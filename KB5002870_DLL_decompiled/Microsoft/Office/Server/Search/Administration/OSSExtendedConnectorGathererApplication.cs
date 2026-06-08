namespace Microsoft.Office.Server.Search.Administration;

internal sealed class OSSExtendedConnectorGathererApplication : GathererApplication
{
	internal OSSExtendedConnectorGathererApplication(SearchServiceInstance serviceInstance, SearchServiceApplication application, string localStoragePath)
		: base(serviceInstance, application, ComponentRole.Admin, 0, localStoragePath, "WSS_WPG", "WSS_ADMIN_WPG")
	{
		base.PrimaryGathererProject = new OSSExtendedConnectorGathererProject(this);
	}

	internal override bool Provision()
	{
		bool result = base.Provision();
		if (base.IsDirty)
		{
			base.IsDirty = false;
		}
		return result;
	}

	protected override void ProvisionPlugins()
	{
	}

	protected override string MakeName()
	{
		return SearchApi.MakeAdminComponentName(base.SearchApplication);
	}
}
