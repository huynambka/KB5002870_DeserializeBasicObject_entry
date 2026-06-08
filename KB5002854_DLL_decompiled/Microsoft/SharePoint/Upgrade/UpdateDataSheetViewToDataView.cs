using System;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.19.0")]
internal class UpdateDataSheetViewToDataView : SPSiteWssAction
{
	public override string Description => "Upgrade DataSheet view (Grid view) to inline editing (xlv/csr based view).";

	public override void Upgrade()
	{
		try
		{
			base.Log.InfoTag(2458517u, "Updating DataSheet view to InlineEditing CSR view in site: {0}\r\nSite Url: {1}", base.Site.RootWeb.Name, base.Site.Url);
			base.Site.UpdateGridViewToDataView();
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(2458518u, "Updating DataSheet view to InlineEditing CSR view in site: {0}\r\nSite Url: {1} with error {2}", base.Site.RootWeb.Name, base.Site.Url, ex);
			throw;
		}
	}
}
