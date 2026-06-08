using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class LockDeadlock : SqlExtendedEvent
{
	public SqlserverLockResourceType ResourceType { get; set; }

	public SqlserverLockMode Mode { get; set; }

	public SqlserverLockOwnerType OwnerType { get; set; }

	public long TransactionId { get; set; }

	public ushort DatabaseId { get; set; }

	public long LockspaceWorkspaceId { get; set; }

	public uint LockspaceSubId { get; set; }

	public uint LockspaceNestId { get; set; }

	public uint Resource0 { get; set; }

	public uint Resource1 { get; set; }

	public uint Resource2 { get; set; }

	public uint DeadlockId { get; set; }

	public override string EventName => "sqlserver.lock_deadlock";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ResourceType = (SqlserverLockResourceType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Mode = (SqlserverLockMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			OwnerType = (SqlserverLockOwnerType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			TransactionId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			LockspaceWorkspaceId = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			LockspaceSubId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			LockspaceNestId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Resource0 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			Resource1 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			Resource2 = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			DeadlockId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
