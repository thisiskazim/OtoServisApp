using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace OtoServis.Application.Customers.Liste
{
    public sealed class ListCustomersQuery
    {
        [EnumDataType(typeof(CustomerSegment))]
        public CustomerSegment Segment { get; init; }

        [EnumDataType(typeof(CustomerListOrder))]
        public CustomerListOrder Order { get; init; }

        [StringLength(100)]
        public string? Search { get; init; }

        [Range(1, int.MaxValue)]
        public int Page { get; init; } = 1;

        [Range(1, 100)]
        public int PageSize { get; init; } = 20;
    }

}
