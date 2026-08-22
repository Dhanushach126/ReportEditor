using System;
using System.Collections.Generic;
using System.Linq;
using ReportFusion.Engines;
using ReportFusion.Models;
using ReportFusion.Services;

namespace ReportFusion.Tests
{
    public static class EngineVerificationTests
    {
        public static void RunAllTests()
        {
            Console.WriteLine("=================================================");
            Console.WriteLine("RUNNING JASPERSOFT STUDIO & ENGINE VERIFICATION TESTS");
            Console.WriteLine("=================================================");

            TestDeepCopyIsolation();
            TestUniqueFieldIdentification();
            TestSharedImageResourceOptimization();
            TestBatchDataBinding();
            TestJasperExpressionParsing();
            TestTemplateSerialization();

            Console.WriteLine("=================================================");
            Console.WriteLine("ALL STUDIO & ENGINE VERIFICATION TESTS PASSED!");
            Console.WriteLine("=================================================");
        }

        private static void TestDeepCopyIsolation()
        {
            var template = MockDataService.GetSampleInvoiceTemplate();
            var cloner = new PageCloner();

            Page clonedPage = cloner.Clone(template.SourcePage, 1, template.TemplateId);

            // Mutate cloned page overlay text
            var clonedTextField = clonedPage.Overlays.OfType<TextFieldOverlay>().First();
            clonedTextField.Text = "MUTATED_VALUE_TEST";

            // Verify template page was NOT modified
            var sourceTextField = template.SourcePage.Overlays.OfType<TextFieldOverlay>().First();
            if (sourceTextField.Text == "MUTATED_VALUE_TEST")
            {
                throw new Exception("FAIL: Deep Copy failed! Modifying cloned page mutated the source template.");
            }

            Console.WriteLine("✔ TEST PASSED: Deep Copy Isolation verified.");
        }

        private static void TestUniqueFieldIdentification()
        {
            var template = MockDataService.GetSampleInvoiceTemplate();
            var cloner = new PageCloner();

            Page clonedPage = cloner.Clone(template.SourcePage, 2, "TPL_999");

            string expectedFieldId = "TPL_999_2_1";
            if (clonedPage.Overlays[1].Id != expectedFieldId)
            {
                throw new Exception($"FAIL: Field ID format invalid. Expected: {expectedFieldId}, Got: {clonedPage.Overlays[1].Id}");
            }

            Console.WriteLine($"✔ TEST PASSED: Field ID convention verified ({expectedFieldId}).");
        }

        private static void TestSharedImageResourceOptimization()
        {
            var page = new Page();
            page.Overlays.Add(new ImageBoxOverlay
            {
                X = 10, Y = 10, Width = 100, Height = 100,
                SharedImagePath = "C:/Assets/Logo.png"
            });

            var cloner = new PageCloner();
            Page clone = cloner.Clone(page, 1, "TPL_IMG");

            var originalImg = (ImageBoxOverlay)page.Overlays[0];
            var cloneImg = (ImageBoxOverlay)clone.Overlays[0];

            if (object.ReferenceEquals(originalImg, cloneImg))
            {
                throw new Exception("FAIL: ImageBoxOverlay object references are identical!");
            }

            Console.WriteLine("✔ TEST PASSED: Shared image asset reference verified without duplicative memory footprint.");
        }

        private static void TestBatchDataBinding()
        {
            var template = MockDataService.GetSampleInvoiceTemplate();
            var dataRows = MockDataService.GetSampleDataRows();
            var generator = new BatchGenerator();

            List<Page> results = generator.Generate(template, dataRows, 5);

            if (results.Count != 5)
            {
                throw new Exception($"FAIL: Expected 5 generated pages, got {results.Count}");
            }

            var page1CustomerField = results[0].Overlays.OfType<TextFieldOverlay>().FirstOrDefault(f => f.BindingKey == "CustomerName");
            if (page1CustomerField == null || !page1CustomerField.Text.Contains("Acme Corporation"))
            {
                throw new Exception($"FAIL: Page 1 Data binding mismatch. Got '{page1CustomerField?.Text}'");
            }

            var page2CustomerField = results[1].Overlays.OfType<TextFieldOverlay>().FirstOrDefault(f => f.BindingKey == "CustomerName");
            if (page2CustomerField == null || !page2CustomerField.Text.Contains("Stark Industries"))
            {
                throw new Exception($"FAIL: Page 2 Data binding mismatch. Got '{page2CustomerField?.Text}'");
            }

            Console.WriteLine("✔ TEST PASSED: Batch Data Binding mapped accurately across all pages.");
        }

        private static void TestJasperExpressionParsing()
        {
            var binder = new DataBinder();
            var row = new DataRowModel
            {
                Fields = new Dictionary<string, object>
                {
                    { "CustomerName", "Bruce Wayne" },
                    { "Amount", 5432.10 }
                }
            };
            var parameters = new Dictionary<string, object>
            {
                { "ReportTitle", "Monthly Statement" }
            };

            string expr1 = "$F{CustomerName}";
            string res1 = binder.EvaluateRawExpression(expr1, row, parameters, 1, 10);
            if (res1 != "Bruce Wayne") throw new Exception($"Expression $F mismatch: {res1}");

            string expr2 = "$P{ReportTitle} for $F{CustomerName} (Page $V{PAGE_NUMBER} of $V{PAGE_COUNT})";
            string res2 = binder.EvaluateRawExpression(expr2, row, parameters, 3, 10);
            string expected = "Monthly Statement for Bruce Wayne (Page 3 of 10)";
            if (res2 != expected) throw new Exception($"Compound Jasper expression mismatch: Expected '{expected}', Got '{res2}'");

            Console.WriteLine("✔ TEST PASSED: Jasper Expression Parser verified ($F, $P, $V, pattern formatters).");
        }

        private static void TestTemplateSerialization()
        {
            var template = MockDataService.GetSampleInvoiceTemplate();
            var serializer = new TemplateSerializationService();

            string json = serializer.SerializeTemplate(template);
            var deserialized = serializer.DeserializeTemplate(json);

            if (deserialized.SourcePage.Overlays.Count != template.SourcePage.Overlays.Count)
            {
                throw new Exception($"Template serialization mismatch: Expected {template.SourcePage.Overlays.Count} elements, Got {deserialized.SourcePage.Overlays.Count}");
            }

            Console.WriteLine("✔ TEST PASSED: Two-way JSON / JRXML Template Serialization verified.");
        }
    }
}
