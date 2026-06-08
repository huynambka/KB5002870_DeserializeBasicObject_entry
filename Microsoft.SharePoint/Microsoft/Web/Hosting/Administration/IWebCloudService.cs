using System;
using System.ComponentModel;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Xml;

namespace Microsoft.Web.Hosting.Administration
{
	// Token: 0x02000CE8 RID: 3304
	[ServiceContract]
	public interface IWebCloudService
	{
		// Token: 0x06008DC3 RID: 36291
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites")]
		[Description("Returns all the sites for a given subscription and webspace.")]
		Sites GetSites(string subscriptionName, string webspaceName);

		// Token: 0x06008DC4 RID: 36292
		[Description("Returns the details of a particular site.")]
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}")]
		Site GetSite(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DC5 RID: 36293
		[Description("Adds a new site")]
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites", Method = "POST")]
		Site CreateSite(string subscriptionName, string webspaceName, Site site);

		// Token: 0x06008DC6 RID: 36294
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}", Method = "PUT")]
		[Description("Updates an existing site")]
		void UpdateSite(string subscriptionName, string webspaceName, string name, Site site);

		// Token: 0x06008DC7 RID: 36295
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?deleteMetrics={deleteMetrics}", Method = "DELETE")]
		[Description("Deletes an existing site.")]
		void DeleteSite(string subscriptionName, string webspaceName, string name, string deleteMetrics);

		// Token: 0x06008DC8 RID: 36296
		[Description("Gets site's configuration settings")]
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/config")]
		SiteConfig GetSiteConfig(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DC9 RID: 36297
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/config", Method = "PUT")]
		[Description("Updates site's configuration settings")]
		void UpdateSiteConfig(string subscriptionName, string webspaceName, string name, SiteConfig siteConfig);

		// Token: 0x06008DCA RID: 36298
		[Description("Creates a repository for a site")]
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository", Method = "POST")]
		void CreateSiteRepository(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DCB RID: 36299
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository")]
		[Description("Gets a site's repository URI")]
		Uri GetSiteRepositoryUri(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DCC RID: 36300
		[Description("Deletes a site's repository")]
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository", Method = "DELETE")]
		void DeleteSiteRepository(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DCD RID: 36301
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev", Method = "POST")]
		[Description("Creates a development site in a site's repository")]
		void CreateDevSite(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DCE RID: 36302
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev")]
		[Description("Gets a development site in a site's repository")]
		SiteRepositoryDev GetDevSite(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DCF RID: 36303
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev", Method = "PUT")]
		[Description("Updates a development site in a site's repository")]
		void UpdateDevSite(string subscriptionName, string webspaceName, string name, SiteRepositoryDev repositoryDevSite);

		// Token: 0x06008DD0 RID: 36304
		[Description("Deletes a development site in a site's repository")]
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/repository/dev", Method = "DELETE")]
		void DeleteDevSite(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DD1 RID: 36305
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/usages")]
		[Description("Returns the quota usage for a particular site.")]
		Usages GetUsages(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DD2 RID: 36306
		[Description("Returns the usage metrics for a particular site.")]
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/metrics?names={metrics}&startTime={startTime}&endTime={endTime}")]
		MetricSets GetMetrics(string subscriptionName, string webspaceName, string name, string metrics, string startTime, string endTime);

		// Token: 0x06008DD3 RID: 36307
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/auditlogs?startTime={startTime}&endTime={endTime}")]
		[Description("Returns the audit logs for a particular site.")]
		AuditLogs GetAuditLogs(string subscriptionName, string webspaceName, string name, string startTime, string endTime);

		// Token: 0x06008DD4 RID: 36308
		[Description("Returns the last audit log for a particular site, if exists.")]
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/lastauditlog")]
		AuditLog GetLastAuditLog(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DD5 RID: 36309
		[Description("Returns all the sites for a given subscription.")]
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/sites")]
		Sites GetSitesPerSubscription(string subscriptionName);

		// Token: 0x06008DD6 RID: 36310
		[Description("Returns the publishing profile xml for a particular site.")]
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}/publishxml")]
		XmlElement GetPublishingProfileXml(string subscriptionName, string webspaceName, string name);

		// Token: 0x06008DD7 RID: 36311
		[Description("Swaps traffic of an existing site with another site.")]
		[WebInvoke(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?Command={command}&OtherSiteName={otherSiteName}", Method = "POST")]
		void SwapSite(string subscriptionName, string webspaceName, string name, string command, string otherSiteName);

		// Token: 0x06008DD8 RID: 36312
		[Description("Checks whether the hostname is available.")]
		[WebInvoke(UriTemplate = "ishostnameavailable/{subDomain}", Method = "GET")]
		bool IsHostNameAvailable(string subDomain);

		// Token: 0x06008DD9 RID: 36313
		[WebGet(UriTemplate = "subscriptions/{subscriptionName}/webspaces/{webspaceName}/sites/{name}?exists")]
		[Description("Checks site exists.")]
		bool CheckSiteExists(string subscriptionName, string webspaceName, string name);
	}
}
