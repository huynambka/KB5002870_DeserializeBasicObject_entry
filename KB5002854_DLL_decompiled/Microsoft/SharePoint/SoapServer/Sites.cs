using System;
using System.Web.Services;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.SoapServer;

[WebService(Namespace = "http://schemas.microsoft.com/sharepoint/soap/")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class Sites : GenericService, ISites
{
	private ISites m_SitesImpl;

	public Sites()
	{
		m_SitesImpl = base.Factory.CreateSites();
	}

	[WebMethod]
	public string GetSite(string SiteUrl)
	{
		try
		{
			return m_SitesImpl.GetSite(SiteUrl);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public uint GetSiteTemplates(uint LCID, out TemplateCollection TemplateList)
	{
		try
		{
			return m_SitesImpl.GetSiteTemplates(LCID, out TemplateList);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string GetUpdatedFormDigest()
	{
		try
		{
			return m_SitesImpl.GetUpdatedFormDigest();
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public FormDigestInformation GetUpdatedFormDigestInformation(string url)
	{
		if (Utility.ShouldForceAuthentication(base.Context))
		{
			ULS.SendTraceTag(2185101u, (ULSCatBase)(object)ULSCat.msoulscat_WSS_Auth, (ULSTraceLevel)50, "The user is not authenticated, send access denied. NullUser={0}, NullIdentity={1}, IsAuthenticated={2}", new object[3]
			{
				base.Context.User == null,
				base.Context.User != null && base.Context.User.Identity == null,
				base.Context.User != null && base.Context.User.Identity != null && base.Context.User.Identity.IsAuthenticated
			});
			SPUtility.SendAccessDeniedHeader((Exception)new UnauthorizedAccessException());
		}
		try
		{
			SPSecurity.InitApplicationPrincipalAndUserPrincipal(base.Context);
			return m_SitesImpl.GetUpdatedFormDigestInformation(url);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
		finally
		{
			SPSecurity.ClearApplicationPrincipal();
		}
	}

	[WebMethod]
	public bool[] IsScriptSafeUrlUsingCustomizedDomain(string[] urls)
	{
		try
		{
			return m_SitesImpl.IsScriptSafeUrlUsingCustomizedDomain(urls);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public bool[] IsScriptSafeUrl(string[] urls)
	{
		try
		{
			return m_SitesImpl.IsScriptSafeUrl(urls);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public int ExportWeb(string jobName, string webUrl, string dataPath, bool includeSubwebs, bool includeUserSecurity, bool overWrite, int cabSize)
	{
		try
		{
			return m_SitesImpl.ExportWeb(jobName, webUrl, dataPath, includeSubwebs, includeUserSecurity, overWrite, cabSize);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public int ImportWeb(string jobName, string webUrl, string[] dataFiles, string logPath, bool includeUserSecurity, bool overWrite)
	{
		try
		{
			return m_SitesImpl.ImportWeb(jobName, webUrl, dataFiles, logPath, includeUserSecurity, overWrite);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string ExportSolution(string solutionFileName, string title, string description, bool fullReuseExportMode, bool includeWebContent)
	{
		try
		{
			return m_SitesImpl.ExportSolution(solutionFileName, title, description, fullReuseExportMode, includeWebContent);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public string ExportWorkflowTemplate(string solutionFileName, string title, string description, string workflowTemplateName, string destinationListUrl)
	{
		try
		{
			return m_SitesImpl.ExportWorkflowTemplate(solutionFileName, title, description, workflowTemplateName, destinationListUrl);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public SoapXmlElement CreateWeb(string url, string title, string description, string templateName, uint language, uint locale, uint collationLocale, bool uniquePermissions, bool anonymous, bool presence)
	{
		try
		{
			return m_SitesImpl.CreateWeb(url, title, description, templateName, language, locale, collationLocale, uniquePermissions, anonymous, presence);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}

	[WebMethod]
	public void DeleteWeb(string url)
	{
		try
		{
			m_SitesImpl.DeleteWeb(url);
		}
		catch (Exception ex)
		{
			throw SoapServerException.HandleException(ex);
		}
	}
}
