using System;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200323E RID: 12862
	[TargetSchemaVersion("15.0.19.0")]
	internal class UpdateDataSheetViewToDataView : SPSiteWssAction
	{
		// Token: 0x17009DC9 RID: 40393
		// (get) Token: 0x0601E8D4 RID: 125140 RVA: 0x00A852E9 File Offset: 0x00A834E9
		public override string Description
		{
			get
			{
				return "Upgrade DataSheet view (Grid view) to inline editing (xlv/csr based view).";
			}
		}

		// Token: 0x0601E8D5 RID: 125141 RVA: 0x00A852F0 File Offset: 0x00A834F0
		public override void Upgrade()
		{
			try
			{
				base.Log.InfoTag(2458517U, "Updating DataSheet view to InlineEditing CSR view in site: {0}\r\nSite Url: {1}", new object[]
				{
					base.Site.RootWeb.Name,
					base.Site.Url
				});
				base.Site.UpdateGridViewToDataView();
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(2458518U, "Updating DataSheet view to InlineEditing CSR view in site: {0}\r\nSite Url: {1} with error {2}", new object[]
				{
					base.Site.RootWeb.Name,
					base.Site.Url,
					ex
				});
				throw;
			}
		}
	}
}
