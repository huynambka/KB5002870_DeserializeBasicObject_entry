namespace Microsoft.SharePoint.SoapServer;

internal interface IProxyFactory
{
	IListSchema CreateListSchema();

	IViews CreateViews();

	IListData CreateListData();

	IMeetings CreateMeetings();

	IImaging CreateImaging();

	IUserGroup CreateUserGroup();

	IPermissions CreatePermissions();

	IWebs CreateWebs();

	IForms CreateForms();

	IDws CreateDws();

	ISiteData CreateSiteData();

	IAlerts CreateAlerts();

	IVersions CreateVersions();

	ISites CreateSites();

	ICopy CreateCopy();

	IContentTypes CreateContentTypes();

	IPeople CreatePeople();

	ISharedAccess CreateSharedAccess();
}
