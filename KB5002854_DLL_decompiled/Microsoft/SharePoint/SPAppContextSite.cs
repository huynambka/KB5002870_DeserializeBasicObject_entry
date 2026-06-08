using System;
using System.Globalization;
using System.Net;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

[ClientCallableType(ServerTypeId = "5530f782-6a0d-41ec-bfd9-2cb628fe1557", Name = "AppContextSite", ClientLibraryTargets = (ClientLibraryTargets.JavaScript | ClientLibraryTargets.RESTful))]
internal sealed class SPAppContextSite : IDisposable
{
	private SPSite m_site;

	private SPWeb m_web;

	[ClientCallable]
	public SPSite Site => m_site;

	[ClientCallable]
	public SPWeb Web => m_web;

	[ClientCallable]
	public SPAppContextSite(string siteUrl)
	{
		if (string.IsNullOrEmpty(siteUrl))
		{
			throw new ArgumentNullException("siteUrl");
		}
		if (SPContext.Current == null || SPContext.Current.Site == null || SPContext.Current.Web == null)
		{
			ULS.SendTraceTag(2413085u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is no context site");
			throw new InvalidOperationException();
		}
		if (SPAppRequestContext.Current == null)
		{
			ULS.SendTraceTag(2413086u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "There is no app request context");
			string text = SPResource.GetString(CultureInfo.CurrentUICulture, "SPAppContextUnavailable");
			ClientServiceException ex = new ClientServiceException(text);
			ex.ErrorInformation = new ErrorInformation();
			ex.ErrorInformation.HttpStatusCode = HttpStatusCode.Forbidden;
			throw new SPException(text, ex);
		}
		m_site = new SPSite(siteUrl);
		if (!IsAccessAllowed(SPContext.Current.Site, m_site, siteUrl))
		{
			ULS.SendTraceTag(2413087u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.High, "The site for {0} cannot be accessed in the context", siteUrl);
			m_site.Close();
			m_site = null;
			UnauthorizedAccessException ex2 = new UnauthorizedAccessException();
			SPGlobal.HandleUnauthorizedAccessException(ex2);
			throw ex2;
		}
		m_web = m_site.OpenWeb();
		ULS.SendTraceTag(2413088u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Verbose, "Checking SPBasePermissions.Open permission for web {0}", siteUrl);
		m_web.CheckPermissions(SPBasePermissions.Open);
		if (m_site.ClientObjectModelRequiresUseRemoteAPIsPermission && m_site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission)
		{
			ULS.SendTraceTag(2413089u, ULSCat.msoulscat_WSS_Csom, ULSTraceLevel.Verbose, "Checking SPBasePermissions.UseRemoteAPIs permission for web {0}", siteUrl);
			m_web.CheckPermissions(SPBasePermissions.UseRemoteAPIs);
		}
		else
		{
			ULS.SendTraceTag(2413090u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Do not check SPBasePermissions.UseRemoteAPIs permission for web {0}. Site.ClientObjectModelRequiresUseRemoteAPIsPermission={1}, IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission={2}", siteUrl, m_site.ClientObjectModelRequiresUseRemoteAPIsPermission, m_site.IisSettings.ClientObjectModelRequiresUseRemoteAPIsPermission);
		}
	}

	internal static bool IsAccessAllowed(SPSite contextSite, SPSite site, string siteInfo)
	{
		if (SPAppRequestContext.Current == null)
		{
			return false;
		}
		if (!InSameSubscription(contextSite, site))
		{
			ULS.SendTraceTag(2413120u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The site for {0} is not in same subscription as context site", siteInfo);
			return false;
		}
		return true;
	}

	internal static bool InSameSubscription(SPSite contextSite, SPSite appSite)
	{
		bool flag = false;
		if (contextSite.SiteSubscription == null && appSite.SiteSubscription == null)
		{
			flag = contextSite.WebApplication.Id == appSite.WebApplication.Id;
			if (!flag)
			{
				ULS.SendTraceTag(2413121u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The sites do not have SiteSubscription and they are not in the same web application");
			}
			return flag;
		}
		if (contextSite.SiteSubscription != null && appSite.SiteSubscription != null)
		{
			flag = contextSite.SiteSubscription.Id == appSite.SiteSubscription.Id;
			if (!flag)
			{
				ULS.SendTraceTag(2413122u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "The sites have different SiteSubscription");
			}
		}
		return flag;
	}

	public void Dispose()
	{
		if (m_web != null)
		{
			m_web.Close();
			m_web = null;
		}
		if (m_site != null)
		{
			m_site.Close();
			m_site = null;
		}
	}
}
