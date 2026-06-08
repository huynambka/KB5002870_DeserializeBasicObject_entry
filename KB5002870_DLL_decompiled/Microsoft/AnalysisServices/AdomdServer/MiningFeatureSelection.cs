using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Design", "CA1027:MarkEnumsWithFlags")]
public enum MiningFeatureSelection
{
	All = 0,
	NotSelected = 1,
	Selected = 2,
	Input = 4,
	Output = 8,
	InputAndOutput = 12
}
