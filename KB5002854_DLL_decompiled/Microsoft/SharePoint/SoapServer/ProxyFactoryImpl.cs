using System.Web.Services;

namespace Microsoft.SharePoint.SoapServer;

internal class ProxyFactoryImpl : IProxyFactory
{
	private WebService m_WebService;

	internal ProxyFactoryImpl(WebService webService)
	{
		m_WebService = webService;
	}

	public IListSchema CreateListSchema()
	{
		return new ListSchemaValidatorImpl(new ListSchemaImpl(m_WebService));
	}

	public IViews CreateViews()
	{
		return new ViewSchemaValidatorImpl(new ViewSchemaImpl(m_WebService));
	}

	public IListData CreateListData()
	{
		return new ListDataValidatorImpl(new ListDataImpl(m_WebService));
	}

	public IMeetings CreateMeetings()
	{
		return new MeetingsImpl(m_WebService);
	}

	public IImaging CreateImaging()
	{
		return new ImagingImpl(m_WebService);
	}

	public IUserGroup CreateUserGroup()
	{
		return new UserGroupImpl(m_WebService);
	}

	public IPermissions CreatePermissions()
	{
		return new PermissionsImpl(m_WebService);
	}

	public IWebs CreateWebs()
	{
		return new WebsValidatorImpl(new WebsImpl(m_WebService));
	}

	public IForms CreateForms()
	{
		return new FormsValidatorImpl(new FormsImpl(m_WebService));
	}

	public IDws CreateDws()
	{
		return new DwsImpl(m_WebService);
	}

	public ISiteData CreateSiteData()
	{
		return new SiteDataImpl(m_WebService);
	}

	public IAlerts CreateAlerts()
	{
		return new AlertsImpl(m_WebService);
	}

	public IVersions CreateVersions()
	{
		return new VersionsImpl(m_WebService);
	}

	public ISites CreateSites()
	{
		return new SitesImpl(m_WebService);
	}

	public ICopy CreateCopy()
	{
		return new CopyImpl(m_WebService);
	}

	public IContentTypes CreateContentTypes()
	{
		return new ContentTypesImpl(m_WebService);
	}

	public IPeople CreatePeople()
	{
		return new PeopleImpl(m_WebService);
	}

	public ISharedAccess CreateSharedAccess()
	{
		return new SharedAccessImpl(m_WebService);
	}
}
