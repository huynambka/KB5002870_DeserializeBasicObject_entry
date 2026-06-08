using System;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Xml;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.Web.Hosting.Administration;

namespace Microsoft.SharePoint.Packaging.RemoteWebHost.Client;

internal class PublicAzureWebClient : WebClient
{
	private const string Header = "x-ms-version: 2012-10-10";

	protected override string SiteResource => "{0}/services/WebSpaces/{1}/sites/{2}";

	protected override string SitesResource => "{0}/services/WebSpaces/{1}/sites";

	protected override string PublishXmlResource => "{0}/services/WebSpaces/{1}/sites/{2}/publishxml";

	protected override string SiteConfigResource => "{0}/services/WebSpaces/{1}/sites/{2}/config";

	public PublicAzureWebClient(Uri serviceAddress, X509Certificate2 certificate, string hostNameFormat)
		: base(serviceAddress, certificate, hostNameFormat)
	{
		base.VersionHeader = "x-ms-version: 2012-10-10";
	}

	public override PublicAzureSite CreateSite(string subscriptionName, string webspaceName, PublicAzureSite site)
	{
		return Post(string.Format(SitesResource, subscriptionName, webspaceName), site);
	}

	public override void ParsePublishingProfile(XmlElement publishingProfile, string siteName, out string webdeployUrl, out string userName, out string password)
	{
		XmlNode xmlNode = publishingProfile.SelectSingleNode("//publishProfile[@publishMethod='MSDeploy']");
		string value = xmlNode.Attributes["publishUrl"].Value;
		UriBuilder uriBuilder = new UriBuilder(new Uri("https://" + value));
		uriBuilder.Port = 443;
		uriBuilder.Path = "msdeploy.axd";
		uriBuilder.Query = string.Format(CultureInfo.InvariantCulture, "Site={0}", new object[1] { siteName });
		webdeployUrl = uriBuilder.Uri.ToString();
		userName = xmlNode.Attributes["userName"].Value;
		password = xmlNode.Attributes["userPWD"].Value;
	}

	public override void SwapSite(string subscriptionName, string webspaceName, Site webSite, string command, Site otherWebSite)
	{
		ULS.SendTraceTag(4507795u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Swapping hostnames for original site {0} and upgrade site {1} in web space {2} for subscription {3}", webSite.Name, otherWebSite.Name, webspaceName, subscriptionName);
		string text = webSite.HostNames[0];
		webSite.HostNames[0] = otherWebSite.HostNames[0];
		ULS.SendTraceTag(4507796u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Setting host name on upgrade site to temporary value {0}", "temp-" + text);
		otherWebSite.HostNames = new string[1] { string.Format(base.HostNameFormat, "temp-" + Guid.NewGuid().ToString()) };
		Put(string.Format(SiteResource, subscriptionName, webspaceName, otherWebSite.Name), otherWebSite);
		ULS.SendTraceTag(4507797u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Set host name of upgrade site to temporary value.");
		ULS.SendTraceTag(4507798u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Setting host name of original site to {0}", webSite.HostNames[0]);
		Put(string.Format(SiteResource, subscriptionName, webspaceName, webSite.Name), webSite);
		ULS.SendTraceTag(4507799u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Set host name of original site to {0}", webSite.HostNames[0]);
		ULS.SendTraceTag(4507800u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Setting host name of upgrade site to {0}", text);
		otherWebSite.HostNames = new string[1] { text };
		Put(string.Format(SiteResource, subscriptionName, webspaceName, otherWebSite.Name), otherWebSite);
		ULS.SendTraceTag(4507801u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Set host name of upgrade site to {0}", text);
		ULS.SendTraceTag(4507802u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "PublicAzureWebClient: SwapSite: Successfully swapped hostnames for original site {0} and upgrade site {1} in web space {2} for subscription {3}", webSite.Name, otherWebSite.Name, webspaceName, subscriptionName);
	}
}
