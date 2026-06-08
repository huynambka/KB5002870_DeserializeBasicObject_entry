using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.Web.Hosting.Administration;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class WebClient : ClientBase, IWebCloudService
{
	private const string SubscriptionSitesResource = "web/subscriptions/{0}/sites";

	private const string SiteMetricsResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/metrics";

	private const string SiteRepositoryResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository";

	private const string SiteRepositoryDevResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository/dev";

	private const string SiteUsagesResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/usages";

	private const string SiteAuditLogsResource = "/web/subscriptions/{0}/webspaces/{1}/sites/{2}/auditlogs?startTime={3}&endTime={4}";

	private const string SiteLastAuditLogResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/lastauditlog";

	private const string SitesSwap = "web/subscriptions/{0}/webspaces/{1}/sites/{2}?Command={3}&OtherSiteName={4}";

	private const string WebSiteCheckAvailability = "subscriptions/{0}/webspaces/{1}/sites/{2}?CheckAvailability";

	private const string DeleteMetricsParameter = "?deleteMetrics={0}";

	protected virtual string SitesResource => "web/subscriptions/{0}/webspaces/{1}/sites";

	protected virtual string SiteResource => "web/subscriptions/{0}/webspaces/{1}/sites/{2}";

	protected virtual string SiteConfigResource => "web/subscriptions/{0}/webspaces/{1}/sites/{2}/config";

	protected virtual string PublishXmlResource => "web/subscriptions/{0}/webspaces/{1}/sites/{2}/publishxml";

	protected string HostNameFormat { get; set; }

	public WebClient(Uri serviceAddress, X509Certificate2 certificate, string hostNameFormat)
		: base(serviceAddress, certificate)
	{
		HostNameFormat = hostNameFormat;
	}

	public WebClient(Uri serviceAddress, string username, string password)
		: base(serviceAddress, username, password)
	{
	}

	public Sites GetSites(string subscriptionName, string webspaceName)
	{
		return Get<Sites>(string.Format(SitesResource, subscriptionName, webspaceName));
	}

	public Site GetSite(string subscriptionName, string webspaceName, string name)
	{
		return Get<Site>(string.Format(SiteResource, subscriptionName, webspaceName, name));
	}

	public Site CreateSite(string subscriptionName, string webspaceName, Site site)
	{
		return Post(string.Format(SitesResource, subscriptionName, webspaceName), site);
	}

	public virtual PublicAzureSite CreateSite(string subscriptionName, string webspaceName, PublicAzureSite site)
	{
		throw new NotImplementedException();
	}

	public void UpdateSite(string subscriptionName, string webspaceName, string name, Site site)
	{
		Put(string.Format(SiteResource, subscriptionName, webspaceName, name), site);
	}

	public void DeleteSite(string subscriptionName, string webspaceName, string name, string deleteMetrics)
	{
		string text = $"?deleteMetrics={deleteMetrics}";
		Delete(string.Format(SiteResource + text, subscriptionName, webspaceName, name));
	}

	public SiteConfig GetSiteConfig(string subscriptionName, string webspaceName, string name)
	{
		return Get<SiteConfig>(string.Format(SiteConfigResource, subscriptionName, webspaceName, name));
	}

	public void UpdateSiteConfig(string subscriptionName, string webspaceName, string name, SiteConfig siteConfig)
	{
		Put(string.Format(SiteConfigResource, subscriptionName, webspaceName, name), siteConfig);
	}

	public void CreateSiteRepository(string subscriptionName, string webspaceName, string name)
	{
		Post($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository", string.Empty);
	}

	public Uri GetSiteRepositoryUri(string subscriptionName, string webspaceName, string name)
	{
		return Get<Uri>($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository");
	}

	public void DeleteSiteRepository(string subscriptionName, string webspaceName, string name)
	{
		Delete($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository");
	}

	public void CreateDevSite(string subscriptionName, string webspaceName, string name)
	{
		Post($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev", string.Empty);
	}

	public SiteRepositoryDev GetDevSite(string subscriptionName, string webspaceName, string name)
	{
		return Get<SiteRepositoryDev>($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev");
	}

	public void UpdateDevSite(string subscriptionName, string webspaceName, string name, SiteRepositoryDev repositoryDevSite)
	{
		Put($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev", repositoryDevSite);
	}

	public void DeleteDevSite(string subscriptionName, string webspaceName, string name)
	{
		Delete($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev");
	}

	public Usages GetUsages(string subscriptionName, string webspaceName, string name)
	{
		return Get<Usages>($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/usages");
	}

	public MetricSets GetMetrics(string subscriptionName, string webspaceName, string name, string metrics, string startTime, string endTime)
	{
		return Get<MetricSets>($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/metrics");
	}

	public AuditLogs GetAuditLogs(string subscriptionName, string webspaceName, string name, string startTime, string endTime)
	{
		return Get<AuditLogs>($"/web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/auditlogs?startTime={startTime}&endTime={endTime}");
	}

	public AuditLog GetLastAuditLog(string subscriptionName, string webspaceName, string name)
	{
		return Get<AuditLog>($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/lastauditlog");
	}

	public Sites GetSitesPerSubscription(string subscriptionName)
	{
		return Get<Sites>($"web/subscriptions/{subscriptionName}/sites");
	}

	public XmlElement GetPublishingProfileXml(string subscriptionName, string webspaceName, string name)
	{
		return Get<XmlElement>(string.Format(PublishXmlResource, subscriptionName, webspaceName, name));
	}

	public virtual void ParsePublishingProfile(XmlElement publishingProfile, string siteName, out string webdeployUrl, out string userName, out string password)
	{
		string text = null;
		XmlNode xmlNode = publishingProfile.SelectSingleNode("//publishProfile[@publishMethod='MSDeploy']");
		text = xmlNode.Attributes["publishUrl"].Value;
		UriBuilder uriBuilder = new UriBuilder();
		uriBuilder.Scheme = "https";
		uriBuilder.Port = 8172;
		uriBuilder.Host = text;
		uriBuilder.Path = "msdeploy.axd";
		uriBuilder.Query = string.Format(CultureInfo.InvariantCulture, "Site={0}", new object[1] { siteName });
		webdeployUrl = uriBuilder.Uri.ToString();
		userName = xmlNode.Attributes["userName"].Value;
		password = xmlNode.Attributes["userPWD"].Value;
	}

	public void SwapSite(string subscriptionName, string webspaceName, string name, string command, string otherSiteName)
	{
		Post($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?Command={command}&OtherSiteName={otherSiteName}", string.Empty);
	}

	public virtual void SwapSite(string subscriptionName, string webspaceName, Site webSite, string command, Site otherWebSite)
	{
		Post($"web/subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{webSite.Name}?Command={command}&OtherSiteName={otherWebSite.Name}", string.Empty);
	}

	public bool IsHostNameAvailable(string subDomain)
	{
		throw new NotImplementedException();
	}

	public bool CheckSiteExists(string subscriptionName, string webspaceName, string name)
	{
		return Get<bool>($"subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?CheckAvailability");
	}
}
