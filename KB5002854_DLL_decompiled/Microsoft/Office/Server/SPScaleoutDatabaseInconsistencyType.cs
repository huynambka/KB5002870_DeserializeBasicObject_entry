namespace Microsoft.Office.Server;

public enum SPScaleoutDatabaseInconsistencyType
{
	Overlap,
	Gap,
	ReadOnlySubRange,
	ChangingSubRange,
	DeletedSubRange
}
