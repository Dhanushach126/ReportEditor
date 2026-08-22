using ReportFusion.Models;

namespace ReportFusion.Engines
{
    public class PageCloner
    {
        /// <summary>
        /// Deep copies a source page and assigns unique Field IDs based on:
        /// FieldId = TemplateId + "_" + PageIndex + "_" + FieldIndex
        /// </summary>
        public Page Clone(Page sourcePage, int pageIndex, string templateId)
        {
            Page clonedPage = sourcePage.Clone();
            clonedPage.PageIndex = pageIndex;

            for (int fieldIndex = 0; fieldIndex < clonedPage.Overlays.Count; fieldIndex++)
            {
                var overlay = clonedPage.Overlays[fieldIndex];
                overlay.Id = $"{templateId}_{pageIndex}_{fieldIndex}";
            }

            return clonedPage;
        }
    }
}
