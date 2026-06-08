using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class BrokerMirroredRouteStateChanged : SqlDenaliExtendedEvent
{
	public SqlserverBrokerMirrorRouteState MirroredRouteState { get; set; }

	public string AddressMirror { get; set; }

	public string AddressPrincipal { get; set; }

	public string ErrorMessageMirror { get; set; }

	public string ErrorMessagePrinicipal { get; set; }

	public string MirroringRoleMirror { get; set; }

	public string MirroringRolePrincipal { get; set; }

	public override string EventName => "sqlserver.broker_mirrored_route_state_changed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			MirroredRouteState = (SqlserverBrokerMirrorRouteState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			AddressMirror = value;
			break;
		case 2:
			AddressPrincipal = value;
			break;
		case 3:
			ErrorMessageMirror = value;
			break;
		case 4:
			ErrorMessagePrinicipal = value;
			break;
		case 5:
			MirroringRoleMirror = value;
			break;
		case 6:
			MirroringRolePrincipal = value;
			break;
		}
	}
}
