namespace Microsoft.Office.Project.Server.Library;

public class TableStrings
{
	public enum Operation
	{
		Insert = 16,
		Commit = 8,
		Update = 2,
		Delete = 1,
		NoOp = 0
	}

	public static readonly string TrackingTable = "Tracking";

	public static readonly string ColumnTrackingTable = "Tracking_Cols";

	public static readonly string KeyTrackingTable = "Tracking_Keys";

	public static readonly string TrackingRelation = "TrackingRelation";

	public static readonly string IdColumn = "id";

	public static readonly string OperationColumn = "optype";

	public static readonly string TableNameColumn = "table";

	public static readonly string KeyHashColumn = "keyhash";

	public static readonly string ColumnNameColumn = "col";

	public static readonly string ValueColumn = "val";

	public static readonly string KeyColumn = "key";

	public static readonly string OldValueColumn = "oldval";

	public static readonly string ValueTypeColumn = "valtype";

	public static readonly string OldValueTypeColumn = "oldvaltype";

	public static readonly string CreatedDateColumn = "CREATED_DATE";

	public static readonly string ModifiedDateColumn = "MOD_DATE";
}
