using System.Collections.Generic;
using ReportFusion.Models;

namespace ReportFusion.Services
{
    public static class MockDataService
    {
        // 1. COMMERCIAL TAX INVOICE TEMPLATE
        public static Template GetSampleInvoiceTemplate()
        {
            var template = new Template
            {
                TemplateId = "TPL_INV_001",
                Name = "Commercial Tax Invoice",
                Description = "JasperReports-style banded invoice template with line items, tax ID, and QR verification",
                Orientation = "Portrait"
            };

            template.Parameters["CompanyName"] = "ReportFusion Cloud Enterprise Inc.";
            template.Parameters["CompanyAddress"] = "100 Tech Parkway, Suite 500, San Francisco, CA 94107";
            template.Parameters["CompanyTaxId"] = "US-987654321";
            template.Parameters["CurrencySymbol"] = "$";

            var page = template.SourcePage;
            page.Width = 816;
            page.Height = 1056;
            page.Margin = 48;

            // Bands configuration
            template.Bands.Clear();
            template.Bands.Add(new ReportBand { Name = "Title", BandType = "Title", Height = 104 });
            template.Bands.Add(new ReportBand { Name = "Page Header", BandType = "PageHeader", Height = 100 });
            template.Bands.Add(new ReportBand { Name = "Detail", BandType = "Detail", Height = 160 });
            template.Bands.Add(new ReportBand { Name = "Summary", BandType = "Summary", Height = 150 });
            template.Bands.Add(new ReportBand { Name = "Page Footer", BandType = "PageFooter", Height = 60 });

            // 1. Top Decorative Brand Bar
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Top Accent Bar",
                X = 0, Y = 0, Width = 816, Height = 8,
                ShapeType = "Rectangle", FillHex = "#3B82F6", StrokeHex = "#2563EB", StrokeThickness = 0, CornerRadius = 0,
                BandType = "Title"
            });

            // 2. Company Header Title
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Header Title",
                X = 48, Y = 28, Width = 380, Height = 36,
                FontSize = 22, FontFamily = "Segoe UI", Text = "INVOICE REPORT", Expression = "$P{CompanyName}", ColorHex = "#0F172A", IsBold = true,
                BandType = "Title"
            });

            // 3. Company Sub-Address
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Company Subtitle",
                X = 48, Y = 68, Width = 400, Height = 22,
                FontSize = 11, FontFamily = "Segoe UI", Text = "$P{CompanyAddress}", Expression = "$P{CompanyAddress}", ColorHex = "#64748B",
                BandType = "Title"
            });

            // 4. Invoice Tag Box
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Invoice Badge Box",
                X = 590, Y = 28, Width = 178, Height = 56,
                ShapeType = "Rectangle", FillHex = "#F1F5F9", StrokeHex = "#CBD5E1", StrokeThickness = 1, CornerRadius = 6,
                BandType = "Title"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Invoice Badge Text",
                X = 598, Y = 36, Width = 162, Height = 18,
                FontSize = 10, FontFamily = "Segoe UI", Text = "INVOICE NUMBER", ColorHex = "#64748B", IsBold = true, TextAlignment = "Center",
                BandType = "Title"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Invoice ID Field",
                X = 598, Y = 54, Width = 162, Height = 24,
                FontSize = 13, FontFamily = "Segoe UI", Text = "#{InvoiceNo}", Expression = "#$F{InvoiceNo}", BindingKey = "InvoiceNo", ColorHex = "#1E293B", IsBold = true, TextAlignment = "Center",
                BandType = "Title"
            });

            // 5. Divider Line
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Header Divider",
                X = 48, Y = 98, Width = 720, Height = 2,
                ShapeType = "Line", StrokeHex = "#E2E8F0", StrokeThickness = 1.5,
                BandType = "PageHeader"
            });

            // 6. Bill To & Customer Info
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Bill To Label",
                X = 48, Y = 112, Width = 200, Height = 18,
                FontSize = 10, FontFamily = "Segoe UI", Text = "BILLED TO:", ColorHex = "#94A3B8", IsBold = true,
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Customer Name Field",
                X = 48, Y = 130, Width = 320, Height = 26,
                FontSize = 15, FontFamily = "Segoe UI", Text = "Customer: {CustomerName}", Expression = "$F{CustomerName}", BindingKey = "CustomerName", ColorHex = "#0F172A", IsBold = true,
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Customer Email Field",
                X = 48, Y = 156, Width = 320, Height = 20,
                FontSize = 11, FontFamily = "Segoe UI", Text = "{CustomerEmail}", Expression = "$F{CustomerEmail}", BindingKey = "CustomerEmail", ColorHex = "#475569",
                BandType = "PageHeader"
            });

            // Dates
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Issue Date Label",
                X = 520, Y = 112, Width = 100, Height = 18,
                FontSize = 11, FontFamily = "Segoe UI", Text = "Issue Date:", ColorHex = "#64748B",
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Issue Date Value",
                X = 620, Y = 112, Width = 148, Height = 18,
                FontSize = 11, FontFamily = "Segoe UI", Text = "{IssueDate}", Expression = "$F{IssueDate}", BindingKey = "IssueDate", ColorHex = "#0F172A", IsBold = true, TextAlignment = "Right",
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Due Date Label",
                X = 520, Y = 134, Width = 100, Height = 18,
                FontSize = 11, FontFamily = "Segoe UI", Text = "Due Date:", ColorHex = "#64748B",
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Due Date Value",
                X = 620, Y = 134, Width = 148, Height = 18,
                FontSize = 11, FontFamily = "Segoe UI", Text = "{DueDate}", Expression = "$F{DueDate}", BindingKey = "DueDate", ColorHex = "#DC2626", IsBold = true, TextAlignment = "Right",
                BandType = "PageHeader"
            });

            // 7. Table Grid
            page.Overlays.Add(new TableOverlay
            {
                Name = "Line Items Grid",
                X = 48, Y = 195, Width = 720, Height = 140,
                HeaderBackgroundHex = "#0F172A", HeaderForegroundHex = "#F8FAFC", RowBackgroundHex = "#FFFFFF", AltRowBackgroundHex = "#F8FAFC", RowForegroundHex = "#1E293B", BorderColorHex = "#E2E8F0", BorderThickness = 1,
                BandType = "Detail"
            });

            // 8. Total Summary Box
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Summary Box",
                X = 460, Y = 360, Width = 308, Height = 95,
                ShapeType = "Rectangle", FillHex = "#F8FAFC", StrokeHex = "#E2E8F0", StrokeThickness = 1, CornerRadius = 6,
                BandType = "Summary"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Amount Due Label",
                X = 476, Y = 372, Width = 140, Height = 22,
                FontSize = 12, FontFamily = "Segoe UI", Text = "Total Amount Due:", ColorHex = "#64748B", IsBold = true,
                BandType = "Summary"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Amount Due Value",
                X = 610, Y = 368, Width = 142, Height = 32,
                FontSize = 18, FontFamily = "Segoe UI", Text = "${Amount}", Expression = "${Amount}", BindingKey = "Amount", FormatPattern = "C2", ColorHex = "#2563EB", IsBold = true, TextAlignment = "Right",
                BandType = "Summary"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Payment Status Badge",
                X = 476, Y = 412, Width = 276, Height = 24,
                FontSize = 11, FontFamily = "Segoe UI", Text = "Status: Pending Payment (Net 30)", ColorHex = "#D97706", IsBold = true,
                BandType = "Summary"
            });

            // 9. QR Code
            page.Overlays.Add(new BarcodeOverlay
            {
                Name = "Verification QR Code",
                X = 48, Y = 360, Width = 85, Height = 85,
                CodeType = "QRCode", ContentExpression = "https://reportfusion.io/inv/{InvoiceNo}", BindingKey = "InvoiceNo", ForegroundHex = "#0F172A", BackgroundHex = "#FFFFFF", BorderColorHex = "#CBD5E1", BorderThickness = 1,
                BandType = "Summary"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Scan Verification Note",
                X = 145, Y = 385, Width = 280, Height = 40,
                FontSize = 9.5, FontFamily = "Segoe UI", Text = "Scan QR code with any mobile device to securely verify invoice authenticity and pay online.", ColorHex = "#64748B",
                BandType = "Summary"
            });

            // 10. Footer
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Footer Line",
                X = 48, Y = 980, Width = 720, Height = 1,
                ShapeType = "Line", StrokeHex = "#E2E8F0", StrokeThickness = 1,
                BandType = "PageFooter"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Footer Notice",
                X = 48, Y = 995, Width = 400, Height = 20,
                FontSize = 9, FontFamily = "Segoe UI", Text = "Thank you for your business. Please remit payment by the due date.", ColorHex = "#94A3B8",
                BandType = "PageFooter"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Page Number Field",
                X = 580, Y = 995, Width = 188, Height = 20,
                FontSize = 9, FontFamily = "Segoe UI", Text = "Page 1 of 1", Expression = "Page $V{PAGE_NUMBER} of $V{PAGE_COUNT}", ColorHex = "#94A3B8", TextAlignment = "Right",
                BandType = "PageFooter"
            });

            return template;
        }

        // 2. CERTIFICATE OF ACHIEVEMENT / EXCELLENCE (Landscape)
        public static Template GetCertificateTemplate()
        {
            var template = new Template
            {
                TemplateId = "TPL_CERT_002",
                Name = "Certificate of Achievement",
                Description = "Luxury landscape certificate of completion with golden borders and signature",
                Orientation = "Landscape"
            };

            template.Parameters["InstitutionName"] = "GLOBAL ACADEMY OF TECHNOLOGY & DESIGN";
            template.Parameters["IssuerTitle"] = "Director of Certification";

            var page = template.SourcePage;
            page.Width = 1056;
            page.Height = 816;
            page.Margin = 40;

            template.Bands.Clear();
            template.Bands.Add(new ReportBand { Name = "Title", BandType = "Title", Height = 140 });
            template.Bands.Add(new ReportBand { Name = "Detail", BandType = "Detail", Height = 480 });
            template.Bands.Add(new ReportBand { Name = "Page Footer", BandType = "PageFooter", Height = 120 });

            // Luxury Golden Outer Border
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Golden Outer Border",
                X = 30, Y = 30, Width = 996, Height = 756,
                ShapeType = "Rectangle", FillHex = "#FAFAF9", StrokeHex = "#D97706", StrokeThickness = 3, CornerRadius = 12,
                BandType = "Title"
            });

            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Inner Fine Border",
                X = 42, Y = 42, Width = 972, Height = 732,
                ShapeType = "Rectangle", FillHex = "#00000000", StrokeHex = "#F59E0B", StrokeThickness = 1, CornerRadius = 8,
                BandType = "Title"
            });

            // Institution Name
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Institution Name",
                X = 60, Y = 65, Width = 936, Height = 26,
                FontSize = 13, FontFamily = "Segoe UI", Text = "$P{InstitutionName}", Expression = "$P{InstitutionName}", ColorHex = "#78350F", IsBold = true, TextAlignment = "Center",
                BandType = "Title"
            });

            // Main Certificate Title
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Certificate Title",
                X = 60, Y = 100, Width = 936, Height = 50,
                FontSize = 34, FontFamily = "Times New Roman", Text = "CERTIFICATE OF ACHIEVEMENT", ColorHex = "#1E293B", IsBold = true, TextAlignment = "Center",
                BandType = "Title"
            });

            // Subtitle text
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Presented To Label",
                X = 60, Y = 180, Width = 936, Height = 24,
                FontSize = 14, FontFamily = "Georgia", Text = "THIS IS PROUDLY PRESENTED TO", ColorHex = "#64748B", IsItalic = true, TextAlignment = "Center",
                BandType = "Detail"
            });

            // Recipient Name (Huge dynamic text)
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Recipient Name",
                X = 60, Y = 220, Width = 936, Height = 56,
                FontSize = 32, FontFamily = "Georgia", Text = "{RecipientName}", Expression = "$F{RecipientName}", BindingKey = "RecipientName", ColorHex = "#1E3A8A", IsBold = true, TextAlignment = "Center",
                BandType = "Detail"
            });

            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Name Underline",
                X = 260, Y = 285, Width = 536, Height = 2,
                ShapeType = "Line", StrokeHex = "#D97706", StrokeThickness = 2,
                BandType = "Detail"
            });

            // Course Description
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Course Description",
                X = 140, Y = 310, Width = 776, Height = 60,
                FontSize = 15, FontFamily = "Segoe UI", Text = "for successfully completing the advanced certification program in {CourseName} with distinguished excellence and dedication.", Expression = "for successfully completing the advanced certification program in $F{CourseName} with distinguished excellence and dedication.", ColorHex = "#334155", TextAlignment = "Center",
                BandType = "Detail"
            });

            // Golden Ribbon Seal Badge
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Golden Seal Circle",
                X = 488, Y = 390, Width = 80, Height = 80,
                ShapeType = "Ellipse", FillHex = "#F59E0B", StrokeHex = "#B45309", StrokeThickness = 3,
                BandType = "Detail"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Seal Text",
                X = 492, Y = 416, Width = 72, Height = 30,
                FontSize = 10, FontFamily = "Segoe UI", Text = "★ OFFICIAL ★\nEXCELLENCE", ColorHex = "#78350F", IsBold = true, TextAlignment = "Center",
                BandType = "Detail"
            });

            // Signatures and Date (Footer)
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Date Line",
                X = 120, Y = 680, Width = 220, Height = 1,
                ShapeType = "Line", StrokeHex = "#94A3B8", StrokeThickness = 1,
                BandType = "PageFooter"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Issue Date Value",
                X = 120, Y = 655, Width = 220, Height = 22,
                FontSize = 12, FontFamily = "Segoe UI", Text = "{IssueDate}", Expression = "$F{IssueDate}", BindingKey = "IssueDate", ColorHex = "#0F172A", IsBold = true, TextAlignment = "Center",
                BandType = "PageFooter"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Date Caption",
                X = 120, Y = 688, Width = 220, Height = 20,
                FontSize = 11, FontFamily = "Segoe UI", Text = "Date of Award", ColorHex = "#64748B", TextAlignment = "Center",
                BandType = "PageFooter"
            });

            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Signature Line",
                X = 716, Y = 680, Width = 220, Height = 1,
                ShapeType = "Line", StrokeHex = "#94A3B8", StrokeThickness = 1,
                BandType = "PageFooter"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Signature Name",
                X = 716, Y = 655, Width = 220, Height = 22,
                FontSize = 14, FontFamily = "Georgia", Text = "Dr. Katherine Vance", ColorHex = "#0F172A", IsBold = true, IsItalic = true, TextAlignment = "Center",
                BandType = "PageFooter"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Director Title",
                X = 716, Y = 688, Width = 220, Height = 20,
                FontSize = 11, FontFamily = "Segoe UI", Text = "$P{IssuerTitle}", Expression = "$P{IssuerTitle}", ColorHex = "#64748B", TextAlignment = "Center",
                BandType = "PageFooter"
            });

            // Certificate Verification QR
            page.Overlays.Add(new BarcodeOverlay
            {
                Name = "Cert QR",
                X = 496, Y = 640, Width = 64, Height = 64,
                CodeType = "QRCode", ContentExpression = "https://verify.academy.org/cert/{CertId}", BindingKey = "CertId", ForegroundHex = "#1E293B", BackgroundHex = "#FFFFFF",
                BandType = "PageFooter"
            });

            return template;
        }

        // 3. EMPLOYEE MONTHLY PAYSLIP / PAYROLL REPORT
        public static Template GetPayslipTemplate()
        {
            var template = new Template
            {
                TemplateId = "TPL_PAY_003",
                Name = "Employee Salary Payslip",
                Description = "Monthly payroll compensation slip with earnings, deductions, and tax withholding breakdown",
                Orientation = "Portrait"
            };

            template.Parameters["CompanyName"] = "NEXUS ROBOTICS CORPORATION";
            template.Parameters["PayPeriod"] = "August 2026";

            var page = template.SourcePage;
            page.Width = 816;
            page.Height = 1056;
            page.Margin = 48;

            template.Bands.Clear();
            template.Bands.Add(new ReportBand { Name = "Title", BandType = "Title", Height = 90 });
            template.Bands.Add(new ReportBand { Name = "Page Header", BandType = "PageHeader", Height = 110 });
            template.Bands.Add(new ReportBand { Name = "Detail", BandType = "Detail", Height = 280 });
            template.Bands.Add(new ReportBand { Name = "Summary", BandType = "Summary", Height = 140 });

            // Header Box
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Header Bg",
                X = 48, Y = 28, Width = 720, Height = 56,
                ShapeType = "Rectangle", FillHex = "#0F172A", StrokeHex = "#0F172A", CornerRadius = 6,
                BandType = "Title"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Company Name",
                X = 64, Y = 36, Width = 400, Height = 24,
                FontSize = 15, FontFamily = "Segoe UI", Text = "$P{CompanyName}", Expression = "$P{CompanyName}", ColorHex = "#F8FAFC", IsBold = true,
                BandType = "Title"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Pay Period Text",
                X = 64, Y = 58, Width = 400, Height = 18,
                FontSize = 11, FontFamily = "Segoe UI", Text = "CONFIDENTIAL SALARY PAYSLIP — $P{PayPeriod}", Expression = "CONFIDENTIAL SALARY PAYSLIP — $P{PayPeriod}", ColorHex = "#94A3B8",
                BandType = "Title"
            });

            // Employee Information Card
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Employee Card",
                X = 48, Y = 98, Width = 720, Height = 90,
                ShapeType = "Rectangle", FillHex = "#F8FAFC", StrokeHex = "#E2E8F0", StrokeThickness = 1, CornerRadius = 6,
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Emp Name",
                X = 64, Y = 110, Width = 300, Height = 22,
                FontSize = 14, FontFamily = "Segoe UI", Text = "Employee: {EmployeeName}", Expression = "$F{EmployeeName}", BindingKey = "EmployeeName", ColorHex = "#0F172A", IsBold = true,
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Emp Role",
                X = 64, Y = 134, Width = 300, Height = 20,
                FontSize = 11, FontFamily = "Segoe UI", Text = "Designation: {Role}", Expression = "$F{Role}", BindingKey = "Role", ColorHex = "#475569",
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Emp ID",
                X = 450, Y = 110, Width = 300, Height = 22,
                FontSize = 12, FontFamily = "Segoe UI", Text = "Emp ID: {EmpId}", Expression = "$F{EmpId}", BindingKey = "EmpId", ColorHex = "#0F172A", IsBold = true,
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Emp Dept",
                X = 450, Y = 134, Width = 300, Height = 20,
                FontSize = 11, FontFamily = "Segoe UI", Text = "Department: {Department}", Expression = "$F{Department}", BindingKey = "Department", ColorHex = "#475569",
                BandType = "PageHeader"
            });

            // Compensation Detail Table
            page.Overlays.Add(new TableOverlay
            {
                Name = "Payroll Breakdown Grid",
                X = 48, Y = 205, Width = 720, Height = 160,
                HeaderBackgroundHex = "#1E293B", HeaderForegroundHex = "#F8FAFC", RowBackgroundHex = "#FFFFFF", AltRowBackgroundHex = "#F8FAFC", RowForegroundHex = "#1E293B", BorderColorHex = "#CBD5E1", BorderThickness = 1,
                BandType = "Detail"
            });

            // Net Pay Total Highlight Card
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Net Pay Card",
                X = 440, Y = 385, Width = 328, Height = 80,
                ShapeType = "Rectangle", FillHex = "#ECFDF5", StrokeHex = "#10B981", StrokeThickness = 1.5, CornerRadius = 6,
                BandType = "Summary"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Net Pay Label",
                X = 456, Y = 398, Width = 140, Height = 22,
                FontSize = 12, FontFamily = "Segoe UI", Text = "NET TAKE-HOME PAY:", ColorHex = "#047857", IsBold = true,
                BandType = "Summary"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Net Pay Value",
                X = 600, Y = 392, Width = 152, Height = 34,
                FontSize = 20, FontFamily = "Segoe UI", Text = "${NetPay}", Expression = "${NetPay}", BindingKey = "NetPay", FormatPattern = "C2", ColorHex = "#059669", IsBold = true, TextAlignment = "Right",
                BandType = "Summary"
            });

            return template;
        }

        // 4. SHIPPING & LOGISTICS DISPATCH LABEL
        public static Template GetShippingLabelTemplate()
        {
            var template = new Template
            {
                TemplateId = "TPL_SHIP_004",
                Name = "Shipping & Logistics Dispatch Label",
                Description = "High-density thermal shipping package label with barcodes, tracking ID, and addresses",
                Orientation = "Portrait"
            };

            template.Parameters["CarrierName"] = "EXPRESS LOGISTICS PRIORITY";

            var page = template.SourcePage;
            page.Width = 816;
            page.Height = 1056;
            page.Margin = 30;

            // Outer Label Container
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Label Outer Border",
                X = 30, Y = 30, Width = 756, Height = 996,
                ShapeType = "Rectangle", FillHex = "#FFFFFF", StrokeHex = "#000000", StrokeThickness = 2.5, CornerRadius = 4,
                BandType = "Title"
            });

            // Carrier Header
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Carrier Header Box",
                X = 30, Y = 30, Width = 756, Height = 60,
                ShapeType = "Rectangle", FillHex = "#000000", StrokeHex = "#000000",
                BandType = "Title"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Carrier Title",
                X = 50, Y = 44, Width = 500, Height = 32,
                FontSize = 20, FontFamily = "Segoe UI", Text = "$P{CarrierName}", Expression = "$P{CarrierName}", ColorHex = "#FFFFFF", IsBold = true,
                BandType = "Title"
            });

            // Priority Badge
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Priority Code",
                X = 640, Y = 38, Width = 120, Height = 44,
                FontSize = 28, FontFamily = "Impact", Text = "PRI-1", ColorHex = "#FFFFFF", TextAlignment = "Center",
                BandType = "Title"
            });

            // From Section
            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "From Label",
                X = 50, Y = 100, Width = 300, Height = 18,
                FontSize = 10, FontFamily = "Segoe UI", Text = "SHIP FROM:", ColorHex = "#64748B", IsBold = true,
                BandType = "PageHeader"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Sender Details",
                X = 50, Y = 120, Width = 340, Height = 60,
                FontSize = 12, FontFamily = "Segoe UI", Text = "Fulfillment Hub #42\n980 Logistics Way, Bay 3\nSeattle, WA 98101", ColorHex = "#000000",
                BandType = "PageHeader"
            });

            // Ship To Section (Large Box)
            page.Overlays.Add(new ShapeOverlay
            {
                Name = "Ship To Box",
                X = 50, Y = 195, Width = 716, Height = 140,
                ShapeType = "Rectangle", FillHex = "#F8FAFC", StrokeHex = "#000000", StrokeThickness = 2, CornerRadius = 4,
                BandType = "Detail"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Ship To Label",
                X = 66, Y = 205, Width = 200, Height = 18,
                FontSize = 11, FontFamily = "Segoe UI", Text = "SHIP TO CONSIQNEE:", ColorHex = "#000000", IsBold = true,
                BandType = "Detail"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Recipient Name",
                X = 66, Y = 226, Width = 680, Height = 28,
                FontSize = 18, FontFamily = "Segoe UI", Text = "{CustomerName}", Expression = "$F{CustomerName}", BindingKey = "CustomerName", ColorHex = "#000000", IsBold = true,
                BandType = "Detail"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Address Line",
                X = 66, Y = 258, Width = 680, Height = 48,
                FontSize = 14, FontFamily = "Segoe UI", Text = "{DeliveryAddress}\nPhone: {Phone}", Expression = "$F{DeliveryAddress}\nPhone: $F{Phone}", ColorHex = "#000000",
                BandType = "Detail"
            });

            // Giant Tracking Barcode
            page.Overlays.Add(new BarcodeOverlay
            {
                Name = "Main Tracking Barcode",
                X = 100, Y = 360, Width = 616, Height = 110,
                CodeType = "Code128", ContentExpression = "TRK{TrackingNo}", BindingKey = "TrackingNo", ForegroundHex = "#000000", BackgroundHex = "#FFFFFF",
                BandType = "Summary"
            });

            page.Overlays.Add(new TextFieldOverlay
            {
                Name = "Tracking Text",
                X = 50, Y = 480, Width = 716, Height = 26,
                FontSize = 16, FontFamily = "Consolas", Text = "TRACKING: {TrackingNo}", Expression = "TRACKING: $F{TrackingNo}", BindingKey = "TrackingNo", ColorHex = "#000000", IsBold = true, TextAlignment = "Center",
                BandType = "Summary"
            });

            return template;
        }

        // DATASETS
        public static List<DataRowModel> GetSampleDataRows()
        {
            return new List<DataRowModel>
            {
                new DataRowModel
                {
                    Fields = new Dictionary<string, object>
                    {
                        { "InvoiceNo", "INV-2026-0801" },
                        { "CustomerName", "Acme Corporation" },
                        { "CustomerEmail", "billing@acmecorp.com" },
                        { "IssueDate", "2026-08-01" },
                        { "DueDate", "2026-08-15" },
                        { "Amount", 1250.50 },
                        { "RecipientName", "Alexander J. Mercer" },
                        { "CourseName", "Enterprise Cloud Architecture" },
                        { "CertId", "CERT-8941-X" },
                        { "EmployeeName", "David Miller" },
                        { "EmpId", "EMP-4029" },
                        { "Role", "Principal Software Engineer" },
                        { "Department", "AI & Robotics Core" },
                        { "NetPay", 8450.00 },
                        { "TrackingNo", "94001118995628491001" },
                        { "DeliveryAddress", "742 Evergreen Terrace, Springfield, OR 97477" },
                        { "Phone", "+1 (555) 382-9102" }
                    }
                },
                new DataRowModel
                {
                    Fields = new Dictionary<string, object>
                    {
                        { "InvoiceNo", "INV-2026-0802" },
                        { "CustomerName", "Stark Industries" },
                        { "CustomerEmail", "accounts@starkindustries.com" },
                        { "IssueDate", "2026-08-05" },
                        { "DueDate", "2026-08-20" },
                        { "Amount", 8990.00 },
                        { "RecipientName", "Elena Rostova" },
                        { "CourseName", "Quantum Cryptography & Security" },
                        { "CertId", "CERT-8942-Y" },
                        { "EmployeeName", "Sarah Connor" },
                        { "EmpId", "EMP-4030" },
                        { "Role", "Staff Infrastructure Architect" },
                        { "Department", "Security Operations" },
                        { "NetPay", 9200.50 },
                        { "TrackingNo", "94001118995628491002" },
                        { "DeliveryAddress", "10880 Wilshire Blvd, Suite 1100, Los Angeles, CA 90024" },
                        { "Phone", "+1 (555) 912-4019" }
                    }
                },
                new DataRowModel
                {
                    Fields = new Dictionary<string, object>
                    {
                        { "InvoiceNo", "INV-2026-0803" },
                        { "CustomerName", "Wayne Enterprises" },
                        { "CustomerEmail", "procurement@wayneenterprises.com" },
                        { "IssueDate", "2026-08-07" },
                        { "DueDate", "2026-08-22" },
                        { "Amount", 4500.75 },
                        { "RecipientName", "Marcus Thorne" },
                        { "CourseName", "Deep Learning Systems Design" },
                        { "CertId", "CERT-8943-Z" },
                        { "EmployeeName", "James Gordon" },
                        { "EmpId", "EMP-4031" },
                        { "Role", "Director of Applied Research" },
                        { "Department", "R&D Labs" },
                        { "NetPay", 11300.00 },
                        { "TrackingNo", "94001118995628491003" },
                        { "DeliveryAddress", "1007 Mountain Drive, Gotham, NJ 07001" },
                        { "Phone", "+1 (555) 749-2810" }
                    }
                },
                new DataRowModel
                {
                    Fields = new Dictionary<string, object>
                    {
                        { "InvoiceNo", "INV-2026-0804" },
                        { "CustomerName", "Cyberdyne Systems" },
                        { "CustomerEmail", "finance@cyberdyne.io" },
                        { "IssueDate", "2026-08-10" },
                        { "DueDate", "2026-08-28" },
                        { "Amount", 3100.00 },
                        { "RecipientName", "Samantha Hayes" },
                        { "CourseName", "Autonomous Navigation Algorithms" },
                        { "CertId", "CERT-8944-W" },
                        { "EmployeeName", "Miles Dyson" },
                        { "EmpId", "EMP-4032" },
                        { "Role", "Lead Neural Network Researcher" },
                        { "Department", "Neural Systems" },
                        { "NetPay", 9850.00 },
                        { "TrackingNo", "94001118995628491004" },
                        { "DeliveryAddress", "2145 Technology Loop, Sunnyvale, CA 94085" },
                        { "Phone", "+1 (555) 603-1829" }
                    }
                },
                new DataRowModel
                {
                    Fields = new Dictionary<string, object>
                    {
                        { "InvoiceNo", "INV-2026-0805" },
                        { "CustomerName", "Umbrella Corp" },
                        { "CustomerEmail", "ap@umbrellacorp.org" },
                        { "IssueDate", "2026-08-12" },
                        { "DueDate", "2026-08-30" },
                        { "Amount", 6200.25 },
                        { "RecipientName", "Victor Sullivan" },
                        { "CourseName", "Biomedical Data Engineering" },
                        { "CertId", "CERT-8945-V" },
                        { "EmployeeName", "Albert Wesker" },
                        { "EmpId", "EMP-4033" },
                        { "Role", "Senior Research Lead" },
                        { "Department", "Bioinformatics" },
                        { "NetPay", 10250.00 },
                        { "TrackingNo", "94001118995628491005" },
                        { "DeliveryAddress", "500 BioPark Boulevard, Cambridge, MA 02142" },
                        { "Phone", "+1 (555) 441-8930" }
                    }
                }
            };
        }
    }
}
