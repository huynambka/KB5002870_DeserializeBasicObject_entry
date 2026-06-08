using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class DatabaseMirroringStateChange : SqlDenaliExtendedEvent
{
	public SqlserverDbMirrorState NewState { get; set; }

	public SqlserverDbMirrorState PriorState { get; set; }

	public uint DatabaseId { get; set; }

	public string DatabaseName { get; set; }

	public string StateChangeDesc { get; set; }

	public override string EventName => "sqlserver.database_mirroring_state_change";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			NewState = (SqlserverDbMirrorState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PriorState = (SqlserverDbMirrorState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DatabaseName = value;
			break;
		case 4:
			StateChangeDesc = value;
			break;
		}
	}
}
