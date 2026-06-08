namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.31.0")]
internal class EnsureSolutionGalleryEventReceiver : SPSiteWssAction
{
	public override string Description => "Adds SolutionGalleryEventReceiver to the Solutions Gallery if missing.";

	public override void Upgrade()
	{
		SPWeb rootWeb = base.Site.RootWeb;
		if (rootWeb == null)
		{
			return;
		}
		SPList catalog = rootWeb.GetCatalog(SPListTemplateType.SolutionCatalog);
		if (catalog == null)
		{
			return;
		}
		SPEventReceiverDefinitionCollection eventReceivers = catalog.EventReceivers;
		bool flag = false;
		bool flag2 = false;
		int count = eventReceivers.Count;
		for (int i = 0; i < count; i++)
		{
			SPEventReceiverDefinition sPEventReceiverDefinition = eventReceivers[i];
			if (sPEventReceiverDefinition.Class.Equals(typeof(SolutionGalleryEventReceiver).FullName))
			{
				if (sPEventReceiverDefinition.Type == SPEventReceiverType.ItemDeleting)
				{
					base.Log.InfoTag(2458573u, "Solutions Gallery event receiver for ItemDeleting already registered. Site='{0}'", base.Site.Url);
					flag = true;
				}
				else if (sPEventReceiverDefinition.Type == SPEventReceiverType.ItemUpdating)
				{
					base.Log.InfoTag(2458574u, "Solutions Gallery event receiver for ItemUpdating already registered. Site='{0}'", base.Site.Url);
					flag2 = true;
				}
			}
		}
		if (!flag)
		{
			base.Log.InfoTag(2458575u, "Registering Solutions Gallery event receiver for ItemDeleting. Site='{0}'", base.Site.Url);
			eventReceivers.Add(SPEventReceiverType.ItemDeleting, typeof(SolutionGalleryEventReceiver).Assembly.FullName, typeof(SolutionGalleryEventReceiver).FullName);
		}
		if (!flag2)
		{
			base.Log.InfoTag(2458576u, "Registering Solutions Gallery event receiver for ItemUpdating. Site='{0}'", base.Site.Url);
			eventReceivers.Add(SPEventReceiverType.ItemUpdating, typeof(SolutionGalleryEventReceiver).Assembly.FullName, typeof(SolutionGalleryEventReceiver).FullName);
		}
	}
}
