using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DatabaseFileSizeChange : SqlDenaliExtendedEvent
{
	public ulong Duration { get; set; }

	public uint DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public SqlserverDatabaseFileType FileType { get; set; }

	public bool IsAutomatic { get; set; }

	public ulong TotalSizeKb { get; set; }

	public long SizeChangeKb { get; set; }

	public string FileName { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.database_file_size_change";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			FileType = (SqlserverDatabaseFileType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			IsAutomatic = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TotalSizeKb = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			SizeChangeKb = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			FileName = value;
			break;
		case 8:
			DatabaseName = value;
			break;
		}
	}
}
