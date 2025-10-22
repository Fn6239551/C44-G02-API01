using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class PaginateResult<TEntity>
    {
        public PaginateResult(int _PageSize, int _PageIndex, int _TotalCount,
                IEnumerable<TEntity> _Data) {
            PageSize = _PageSize;
            PageIndex= _PageIndex;
            TotalCount = _TotalCount;
            Data = _Data;

                }
        public int PageIndex { get; set; }

        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public IEnumerable<TEntity> Data { get; set; }
    }
}
