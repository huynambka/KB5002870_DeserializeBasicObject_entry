using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Web.Hosting.Administration;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client
{
	// Token: 0x02000D15 RID: 3349
	internal class PublicAzureWebClient : WebClient
	{
		// Token: 0x17002AD8 RID: 10968
		// (get) Token: 0x06008F18 RID: 36632 RVA: 0x003E2F83 File Offset: 0x003E1183
		protected override string SiteResource
		{
			get
			{
				return "{0}/services/WebSpaces/{1}/sites/{2}";
			}
		}

		// Token: 0x17002AD9 RID: 10969
		// (get) Token: 0x06008F19 RID: 36633 RVA: 0x003E2F8A File Offset: 0x003E118A
		protected override string SitesResource
		{
			get
			{
				return "{0}/services/WebSpaces/{1}/sites";
			}
		}

		// Token: 0x17002ADA RID: 10970
		// (get) Token: 0x06008F1A RID: 36634 RVA: 0x003E2F91 File Offset: 0x003E1191
		protected override string PublishXmlResource
		{
			get
			{
				return "{0}/services/WebSpaces/{1}/sites/{2}/publishxml";
			}
		}

		// Token: 0x17002ADB RID: 10971
		// (get) Token: 0x06008F1B RID: 36635 RVA: 0x003E2F98 File Offset: 0x003E1198
		protected override string SiteConfigResource
		{
			get
			{
				return "{0}/services/WebSpaces/{1}/sites/{2}/config";
			}
		}

		// Token: 0x06008F1C RID: 36636 RVA: 0x003E2F9F File Offset: 0x003E119F
		public PublicAzureWebClient(Uri serviceAddress, X509Certificate2 certificate, string hostNameFormat)
			: base(serviceAddress, certificate, hostNameFormat)
		{
			base.VersionHeader = "x-ms-version: 2012-10-10";
		}

		// Token: 0x06008F1D RID: 36637 RVA: 0x003E2FB5 File Offset: 0x003E11B5
		public override PublicAzureSite CreateSite(string subscriptionName, string webspaceName, PublicAzureSite site)
		{
			return base.Post<PublicAzureSite>(string.Format(this.SitesResource, subscriptionName, webspaceName), site);
		}

		// Token: 0x06008F1E RID: 36638 RVA: 0x003E2FCC File Offset: 0x003E11CC
		public override void ParsePublishingProfile(XmlElement publishingProfile, string siteName, out string webdeployUrl, out string userName, out string password)
		{
			XmlNode xmlNode = publishingProfile.SelectSingleNode("//publishProfile[@publishMethod='MSDeploy']");
			string value = xmlNode.Attributes["publishUrl"].Value;
			webdeployUrl = new UriBuilder(new Uri("https://" + value))
			{
				Port = 443,
				Path = "msdeploy.axd",
				Query = string.Format(CultureInfo.InvariantCulture, "Site={0}", new object[] { siteName })
			}.Uri.ToString();
			userName = xmlNode.Attributes["userName"].Value;
			password = xmlNode.Attributes["userPWD"].Value;
		}

		// Token: 0x06008F1F RID: 36639 RVA: 0x003E3088 File Offset: 0x003E1288
		public override void SwapSite(string subscriptionName, string webspaceName, Site webSite, string command, Site otherWebSite)
		{
			ULS.SendTraceTag(4507795U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Swapping hostnames for original site {0} and upgrade site {1} in web space {2} for subscription {3}", new object[] { webSite.Name, otherWebSite.Name, webspaceName, subscriptionName });
			string text = webSite.HostNames[0];
			webSite.HostNames[0] = otherWebSite.HostNames[0];
			ULS.SendTraceTag(4507796U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Setting host name on upgrade site to temporary value {0}", new object[] { "temp-" + text });
			otherWebSite.HostNames = new string[] { string.Format(base.HostNameFormat, "temp-" + Guid.NewGuid().ToString()) };
			base.Put<Site>(string.Format(this.SiteResource, subscriptionName, webspaceName, otherWebSite.Name), otherWebSite);
			ULS.SendTraceTag(4507797U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Set host name of upgrade site to temporary value.");
			ULS.SendTraceTag(4507798U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Setting host name of original site to {0}", new object[] { webSite.HostNames[0] });
			base.Put<Site>(string.Format(this.SiteResource, subscriptionName, webspaceName, webSite.Name), webSite);
			ULS.SendTraceTag(4507799U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Set host name of original site to {0}", new object[] { webSite.HostNames[0] });
			ULS.SendTraceTag(4507800U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Setting host name of upgrade site to {0}", new object[] { text });
			otherWebSite.HostNames = new string[] { text };
			base.Put<Site>(string.Format(this.SiteResource, subscriptionName, webspaceName, otherWebSite.Name), otherWebSite);
			ULS.SendTraceTag(4507801U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Set host name of upgrade site to {0}", new object[] { text });
			ULS.SendTraceTag(4507802U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Successfully swapped hostnames for original site {0} and upgrade site {1} in web space {2} for subscription {3}", new object[] { webSite.Name, otherWebSite.Name, webspaceName, subscriptionName });
		}

		// Token: 0x04004FDF RID: 20447
		private const string Header = "x-ms-version: 2012-10-10";
	}
}
