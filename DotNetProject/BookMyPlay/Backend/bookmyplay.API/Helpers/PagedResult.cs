using System.Collections.Generic;

namespace bookmyplay.API.Helpers
{
    public class PagedResult<T>
    {
        public List<T> Content { get; set; } = new();
        public int TotalPages { get; set; }
        public long TotalElements { get; set; }
        public int Size { get; set; }
        public int Number { get; set; } // 0-based page index
        public bool First { get; set; }
        public bool Last { get; set; }
        public int NumberOfElements { get; set; }
        public bool Empty { get; set; }

        public PagedResult() { }

        public PagedResult(List<T> content, int pageIndex, int pageSize, long totalElements)
        {
            Content = content;
            Size = pageSize;
            Number = pageIndex;
            TotalElements = totalElements;
            TotalPages = (int)System.Math.Ceiling((double)totalElements / pageSize);
            First = pageIndex == 0;
            Last = pageIndex >= TotalPages - 1 || TotalPages == 0;
            NumberOfElements = content.Count;
            Empty = content.Count == 0;
        }
    }
}
