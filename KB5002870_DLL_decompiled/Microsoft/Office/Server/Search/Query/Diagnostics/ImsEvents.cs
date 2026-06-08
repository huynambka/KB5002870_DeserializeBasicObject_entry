using System.Security.Permissions;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class ImsEvents
{
	public static void SendAllQueryProcessingComponentsFailedEvent()
	{
		if (ULSEvent.eventSearch_QueryLoadBalancer_AllQueryProcessingComponentsFailed != null)
		{
			ULSEvent.eventSearch_QueryLoadBalancer_AllQueryProcessingComponentsFailed.Send(ULS.LogSourceName);
		}
	}

	public static void SendQueryProcessingComponentAvailableEvent(string queryProcessingComponentAddress)
	{
		if (ULSEvent.eventSearch_QueryLoadBalancer_QueryProcessingComponentAvailable != null)
		{
			ULSEvent.eventSearch_QueryLoadBalancer_QueryProcessingComponentAvailable.Send(ULS.LogSourceName, queryProcessingComponentAddress);
		}
	}

	public static void SendQueryProcessingComponentFailedEvent(string queryProcessingComponentAddress)
	{
		if (ULSEvent.eventSearch_QueryLoadBalancer_QueryProcessingComponentFailed != null)
		{
			ULSEvent.eventSearch_QueryLoadBalancer_QueryProcessingComponentFailed.Send(ULS.LogSourceName, queryProcessingComponentAddress);
		}
	}
}
