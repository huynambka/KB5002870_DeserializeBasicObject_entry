using System.Security.Permissions;
using Microsoft.Ceres.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Query.Diagnostics;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public static class SearchFoundationEvents
{
	public static void SendSsaNotAvailableEvent(string ssaId)
	{
		if (ULSEvent.eventSearch_QueryParsing_SearchServiceApplicationNotAvailable != null)
		{
			ULSEvent.eventSearch_QueryParsing_SearchServiceApplicationNotAvailable.Send(ULS.LogSourceName, ssaId);
		}
	}

	public static void SendSchemaServiceNotAvailableEvent(string ssaId)
	{
		if (ULSEvent.eventSearch_QueryParsing_SchemaServiceNotAvailable != null)
		{
			ULSEvent.eventSearch_QueryParsing_SchemaServiceNotAvailable.Send(ULS.LogSourceName, ssaId);
		}
	}

	public static void SendScopeCacheNotAvailableEvent(string ssaId)
	{
		if (ULSEvent.eventSearch_QueryParsing_ScopeCacheNotAvailable != null)
		{
			ULSEvent.eventSearch_QueryParsing_ScopeCacheNotAvailable.Send(ULS.LogSourceName, ssaId);
		}
	}

	public static void SendAlternateUrlMappingServiceNotAvailableEvent()
	{
		if (ULSEvent.eventSearch_QueryUrlMapping_AlternateUrlMappingServiceNotAvailable != null)
		{
			ULSEvent.eventSearch_QueryUrlMapping_AlternateUrlMappingServiceNotAvailable.Send(ULS.LogSourceName);
		}
	}

	public static void SendUnableToStartServiceEvent(string serviceEndpoint, string errorMessage)
	{
		if (ULSEvent.eventSearch_QueryService_UnableToStartService != null)
		{
			ULSEvent.eventSearch_QueryService_UnableToStartService.Send(ULS.LogSourceName, serviceEndpoint, errorMessage);
		}
	}

	public static void SendUnableToStopServiceEvent(string serviceEndpoint, string errorMessage)
	{
		if (ULSEvent.eventSearch_QueryService_UnableToStopService != null)
		{
			ULSEvent.eventSearch_QueryService_UnableToStopService.Send(ULS.LogSourceName, serviceEndpoint, errorMessage);
		}
	}

	public static void SendServiceStartedEvent(string serviceEndpoint)
	{
		if (ULSEvent.eventSearch_QueryService_ServiceStarted != null)
		{
			ULSEvent.eventSearch_QueryService_ServiceStarted.Send(ULS.LogSourceName, serviceEndpoint);
		}
	}

	public static void SendServiceStoppedEvent(string serviceEndpoint)
	{
		if (ULSEvent.eventSearch_QueryService_ServiceStopped != null)
		{
			ULSEvent.eventSearch_QueryService_ServiceStopped.Send(ULS.LogSourceName, serviceEndpoint);
		}
	}
}
