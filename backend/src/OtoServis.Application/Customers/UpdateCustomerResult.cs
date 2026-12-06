using System;
using System.Collections.Generic;
using System.Text;

namespace OtoServis.Application.Customers
{
    public enum UpdateCustomerResult
    {
        Updated,
        NotFound,
        PhoneAlreadyInUse
    }
}
