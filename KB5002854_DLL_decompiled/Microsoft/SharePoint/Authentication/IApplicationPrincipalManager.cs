namespace Microsoft.SharePoint.Authentication;

internal interface IApplicationPrincipalManager
{
	SPApplicationPrincipal CreateApplicationPrincipal(SPApplicationPrincipalCreationParameters creationParameters);

	SPApplicationPrincipal LookupApplicationPrincipal(string nameIdentifier);

	void DeleteApplicationPrincipal(string nameIdentifier);

	SPApplicationPrincipalConfiguration GetApplicationPrincipalConfiguration(string nameIdentifier);

	void SetApplicationPrincipalConfiguration(SPApplicationPrincipalConfiguration principalConfiguration);
}
