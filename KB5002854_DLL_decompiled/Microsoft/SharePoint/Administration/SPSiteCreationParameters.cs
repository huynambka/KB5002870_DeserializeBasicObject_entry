using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPSiteCreationParameters
{
	private SPWebApplication m_WebApplication;

	private Uri m_Uri;

	private bool m_HostHeader;

	private SPSiteSubscription m_SiteSubscription;

	private SPDatabaseServiceInstance m_sqlServerInstance;

	public SPWebApplication WebApplication => m_WebApplication;

	public Uri Uri => m_Uri;

	public bool HostHeader => m_HostHeader;

	public SPSiteSubscription SiteSubscription => m_SiteSubscription;

	public SPDatabaseServiceInstance ServiceInstance => m_sqlServerInstance;

	private SPSiteCreationParameters(SPWebApplication webApplication, Uri uri, bool hostHeader, SPSiteSubscription siteSubscription, SPDatabaseServiceInstance sqlServerInstance)
	{
		m_WebApplication = webApplication;
		m_Uri = uri;
		m_HostHeader = hostHeader;
		m_SiteSubscription = siteSubscription;
		m_sqlServerInstance = sqlServerInstance;
	}

	internal static SPSiteCreationParameters Create(SPWebApplication webApplication, Uri uri, bool hostHeader, SPSiteSubscription siteSubscription, SPDatabaseServiceInstance sqlServerInstance = null)
	{
		if (null == webApplication)
		{
			throw new ArgumentNullException("webApplication");
		}
		if (null == uri)
		{
			throw new ArgumentNullException("uri");
		}
		return new SPSiteCreationParameters(webApplication, uri, hostHeader, siteSubscription, sqlServerInstance);
	}
}
