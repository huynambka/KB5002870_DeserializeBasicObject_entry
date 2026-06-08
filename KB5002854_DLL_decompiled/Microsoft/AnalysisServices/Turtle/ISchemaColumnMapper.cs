namespace Microsoft.AnalysisServices.Turtle;

internal interface ISchemaColumnMapper
{
	int[] ColumnMapping { get; }

	int ColumnID { get; }

	int ColumnParentID { get; }

	int ColumnImpactType { get; }
}
