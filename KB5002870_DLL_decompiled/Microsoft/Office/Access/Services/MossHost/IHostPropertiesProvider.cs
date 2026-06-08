namespace Microsoft.Office.Access.Services.MossHost;

internal interface IHostPropertiesProvider
{
	bool IsAppLocked();

	bool UserHasPrivileges(UserPrivileges privileges);

	bool UserIsAuthenticated();
}
