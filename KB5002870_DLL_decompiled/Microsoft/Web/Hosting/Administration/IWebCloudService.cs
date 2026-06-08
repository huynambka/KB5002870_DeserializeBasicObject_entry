using System;
using System.ComponentModel;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Xml;

namespace Microsoft.Web.Hosting.Administration;

[ServiceContract]
public interface IWebCloudService
{
	[Description("Returns all the sites for a given subscription and webspace.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites")]
	Sites GetSites(string subscriptionName, string webspaceName);

	[Description("Returns the details of a particular site.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}")]
	Site GetSite(string subscriptionName, string webspaceName, string name);

	[Description("Adds a new site")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites", Method = "POST")]
	Site CreateSite(string subscriptionName, string webspaceName, Site site);

	[Description("Updates an existing site")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}", Method = "PUT")]
	void UpdateSite(string subscriptionName, string webspaceName, string name, Site site);

	[Description("Deletes an existing site.")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?deleteMetrics={deleteMetrics}", Method = "DELETE")]
	void DeleteSite(string subscriptionName, string webspaceName, string name, string deleteMetrics);

	[Description("Gets site's configuration settings")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/config")]
	SiteConfig GetSiteConfig(string subscriptionName, string webspaceName, string name);

	[Description("Updates site's configuration settings")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/config", Method = "PUT")]
	void UpdateSiteConfig(string subscriptionName, string webspaceName, string name, SiteConfig siteConfig);

	[Description("Creates a repository for a site")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository", Method = "POST")]
	void CreateSiteRepository(string subscriptionName, string webspaceName, string name);

	[Description("Gets a site's repository URI")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository")]
	Uri GetSiteRepositoryUri(string subscriptionName, string webspaceName, string name);

	[Description("Deletes a site's repository")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository", Method = "DELETE")]
	void DeleteSiteRepository(string subscriptionName, string webspaceName, string name);

	[Description("Creates a development site in a site's repository")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev", Method = "POST")]
	void CreateDevSite(string subscriptionName, string webspaceName, string name);

	[Description("Gets a development site in a site's repository")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev")]
	SiteRepositoryDev GetDevSite(string subscriptionName, string webspaceName, string name);

	[Description("Updates a development site in a site's repository")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev", Method = "PUT")]
	void UpdateDevSite(string subscriptionName, string webspaceName, string name, SiteRepositoryDev repositoryDevSite);

	[Description("Deletes a development site in a site's repository")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev", Method = "DELETE")]
	void DeleteDevSite(string subscriptionName, string webspaceName, string name);

	[Description("Returns the quota usage for a particular site.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/usages")]
	Usages GetUsages(string subscriptionName, string webspaceName, string name);

	[Description("Returns the usage metrics for a particular site.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/metrics?names={metrics}&startTime={startTime}&endTime={endTime}")]
	MetricSets GetMetrics(string subscriptionName, string webspaceName, string name, string metrics, string startTime, string endTime);

	[Description("Returns the audit logs for a particular site.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/auditlogs?startTime={startTime}&endTime={endTime}")]
	AuditLogs GetAuditLogs(string subscriptionName, string webspaceName, string name, string startTime, string endTime);

	[Description("Returns the last audit log for a particular site, if exists.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/lastauditlog")]
	AuditLog GetLastAuditLog(string subscriptionName, string webspaceName, string name);

	[Description("Returns all the sites for a given subscription.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/sites")]
	Sites GetSitesPerSubscription(string subscriptionName);

	[Description("Returns the publishing profile xml for a particular site.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/publishxml")]
	XmlElement GetPublishingProfileXml(string subscriptionName, string webspaceName, string name);

	[Description("Swaps traffic of an existing site with another site.")]
	[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?Command={command}&OtherSiteName={otherSiteName}", Method = "POST")]
	void SwapSite(string subscriptionName, string webspaceName, string name, string command, string otherSiteName);

	[Description("Checks whether the hostname is available.")]
	[WebInvoke(UriTemplate = "ishostnameavailable/{subDomain}", Method = "GET")]
	bool IsHostNameAvailable(string subDomain);

	[Description("Checks site exists.")]
	[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?exists")]
	bool CheckSiteExists(string subscriptionName, string webspaceName, string name);
}
