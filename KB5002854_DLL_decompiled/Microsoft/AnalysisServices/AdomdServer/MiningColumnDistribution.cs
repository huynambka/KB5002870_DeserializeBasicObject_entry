using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AnalysisServices.AdomdServer;

public enum MiningColumnDistribution
{
	Missing = 0,
	Normal = 198,
	Uniform = 199,
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly")]
	LogNormal = 584,
	Custom = -1
}
