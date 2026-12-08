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

---

## Files in this folder

```
homework-3-bit-shifting-and-email-forensics/
├── README.md
├── BitShiftFile.cs            # the bit-shift tool (student ID removed from output names)
├── input_sample.txt           # neutral sample input
├── logical_shift_output.txt   # regenerated from the sample
└── circular_shift_output.txt  # regenerated from the sample
```
