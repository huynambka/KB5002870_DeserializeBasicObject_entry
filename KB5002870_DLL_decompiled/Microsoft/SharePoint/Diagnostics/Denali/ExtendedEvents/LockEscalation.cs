using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LockEscalation : SqlDenaliExtendedEvent
{
	public SqlserverLockResourceType ResourceType { get; set; }

	public SqlserverLockMode Mode { get; set; }

	public SqlserverLockOwnerType OwnerType { get; set; }

	public long TransactionId { get; set; }

	public uint DatabaseId { get; set; }

	public string LockspaceWorkspaceId { get; set; }

	public uint LockspaceSubId { get; set; }

	public uint LockspaceNestId { get; set; }

	public uint Resource0 { get; set; }

	public uint Resource1 { get; set; }

	public uint Resource2 { get; set; }

	public SqlserverLockEscalationCause EscalationCause { get; set; }

	public int ObjectId { get; set; }

	public ulong HobtId { get; set; }

	public uint EscalatedLockCount { get; set; }

	public uint HobtLockCount { get; set; }

	public string Statement { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.lock_escalation";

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
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			LockspaceWorkspaceId = value;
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
			EscalationCause = (SqlserverLockEscalationCause)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			EscalatedLockCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			HobtLockCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 16:
			Statement = value;
			break;
		case 17:
			DatabaseName = value;
			break;
		}
	}
}
