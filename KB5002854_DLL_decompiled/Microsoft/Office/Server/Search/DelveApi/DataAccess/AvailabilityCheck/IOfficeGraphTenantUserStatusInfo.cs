namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.AvailabilityCheck;

internal interface IOfficeGraphTenantUserStatusInfo
{
	bool IsOfficeGraphFlightEnabled();

	bool IsOfficeGraphOptedOutByTenantAdmin();

	bool IsOfficeGraphDisabledInUserSettings();
}
