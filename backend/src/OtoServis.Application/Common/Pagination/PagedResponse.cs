using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Common.Pagination
{
    public sealed record PagedResponse<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount);
}
