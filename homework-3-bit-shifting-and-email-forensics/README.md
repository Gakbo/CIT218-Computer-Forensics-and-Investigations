# HW3 — Password Tools, Email-Header Forensics & Bit Shifting

![Language](https://img.shields.io/badge/Language-C%23-239120?logo=csharp&logoColor=white)
![Topic](https://img.shields.io/badge/Topic-Email%20Header%20Forensics-0078D6)
![Topic](https://img.shields.io/badge/Topic-Bit%20Shifting-8E44AD)

Homework 3 for **CIT-218: Computer Forensics and Investigations**. Three parts: comparing
file/folder password-protection tools, analyzing e-mail headers, and writing a C# bit-shift
tool to scramble a file.

> ⚠️ **Privacy note — what was changed.** The original Question 2 answer included
> screenshots of real e-mails whose subject/body contained the author's **name, student ID
> and e-mail address**, plus mail-server **IP addresses**. Those screenshots are **not**
> published. Question 3 originally scrambled a file containing the author's name and ID; it
> has been re-run here on the neutral sample `CIT-218 Student - 000000000`. Student ID has
> been removed from the code's output filenames.

**Contents:** [Q1](#question-1--password-protection-tools-compared) ·
[Q2](#question-2--e-mail-header-forensics-gmail-vs-outlook) ·
[Q3](#question-3--bit-shifting-tool-c) ·
[Resources & Links](#-resources--links) ·
[Tools & Gadgets](#%EF%B8%8F-tools--gadgets-and-how-they-were-used) ·
[Key Pictures](#-key-pictures) ·
[Source file map](#%EF%B8%8F-source-file-map)

---

## Question 1 — Password-protection tools compared

A comparison of five tools that protect files/folders with passwords, including what
happens when the password is forgotten:

| Tool | Type | Platforms | Encryption (example) | Recovery option? | If password is forgotten |
|---|---|---|---|---|---|
| **7-Zip** | Encrypted archive | Windows, Linux | AES-256 for `.7z` | No recovery, no hints/keys | Data practically unrecoverable; only brute-force possible |
| **WinRAR** | Encrypted archive | Windows | AES-256 for RAR | No official recovery; optional manual hints | Archive cannot be decrypted |
| **VeraCrypt** | Encrypted container / disk | Windows / macOS / Linux | AES, Serpent, Twofish, … | No password reset; rescue disk only for boot issues | If password + keyfiles lost, data permanently unrecoverable |
| **BitLocker** | Full-disk / volume | Windows Pro/Ent | AES-based | Yes — recovery key acts as backup | If both password and recovery key are lost, data unrecoverable |
| **AxCrypt** | Individual file | Windows, others | AES-128/256 | Account passphrase can be reset (for future files) | Old files may stay locked if original key is lost |

**Takeaway:** strong, modern encryption is designed so that *forgetting the password means
losing the data*. Tools like BitLocker mitigate this with a separate **recovery key** — the
legitimate "backdoor" — rather than any way to break the cipher.

---

## Question 2 — E-mail header forensics (Gmail vs Outlook)

The same message was sent to the author through two clients, and the full headers were
compared. (Screenshots omitted for privacy; the analysis is summarized.)

**Gmail headers** — clean and compact:
- `SPF: PASS`, `DKIM: PASS`, `DMARC: PASS`
- Google-generated `Message-ID`, short routing path, few `Received:` hops
- Easy for an examiner to verify authenticity quickly

**Outlook/Hotmail headers** — longer, more technical:
- Many hop-by-hop `Received:` lines through Microsoft Exchange front-end servers
- Each hop records IP address, timestamp, TLS details and server hostname
- Also shows SPF/DKIM/DMARC results; richer SMTP handshake detail

**Forensic comparison:**

| Feature | Gmail | Outlook |
|---|---|---|
| Readability | Very organized, user-friendly | More complex, more technical |
| Routing hops | Few, simple | Many, detailed |
| Authentication | SPF / DKIM / DMARC shown clearly | SPF / DKIM / DMARC shown |
| Forensic value | Fast sender-authenticity check | Full reconstruction of delivery path |

Both provide reliable forensic metadata (authentication, routing transparency,
traceability). Gmail favors clarity; Outlook favors a complete server-by-server record
that helps reconstruct the exact path a message took — useful when proving chain-of-custody
for an e-mail.

Reference: *Computer Forensics and Investigations*, 7th ed., e-mail header analysis
(pp. 463–464).

---

## Question 3 — Bit-shifting tool (C#)

[`BitShiftFile.cs`](BitShiftFile.cs) reads a text file and prints each byte shifted by
**1–7 bits**, as hex, using two methods:

- **Logical shift** — `(b << bits) & 0xFF`. Bits pushed off the top are lost, so the
  result is **not fully reversible** (information is destroyed). Shift by 8 → all zeros.
- **Circular (rotate) shift** — `((b << bits) | (b >> (8 - bits))) & 0xFF`. Bits that fall
  off the top wrap around to the bottom, so the original **can** be recovered by rotating
  the other way (a rotate by 8 returns the original).

### Build & run

```bash
# compile (Developer Command Prompt / .NET)
csc BitShiftFile.cs
# or: dotnet build

# run against an input file
BitShiftFile.exe input_sample.txt
```

It writes `logical_shift_output.txt` and `circular_shift_output.txt` into an `output/`
folder.

### Sample run (neutral data)

Input — [`input_sample.txt`](input_sample.txt):
```
CIT-218 Student - 000000000
```

Outputs regenerated from that sample:
- [`logical_shift_output.txt`](logical_shift_output.txt)
- [`circular_shift_output.txt`](circular_shift_output.txt)

Example — at a **1-bit** shift the two methods match (these ASCII bytes are all `< 0x80`,
so nothing wraps off the top):
```
1 bit  Logical  : 86 92 A8 5A 64 62 70 40 ...
1 bit  Circular : 86 92 A8 5A 64 62 70 40 ...
```
At a **7-bit** shift they diverge — logical loses the bits pushed off the top (lots of
`00`/`80`), while circular wraps them around:
```
7 bits Logical  : 80 80 00 80 00 80 00 00 ...
7 bits Circular : A1 A4 2A 96 19 98 1C 10 ...
```

**Forensic relevance:** bit-shifting is a simple obfuscation an attacker might use to hide
data from basic keyword searches. Knowing logical vs circular behavior tells an examiner
whether scrambled data can be recovered and how.

**Can the original be recovered?**
- **Logical:** no. Each shift throws away the top bits, and by 7 bits every byte is only
  `00` or `80` — the text is gone for good.
- **Circular:** yes. Rotating right by the same number of bits (or left by `8 − bits`)
  gives back the original bytes exactly.

---

## 📚 Resources & Links

| Resource | Used for |
|---|---|
| Textbook *Guide to Computer Forensics and Investigations*, 7th ed., pp. 463–464 (e-mail headers) | Q2 — which header fields matter. The textbook pages are not included (publisher copyright). |
| [Gmail — Trace an email with its full headers](https://support.google.com/mail/answer/29436) | Q2 — *Show original* in Gmail |
| [Outlook — View internet message headers](https://support.microsoft.com/en-us/office/view-internet-message-headers-in-outlook-cd039382-dc6e-4264-ac74-c048563d212c) | Q2 — message source / properties in Outlook |
| [MxToolbox Email Header Analyzer](https://mxtoolbox.com/EmailHeaders.aspx) | Q2 — optional: turns raw headers into a readable hop table |
| [7-Zip](https://www.7-zip.org/) · [WinRAR](https://www.win-rar.com/) · [VeraCrypt](https://www.veracrypt.fr/) · [BitLocker](https://learn.microsoft.com/en-us/windows/security/operating-system-security/data-protection/bitlocker/) · [AxCrypt](https://axcrypt.net/) | Q1 — the five tools compared |
| [C# bitwise and shift operators](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/bitwise-and-shift-operators) | Q3 — `<<`, `>>`, `&`, `\|` |
| Instructor's C# template (`Q3_Code.docx`) | Q3 — starting point; not included (course material) |

---

## 🛠️ Tools & Gadgets (and how they were used)

| Tool | Question | Method |
|---|---|---|
| 7-Zip, WinRAR, VeraCrypt, BitLocker, AxCrypt | Q1 | Compared on type, platform, encryption, and what happens when the password is lost |
| Gmail (web) | Q2 | Sent a message to self → *More (⋮) → Show original* → read SPF/DKIM/DMARC, `Message-ID`, `Received:` hops |
| Outlook / Hotmail | Q2 | Same message → *View message source / details* → followed every `Received:` hop (server, IP, time, TLS) |
| Notepad | Q3 | Wrote `BitShiftFile.cs` and the input text file |
| C# compiler `csc.exe` (.NET Framework 4.8, C# 5) | Q3 | `csc BitShiftFile.cs` in Command Prompt → `BitShiftFile.exe` |
| Command Prompt | Q3 | `BitShiftFile.exe input.txt` → writes both output files |

**Q3 method, step by step**
1. Read the input file and drop the line breaks.
2. For each character take one byte (`c & 0xFF`).
3. **Logical:** `(b << bits) & 0xFF` — shift left, keep 8 bits.
4. **Circular:** `((b << bits) | (b >> (8 - bits))) & 0xFF` — the bits that fall off the left
   come back on the right.
5. Do it for **1 to 7 bits** in a loop and write each result as hex, one block per shift.

**Changes from the instructor's template:** the program loops 1–7 by itself, so it takes
only the input file (`BitShiftFile.exe [inputfile]`) instead of `[inputfile] [number of bits]`;
it prints the result as **hex** so the scrambled bytes are readable; it skips line breaks;
and it saves both files into an `output\` folder.

---

## 📸 Key Pictures

The original screenshots are **not** published — they show the author's name and student
ID (in the input file, file names and output), e-mail addresses, and a profile picture.
These pictures were **re-created** from the files in this folder, run on the neutral sample.

| # | Picture | What it shows | Done by |
|:---:|:---:|---|---|
| 1 | <a href="images/01-build-and-run.png"><img src="images/01-build-and-run.png" width="360"></a> | Compiling `BitShiftFile.cs` and running it on `input_sample.txt` — it reports the two output files | The author (re-created on sample data) |
| 2 | <a href="images/02-logical-vs-circular.png"><img src="images/02-logical-vs-circular.png" width="360"></a> | Logical vs circular result for every shift from 1 to 7 bits. Logical fills up with `00`/`80`; circular keeps all the bits | The author (re-created on sample data) |

No pictures are shown for Q2 — every header screenshot contained personal e-mail data.

---

## 🗂️ Source file map

| Original file | In this repo |
|---|---|
| `HW3.docx` (the answers) | **Not published** — name, ID, e-mails and headers. Q1–Q3 answers are summarized above. |
| `BitShiftFile.cs` | [`BitShiftFile.cs`](BitShiftFile.cs) — output folder changed from a local drive path to `output`, and the student ID removed from the output file names |
| `BitShiftFile.exe` | Not published — build it from the source with `csc` |
| `input_<ID>.txt` | Replaced by [`input_sample.txt`](input_sample.txt) (neutral text) |
| `logical_shift_output_<ID>.txt`, `circular_shift_output_<ID>.txt` | Replaced by [`logical_shift_output.txt`](logical_shift_output.txt) and [`circular_shift_output.txt`](circular_shift_output.txt), regenerated from the sample |
| `Q3_Code.docx` | Not published — instructor's code template |
| `Pages463-464.pdf` | Not published — textbook pages (cited above) |

## Files in this folder

```
homework-3-bit-shifting-and-email-forensics/
├── README.md
├── BitShiftFile.cs            # the bit-shift tool (student ID removed from output names)
├── input_sample.txt           # neutral sample input
├── logical_shift_output.txt   # regenerated from the sample
├── circular_shift_output.txt  # regenerated from the sample
└── images/                    # re-created pictures (sample data only)
```
