using System.Collections.Generic;

namespace ReportFusion.Models
{
    public class DataRowModel
    {
        public Dictionary<string, object> Fields { get; set; } = new Dictionary<string, object>();

        public object? this[string key]
        {
            get => Fields.TryGetValue(key, out var val) ? val : null;
            set => Fields[key] = value!;
        }
    }
}
