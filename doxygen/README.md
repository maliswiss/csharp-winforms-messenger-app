# Doxygen Documentation

This folder contains the Doxygen configuration to generate browsable HTML
documentation from the XML doc comments in the source code.

---

## Prerequisites

Install Doxygen:

### Windows (winget)
```powershell
winget install --id DimitriVanHeesch.Doxygen
```

### Windows (Chocolatey)
```powershell
choco install doxygen.install
```

### Linux / macOS
```bash
sudo apt install doxygen graphviz   # Debian/Ubuntu
brew install doxygen graphviz       # macOS
```

> **Graphviz** is optional but recommended — it enables class diagrams and
> call graphs in the generated HTML.

---

## Generating the docs

From this folder:

```bash
doxygen Doxyfile
```

Output appears in `../docs/html/index.html`. Open it in a browser.

---

## What Doxygen produces

For each documented type and member, you get:
- A page with the full XML summary, parameters, remarks, exceptions
- Cross-references (`<see cref="..."/>` becomes hyperlinks)
- A **class index** sorted alphabetically
- An **inheritance diagram** for each class (if Graphviz is installed)
- A **collaboration diagram** showing which types use which
- A full-text search box

---

## Key Doxyfile settings (already tuned)

| Setting | Value | Why |
|---------|-------|-----|
| `PROJECT_NAME` | `MessengerApp` | Title shown in the docs |
| `OUTPUT_DIRECTORY` | `../docs` | Where HTML goes |
| `INPUT` | `../src/MessengerApp` | Source folder to scan |
| `RECURSIVE` | `YES` | Walk subfolders |
| `EXTRACT_ALL` | `YES` | Document every type, public or not |
| `EXTRACT_PRIVATE` | `YES` | Include private members |
| `HAVE_DOT` | `YES` | Use Graphviz for diagrams |
| `UML_LOOK` | `YES` | UML-style class diagrams |
| `GENERATE_LATEX` | `NO` | Skip LaTeX (HTML is enough) |
| `WARN_AS_ERROR` | `NO` | Don't fail build on missing docs |

---

## Tip: keep the docs in sync with the code

If you change a public API and forget to update the XML doc, Doxygen will
either skip it silently or carry stale documentation. Add this to your
pre-commit checklist:

```bash
# 1. Build the project (catches syntax errors)
dotnet build

# 2. Regenerate docs (catches missing doc warnings)
cd doxygen && doxygen Doxyfile

# 3. Open and skim the index
xdg-open ../docs/html/index.html   # Linux
start ../docs/html/index.html      # Windows
open ../docs/html/index.html       # macOS
```
