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

## Files in this folder

```
homework-2-steganography-and-hex/
├── README.md
└── images/
    ├── sample-cover.jpg     # neutral placeholder cover (before)
    ├── secret.zip           # harmless payload (contains secret.txt)
    └── sample-hidden.jpg    # cover + appended ZIP (after)
```

The original `.docx` write-up is **not** published because its embedded screenshots show
the author's real ID card, photo and name. This README reproduces the same method with
safe placeholder data instead.
