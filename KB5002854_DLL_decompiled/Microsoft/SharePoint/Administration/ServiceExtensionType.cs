namespace Microsoft.SharePoint.Administration;

public enum ServiceExtensionType
{
	DefaultDatabase = 1,
	Project = 2,
	UserProfile = 4,
	SiteSubscription = 8,
	BDC = 16,
	Securityobjects = 32,
	Taxonomy = 64,
	AppManagement = 128,
	SPSearch = 256,
	All = int.MaxValue
}
