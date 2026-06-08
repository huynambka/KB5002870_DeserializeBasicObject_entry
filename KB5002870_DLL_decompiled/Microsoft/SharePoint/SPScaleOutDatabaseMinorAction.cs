namespace Microsoft.SharePoint;

public enum SPScaleOutDatabaseMinorAction
{
	SubRangeMarkedReadWrite,
	SubRangeMarkedReadOnly,
	SubRangeMarkedChanging,
	SubRangeMarkedDeleted,
	RangedExtended,
	DeletedSubRangeCleared
}
