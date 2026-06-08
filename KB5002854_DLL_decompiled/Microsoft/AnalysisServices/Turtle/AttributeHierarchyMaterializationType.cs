namespace Microsoft.AnalysisServices.Turtle;

public enum AttributeHierarchyMaterializationType
{
	Undefined = -1,
	TwoColumns,
	ColumnAndHash,
	Empty,
	Identity,
	Unoptimized
}
