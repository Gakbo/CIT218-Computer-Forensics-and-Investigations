# CIT-218 — Computer Forensics and Investigations

![Course](https://img.shields.io/badge/Course-CIT--218-0B5394)
![Topic](https://img.shields.io/badge/Topic-Digital%20Forensics%20%2F%20DFIR-557C94)
![Tools](https://img.shields.io/badge/Tools-FTK%20Imager%20%C2%B7%20Wireshark%20%C2%B7%20OSForensics-2596CD)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Coursework for **CIT-218: Computer Forensics and Investigations** — a full team
**network-forensics investigation** plus two homework assignments on steganography,
hex editing, e-mail-header analysis and bit shifting.

> 🎓 Dammam Community College · Semester 251

---

## 🔒 Privacy — what was changed before publishing

This is real student coursework, so **personal information was removed or replaced** before
it was made public. Specifically:

- The four **team members' names** and the **advisor's name** are **kept** as project credit —
  they worked on this project together — but **no other personal data** about them is included.
- **Student ID numbers** → **removed** throughout (report, slides, filenames, output data).
- **Document properties** (author / last-modified-by) on every Office file → set to **"CIT-218 Team"**.
- **HW2** was built around the author's **real student ID card, a personal photo and a
  personal video**. None of that media is included — HW2 is reproduced as a method
  write-up using a **neutral placeholder image**. The original `.docx` (whose embedded
  screenshots show the ID card and face) is **not** published.
- **HW3** e-mail screenshots (which showed a name, student ID, e-mail address and mail-server
  IPs) are **not** published; the bit-shift demo was re-run on neutral sample data.

All forensic evidence shown in the project (IP addresses, hashes, carved files, registry
keys) belongs to the **simulated training scenario**, not to any real person.

---

## 📁 What's inside

### 1. `project/` — Network Forensics on a Simulated Corporate Breach

A team DFIR investigation of a simulated internal breach. An employee workstation ("Jo")
was found communicating with an external server; the team acquired and verified multiple
evidence sources and reconstructed the full attack.

**Evidence set:** Windows disk images (Jo, Terry), a USB image, a Linux server image
(`server_raw.dd`), and a network capture (`.pcap`).

**Six-stage workflow:**

| Stage | Focus | Key tools |
|---|---|---|
| 1. Acquisition & imaging | Hash-verify and mount evidence read-only | FTK Imager, PowerShell `Get-FileHash` |
| 2. Network examination | Find attacker IP, suspicious GETs, exported objects | Wireshark |
| 3. Disk examination & carving | Recover deleted / hidden files from unallocated space | OSForensics, ProDiscover |
| 4. Registry & artifacts | USBSTOR, Run keys, UserAssist, Prefetch, ShimCache | Registry Viewer, RegRipper |
| 5. Steganography detection | Find & extract payloads hidden in carved images | StegSolve, ExifTool, `strings`, binwalk |
| 6. Correlation | Build a master timeline of the whole attack | — |

**Headline findings:** internal host `192.168.1.105` contacted external IP
`150.214.142.197`, downloading a suspicious `main-50.pdf` from `local.domain`. Carved
images from unallocated space hid the exfiltrated data (text notes, the PDF, and a ZIP)
using GIF comment chunks, PNG text chunks and appended base64 — later copied to a USB
drive and deleted to cover tracks.

```
project/
├── CIT-218 Network Forensics Investigation - Final Report.docx   # full report (redacted)
├── CIT-218 Network Forensics - Presentation.pptx                 # slide deck (redacted)
├── artifacts/
│   ├── network_timeline.csv / .xlsx   # Stage-2 network event timeline
│   ├── sources.txt                    # tools, commands and evidence sources
│   └── Stego-report.txt               # Stage-5 steganography analysis walkthrough
└── working-documents/
    ├── CIT-218 Project RoadMap.docx                 # team methodology / step-by-step plan
    └── CIT-218 Pre-Report 2 (Progress Report).docx  # Stage 0–6 progress report (59 evidence screenshots)
```

### 2. [`homework-2-steganography-and-hex/`](homework-2-steganography-and-hex/)

Hiding text/ZIPs in files with a hex editor, identifying file types by their hex headers
(magic numbers), and comparing manual appending vs. a steganography tool — demonstrated on
a **placeholder image** with a reproducible before/after ZIP-append.

### 3. [`homework-3-bit-shifting-and-email-forensics/`](homework-3-bit-shifting-and-email-forensics/)

Comparing password-protection tools, e-mail-header forensics (Gmail vs Outlook), and a
**C# bit-shifting tool** (logical vs circular shift) with sample input/output.

---

## ⚠️ Known notes

- The documents are published **as submitted** (apart from the privacy redactions), so some
  formatting quirks from the originals remain.
- Several intermediate drafts (pre-reports, roadmap) existed in the source folder and are
  not included; this repo keeps the final report, final presentation and the data artifacts.

---

## 👥 Team & Roles

Roles and the recommended **semester week** for each member, as set out in the project RoadMap:

| Member | Role | Semester weeks |
|---|---|---|
| **Mohammed Khalil Al Saeed** | Team Leader — acquisition, imaging, timeline coordination, final report | 9–14 |
| **Abdulrahman Nabeel Faisal** | Network Analyst — PCAP / Wireshark examination | 12–13 |
| **Saud Almarri** | Disk Analyst — disk imaging, file carving, recovery | 12–13 |
| **Abdulaziz Almoajil** | Registry & Steganography Analyst — registry artifacts, stego detection | 12–13 |
| **Mustifa** | Report & Demo Specialist — report assembly and presentation (imaging/disk backup) | 11–15 |

Stage-by-stage assignment (from the RoadMap's *Who* / *When*). "When" is the week of the semester:

| Stage | Who | When (semester week) |
|---|---|---|
| 0 — Acquisition & verify evidence | Mohammed (Leader), or any assigned member | Week 9–10 |
| 1 — Create forensic copies (imaging) | Mohammed (Leader) + Mustifa (backup) | Week 11 |
| 2 — Network examination (Wireshark) | Abdulrahman (Network Analyst) | Week 12 |
| 3 — Disk/image examination & carving | Saud (Disk Analyst) + Mustifa (backup) | Week 12 |
| 4 — Registry & artifacts analysis | Abdulaziz (Registry & Stego Analyst) | Week 12–13 |
| 5 — Steganography detection & extraction | Abdulaziz (lead) + Saud (assist) | Week 13 |
| 6 — Correlation & master timeline | Saud + Abdulaziz + Abdulrahman, coordinated by Mohammed | Week 13 |
| 7 — Reports & exports | Mustifa (Report & Demo Specialist) + Mohammed (Leader) | Week 14 |
| 8 — Presentation & demo | All members; Mustifa leads the demo | Week 15 |

---

## 📚 Course Information

| | |
|---|---|
| **Course** | CIT-218: Computer Forensics and Investigations |
| **Project** | Network Forensics on a Simulated Corporate Breach (Team 2A) |
| **Semester** | 251 |
| **Advisor** | Dr. Muhammed Faisal |
| **Maintainer** | [Gakbo](https://github.com/Gakbo) |

---

## 📄 License

Licensed under the [MIT License](LICENSE). Third-party tool logos and any stock images in
the presentation belong to their respective owners.
