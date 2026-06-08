using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("32A8A4AF-4F73-49e5-8D92-FDB18310262E")]
public enum MeasureGroupType
{
	Regular,
	ExchangeRate,
	Sales,
	Budget,
	FinancialReporting,
	Marketing,
	Inventory
}
