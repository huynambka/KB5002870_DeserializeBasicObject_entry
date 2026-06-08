using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableStoreDatabaseOperation : SqlDenaliExtendedEvent
{
	public ulong Duration { get; set; }

	public DateTime StartTimestamp { get; set; }

	public DateTime EndTimestamp { get; set; }

	public FilestreamFiletableStoreDbOperationType OperationType { get; set; }

	public FilestreamFiletableStorePhase OperationPhase { get; set; }

	public uint DatabaseId { get; set; }

	public short ConfigVersion { get; set; }

	public FilestreamFiletableDatabaseNonTransactedAccessLevel NonTransactedAccessLevel { get; set; }

	public DateTime CreationTime { get; set; }

	public DateTime LastWriteTime { get; set; }

	public string DatabaseDirectoryName { get; set; }

	public override string EventName => "filestream.filetable_store_database_operation";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			StartTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			EndTimestamp = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			OperationType = (FilestreamFiletableStoreDbOperationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			OperationPhase = (FilestreamFiletableStorePhase)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ConfigVersion = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			NonTransactedAccessLevel = (FilestreamFiletableDatabaseNonTransactedAccessLevel)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			CreationTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			LastWriteTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			DatabaseDirectoryName = value;
			break;
		}
	}
}
