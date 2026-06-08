namespace Microsoft.SharePoint.Portal.Diagnostics;

internal enum PortalEventID
{
	Runtime_Error_PortalApplicationInitialization = 101,
	Runtime_Error_TopologyCacheRefresh = 102,
	Runtime_Error_TopologyCacheTimerReset = 103,
	Runtime_Error_SharedServicesConsumerIsProvider = 104,
	Runtime_Error_SharedServicesProviderNotConfigured = 105,
	Runtime_Error_SharedServicesProviderIsConsumer = 106,
	Runtime_Error_SharedServicesPortalNotFound = 107,
	Runtime_Error_InvalidCanary = 108,
	Profile_Error_DomainNotFound = 201
}
