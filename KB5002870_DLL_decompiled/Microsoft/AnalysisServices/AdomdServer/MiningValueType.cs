using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AnalysisServices.AdomdServer;

public enum MiningValueType
{
	PreRenderedString = -1,
	AutoDetect,
	Missing,
	Existing,
	Continuous,
	Discrete,
	Discretized,
	Boolean,
	Coefficient,
	ScoreGain,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
	RegressorStatistics,
	NodeUniqueName,
	Intercept,
	Periodicity,
	AutoRegressiveOrder,
	MovingAverageOrder,
	DifferenceOrder,
	Other
}
