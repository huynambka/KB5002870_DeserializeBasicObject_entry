using System;

namespace Microsoft.Office.Project.Server.Library;

public class TableConstants
{
	public enum TableType
	{
		NONE,
		TASKTABLE,
		ASSNTABLE,
		RESOURCETABLE
	}

	public static TableType GetTableTypeFromGuid(Guid tableUid)
	{
		return ("{" + tableUid.ToString().ToUpper() + "}") switch
		{
			"{EBAD93E7-2149-410D-9A39-A8680738329D}" => TableType.TASKTABLE, 
			"{C8C72436-F730-4443-B82B-52341ABFF84C}" => TableType.RESOURCETABLE, 
			"{BED1FDB9-6D08-4197-8BC2-9B6D6AA1D1CA}" => TableType.ASSNTABLE, 
			_ => TableType.NONE, 
		};
	}
}
