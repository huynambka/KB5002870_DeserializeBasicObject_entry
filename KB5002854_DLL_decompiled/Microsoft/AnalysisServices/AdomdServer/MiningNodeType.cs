using System.Diagnostics.CodeAnalysis;

namespace Microsoft.AnalysisServices.AdomdServer;

[SuppressMessage("Microsoft.Design", "CA1008:EnumsShouldHaveZeroValue")]
public enum MiningNodeType
{
	Model = 1,
	Tree = 2,
	Interior = 3,
	Distribution = 4,
	Cluster = 5,
	Unknown = 6,
	ItemSet = 7,
	AssociationRule = 8,
	PredictableAttribute = 9,
	InputAttribute = 10,
	InputAttributeState = 11,
	Sequence = 13,
	Transition = 14,
	TimeSeries = 15,
	[SuppressMessage("Microsoft.Naming", "CA1706:ShortAcronymsShouldBeUppercase")]
	TsTree = 16,
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
	NNetSubnetwork = 17,
	NNetInputLayer = 18,
	NNetHiddenLayer = 19,
	NNetOutputLayer = 20,
	NNetInputNode = 21,
	NNetHiddenNode = 22,
	NNetOutputNode = 23,
	NNetMarginalNode = 24,
	RegressionTreeRoot = 25,
	NaiveBayesMarginalStatNode = 26,
	ArimaRoot = 27,
	ArimaPeriodicStructure = 28,
	ArimaAutoRegressive = 29,
	ArimaMovingAverage = 30,
	CustomBase = 1000
}
