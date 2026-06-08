using System;

namespace Microsoft.Office.Project.Server.Schema;

[Flags]
public enum ResourceRateFields
{
	ResourceRatesRES_COST_PER_USE = 0,
	ResourceRatesRES_OVT_RATE = 1,
	ResourceRatesRES_RATE_EFFECTIVE_DATE = 2,
	ResourceRatesRES_RATE_TABLE = 3,
	ResourceRatesRES_STD_RATE = 4,
	ResourceRatesRES_UID = 5
}
