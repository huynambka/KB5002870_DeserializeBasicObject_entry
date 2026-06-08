using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class SPWebServer
{
	private Guid m_gId;

	private string m_sName;

	private string m_sHostName;

	private int m_lAdminPort;

	private bool m_bSsl;

	private Uri m_uAdminPortUrl;

	public string Name => m_sName;

	public string Address => m_sHostName;

	public int AdminPort => m_lAdminPort;

	public Guid Id => m_gId;

	public Uri AdminPortUrl
	{
		get
		{
			if (m_uAdminPortUrl == null)
			{
				string text = "";
				text = ((!m_bSsl) ? "http://" : "https://");
				text += m_sHostName;
				text += ':';
				text += m_lAdminPort;
				m_uAdminPortUrl = new Uri(text);
			}
			return m_uAdminPortUrl;
		}
	}

	internal SPWebServer(Guid gId)
	{
		SPServer sPServer = SPFarm.Local.Servers[gId];
		SPWebService value = SPFarm.Local.Services.GetValue<SPWebService>(SPConstants.AdminObjectName);
		SPAdministrationWebApplication value2 = value.WebApplications.GetValue<SPAdministrationWebApplication>();
		m_gId = sPServer.Id;
		m_sName = sPServer.Name;
		m_sHostName = sPServer.Name;
		Uri responseUri = value2.GetResponseUri(SPUrlZone.Default);
		m_lAdminPort = responseUri.Port;
		m_bSsl = responseUri.Scheme == Uri.UriSchemeHttps;
	}
}
