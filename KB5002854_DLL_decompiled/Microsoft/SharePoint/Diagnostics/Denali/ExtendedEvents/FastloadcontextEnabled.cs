using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class FastloadcontextEnabled : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong RowsetId { get; set; }

	public SqlserverFastloadctxState State { get; set; }

	public override string EventName => "sqlserver.fastloadcontext_enabled";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			State = (SqlserverFastloadctxState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
