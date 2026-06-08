using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrTransportDumpConfigMessage : SqlDenaliExtendedEvent
{
	public SqlserverHadrMessageType MessageType { get; set; }

	public ulong MinVersion { get; set; }

	public ulong MaxVersion { get; set; }

	public Guid MessageLogId { get; set; }

	public override string EventName => "sqlserver.hadr_transport_dump_config_message";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			MinVersion = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			MaxVersion = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			MessageLogId = Guid.Parse(value);
			break;
		}
	}
}
