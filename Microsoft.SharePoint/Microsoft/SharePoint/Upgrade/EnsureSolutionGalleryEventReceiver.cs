using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003247 RID: 12871
	[TargetSchemaVersion("15.0.31.0")]
	internal class EnsureSolutionGalleryEventReceiver : SPSiteWssAction
	{
		// Token: 0x17009DD2 RID: 40402
		// (get) Token: 0x0601E8EF RID: 125167 RVA: 0x00A85E1D File Offset: 0x00A8401D
		public override string Description
		{
			get
			{
				return "Adds SolutionGalleryEventReceiver to the Solutions Gallery if missing.";
			}
		}

		// Token: 0x0601E8F0 RID: 125168 RVA: 0x00A85E24 File Offset: 0x00A84024
		public override void Upgrade()
		{
			SPWeb rootWeb = base.Site.RootWeb;
			if (rootWeb != null)
			{
				SPList catalog = rootWeb.GetCatalog(SPListTemplateType.SolutionCatalog);
				if (catalog != null)
				{
					SPEventReceiverDefinitionCollection eventReceivers = catalog.EventReceivers;
					bool flag = false;
					bool flag2 = false;
					int count = eventReceivers.Count;
					for (int i = 0; i < count; i++)
					{
						SPEventReceiverDefinition speventReceiverDefinition = eventReceivers[i];
						if (speventReceiverDefinition.Class.Equals(typeof(SolutionGalleryEventReceiver).FullName))
						{
							if (speventReceiverDefinition.Type == SPEventReceiverType.ItemDeleting)
							{
								base.Log.InfoTag(2458573U, "Solutions Gallery event receiver for ItemDeleting already registered. Site='{0}'", new object[] { base.Site.Url });
								flag = true;
							}
							else if (speventReceiverDefinition.Type == SPEventReceiverType.ItemUpdating)
							{
								base.Log.InfoTag(2458574U, "Solutions Gallery event receiver for ItemUpdating already registered. Site='{0}'", new object[] { base.Site.Url });
								flag2 = true;
							}
						}
					}
					if (!flag)
					{
						base.Log.InfoTag(2458575U, "Registering Solutions Gallery event receiver for ItemDeleting. Site='{0}'", new object[] { base.Site.Url });
						eventReceivers.Add(SPEventReceiverType.ItemDeleting, typeof(SolutionGalleryEventReceiver).Assembly.FullName, typeof(SolutionGalleryEventReceiver).FullName);
					}
					if (!flag2)
					{
						base.Log.InfoTag(2458576U, "Registering Solutions Gallery event receiver for ItemUpdating. Site='{0}'", new object[] { base.Site.Url });
						eventReceivers.Add(SPEventReceiverType.ItemUpdating, typeof(SolutionGalleryEventReceiver).Assembly.FullName, typeof(SolutionGalleryEventReceiver).FullName);
					}
				}
			}
		}
	}
}
