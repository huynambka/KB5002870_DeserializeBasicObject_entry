using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.2.0")]
internal class SearchWebPartsFeatureActivation : SiteAction
{
	private static readonly Guid SearchWebpartsFeatureId = new Guid("EAF6A128-0482-4F71-9A2F-B1C650680E77");

	public override string Description => "Activates Search Web Parts feature on every site.";

	public override void Upgrade()
	{
		SPSite site = base.Site;
		if (site == null)
		{
			return;
		}
		SPWeb rootWeb = site.RootWeb;
		if (rootWeb != null)
		{
			if (site.Features[SearchWebpartsFeatureId] == null)
			{
				((SPAction)this).Log.InfoTag(2474442u, "Activating search webparts feature for site '{0}' with site template of '{1}'", new object[2] { site.Url, rootWeb.WebTemplate });
				site.Features.Add(SearchWebpartsFeatureId);
			}
			else
			{
				((SPAction)this).Log.InfoTag(2474443u, "Search webparts feature already activated for site '{0}' with site template of '{1}'", new object[2] { site.Url, rootWeb.WebTemplate });
			}
		}
	}
}
