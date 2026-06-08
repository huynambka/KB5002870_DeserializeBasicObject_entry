using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.Web.Hosting.Administration;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000D14 RID: 3348
	internal class WebClient : ClientBase, IWebCloudService
	{
		// Token: 0x17002AD3 RID: 10963
		// (get) Token: 0x06008EF6 RID: 36598 RVA: 0x003E2BC2 File Offset: 0x003E0DC2
		protected virtual string SitesResource
		{
			get
			{
				return "web/subscriptions/{0}/webspaces/{1}/sites";
			}
		}

		// Token: 0x17002AD4 RID: 10964
		// (get) Token: 0x06008EF7 RID: 36599 RVA: 0x003E2BC9 File Offset: 0x003E0DC9
		protected virtual string SiteResource
		{
			get
			{
				return "web/subscriptions/{0}/webspaces/{1}/sites/{2}";
			}
		}

		// Token: 0x17002AD5 RID: 10965
		// (get) Token: 0x06008EF8 RID: 36600 RVA: 0x003E2BD0 File Offset: 0x003E0DD0
		protected virtual string SiteConfigResource
		{
			get
			{
				return "web/subscriptions/{0}/webspaces/{1}/sites/{2}/config";
			}
		}

		// Token: 0x17002AD6 RID: 10966
		// (get) Token: 0x06008EF9 RID: 36601 RVA: 0x003E2BD7 File Offset: 0x003E0DD7
		protected virtual string PublishXmlResource
		{
			get
			{
				return "web/subscriptions/{0}/webspaces/{1}/sites/{2}/publishxml";
			}
		}

		// Token: 0x06008EFA RID: 36602 RVA: 0x003E2BDE File Offset: 0x003E0DDE
		public WebClient(Uri serviceAddress, X509Certificate2 certificate, string hostNameFormat)
			: base(serviceAddress, certificate)
		{
			this.HostNameFormat = hostNameFormat;
		}

		// Token: 0x06008EFB RID: 36603 RVA: 0x003E2BEF File Offset: 0x003E0DEF
		public WebClient(Uri serviceAddress, string username, string password)
			: base(serviceAddress, username, password)
		{
		}

		// Token: 0x17002AD7 RID: 10967
		// (get) Token: 0x06008EFC RID: 36604 RVA: 0x003E2BFA File Offset: 0x003E0DFA
		// (set) Token: 0x06008EFD RID: 36605 RVA: 0x003E2C02 File Offset: 0x003E0E02
		protected string HostNameFormat { get; set; }

		// Token: 0x06008EFE RID: 36606 RVA: 0x003E2C0B File Offset: 0x003E0E0B
		public Sites GetSites(string subscriptionName, string webspaceName)
		{
			return base.Get<Sites>(string.Format(this.SitesResource, subscriptionName, webspaceName));
		}

		// Token: 0x06008EFF RID: 36607 RVA: 0x003E2C20 File Offset: 0x003E0E20
		public Site GetSite(string subscriptionName, string webspaceName, string name)
		{
			return base.Get<Site>(string.Format(this.SiteResource, subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F00 RID: 36608 RVA: 0x003E2C36 File Offset: 0x003E0E36
		public Site CreateSite(string subscriptionName, string webspaceName, Site site)
		{
			return base.Post<Site>(string.Format(this.SitesResource, subscriptionName, webspaceName), site);
		}

		// Token: 0x06008F01 RID: 36609 RVA: 0x003E2C4C File Offset: 0x003E0E4C
		public virtual PublicAzureSite CreateSite(string subscriptionName, string webspaceName, PublicAzureSite site)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06008F02 RID: 36610 RVA: 0x003E2C53 File Offset: 0x003E0E53
		public void UpdateSite(string subscriptionName, string webspaceName, string name, Site site)
		{
			base.Put<Site>(string.Format(this.SiteResource, subscriptionName, webspaceName, name), site);
		}

		// Token: 0x06008F03 RID: 36611 RVA: 0x003E2C6C File Offset: 0x003E0E6C
		public void DeleteSite(string subscriptionName, string webspaceName, string name, string deleteMetrics)
		{
			string text = string.Format("?deleteMetrics={0}", deleteMetrics);
			base.Delete(string.Format(this.SiteResource + text, subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F04 RID: 36612 RVA: 0x003E2CA0 File Offset: 0x003E0EA0
		public SiteConfig GetSiteConfig(string subscriptionName, string webspaceName, string name)
		{
			return base.Get<SiteConfig>(string.Format(this.SiteConfigResource, subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F05 RID: 36613 RVA: 0x003E2CB6 File Offset: 0x003E0EB6
		public void UpdateSiteConfig(string subscriptionName, string webspaceName, string name, SiteConfig siteConfig)
		{
			base.Put<SiteConfig>(string.Format(this.SiteConfigResource, subscriptionName, webspaceName, name), siteConfig);
		}

		// Token: 0x06008F06 RID: 36614 RVA: 0x003E2CCE File Offset: 0x003E0ECE
		public void CreateSiteRepository(string subscriptionName, string webspaceName, string name)
		{
			base.Post<string>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository", subscriptionName, webspaceName, name), string.Empty);
		}

		// Token: 0x06008F07 RID: 36615 RVA: 0x003E2CE9 File Offset: 0x003E0EE9
		public Uri GetSiteRepositoryUri(string subscriptionName, string webspaceName, string name)
		{
			return base.Get<Uri>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository", subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F08 RID: 36616 RVA: 0x003E2CFE File Offset: 0x003E0EFE
		public void DeleteSiteRepository(string subscriptionName, string webspaceName, string name)
		{
			base.Delete(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository", subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F09 RID: 36617 RVA: 0x003E2D13 File Offset: 0x003E0F13
		public void CreateDevSite(string subscriptionName, string webspaceName, string name)
		{
			base.Post<string>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository/dev", subscriptionName, webspaceName, name), string.Empty);
		}

		// Token: 0x06008F0A RID: 36618 RVA: 0x003E2D2E File Offset: 0x003E0F2E
		public SiteRepositoryDev GetDevSite(string subscriptionName, string webspaceName, string name)
		{
			return base.Get<SiteRepositoryDev>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository/dev", subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F0B RID: 36619 RVA: 0x003E2D43 File Offset: 0x003E0F43
		public void UpdateDevSite(string subscriptionName, string webspaceName, string name, SiteRepositoryDev repositoryDevSite)
		{
			base.Put<SiteRepositoryDev>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository/dev", subscriptionName, webspaceName, name), repositoryDevSite);
		}

		// Token: 0x06008F0C RID: 36620 RVA: 0x003E2D5A File Offset: 0x003E0F5A
		public void DeleteDevSite(string subscriptionName, string webspaceName, string name)
		{
			base.Delete(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository/dev", subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F0D RID: 36621 RVA: 0x003E2D6F File Offset: 0x003E0F6F
		public Usages GetUsages(string subscriptionName, string webspaceName, string name)
		{
			return base.Get<Usages>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/usages", subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F0E RID: 36622 RVA: 0x003E2D84 File Offset: 0x003E0F84
		public MetricSets GetMetrics(string subscriptionName, string webspaceName, string name, string metrics, string startTime, string endTime)
		{
			return base.Get<MetricSets>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/metrics", subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F0F RID: 36623 RVA: 0x003E2D9C File Offset: 0x003E0F9C
		public AuditLogs GetAuditLogs(string subscriptionName, string webspaceName, string name, string startTime, string endTime)
		{
			return base.Get<AuditLogs>(string.Format("/web/subscriptions/{0}/webspaces/{1}/sites/{2}/auditlogs?startTime={3}&endTime={4}", new object[] { subscriptionName, webspaceName, name, startTime, endTime }));
		}

		// Token: 0x06008F10 RID: 36624 RVA: 0x003E2DD7 File Offset: 0x003E0FD7
		public AuditLog GetLastAuditLog(string subscriptionName, string webspaceName, string name)
		{
			return base.Get<AuditLog>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}/lastauditlog", subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F11 RID: 36625 RVA: 0x003E2DEC File Offset: 0x003E0FEC
		public Sites GetSitesPerSubscription(string subscriptionName)
		{
			return base.Get<Sites>(string.Format("web/subscriptions/{0}/sites", subscriptionName));
		}

		// Token: 0x06008F12 RID: 36626 RVA: 0x003E2DFF File Offset: 0x003E0FFF
		public XmlElement GetPublishingProfileXml(string subscriptionName, string webspaceName, string name)
		{
			return base.Get<XmlElement>(string.Format(this.PublishXmlResource, subscriptionName, webspaceName, name));
		}

		// Token: 0x06008F13 RID: 36627 RVA: 0x003E2E18 File Offset: 0x003E1018
		public virtual void ParsePublishingProfile(XmlElement publishingProfile, string siteName, out string webdeployUrl, out string userName, out string password)
		{
			XmlNode xmlNode = publishingProfile.SelectSingleNode("//publishProfile[@publishMethod='MSDeploy']");
			string value = xmlNode.Attributes["publishUrl"].Value;
			webdeployUrl = new UriBuilder
			{
				Scheme = "https",
				Port = 8172,
				Host = value,
				Path = "msdeploy.axd",
				Query = string.Format(CultureInfo.InvariantCulture, "Site={0}", new object[] { siteName })
			}.Uri.ToString();
			userName = xmlNode.Attributes["userName"].Value;
			password = xmlNode.Attributes["userPWD"].Value;
		}

		// Token: 0x06008F14 RID: 36628 RVA: 0x003E2ED8 File Offset: 0x003E10D8
		public void SwapSite(string subscriptionName, string webspaceName, string name, string command, string otherSiteName)
		{
			base.Post<string>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}?Command={3}&OtherSiteName={4}", new object[] { subscriptionName, webspaceName, name, command, otherSiteName }), string.Empty);
		}

		// Token: 0x06008F15 RID: 36629 RVA: 0x003E2F1C File Offset: 0x003E111C
		public virtual void SwapSite(string subscriptionName, string webspaceName, Site webSite, string command, Site otherWebSite)
		{
			base.Post<string>(string.Format("web/subscriptions/{0}/webspaces/{1}/sites/{2}?Command={3}&OtherSiteName={4}", new object[] { subscriptionName, webspaceName, webSite.Name, command, otherWebSite.Name }), string.Empty);
		}

		// Token: 0x06008F16 RID: 36630 RVA: 0x003E2F67 File Offset: 0x003E1167
		public bool IsHostNameAvailable(string subDomain)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06008F17 RID: 36631 RVA: 0x003E2F6E File Offset: 0x003E116E
		public bool CheckSiteExists(string subscriptionName, string webspaceName, string name)
		{
			return base.Get<bool>(string.Format("subscriptions/{0}/webspaces/{1}/sites/{2}?CheckAvailability", subscriptionName, webspaceName, name));
		}

		// Token: 0x04004FD4 RID: 20436
		private const string SubscriptionSitesResource = "web/subscriptions/{0}/sites";

		// Token: 0x04004FD5 RID: 20437
		private const string SiteMetricsResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/metrics";

		// Token: 0x04004FD6 RID: 20438
		private const string SiteRepositoryResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository";

		// Token: 0x04004FD7 RID: 20439
		private const string SiteRepositoryDevResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/repository/dev";

		// Token: 0x04004FD8 RID: 20440
		private const string SiteUsagesResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/usages";

		// Token: 0x04004FD9 RID: 20441
		private const string SiteAuditLogsResource = "/web/subscriptions/{0}/webspaces/{1}/sites/{2}/auditlogs?startTime={3}&endTime={4}";

		// Token: 0x04004FDA RID: 20442
		private const string SiteLastAuditLogResource = "web/subscriptions/{0}/webspaces/{1}/sites/{2}/lastauditlog";

		// Token: 0x04004FDB RID: 20443
		private const string SitesSwap = "web/subscriptions/{0}/webspaces/{1}/sites/{2}?Command={3}&OtherSiteName={4}";

		// Token: 0x04004FDC RID: 20444
		private const string WebSiteCheckAvailability = "subscriptions/{0}/webspaces/{1}/sites/{2}?CheckAvailability";

		// Token: 0x04004FDD RID: 20445
		private const string DeleteMetricsParameter = "?deleteMetrics={0}";
	}
}
