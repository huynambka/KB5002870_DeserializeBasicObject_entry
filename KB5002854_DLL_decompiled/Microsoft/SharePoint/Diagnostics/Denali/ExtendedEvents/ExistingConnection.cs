using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class ExistingConnection : SqlDenaliExtendedEvent
{
	public short SessionId { get; set; }

	public bool IsDac { get; set; }

	public uint DatabaseId { get; set; }

	public uint PacketSize { get; set; }

	public uint TransactionCount { get; set; }

	public uint GroupId { get; set; }

	public ulong Duration { get; set; }

	public uint ClientPid { get; set; }

	public byte[] Options { get; set; }

	public string OptionsText { get; set; }

	public string StartedEventSessionName { get; set; }

	public string DatabaseName { get; set; }

	public string ClientAppName { get; set; }

	public string ClientHostname { get; set; }

	public string NtDomain { get; set; }

	public string NtUser { get; set; }

	public string SessionNtDomain { get; set; }

	public string SessionNtUser { get; set; }

	public string ServerPrincipalName { get; set; }

	public byte[] ServerPrincipalSid { get; set; }

	public string SessionServerPrincipalName { get; set; }

	public byte[] SessionServerPrincipalSid { get; set; }

	public override string EventName => "sqlserver.existing_connection";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsDac = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			PacketSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TransactionCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			GroupId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			ClientPid = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Options = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 9:
			OptionsText = value;
			break;
		case 10:
			StartedEventSessionName = value;
			break;
		case 11:
			DatabaseName = value;
			break;
		case 12:
			ClientAppName = value;
			break;
		case 13:
			ClientHostname = value;
			break;
		case 14:
			NtDomain = value;
			break;
		case 15:
			NtUser = value;
			break;
		case 16:
			SessionNtDomain = value;
			break;
		case 17:
			SessionNtUser = value;
			break;
		case 18:
			ServerPrincipalName = value;
			break;
		case 19:
			ServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		case 20:
			SessionServerPrincipalName = value;
			break;
		case 21:
			SessionServerPrincipalSid = SqlExtendedEvent.ConvertStringToByteArray(value);
			break;
		}
	}
}
