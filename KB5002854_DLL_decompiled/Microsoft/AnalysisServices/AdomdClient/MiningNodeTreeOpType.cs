namespace Microsoft.AnalysisServices.AdomdClient;

internal enum MiningNodeTreeOpType
{
	TreeopChildren = 1,
	TreeopSiblings = 2,
	TreeopParent = 4,
	TreeopSelf = 8,
	TreeopDescendants = 0x10,
	TreeopAncestors = 0x20
}
