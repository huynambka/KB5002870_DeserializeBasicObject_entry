namespace Microsoft.SharePoint.Administration;

public enum IdentityType
{
	LocalSystem = 0,
	LocalService = 1,
	NetworkService = 2,
	SpecificUser = 3,
	ApplicationPoolIdentity = 4,
	WindowsServiceVirtualAccount = 10
}
