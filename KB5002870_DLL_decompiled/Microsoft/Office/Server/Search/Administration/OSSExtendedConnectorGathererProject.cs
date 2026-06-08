namespace Microsoft.Office.Server.Search.Administration;

internal sealed class OSSExtendedConnectorGathererProject : PrimaryGathererProject
{
	internal OSSExtendedConnectorGathererProject(GathererApplication gathererApplication)
		: base("Portal_Content", gathererApplication, isIndex: true)
	{
	}

	protected override void ProvisionPlugins()
	{
	}

	protected override void ProvisionActivePlugins()
	{
	}
}
