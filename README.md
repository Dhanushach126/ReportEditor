# ⚡ ReportFusion Studio

<div align="center">

[![.NET](https://img.shields.io/badge/.NET-8.0--windows-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![WPF](https://img.shields.io/badge/UI-WPF%20XAML-0078D7?style=for-the-badge&logo=windows&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/desktop/wpf/)
[![C#](https://img.shields.io/badge/Language-C%23%2012-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)](LICENSE)
[![Platform](https://img.shields.io/badge/Platform-Windows%2010%20%7C%2011-00A4EF?style=for-the-badge&logo=windows11&logoColor=white)](https://www.microsoft.com/windows)

**Enterprise-Grade Visual PDF & Report Designer, Template Replication, and Batch Generation Engine for .NET 8 WPF**

*Inspired by Jaspersoft Studio, JasperReports, and Enterprise Mail-Merge Systems.*

</div>

---

## 📖 Table of Contents

- [Overview](#-overview)
- [Key Features](#-key-features)
- [JasperReports Band Architecture](#-jasperreports-band-architecture)
- [Expression Syntax & Formatting](#-expression-syntax--formatting)
- [System Architecture](#-system-architecture)
- [Project Structure](#-project-structure)
- [Pre-built Template Gallery](#-pre-built-template-gallery)
- [Getting Started](#-getting-started)
- [Automated Verification Tests](#-automated-verification-tests)
- [Keyboard Shortcuts](#-keyboard-shortcuts)
- [Contributing & Roadmap](#-contributing--roadmap)
- [License](#-license)

---

## 🧠 Overview

**ReportFusion Studio** is a high-performance, standalone document automation platform and visual report designer built with **.NET 8 and WPF**. It bridges the gap between static visual page editing and scalable batch data generation.

With ReportFusion, you can design a pixel-perfect template layout once, bind dynamic fields and expressions, and instantly replicate and export thousands of customized invoices, certificates, payslips, and dispatch labels to **PDF**, **XPS**, **high-resolution PNG**, or physical print.

```
+------------------+       +-------------------+       +----------------------+
|  Visual Template |  ==>  |  Data Source / DB |  ==>  |  Batch Multi-Page    |
|  Designer Canvas |       |  (JSON, CSV, Row) |       |  PDF / XPS / PNG Doc |
+------------------+       +-------------------+       +----------------------+
```

---

## 🌟 Key Features

### 🎨 1. Interactive WYSIWYG Designer Canvas
- **8-Point Transformation Adorner**: Precise multi-directional resizing and drag-to-move repositioning.
- **Ruler & Real-time Tracking**: Interactive horizontal and vertical rulers (pixels & inches) with active cursor coordinate tracking.
- **Snap-to-Grid & Guides**: Customizable alignment grid with automatic snapping to guarantee layout precision.
- **Direct Inline Editing**: Double-click any text element on canvas to immediately modify text without opening sidebar panels.

### 📦 2. Component Palette
- **Static Text & Headings**: Rich typography for fixed titles, section dividers, and legal disclaimers.
- **Dynamic Text Fields**: Full expression evaluation (`$F{}`, `$P{}`, `$V{}`) with culture-aware format patterns (`C2`, `N2`, `yyyy-MM-dd`).
- **Shared Image Boxes**: Reusable asset engine ensuring high-res logos/photos do not inflate batch document memory.
- **Vector Shapes**: Custom rectangles, rounded borders, divider lines, and ellipses with customizable strokes and fills.
- **Tabular Data Grids**: Multi-column line item tables with auto-calculating subtotal rows for complex invoices.
- **1D & 2D Barcodes**: Dynamic QR codes and Code 128 barcodes rendered as vector paths for instant scanning.
- **Dynamic Pagination**: Built-in Jasper-style page numbering expressions (`Page $V{PAGE_NUMBER} of $V{PAGE_COUNT}`).

### 🔄 3. Tri-Mode View Synchronizer
- 🎨 **Design View**: Visual drag-and-drop WYSIWYG editor.
- 💻 **Source View**: Live bi-directional JSON/JRXML report definition editor with instant structural validation.
- 👁 **Preview & Export View**: Live compiled batch runner with real bound data, page thumbnail carousel, and single-click export.

### 🛠 4. Property Inspector & Ribbon
- **Layout & Alignment**: Align Left, Center, Right, Top, Middle, Bottom, and Distribute Horizontally/Vertically.
- **Z-Order Layering**: Bring to Front, Send to Back, Bring Forward, Send Backward.
- **Typography & Styling**: Font family, size, bold, italic, underline, text alignment, foreground/background color swatches, opacity, border thickness, and corner radius.
- **History Management**: Full Undo (`Ctrl+Z`) and Redo (`Ctrl+Y`) transaction stack.

---

## 📐 JasperReports Band Architecture

ReportFusion organizes report documents into structured, collapsible horizontal bands inspired by **Jaspersoft Studio**:

| Band | Purpose | Frequency |
| :--- | :--- | :--- |
| **Title** | Report header, main company logo, document title | Rendered once at the start |
| **Page Header** | Repeating top header, invoice summary metadata | Rendered on every page |
| **Column Header** | Table column headers (e.g. *Item, Qty, Unit Price, Total*) | Precedes data table rows |
| **Detail** | Main repeating content, customer info, transaction rows | Evaluated per record |
| **Column Footer** | Table footers, sub-totals, discounts | Rendered below data table |
| **Page Footer** | Page numbers, confidentiality notices, signatures | Rendered at bottom of every page |
| **Summary** | Grand totals, authorization stamps, terms & conditions | Rendered at end of report |

---

## 🔤 Expression Syntax & Formatting

ReportFusion includes a built-in expression compiler supporting standard JasperReports token notations:

### Expression Tokens
- **Fields (`$F{...}`)**: Evaluated against the active row in the bound dataset.
  - Example: `$F{CustomerName}`, `$F{InvoiceTotal}`, `$F{IssueDate}`
- **Parameters (`$P{...}`)**: Global template parameters passed during batch execution.
  - Example: `$P{CompanyName}`, `$P{CurrencySymbol}`, `$P{TaxRate}`
- **Variables (`$V{...}`)**: System calculation variables maintained by the engine.
  - Example: `$V{PAGE_NUMBER}`, `$V{PAGE_COUNT}`, `$V{ROW_INDEX}`
- **Compound Expressions**: Mix literals and multiple tokens freely:
  - Example: `"Invoice #$F{InvoiceNumber} - $P{CompanyName} (Page $V{PAGE_NUMBER} of $V{PAGE_COUNT})"`

### Standard Format Patterns
Fields support format strings matching .NET standard format specifiers:
- `C2` &rarr; `$1,250.00` (Currency)
- `N2` &rarr; `1,250.00` (Number with decimal precision)
- `P1` &rarr; `18.5%` (Percentage)
- `yyyy-MM-dd` &rarr; `2026-08-22` (ISO Date)
- `dd MMM yyyy` &rarr; `22 Aug 2026` (Formatted Date)

---

## 🏗 System Architecture

```mermaid
graph TD
    subgraph UI_Layer [Presentation Layer - WPF]
        RC[ReportCanvas WYSIWYG]
        SA[Selection & Resize Adorner]
        RCtrl[Pixel & Inch Rulers]
        MVVM[MainViewModel & RelayCommands]
    end

    subgraph Core_Engines [Core Automation Engines]
        PC[PageCloner - Deep Copy Engine]
        DB[DataBinder - Jasper Expression Evaluator]
        BG[BatchGenerator - Orchestration]
        PE[PdfExportEngine - Vector Renderer]
    end

    subgraph Service_Layer [Services & Data]
        TSS[TemplateSerializationService]
        MDS[MockDataService / Data Source]
    end

    subgraph Models [Document Object Model]
        TPL[Template & ReportBands]
        PG[Page & Margins]
        OE[OverlayElement Hierarchy]
    end

    UI_Layer --> MVVM
    MVVM --> BG
    MVVM --> TSS
    MVVM --> PE
    BG --> PC
    BG --> DB
    PC --> PG
    PC --> OE
    DB --> OE
    TSS --> TPL
    PE --> PG
```

---

## 📁 Project Structure

```text
ReportFusion/
├── Controls/
│   ├── SelectionAdorner.cs       # 8-point resize handles & interactive drag adorner
│   ├── RulerControl.cs           # Horizontal & vertical inch/pixel rulers with mouse tracker
│   ├── ReportCanvas.xaml         # Canvas container layout
│   └── ReportCanvas.xaml.cs      # WYSIWYG designer canvas with snap grid & inline editing
├── Converters/
│   └── ValueConverters.cs        # Boolean, null, and visibility value converters
├── Engines/
│   ├── PageCloner.cs             # Deep copies page instances with isolated element references
│   ├── DataBinder.cs             # Evaluates $F{}, $P{}, $V{} expressions & formats patterns
│   ├── BatchGenerator.cs         # Orchestrates batch replication across data rows
│   └── PdfExportEngine.cs        # Renders vector pages to XPS, PDF FixedDocument, and PNG
├── Models/
│   ├── OverlayElement.cs         # Abstract base overlay with X/Y/Width/Height/Styles
│   ├── TextFieldOverlay.cs       # Dynamic typography, format patterns, and expressions
│   ├── ImageBoxOverlay.cs        # Shared image assets with aspect ratio & corner radius
│   ├── ShapeOverlay.cs           # Vector rectangles, divider lines, and ellipses
│   ├── TableOverlay.cs           # Multi-column tabular data grid with row items
│   ├── BarcodeOverlay.cs         # Vector QR codes and 1D barcodes
│   ├── DataRowModel.cs           # Key-value indexer model for data rows
│   ├── Page.cs                   # Page dimensions, margins, and overlay collections
│   ├── ReportBand.cs             # JasperReports band definitions
│   └── Template.cs               # Source layout, bands, parameters, and metadata
├── ViewModels/
│   ├── BaseViewModel.cs          # INotifyPropertyChanged base implementation
│   ├── MainViewModel.cs          # IDE state, ribbon commands, and undo/redo stacks
│   └── RelayCommand.cs           # WPF ICommand implementation
├── Services/
│   ├── MockDataService.cs        # Pre-built enterprise templates and mock datasets
│   └── TemplateSerializationService.cs # JSON template import and export
├── Tests/
│   └── EngineVerificationTests.cs # Automated verification test suite
├── App.xaml / MainWindow.xaml     # Modern Dark Mode Studio IDE Interface
└── ReportFusion.csproj            # .NET 8 WPF project file
```

---

## 🖼 Pre-built Template Gallery

ReportFusion comes bundled with enterprise templates ready for immediate preview and customization:

1. **Commercial Tax Invoice**: Complete with corporate headers, buyer/seller tax IDs, line-item pricing table, tax breakdowns, and payment QR code.
2. **Certificate of Achievement**: Ornate certificate layout with gold borders, dynamic recipient names, course details, issuance date, and verification barcode.
3. **Employee Salary Payslip**: Detailed earnings and deductions ledger, net pay calculator, PF/Tax records, and company signature block.
4. **Shipping & Logistics Dispatch Label**: Standard 4x6 logistics dispatch label with tracking barcodes, receiver routing, weight, and delivery instructions.

---

## 🚀 Getting Started

### Prerequisites
- **Operating System**: Windows 10 or Windows 11
- **Developer Tools**: [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or Visual Studio 2022 v17.8+)

### Installation & Execution

1. **Clone the repository**:
   ```bash
   git clone https://github.com/your-username/ReportFusion.git
   cd ReportFusion
   ```

2. **Restore & Build**:
   ```powershell
   dotnet build
   ```

3. **Run the Studio**:
   ```powershell
   dotnet run
   ```

> [!TIP]
> If your `dotnet` CLI is installed in a custom user location, ensure your environment path is configured:
> ```powershell
> $env:PATH = "C:\Users\HP\.dotnet;" + $env:PATH
> dotnet run
> ```

---

## 🧪 Automated Verification Tests

ReportFusion executes an automated architectural test suite at startup via `EngineVerificationTests.RunAllTests()`:

```text
=================================================
RUNNING JASPERSOFT STUDIO & ENGINE VERIFICATION TESTS
=================================================
✔ TEST PASSED: Deep Copy Isolation verified.
✔ TEST PASSED: Field ID convention verified (TPL_999_2_1).
✔ TEST PASSED: Shared image asset reference verified without duplicative memory footprint.
✔ TEST PASSED: Batch Data Binding mapped accurately across all pages.
✔ TEST PASSED: Jasper Expression Parser verified ($F, $P, $V, pattern formatters).
✔ TEST PASSED: Two-way JSON / JRXML Template Serialization verified.
=================================================
ALL STUDIO & ENGINE VERIFICATION TESTS PASSED!
=================================================
```

---

## ⌨ Keyboard Shortcuts

| Shortcut | Action |
| :--- | :--- |
| `Ctrl + N` | Create New Template |
| `Ctrl + O` | Open Saved Template (`.json`) |
| `Ctrl + S` | Save Current Template (`.json`) |
| `Ctrl + P` | Print Document |
| `Ctrl + E` | Export to PDF |
| `Ctrl + Z` | Undo last action |
| `Ctrl + Y` | Redo action |
| `Delete` / `Backspace` | Delete selected element |
| `Escape` | Deselect element / Switch to Select tool |
| `Ctrl + Scroll` | Zoom in / Zoom out canvas |
| `Double Click (Text)` | Direct inline text editing |

---

## 🤝 Contributing & Roadmap

Contributions, issues, and feature requests are welcome!

### Upcoming Milestones
- [ ] Excel (`.xlsx`) & CSV direct dataset file importer
- [ ] Conditional visibility rules per element based on field criteria
- [ ] Advanced Chart overlays (Bar, Line, Pie)
- [ ] JRXML bidirectional import/export engine compatibility

---

## 📄 License

This project is licensed under the **MIT License** - see the [LICENSE](LICENSE) file for details.
