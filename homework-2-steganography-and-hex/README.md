# HW2 — Steganography & Hex Editing

![Topic](https://img.shields.io/badge/Topic-Steganography-6D4C41)
![Tool](https://img.shields.io/badge/Tool-Hex%20Editor%20(WinHex%2FHxD)-1565C0)
![Tool](https://img.shields.io/badge/Tool-OpenPuff-8E44AD)

Homework 2 for **CIT-218: Computer Forensics and Investigations**. It covers three
techniques: hiding text in a file with a hex editor, identifying file types by their
hex header signatures, and hiding a ZIP archive inside an image (manually and with a
steganography tool).

> ⚠️ **Privacy note — what was changed.**
> The original homework required using **an image of the author's own student ID card**,
> **a personal photo**, and **a short personal video** as the cover/demo files. Those
> files contain real personal data (name, national ID number, date of birth, blood
> group, face) and are **deliberately NOT included here.** Everything below is
> reproduced with a **neutral placeholder image** (`images/sample-cover.jpg`) and a
> harmless sample secret, so the method is fully demonstrated without exposing anyone's
> identity. The author's name and student ID have likewise been removed throughout.

**Contents:** [Q1](#question-1--hide-text-in-a-file-and-reveal-it-with-a-hex-editor) ·
[Q2](#question-2--identify-file-types-by-their-hex-header-magic-numbers) ·
[Q3](#question-3--hide-a-zip-inside-an-image-manual--tool) ·
[Resources & Links](#-resources--links) ·
[Tools & Gadgets](#%EF%B8%8F-tools--gadgets-and-how-they-were-used) ·
[Key Pictures](#-key-pictures) ·
[Source file map](#%EF%B8%8F-source-file-map)

---

## Question 1 — Hide text in a file and reveal it with a Hex Editor

**Method (copy / append):** a hex editor (WinHex or HxD) lets you add bytes to the end
of a file without disturbing how a viewer renders it. A short text message (for example
a name) is appended after a file's normal end-of-data marker; the picture still opens
normally, but the hidden text is visible when the file is opened in a hex editor and you
scroll to the end.

**Reveal:** open the file in the hex editor, read the ASCII column on the right, and the
appended text appears after the image's real data.

---

## Question 2 — Identify file types by their hex header (magic numbers)

Every file format starts with a signature at **offset 0**. Opening files in a hex editor
and reading the first bytes lets a forensic examiner confirm a file's true type,
regardless of its extension. The headers observed in this exercise:

| File type | Hex header (offset 0) | Notes |
|---|---|---|
| `.docx` / `.xlsx` / `.pptx` | `50 4B 03 04 14 00 06 00` | All Office Open XML files are ZIP containers → start with `PK..` (`50 4B`) |
| `.jpg` | `FF D8 FF E0 00 10 4A 46` | JPEG / JFIF |
| `.gif` | `47 49 46 38 39 61` | ASCII `GIF89a` |
| `.mp3` | `FF FB` (or `49 44 33` for ID3) | MPEG audio frame sync |
| `.mp4` | `00 00 00 18 66 74 79 70` | `....ftyp` box |

Each file also has a **hash value** (MD5 / SHA-256) that acts as a unique fingerprint —
changing a single byte changes the hash, which is how investigators prove a file has not
been altered. (The actual hashes in the original submission were computed over files that
contained the author's name/ID, so they are not reproduced here.)

---

## Question 3 — Hide a ZIP inside an image (manual + tool)

### Part A — Reveal the secret key in the handout's `spamcarver.jpg`

The handout (based on the InfoSec Institute article *"Steganography: What your eyes don't
see"*) gives a CTF picture, `spamcarver.jpg`, with a key hidden inside it. The name is the
hint: **file carving**. The steps, with the offsets found in that file:

1. Open `spamcarver.jpg` in the hex editor. It starts with `FF D8` (JPEG Start-Of-Image) as normal.
2. Search for the JPEG end marker `FF D9`. There are **two** hits — `0xCB8C` and `0xE829` —
   which is a sign that something is stuck on after the picture.
3. Right after the first one, at **`0xCB8E`**, comes `50 4B 03 04` — a ZIP header.
   The ZIP's end record `50 4B 05 06` is at **`0xFA01`**, and the file ends at `0xFA17`.
4. Select from `0xCB8E` to the end → **Copy Block → Into New File** → save as a `.zip`.
5. The ZIP holds one file whose name is **eight spaces**, which won't extract. In the hex
   editor, replace the `20 20 20 20 20 20 20 20` name (it appears twice — local header and
   central directory) with a normal name.
6. Extract it: the file inside is another **JPEG**. Rename it to `.jpg` and open it — the
   key is written in the picture.

`spamcarver.jpg` and the handout belong to their authors, so they are not included here.
The [article](https://resources.infosecinstitute.com/topic/steganography-what-your-eyes-dont-see/)
explains the same steps.

### Part B — Append a ZIP to an image with a hex editor

A ZIP archive can be appended to the end of a JPEG. Image viewers stop reading at the
JPEG end-of-image marker, so the picture still displays; a ZIP tool, reading from the
end, still finds the archive. This folder contains a **working, reproducible demo** built
on the placeholder image:

| File | Size (bytes) | What it is |
|---|---|---|
| `images/sample-cover.jpg` | 56,771 | Clean placeholder image (the "before" file) |
| `images/secret.zip` | 181 | A ZIP containing a harmless `secret.txt` |
| `images/sample-hidden.jpg` | 56,952 | Cover **+** appended ZIP (`56,771 + 181`) |

**Hex markers of the embedded ZIP (inside `sample-hidden.jpg`):**

| Marker | Hex value | Location |
|---|---|---|
| ZIP local-file-header (start) | `50 4B 03 04` | offset **56,771** (right after the cover's bytes) |
| ZIP end-of-central-directory (end) | `50 4B 05 06` | near the end of the file |

**Retrieve it (as in the original, using a hex editor):**
1. Open `sample-hidden.jpg` in WinHex/HxD.
2. Select from the first `50 4B 03 04` to the final `50 4B 05 06` (plus the EOCD's trailing bytes).
3. **Copy Block → New File → save as `secret.zip`.**
4. Extract it — `secret.txt` opens normally.

Or from a shell, carve it directly:
```bash
# everything from the ZIP signature onward is a valid archive
dd if=sample-hidden.jpg bs=1 skip=56771 of=recovered.zip
unzip recovered.zip
```

### Part C — Hide data with a steganography tool (OpenPuff)

The original used **OpenPuff** with a **BMP** cover (the tool requires lossless formats
such as BMP). Unlike the manual append in Part B — which simply tacks the payload onto the
end and therefore **increases the file size** — a true steganography tool embeds the
message *inside* the pixel data (e.g. least-significant-bit encoding), so the stego image
is the **same size** as the original and the change is not visible.

**Comparison of the two approaches:**

| Approach | File size after hiding | Detectability |
|---|---|---|
| Manual ZIP append (Part B) | Larger (cover + payload) | Easy — visible as extra bytes / a ZIP signature at the end in a hex editor |
| Stego tool / LSB (Part C) | Same as original | Harder — needs statistical / LSB analysis to detect |

---

## 📚 Resources & Links

| Resource | Used for |
|---|---|
| Course handouts *StegAndHexEditor* (`.docx` and `_2.pdf`) | Q1 and Q3 — step-by-step guide. Not included (course material). |
| [InfoSec Institute — *Steganography: What your eyes don't see*](https://resources.infosecinstitute.com/topic/steganography-what-your-eyes-dont-see/) | Q3a — the `spamcarver.jpg` walkthrough the handout is based on |
| [Gary Kessler — File Signatures table](https://www.garykessler.net/library/file_sigs.html) | Q2 — checking the "actual" hex headers found online |
| [Wikipedia — List of file signatures](https://en.wikipedia.org/wiki/List_of_file_signatures) | Q2 — second source for magic numbers |
| [WinHex (X-Ways)](https://www.x-ways.net/winhex/) · [HxD](https://mh-nexus.de/en/hxd/) | Q1–Q3 — hex editors |
| [OpenPuff](https://embeddedsw.net/OpenPuff_Steganography_Home.html) | Q3c — steganography tool |

---

## 🛠️ Tools & Gadgets (and how they were used)

| Tool | Question | Method |
|---|---|---|
| **WinHex / HxD** (hex editor) | Q1, Q2, Q3 | Read headers at offset 0; *Find Hex Values* for `FF D9` and `50 4B 03 04`; *Copy Block → Into New File* to carve out a ZIP; edit bytes in place |
| **Copy method** (from the handout) | Q1 | Join a short text onto the end of an image so the text sits after the image data |
| **Word, Excel, PowerPoint** | Q2 | Made one sample file of each type to read its header |
| **Photo and short video** | Q2 | Made `.jpg`, `.gif`, `.mp3`, `.mp4` samples (personal files — not published) |
| **Hash calculator** (SHA-224 / SHA-256) | Q2 | Hash of each file as its fingerprint |
| **ZIP tool** (Windows / 7-Zip) | Q3 | Made the ZIP to hide, and opened the carved ZIP |
| **OpenPuff** | Q3c | Hid a message inside a **BMP** (lossless) cover with a password; the stego BMP stayed the **same size** |

**Method in short**
1. **Hide (append):** put the payload *after* the cover's end marker (`FF D9` for JPEG).
   Viewers stop at the marker, so the picture looks the same; the file is bigger.
2. **Find:** in the hex editor, look for a second end marker or a known header
   (`50 4B 03 04` = ZIP) after the real end of the file.
3. **Carve:** copy from the header to the end record (`50 4B 05 06` + 18 bytes) into a new file.
4. **Compare:** appending makes the file larger; a stego tool like OpenPuff hides the data
   inside the pixels, so the size stays the same and a hex editor shows nothing obvious.

---

## 📸 Key Pictures

The original screenshots are **not** published — they show the author's ID card, face,
name and student ID. These pictures were **re-created** from the placeholder files in this
folder, so they show the same thing with no personal data.

| # | Picture | What it shows | Done by |
|:---:|:---:|---|---|
| 1 | <a href="images/sample-cover.jpg"><img src="images/sample-cover.jpg" width="170"></a> <a href="images/sample-hidden.jpg"><img src="images/sample-hidden.jpg" width="170"></a> | Before and after: `sample-cover.jpg` (56,771 bytes) and `sample-hidden.jpg` (56,952 bytes). They look the same — the 181-byte ZIP is only visible in a hex editor | The author (placeholder) |
| 2 | <a href="images/hex-views/01-hex-jpeg-header.png"><img src="images/hex-views/01-hex-jpeg-header.png" width="360"></a> | Q2 — a JPEG header at offset 0: `FF D8 FF E0`, then `JFIF` | The author (re-created) |
| 3 | <a href="images/hex-views/02-hex-zip-start.png"><img src="images/hex-views/02-hex-zip-start.png" width="360"></a> | Q3b — the picture ends with `FF D9`, and the ZIP header `50 4B 03 04` starts right after it at offset 56,771 (`0xDDC3`); the hidden file name `secret.txt` is readable | The author (re-created) |
| 4 | <a href="images/hex-views/03-hex-zip-end.png"><img src="images/hex-views/03-hex-zip-end.png" width="360"></a> | Q3b — the ZIP's end record `50 4B 05 06` at `0xDE62`, in the last 22 bytes of the file | The author (re-created) |

---

## 🗂️ Source file map

| Original file | In this repo |
|---|---|
| `HW2 (1).docx` (the answers) | **Not published** — screenshots of the ID card, face, name and ID. Method summarized above. |
| `ID.jpg`, `ID - Copy.jpg/.bmp`, `ID - Copy_steg.bmp`, `hidden.jpg`, `hidden2.jpg` | **Not published** — the real ID card (and copies with data hidden inside). Replaced by `images/sample-cover.jpg` and `images/sample-hidden.jpg`. |
| Personal sample files (`.docx`, `.xlsx`, `.pptx`, `.txt`, `.gif`, `.jpg`, `.mp3`, `.mp4`, `.zip`) | **Not published** — they hold the author's name, ID, photo and video. Their headers are listed in the Q2 table. |
| `spamcarver.jpg`, carved `.zip` files | Not published — the handout's CTF file (see Q3a) |
| `StegAndHexEditor.docx`, `StegAndHexEditor_2.pdf` | Not published — course handouts |

## Files in this folder

```
homework-2-steganography-and-hex/
├── README.md
└── images/
    ├── sample-cover.jpg     # neutral placeholder cover (before)
    ├── secret.zip           # harmless payload (contains secret.txt)
    ├── sample-hidden.jpg    # cover + appended ZIP (after)
    └── hex-views/           # re-created hex-editor pictures of the files above
```

The original `.docx` write-up is **not** published because its embedded screenshots show
the author's real ID card, photo and name. This README reproduces the same method with
safe placeholder data instead.
