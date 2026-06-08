using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BlockedProcessReport : SqlDenaliExtendedEvent
{
	public ulong Duration { get; set; }

	public short DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public uint IndexId { get; set; }

	public SqlserverLockMode LockMode { get; set; }

	public long TransactionId { get; set; }

	public SqlserverResourceOwnerType ResourceOwnerType { get; set; }

	public string BlockedProcess { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.blocked_process_report";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			IndexId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			LockMode = (SqlserverLockMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ResourceOwnerType = (SqlserverResourceOwnerType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			BlockedProcess = value;
			break;
		case 8:
			DatabaseName = value;
			break;
		}
	}
}
