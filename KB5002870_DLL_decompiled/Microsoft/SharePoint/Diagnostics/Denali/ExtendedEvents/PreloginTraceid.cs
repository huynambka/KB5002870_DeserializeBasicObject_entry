using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PreloginTraceid : SqlDenaliExtendedEvent
{
	public uint ClientSequence { get; set; }

	public Guid ClientConnectionId { get; set; }

	public Guid ClientActivityId { get; set; }

	public override string EventName => "sqlserver.prelogin_traceid";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ClientSequence = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			ClientConnectionId = Guid.Parse(value);
			break;
		case 2:
			ClientActivityId = Guid.Parse(value);
			break;
		}
	}
}
