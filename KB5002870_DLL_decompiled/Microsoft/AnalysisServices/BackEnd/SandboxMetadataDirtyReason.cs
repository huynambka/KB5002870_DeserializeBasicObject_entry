namespace Microsoft.AnalysisServices.BackEnd;

public enum SandboxMetadataDirtyReason
{
	Unspecified,
	ColumnAdded,
	ColumnDeleted,
	ColumnRenamed,
	ColumnReordered,
	ColumnHideUnhide,
	ColumnDataTypeChange,
	TableAdded,
	TableDeleted,
	TableHideUnhide,
	TableRenamed,
	TableReordered,
	RelationshipAdded,
	RelationshipDeleted,
	RelationshipUpdated,
	PerspectivesModified,
	SortByColumn
}
