using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class UcsChangeNotification : SqlDenaliExtendedEvent
{
	public UcsChangeType ChangeType { get; set; }

	public UcsEndpointType EndpointType { get; set; }

	public override string EventName => "ucs.ucs_change_notification";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			ChangeType = (UcsChangeType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			EndpointType = (UcsEndpointType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
