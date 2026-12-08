# CIT-218 — Computer Forensics and Investigations

![Course](https://img.shields.io/badge/Course-CIT--218-0B5394)
![Topic](https://img.shields.io/badge/Topic-Digital%20Forensics%20%2F%20DFIR-557C94)
![Tools](https://img.shields.io/badge/Tools-FTK%20Imager%20%C2%B7%20Wireshark%20%C2%B7%20OSForensics-2596CD)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

Coursework for **CIT-218: Computer Forensics and Investigations** — a full team
**network-forensics investigation** plus two homework assignments on steganography,
hex editing, e-mail-header analysis and bit shifting.

> 🎓 Dammam Community College · Semester 251

**Contents:** [Privacy](#-privacy--what-was-changed-before-publishing) ·
[What's inside](#-whats-inside) ·
[Evidence & Resources](#-evidence-resources--links) ·
[Tools & Gadgets](#%EF%B8%8F-tools--gadgets-and-how-they-were-used) ·
[Key Pictures](#-key-pictures) ·
[Exported Tool Reports](#-exported-tool-reports) ·
[Source file map](#%EF%B8%8F-source-file-map) ·
[Team & Roles](#-team--roles) ·
[Course Information](#-course-information)

---

## 🔒 Privacy — what was changed before publishing

This is real student coursework, so **personal information was removed or replaced** before
it was made public. Specifically:

- The four **team members' names** and the **advisor's name** are **kept** as project credit —
  they worked on this project together — but **no other personal data** about them is included.
- **Student ID numbers** → **removed** throughout (report, slides, proposal, filenames, output data).
  The proposal and the RoadMap also name a fifth student who appears in the early planning
  documents but not in the final report; his name was left as written and his ID removed.
- **Document properties** (author / last-modified-by) on every Office file → set to **"CIT-218 Team"**.
- **HW2** was built around the author's **real student ID card, a personal photo and a
  personal video**. None of that media is included — HW2 is reproduced as a method
  write-up using a **neutral placeholder image**. The original `.docx` (whose embedded
  screenshots show the ID card and face) is **not** published.
- **HW3** e-mail screenshots (which showed a name, student ID, e-mail address and mail-server
  IPs) are **not** published; the bit-shift demo was re-run on neutral sample data.

All forensic evidence shown in the project (IP addresses, hashes, carved files, registry
keys, user names such as "Jo" and "Terry") belongs to the **simulated M57-Patents training
scenario**, not to any real person.

---

## 📁 What's inside

### 1. `project/` — Network Forensics on a Simulated Corporate Breach

A team DFIR investigation of a simulated internal breach. An employee workstation ("Jo")
was found communicating with an external server; the team acquired and verified multiple
evidence sources and reconstructed the full attack.

**Evidence set:** Windows disk images (Jo, Terry), a USB image, a Linux server image
(`server_raw.dd`), and a network capture (`.pcap.gz`). See [Evidence & Resources](#-evidence-resources--links).

**Six-stage workflow:**

| Stage | Focus | Key tools |
|---|---|---|
| 1. Acquisition & imaging | Hash-verify and mount evidence read-only | FTK Imager, PowerShell `Get-FileHash` / `certutil` |
| 2. Network examination | Find attacker IP, suspicious GETs, exported objects | Wireshark |
| 3. Disk examination & carving | Recover deleted / hidden files from unallocated space | OSForensics, ProDiscover |
| 4. Registry & artifacts | USBSTOR, Run keys, UserAssist, Prefetch, ShimCache | Registry Viewer, RegRipper |
| 5. Steganography detection | Find & extract payloads hidden in carved images | steghide, StegSolve, Forensically, ExifTool, `strings` |
| 6. Correlation | Build a master timeline of the whole attack | Excel, OSForensics timeline |

**Headline findings:** internal host `192.168.1.105` contacted external IP
`150.214.142.197`, downloading a suspicious `main-50.pdf` from `local.domain`. Carved
images from unallocated space hid the exfiltrated data (text notes, the PDF, and a ZIP)
using GIF comment chunks, PNG text chunks and appended base64 — later copied to a USB
drive and deleted to cover tracks.

```
project/
├── CIT-218 Project Proposal.docx                                 # Week 9 proposal: idea, tools, roles, weekly plan
├── CIT-218 Network Forensics Investigation - Final Report.docx   # full report
├── CIT-218 Network Forensics - Presentation.pptx                 # slide deck (22 slides)
├── artifacts/
│   ├── network_timeline.csv / .xlsx   # Stage-2 network event timeline
│   ├── sources.txt                    # tools, commands and evidence sources
│   └── Stego-report.txt               # Stage-5 steganography analysis walkthrough
├── exported-reports/                  # raw exports from OSForensics (see "Exported Tool Reports")
│   ├── carving/                       # deleted-file carving results (Jo, Terry) — .csv + .html
│   ├── timelines/                     # user-activity timelines (Jo, Terry) — .csv + .html
│   ├── keyword-search/                # 12 indexed keyword searches — .csv
│   └── carved-carriers/               # the 4 carved images used as stego carriers
├── images/                            # key screenshots shown in this README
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

## 📦 Evidence, Resources & Links

### Evidence downloaded or created

Four of the five evidence files come from the public **Digital Corpora 2009-M57-Patents**
scenario (a fictional patent-search company, built for forensics teaching). The Linux image
was made by the team.

| Evidence | File | Extension / format | Where it came from | Size | Acquired by |
|---|---|---|---|---|---|
| Jo's workstation (primary victim) | `jo-2009-12-11-001.E01` | **`.E01`** — EnCase / Expert Witness disk image, Windows (NTFS) | [M57 redacted drive images](https://downloads.digitalcorpora.org/corpora/scenarios/2009-m57-patents/drives-redacted/jo-2009-12-11-001.E01) | 5.9 GB | Mohammed Khalil Al Saeed |
| Terry's workstation (secondary) | `terry-2009-12-11-001.E01` | **`.E01`** — Windows (NTFS) | [M57 redacted drive images](https://downloads.digitalcorpora.org/corpora/scenarios/2009-m57-patents/drives-redacted/terry-2009-12-11-001.E01) | 10.6 GB | Mohammed Khalil Al Saeed |
| Jo's USB flash drive | `jo-work-usb-2009-12-11.E01` | **`.E01`** — USB image (FAT32) | [M57 USB images](https://downloads.digitalcorpora.org/corpora/scenarios/2009-m57-patents/usb/jo-work-usb-2009-12-11.E01) | 118 MB | Abdulrahman Nabeel Faisal |
| Network traffic | `net-2009-12-11-12_00.pcap.gz` | **`.pcap.gz`** — gzip-compressed packet capture (opens in Wireshark) | [M57 network traffic](https://downloads.digitalcorpora.org/corpora/scenarios/2009-m57-patents/net/net-2009-12-11-12%3A00.pcap.gz) — online the name has a `:` (`12:00`), which Windows saves as `12_00` | 8 MB | Abdulrahman Nabeel Faisal |
| Linux server | `server_raw.dd` | **`.dd`** — raw (bit-for-bit) disk image | **Created by the team**: a Kali Linux VM in VirtualBox with Apache and a planted `secret.txt`, exported from `.vdi` with `VBoxManage clonemedium … --format RAW` (see [`sources.txt`](project/artifacts/sources.txt)) | ~20 GB | Saud Almarri |

The large evidence images themselves are **not** stored in this repository — download them
from the links above. The "acquired by" column follows the report's chain-of-custody table.

**Hashes recorded by the team** (transcribed from the Pre-Report 2 screenshots):

| File | Algorithm | Hash |
|---|---|---|
| `jo-2009-12-11-001.E01` (original) | SHA-256 | `8e5035afa164d89d69c7d6316a4f0ac0e995e4b9a00e558000ffde2e8238dded` |
| `server_raw.dd` | MD5 | `9D13C5A643E86FFBCCA253AF50B9B5C3` |
| `server_raw.dd` | SHA-256 | `C30FEB8A45F5764915BF2681B3AED26EEBF0C798E80B97B0B17127B961A0A570` |

The FTK Imager verification of the working copies (Jo, Jo-USB, Terry) all reported
**Match** for MD5 and SHA-1 — see picture 2 below and Stage 1 of the Pre-Report.

### File extensions used in this project

| Extension | What it is |
|---|---|
| `.E01` (and `.E02`…) | EnCase / Expert Witness Format forensic image — compressed, with built-in hashes and case metadata |
| `.dd` | Raw disk image — an exact sector-by-sector copy, no compression or metadata |
| `.pcap` / `.pcap.gz` | Packet capture (libpcap format), here gzip-compressed |
| `.vdi` | VirtualBox virtual disk (source of `server_raw.dd`) |
| `.csv` / `.html` / `.xlsx` | Exported tool reports and timelines |
| `.OSFCase`, `.OSFMeta`, `.osflog`, `.zdat` | OSForensics case, device, log and index files (kept locally, not published) |
| `.cer` | The two "certificate" objects exported from the PCAP (`36b3335e000500013491.cer`, `61166d2f000400000020.cer`) |
| `.lnk`, `.pf`, `NTUSER.DAT`, `SYSTEM`, `SOFTWARE` | Windows shortcut, Prefetch and registry-hive artifacts examined in Stage 4 |
| `.docx` / `.pptx` | Report, proposal, RoadMap and presentation |

### Resources & links

**Evidence sources**
- Digital Corpora — 2009-M57-Patents scenario: <https://digitalcorpora.org/corpora/scenarios/m57-patents-scenario/>
- All M57 downloads (drives, USB, RAM, network): <https://downloads.digitalcorpora.org/corpora/scenarios/2009-m57-patents/>
- NIST CFReDS — Windows registry data set (reference): <https://cfreds-archive.nist.gov/winreg/cfreds-2017-winreg/cfreds-2017-winreg.html>
- Malware-Traffic-Analysis training exercises (PCAP reference): <https://www.malware-traffic-analysis.net/training-exercises.html>

**Tool documentation**
- FTK Imager (Exterro / AccessData): <https://www.exterro.com/digital-forensics-software/ftk-imager>
- OSForensics (PassMark): <https://www.osforensics.com/>
- Wireshark User's Guide: <https://www.wireshark.org/docs/>
- RegRipper 3.0: <https://github.com/keydet89/RegRipper3.0>
- StegSolve — Java tool for viewing image bit-planes (the ctf-tools link in the slides no longer works)
- Steghide: <https://steghide.sourceforge.net/>
- ExifTool: <https://exiftool.org/>
- Forensically (online image forensics): <https://29a.ch/photo-forensics/>
- Autopsy / The Sleuth Kit: <https://www.autopsy.com/>

**Course materials** (used as guidance only — instructor files, not included here): the
CIT-218 *Project Description*, *Project Checklist* and the *Chapter 07 sample evidence*
exercise, plus the textbook *Guide to Computer Forensics and Investigations*.

---

## 🛠️ Tools & Gadgets (and how they were used)

### Lab setup

| Item | Role |
|---|---|
| Windows analysis PC | Main forensic workstation; evidence kept in `Evidence_raw\`, working copies in `EvidenceCopies\`, plus `exports\`, `logs\`, `reports\` folders |
| Oracle VM VirtualBox + Kali Linux VM | Built the Linux "server" evidence (Apache + planted file), then cloned its disk to `server_raw.dd` |
| Read-only mounting | Every image was opened read-only (FTK Imager / OSForensics / ProDiscover) — no writes to evidence |
| Chain-of-custody log | `chain_of_custody.csv` + `hashes.txt` recorded who touched which file, when, and its hash |

### Forensic tools

| Tool | Version (as recorded) | Stage | Method — what it was used for |
|---|---|---|---|
| **FTK Imager** | 4.x | 1 | *Add Evidence Item* to open each `.E01`; *Create Image* to make working copies; *Verify Drive/Image* to compare MD5/SHA-1 of copy vs. source |
| **PowerShell `Get-FileHash` / `certutil -hashfile`** | Windows built-in | 0–1, 3 | SHA-256 / MD5 of downloads, copies and every carved file, written to `hashes.txt` |
| **ProDiscover Basic** | 8.x | 1, 3 | Second tool to mount the images read-only and cross-check the partitions and files |
| **Wireshark** (+ tshark) | 4.x | 2 | *Statistics → Conversations / Endpoints / Flow Graph* to find the busy external IP; filter `http.request`; *Follow → TCP Stream*; *File → Export Objects → HTTP* to save `main-50.pdf` and the two `.cer` files |
| **OSForensics** | case file v11.1 (report says 9.1) | 3–4, 6 | Case `CIT218_TeamX` with 4 devices; *Deleted Files Search* with carving enabled; *Create Index* + keyword search; *User Activity* timeline; exports to CSV/HTML |
| **Autopsy / Sleuth Kit** | — | 3 | Secondary carving run to confirm the OSForensics results |
| **AccessData Registry Viewer** | — | 4 | Loaded `SYSTEM`, `SOFTWARE`, `NTUSER.DAT`: `USBSTOR`, `Run`/`RunOnce`, `UserAssist` (ROT13), ShimCache |
| **RegRipper** | 2.8 / 3.0 | 4 | Automated parsing of the same hives (`run`, `usb` plugins) to double-check |
| **steghide** | 0.5.1 (win32) | 5 | `steghide info <file>` on each candidate image |
| **stegseek** | — | 5 | Brute-force check for steghide passphrases (nothing found) |
| **StegSolve** | — | 5 | Cycled colour planes and LSB layers looking for hidden pixels |
| **Forensically** (web) | — | 5 | Error Level Analysis, Noise Analysis, Level Sweep, PCA, Clone Detection |
| **ExifTool** | 12.x | 5 | Showed the custom PNG `tEXt` chunks (`stego_payload_type`, `stego_payload_data`) |
| **`strings` / `grep` / `base64`** (WSL) | — | 5 | Found the `HIDDEN_…_START` markers in the JPEGs and decoded the base64 payloads |
| **HxD / Notepad++ / IrfanView** | — | 3, 5 | Hex view of carved files (GIF comment block), file info, text editing |
| **Microsoft Excel** | — | 2, 6 | `network_timeline.xlsx` and the master timeline chart |

### Method in short

1. **Acquire & verify** — download the M57 images and PCAP, build `server_raw.dd`, hash
   everything, make working copies with FTK Imager and verify they match.
2. **Network** — in Wireshark, find the internal host talking to an unknown external IP,
   isolate the HTTP `GET /main-50.pdf` to `local.domain`, export the objects, and log the
   key timestamps (≈ 936.29 s and 936.75 s into the capture).
3. **Disk** — index and carve Jo's image in OSForensics; 1,604 items searched, 259 carved
   files found; pull out the four image files at the offsets `0x3A2D83000`, `0x6E9D5B000`,
   `0x708C1D000`, `0x2781A6000`; build per-image timelines.
4. **Registry & artifacts** — check USB history, autoruns, UserAssist, Prefetch and
   ShimCache to place program runs and the USB insertion on the timeline.
5. **Steganography** — the team hid four payloads in copies of the carved images and then
   detected them:

   | Carrier | Hiding method | Payload | How it was detected |
   |---|---|---|---|
   | GIF `0x3A2D83000` | GIF Comment Extension | `hidden_part1.txt` (IPs, attacker host) | Hex viewer / GIF comment |
   | JPG `0x6E9D5B000` | Text appended after the JPEG end marker, between `HIDDEN_STEGO_PART2` markers | `hidden_part2.txt` (filenames, URLs, timestamps) | `strings` |
   | JPG `0x708C1D000` | Base64 of the PDF appended, between `HIDDEN_MAIN50_PDF_B64` markers | `main-50.pdf` | `strings` + `base64 -d` |
   | PNG `0x2781A6000` | Base64 ZIP stored in PNG `tEXt` chunks | `payload.zip` (all parts + summary) | `exiftool` + `base64 -d` + unzip |

   Signature tools (steghide/stegseek, StegSolve, Forensically) found **nothing** — the
   custom methods leave no steghide header — which is the lesson of this stage.
6. **Correlate** — merge network, disk, registry and stego findings into one master timeline.

---

## 📸 Key Pictures

Who did each step follows the RoadMap's *Who:* assignments and the analyst names written in
the reports. Click a picture to open it full size.

| # | Picture | What it shows | Stage | Done by |
|:---:|:---:|---|:---:|---|
| 1 | <a href="project/images/01-evidence-raw-files.png"><img src="project/images/01-evidence-raw-files.png" width="300"></a> | The `Evidence_raw` folder after downloading: the three M57 `.E01` images and the `.pcap.gz` capture, with their sizes | 0 | Mohammed Khalil Al Saeed |
| 2 | <a href="project/images/02-ftk-verify-jo-copy.png"><img src="project/images/02-ftk-verify-jo-copy.png" width="300"></a> | FTK Imager *Verify Results* for the working copy `jo-2009-copy.E01` — MD5 and SHA-1 both **Match**, no bad blocks | 1 | Mohammed Khalil Al Saeed |
| 3 | <a href="project/images/03-wireshark-conversations.png"><img src="project/images/03-wireshark-conversations.png" width="300"></a> | Wireshark *Statistics → Conversations*: the traffic overview used to spot the busy hosts | 2 | Abdulrahman Nabeel Faisal |
| 4 | <a href="project/images/04-wireshark-http-get-main50.png"><img src="project/images/04-wireshark-http-get-main50.png" width="300"></a> | HTTP filter showing the victim `192.168.1.105` requesting `main-50.pdf` from the attacker `150.214.142.197` | 2 | Abdulrahman Nabeel Faisal |
| 5 | <a href="project/images/05-osforensics-deleted-files-carving.png"><img src="project/images/05-osforensics-deleted-files-carving.png" width="300"></a> | OSForensics *Deleted Files Search* with carving on Jo's image — 1,604 items searched, 259 carved files found | 3 | Saud Almarri |
| 6 | <a href="project/images/06-osforensics-user-activity.png"><img src="project/images/06-osforensics-user-activity.png" width="300"></a> | OSForensics *User Activity* on Jo's workstation — Shellbags, Prefetch and UserAssist entries (1,196 items) | 3 | Saud Almarri |
| 7 | <a href="project/images/07-registry-viewer-usbstor.png"><img src="project/images/07-registry-viewer-usbstor.png" width="300"></a> | Registry Viewer on the `SYSTEM` hive — `USBSTOR` lists the Generic, Imation and USB 2.0 flash drives | 4 | Abdulaziz Almoajil |
| 8 | <a href="project/images/08-steghide-info.png"><img src="project/images/08-steghide-info.png" width="300"></a> | `steghide info` on the stego candidates — no data extracted, and GIF not supported | 5 | Abdulaziz Almoajil |
| 9 | <a href="project/images/09-stego-report.png"><img src="project/images/09-stego-report.png" width="300"></a> | The Stage-5 stego report: which carved image hides which payload and how | 5 | Abdulaziz Almoajil |
| 10 | <a href="project/images/10-master-timeline.png"><img src="project/images/10-master-timeline.png" width="300"></a> | Master timeline chart built from the network timeline (GET `main-50.pdf` → PDF payload sent) | 6 | Saud, Abdulaziz and Abdulrahman, coordinated by Mohammed |

### The four carved carrier images

Recovered by **Saud Almarri** with OSForensics carving (Stage 3) from the unallocated space
of Jo's image, and named after their byte offsets. These are the **original carved files**
(the scenario's pictures, before any payload was added); the stego copies with the hidden
payloads are described in the [Stego report](project/artifacts/Stego-report.txt).

| GIF `0x3A2D83000` | JPG `0x6E9D5B000` | JPG `0x708C1D000` | PNG `0x2781A6000` |
|:---:|:---:|:---:|:---:|
| <img src="project/exported-reports/carved-carriers/carved_0x3A2D83000.gif" width="190"> | <img src="project/exported-reports/carved-carriers/carved_0x6E9D5B000.jpg" width="190"> | <img src="project/exported-reports/carved-carriers/carved_0x708C1D000.jpg" width="190"> | <img src="project/exported-reports/carved-carriers/carved_0x2781A6000.png" width="190"> |
| A printer *Cover Page* dialog | A small web-page screenshot | A LaCie hard-drive setup screen | A page of a US patent (fits M57's patent-search business) |
| → `hidden_part1.txt` | → `hidden_part2.txt` | → `main-50.pdf` | → `payload.zip` |

---

## 📊 Exported Tool Reports

The checklist asks for exported reports (HTML/CSV). These are the raw exports from the
team's OSForensics case, published unchanged (they contain only M57 scenario data):

| Folder | Files | Contents |
|---|---|---|
| [`exported-reports/carving/`](project/exported-reports/carving/) | `carving_jo.csv/.html`, `carving_terry.csv/.html` | Every carved file: name, location (byte offset), estimated quality, size |
| [`exported-reports/timelines/`](project/exported-reports/timelines/) | `jo_timeline.csv/.html`, `terry_timeline.csv/.html` | Most-recently-used files, shortcuts, user and evidence location for each workstation |
| [`exported-reports/keyword-search/`](project/exported-reports/keyword-search/) | 12 × `search_<term>.csv` | Index searches for `companyname`, `confidential`, `invoice`, `jo`, `key`, `malware`, `password`, `patents`, `secret`, `terry`, `update`, `usb` |
| [`exported-reports/carved-carriers/`](project/exported-reports/carved-carriers/) | 4 images | The carved stego carriers shown above |

**OSForensics case folder (not published):** the team's case `CIT218_TeamX` (OSForensics
11.1) held four devices — `JO_Workstation`, `JO_USB`, `TERRY_Workstation`, `SERVER_LINUX` —
plus the full-text index `CIT218_Index`. It is a 41 MB tool database (`.OSFCase`, `.OSFMeta`,
`.zdat`) that only opens in OSForensics, so only its exports are included here.

---

## ⚠️ Known notes

- The documents are published **as submitted** (apart from the privacy redactions), so some
  formatting quirks from the originals remain.
- The Pre-Report 2 (and slide 16) recorded **no malicious Run key** and **no stego content**
  in the first candidate images, while the final report describes the planned scenario
  (a fake `javaupdate.exe` Run key and the four stego payloads). Both are kept as they were
  written.
- The tool versions differ a little between documents (e.g., OSForensics 9.1 in the report,
  v10 in the slides, 11.1 in the case file).
- Earlier drafts (Pre-Report 1, Stage 2 draft, older presentations) are not included.

---

## 🗂️ Source file map

How the team's original files map to this repository (all were checked against the
latest versions in the course folder):

| Original file | In this repo |
|---|---|
| `CIT-218 Final Report2.docx` | [`project/CIT-218 Network Forensics Investigation - Final Report.docx`](project/CIT-218%20Network%20Forensics%20Investigation%20-%20Final%20Report.docx) |
| `CIT-218 Pre-Report2.docx` | [`project/working-documents/CIT-218 Pre-Report 2 (Progress Report).docx`](project/working-documents/CIT-218%20Pre-Report%202%20(Progress%20Report).docx) |
| `CIT-218_Presentation.pptx` | [`project/CIT-218 Network Forensics - Presentation.pptx`](project/CIT-218%20Network%20Forensics%20-%20Presentation.pptx) |
| `RoadMap.docx` | [`project/working-documents/CIT-218 Project RoadMap.docx`](project/working-documents/CIT-218%20Project%20RoadMap.docx) |
| `Project_Proposal .docx` | [`project/CIT-218 Project Proposal.docx`](project/CIT-218%20Project%20Proposal.docx) |
| `network_timeline.csv`, `network_timeline.xlsx` | [`project/artifacts/`](project/artifacts/) |
| `sources.txt` | [`project/artifacts/sources.txt`](project/artifacts/sources.txt) (Windows user name replaced with `<user>`) |
| `stego_results/Stego-report.txt` | [`project/artifacts/Stego-report.txt`](project/artifacts/Stego-report.txt) |
| `Export/`, `report_search/` | [`project/exported-reports/`](project/exported-reports/) |

---

## 👥 Team & Roles

Roles and the recommended **semester week** for each member, as set out in the project RoadMap:

| Member | Role | Semester weeks |
|---|---|---|
| **Mohammed Khalil Al Saeed** | Team Leader — acquisition, imaging, timeline coordination, final report | 9–14 |
| **Abdulrahman Nabeel Faisal** | Network Analyst — PCAP / Wireshark examination | 12–13 |
| **Saud Almarri** | Disk Analyst — disk imaging, file carving, recovery | 12–13 |
| **Abdulaziz Almoajil** | Registry & Steganography Analyst — registry artifacts, stego detection | 12–13 |

Stage-by-stage assignment (from the RoadMap's *Who* / *When*). "When" is the week of the semester:

| Stage | Who | When (semester week) |
|---|---|---|
| 0 — Acquisition & verify evidence | Mohammed (Leader), or any assigned member | Week 9–10 |
| 1 — Create forensic copies (imaging) | Mohammed (Leader) | Week 11 |
| 2 — Network examination (Wireshark) | Abdulrahman (Network Analyst) | Week 12 |
| 3 — Disk/image examination & carving | Saud (Disk Analyst) | Week 12 |
| 4 — Registry & artifacts analysis | Abdulaziz (Registry & Stego Analyst) | Week 12–13 |
| 5 — Steganography detection & extraction | Abdulaziz (lead) + Saud (assist) | Week 13 |
| 6 — Correlation & master timeline | Saud + Abdulaziz + Abdulrahman, coordinated by Mohammed | Week 13 |
| 7 — Reports & exports | Mohammed (Leader) | Week 14 |
| 8 — Presentation & demo | All members | Week 15 |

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

Licensed under the [MIT License](LICENSE). The M57-Patents evidence and the carved images
come from Digital Corpora's public training data set; third-party tool logos and any stock
images in the presentation belong to their respective owners.
