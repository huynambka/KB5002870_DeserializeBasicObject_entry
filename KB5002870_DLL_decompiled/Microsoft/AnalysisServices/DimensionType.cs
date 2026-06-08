using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("FDC2AA4D-77F7-4df8-ADA1-70EE3836F3FD")]
public enum DimensionType
{
	Regular,
	Time,
	Geography,
	Organization,
	BillOfMaterials,
	Accounts,
	Customers,
	Products,
	Scenario,
	Quantitative,
	Utility,
	Currency,
	Rates,
	Channel,
	Promotion
}
