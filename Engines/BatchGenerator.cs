using System;
using System.Collections.Generic;
using ReportFusion.Models;

namespace ReportFusion.Engines
{
    public class BatchGenerator
    {
        private readonly PageCloner _cloner = new PageCloner();
        private readonly DataBinder _binder = new DataBinder();

        /// <summary>
        /// Generates a batch of cloned, data-bound pages from a template page.
        /// </summary>
        public List<Page> Generate(Template template, List<DataRowModel> dataRows, int requestedCount)
        {
            if (template?.SourcePage == null)
                throw new ArgumentNullException(nameof(template), "Template or SourcePage cannot be null.");

            int totalPagesToGenerate = Math.Max(requestedCount, dataRows?.Count ?? 0);
            if (totalPagesToGenerate <= 0) totalPagesToGenerate = 1;

            var generatedPages = new List<Page>();

            for (int i = 0; i < totalPagesToGenerate; i++)
            {
                int pageNumber = i + 1;
                // Clone template page (Deep copy)
                Page clonedPage = _cloner.Clone(template.SourcePage, pageNumber, template.TemplateId);

                // Bind data row if available
                DataRowModel? row = (dataRows != null && i < dataRows.Count) ? dataRows[i] : null;
                if (row == null)
                {
                    row = new DataRowModel();
                }

                _binder.ApplyDataBinding(clonedPage, row, template.Parameters, pageNumber, totalPagesToGenerate);

                generatedPages.Add(clonedPage);
            }

            return generatedPages;
        }
    }
}
