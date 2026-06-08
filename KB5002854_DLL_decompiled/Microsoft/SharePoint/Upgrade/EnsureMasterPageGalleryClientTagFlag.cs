namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.11.0")]
internal class EnsureMasterPageGalleryClientTagFlag : SPSiteWssAction
{
	public override string Description => "Sets flag on Master Page Gallery list to connect to Site ClientTag.";

	public override void Upgrade()
	{
		SPWeb rootWeb = base.Site.RootWeb;
		if (rootWeb != null)
		{
			SPList catalog = rootWeb.GetCatalog(SPListTemplateType.MasterPageCatalog);
			if (catalog != null)
			{
				catalog.NeedUpdateSiteClientTag = true;
				catalog.Update();
			}
		}
	}
}
