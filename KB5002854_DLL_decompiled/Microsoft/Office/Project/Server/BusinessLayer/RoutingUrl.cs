namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RoutingUrl
{
	public string Url { get; private set; }

	public RoutingUrlType UrlType { get; private set; }

	public static RoutingUrl NewSiteUrl(string url)
	{
		RoutingUrl routingUrl = new RoutingUrl();
		routingUrl.Url = url;
		routingUrl.UrlType = RoutingUrlType.SiteUrl;
		return routingUrl;
	}

	public static RoutingUrl NewWebUrl(string url)
	{
		RoutingUrl routingUrl = new RoutingUrl();
		routingUrl.Url = url;
		routingUrl.UrlType = RoutingUrlType.WebUrl;
		return routingUrl;
	}
}
