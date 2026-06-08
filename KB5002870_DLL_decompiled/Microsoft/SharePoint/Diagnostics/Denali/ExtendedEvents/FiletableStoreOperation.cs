using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FiletableStoreOperation : SqlDenaliExtendedEvent
{
	public ulong Duration { get; set; }

	public DateTime StartTimestamp { get; set; }

	public DateTime EndTimestamp { get; set; }

	public FilestreamFiletableStoreOperationType OperationType { get; set; }

	public bool EnableOutOfBandAccess { get; set; }

	public Guid ConnectionId { get; set; }

	public string InstanceName { get; set; }

	public override string EventName => "filestream.filetable_store_operation";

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
			OperationType = (FilestreamFiletableStoreOperationType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			EnableOutOfBandAccess = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ConnectionId = Guid.Parse(value);
			break;
		case 6:
			InstanceName = value;
			break;
		}
	}
}
