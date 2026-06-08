namespace Microsoft.Office.Server.Metabase;

internal sealed class WebService : MetabaseObject
{
	public ApplicationPoolCollection ApplicationPools => new ApplicationPoolCollection(base.InternalServerManager);

	public WebSiteCollection WebSites => new WebSiteCollection(base.InternalServerManager);

	public WebService()
	{
	}

	public WebService(string serverName)
		: base(serverName)
	{
	}
}
