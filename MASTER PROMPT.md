# 🧠 MASTER PROMPT — TEMPLATE REPLICATION + BATCH PAGE GENERATION ENGINE (PHASE 7)

Build a **Template Replication and Batch Page Generation System** for a Windows Desktop PDF Editor using .NET 8 and WPF, extending the existing multi-phase editor architecture inspired by Syncfusion and Microsoft Word document systems.

---

# 🎯 OBJECTIVE

Implement a system that allows:

* Selecting an existing page as a **template**
* Generating multiple copies of that page
* Cloning all layout and overlay elements
* Supporting **data-driven population** of fields
* Exporting generated pages into final PDF output

---

# 🧱 TECH STACK

* .NET 8
* WPF (MVVM)
* C#
* Custom rendering engine (no RichTextBox)
* Existing phases (1–6) must be reused

---

# 🧩 CORE FEATURES

## 1. Page Selection

* User selects a page as template
* UI provides numeric input for number of copies
* Action trigger: "Generate Pages"

---

## 2. Page Cloning Engine

Create:

```csharp
class PageCloner
{
    Page Clone(Page sourcePage);
}
```

### Requirements:

* Deep copy (no shared references)
* Clone:

  * Layout
  * Text elements
  * Overlay elements
  * Images
  * Tables
* Preserve page dimensions and margins

---

## 3. Overlay Replication

Each cloned page must:

* Contain identical overlay elements
* Maintain same positions
* Have independent values

---

## 4. Unique Field Identification

```csharp
FieldId = TemplateId + "_" + PageIndex + "_" + FieldIndex;
```

---

## 5. Batch Generation Engine

```csharp
class BatchGenerator
{
    List<Page> Generate(Page template, int count);
}
```

### Behavior:

* Insert pages:

  * After template
  * Or append to document
* Maintain page order

---

## 6. Data Binding System

Support external data input:

```csharp
class DataRow
{
    Dictionary<string, object> Fields;
}
```

---

## Binding Example:

```csharp
TextField.Key = "Name";
TextField.Value = Data["Name"];
```

---

## 7. Data Mapping

* Page 1 → Data[0]
* Page 2 → Data[1]
* Page N → Data[N]

---

## 8. Template Engine

```csharp
class Template
{
    Page SourcePage;
    List<OverlayElement> Elements;
    Dictionary<string, string> Bindings;
}
```

---

## 9. Template Reuse

* Save template definition
* Reload and apply later

---

## 10. Layout Consistency

Ensure:

* Same page size
* Same margins
* Same scaling

---

## 11. Sync Mode (Optional)

If enabled:

* Editing template updates all generated pages

---

## 12. Save System Extension

```json
{
  "templates": [],
  "generatedPages": [],
  "dataBindings": []
}
```

---

## 13. Export Integration

* Generated pages included in export
* Overlay values rendered into PDF (Phase 5 engine)

---

## 14. Performance Constraints

* Do NOT duplicate heavy assets (images)
* Share immutable resources
* Clone only dynamic data

---

## 15. Error Handling

* Validate data count vs page count
* Handle missing binding keys
* Prevent invalid cloning

---

## 16. UI REQUIREMENTS

* Page selection UI
* Input: number of pages
* Button: Generate
* Optional:

  * Preview generated pages
  * Data binding panel

---

## 17. DELIVERABLE

System must support:

✔ Page selection
✔ Page cloning
✔ Batch generation
✔ Data binding
✔ Template reuse
✔ Export with generated pages

---

## 🧠 DESIGN PRINCIPLE

This system must behave like:

* Mail merge engine in Microsoft Word
* Template processing system in Syncfusion

Focus on:

* Scalability
* Data-driven architecture
* Performance
* Clean separation of concerns
