using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;

namespace Microsoft.SharePoint.ApplicationServices;

internal class OAuthMetricsEvent : IncomingRequestQosEvent, IMetricEvent
{
	private SPIncomingOAuthIdentityType identityType;

	private ClientName clientName;

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public SPIncomingOAuthIdentityType IdentityType
	{
		get
		{
			return identityType;
		}
		set
		{
			identityType = value;
		}
	}

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public ClientName ClientName
	{
		get
		{
			return clientName;
		}
		set
		{
			clientName = value;
		}
	}
}
