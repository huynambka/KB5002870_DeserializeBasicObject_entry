using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class Attention : SqlDenaliExtendedEvent
{
	public ulong Duration { get; set; }

	public int RequestId { get; set; }

	public override string EventName => "sqlserver.attention";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RequestId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
