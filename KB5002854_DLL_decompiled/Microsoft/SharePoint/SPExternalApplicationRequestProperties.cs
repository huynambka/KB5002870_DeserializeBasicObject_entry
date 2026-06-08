using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPExternalApplicationRequestProperties
{
	private string m_requestTokenPrefix;

	private SPWeb m_web;

	private string m_applicationPrincipal;

	private string m_applicationUrl;

	private string m_applicationXml;

	public string RequestTokenPrefix => m_requestTokenPrefix;

	public SPWeb Web => m_web;

	public string ApplicationPrincipalLogOnName => m_applicationPrincipal;

	public string ApplicationUrl => m_applicationUrl;

	public string ApplicationXml => m_applicationXml;

	internal SPExternalApplicationRequestProperties(SPWeb web, string applicationUrl, string applicationXml, string applicationPrincipalLogin, string requestTokenPrefix)
	{
		m_web = web;
		m_applicationUrl = applicationUrl;
		m_applicationXml = applicationXml;
		m_applicationPrincipal = applicationPrincipalLogin;
		m_requestTokenPrefix = requestTokenPrefix;
	}
}
