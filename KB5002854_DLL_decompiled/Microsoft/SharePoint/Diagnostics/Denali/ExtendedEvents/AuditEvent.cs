using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class AuditEvent : SqlDenaliExtendedEvent
{
	public DateTime EventTime { get; set; }

	public int SequenceNumber { get; set; }

	public int ActionId { get; set; }

	public bool Succeeded { get; set; }

	public bool IsColumnPermission { get; set; }

	public short SessionId { get; set; }

	public int ServerPrincipalId { get; set; }

	public int DatabasePrincipalId { get; set; }

	public int TargetServerPrincipalId { get; set; }

	public int TargetDatabasePrincipalId { get; set; }

	public int ObjectId { get; set; }

	public short UserDefinedEventId { get; set; }

	public short ClassType { get; set; }

	public byte[] PermissionBitmask { get; set; }

	public string SessionServerPrincipalName { get; set; }

	public string ServerPrincipalName { get; set; }

	public byte[] ServerPrincipalSid { get; set; }

	public string DatabasePrincipalName { get; set; }

	public string TargetServerPrincipalName { get; set; }

	public byte[] TargetServerPrincipalSid { get; set; }

	public string TargetDatabasePrincipalName { get; set; }

	public string ServerInstanceName { get; set; }

	public string DatabaseName { get; set; }

	public string SchemaName { get; set; }

	public string ObjectName { get; set; }

	public string Statement { get; set; }

	public string AdditionalInformation { get; set; }

	public string UserDefinedInformation { get; set; }

	public override string EventName => "SecAudit.audit_event";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			EventTime = Convert.ToDateTime(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			SequenceNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ActionId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Succeeded = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			IsColumnPermission = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ServerPrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			DatabasePrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			TargetServerPrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			TargetDatabasePrincipalId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			UserDefinedEventId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			ClassType = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			PermissionBitmask = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 14:
			SessionServerPrincipalName = value;
			break;
		case 15:
			ServerPrincipalName = value;
			break;
		case 16:
			ServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 17:
			DatabasePrincipalName = value;
			break;
		case 18:
			TargetServerPrincipalName = value;
			break;
		case 19:
			TargetServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 20:
			TargetDatabasePrincipalName = value;
			break;
		case 21:
			ServerInstanceName = value;
			break;
		case 22:
			DatabaseName = value;
			break;
		case 23:
			SchemaName = value;
			break;
		case 24:
			ObjectName = value;
			break;
		case 25:
			Statement = value;
			break;
		case 26:
			AdditionalInformation = value;
			break;
		case 27:
			UserDefinedInformation = value;
			break;
		}
	}
}
