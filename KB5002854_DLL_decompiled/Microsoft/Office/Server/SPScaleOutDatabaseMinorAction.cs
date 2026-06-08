namespace Microsoft.Office.Server;

public enum SPScaleOutDatabaseMinorAction
{
	SubRangeMarkedReadWrite,
	SubRangeMarkedReadOnly,
	SubRangeMarkedChanging,
	SubRangeMarkedDeleted,
	RangedExtended,
	DeletedSubRangeCleared
}
