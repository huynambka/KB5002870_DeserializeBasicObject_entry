using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.Office.Server.Social;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public sealed class AnnouncementTilesWebPart : TilesViewWebPart
{
	private bool showEditLink;

	private TileData[] tileData;

	private string listUrlDir = "";

	protected override string ViewTitle => string.Empty;

	protected override string CustomContextInfoJson
	{
		get
		{
			string text = string.Format(CultureInfo.InvariantCulture, "ctx.ShowEditLink = {0}; ctx.listUrlDir = '{1}';", new object[2]
			{
				showEditLink ? "1" : "0",
				SPHttpUtility.EcmaScriptStringLiteralEncode(listUrlDir)
			});
			if (showEditLink && tileData == null)
			{
				text += " ctx.ShowListNotFoundError = '1';";
			}
			return text;
		}
	}

	protected override string JSLink => "SP.UI.AnnouncementTiles.js";

	protected override int ListTemplateType => 563;

	protected override string ViewName => "AnnouncementTiles";

	public AnnouncementTilesWebPart()
	{
		((TilesViewWebPart)this).BaseViewID = "2";
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I8
		SPWeb web = SPContext.Current.Web;
		listUrlDir = SPSocialAnnouncementManager.GetAnnouncementTilesListUrl(web);
		SPBasePermissions val = (SPBasePermissions)14;
		showEditLink = (long)(((SPSecurableObject)web).EffectiveBasePermissions & val) != 0;
		tileData = GetAnnouncementTiles(web);
		if ((tileData == null || tileData.Length == 0) && !showEditLink)
		{
			((WebPart)(object)this).Hidden = true;
		}
		((WebPart)this).OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		ScriptLink.RegisterOnDemand(((Control)(object)this).Page, "SP.Core.js", false);
		CssRegistration.Register("Themable/portal.css");
		((TilesViewWebPart)this).OnPreRender(e);
	}

	protected override TileData[] GetTiles()
	{
		return tileData;
	}

	internal static TileData[] GetAnnouncementTiles(SPWeb web)
	{
		try
		{
			return SPSocialAnnouncementManager.GetCurrentAnnouncements(web)?.ToArray();
		}
		catch (Exception)
		{
			return (TileData[])(object)new TileData[0];
		}
	}
}
