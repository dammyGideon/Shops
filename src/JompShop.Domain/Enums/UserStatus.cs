using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JompShop.Domain.Enums
{
    public enum UserStatus
    {
        [Description("Active")]
        Active,
        [Description("Inactive")]
        Inactive,
        [Description("Suspended")]
        Suspended
    }

    public enum CustomerType
    {
        [Description("Direct Customer")]
        DirectCustomer,
        [Description("Reseller / Bulk Buyer")]
        ResellerBulkBuyer,
        [Description("African Exporter")]
        AfricanExporter
    }
}
