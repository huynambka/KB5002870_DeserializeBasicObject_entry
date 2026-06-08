using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200323D RID: 12861
	[TargetSchemaVersion("15.0.11.0")]
	internal class EnsureMasterPageGalleryClientTagFlag : SPSiteWssAction
	{
		// Token: 0x17009DC8 RID: 40392
		// (get) Token: 0x0601E8D1 RID: 125137 RVA: 0x00A852A5 File Offset: 0x00A834A5
		public override string Description
		{
			get
			{
				return "Sets flag on Master Page Gallery list to connect to Site ClientTag.";
			}
		}

		// Token: 0x0601E8D2 RID: 125138 RVA: 0x00A852AC File Offset: 0x00A834AC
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
}
