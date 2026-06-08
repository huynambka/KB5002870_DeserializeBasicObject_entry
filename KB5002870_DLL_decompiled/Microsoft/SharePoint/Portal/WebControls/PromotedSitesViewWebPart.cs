using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Serialization;
using Microsoft.SharePoint.Portal.UserProfiles;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.Demand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[XmlRoot(Namespace = "urn:schemas-microsoft-com:PromotedSitesViewWebPart")]
public sealed class PromotedSitesViewWebPart : TilesViewWebPart
{
	private bool isProfileAdmin;

	private TileData[] tileData;

	protected override string CustomContextInfoJson => string.Format(CultureInfo.InvariantCulture, "ctx.IsProfileAdmin = {0};", new object[1] { isProfileAdmin ? "1" : "0" });

	protected override string JSLink => "SP.UI.PromotedSites.js";

	protected override string ViewTitle => string.Empty;

	public PromotedSitesViewWebPart()
	{
		((TilesViewWebPart)this).BaseViewID = "0";
	}

	protected override TileData[] GetTiles()
	{
		return tileData;
	}

	protected override void OnInit(EventArgs e)
	{
		if (((Control)(object)this).Page is IPersonalPage personalPage)
		{
			isProfileAdmin = personalPage.Profile != null && personalPage.Profile.IsProfileAdmin;
		}
		tileData = PromotedSitesViewWorker.GetPromotedLinksAsTiles(((Control)(object)this).Page);
		if (tileData.Length == 0 && !isProfileAdmin)
		{
			((WebPart)(object)this).Hidden = true;
		}
		((WebPart)this).OnInit(e);
	}
}
