namespace Microsoft.SharePoint;

public enum SPScaleoutDatabaseInconsistencyType
{
	Overlap,
	Gap,
	ReadOnlySubRange,
	ChangingSubRange,
	DeletedSubRange
}
