namespace Microsoft.AnalysisServices.AdomdClient;

public enum MiningValueType
{
	PreRenderedString = -1,
	Missing = 1,
	Existing = 2,
	Continuous = 3,
	Discrete = 4,
	Discretized = 5,
	Boolean = 6,
	Coefficient = 7,
	ScoreGain = 8,
	RegressorStatistics = 9,
	NodeUniqueName = 10,
	Intercept = 11,
	Periodicity = 12,
	AutoRegressiveOrder = 13,
	MovingAverageOrder = 14,
	DifferenceOrder = 15,
	Other = 16
}
