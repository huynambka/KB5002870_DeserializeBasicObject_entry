using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[Obsolete("This class is obsolete.")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class EditViewToolBarButton : ToolBarButton
{
	protected override void OnInit(EventArgs e)
	{
		SQM.SetDpBitsOr(SQMDP.DATAID_UPGRADEWEBCONTROLSOM, 32768u);
		base.OnInit(e);
	}

	protected override void OnPreRender(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPRights permissionMask = (SPRights)1073741824;
		if (!SiteInfo.HasPermissions(permissionMask))
		{
			Visible = false;
		}
		base.OnPreRender(e);
	}

	protected override string GetHrefString()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected O, but got Unknown
		string text = SPAlternateUrl.ContextUri.ToString();
		SPWeb val = null;
		SPList val2 = null;
		if (DesignTimeHtmlProviderHelper.IsRenderingDesignTime)
		{
			return "http://www.microsoft.com";
		}
		val = SPControl.GetContextWeb(HttpContext.Current);
		string url = val.Url;
		string text2 = text.Substring(length: checked(((text.IndexOf("?") <= 0) ? text.Length : text.IndexOf("?")) - url.Length), startIndex: url.Length);
		if (text2.StartsWith("/"))
		{
			text2 = text2.Remove(0, 1);
		}
		val2 = SiteRegCatPicker.GetList(Page.Request);
		SPViewCollection views = val2.Views;
		Guid guid = Guid.Empty;
		foreach (SPView item in (SPBaseCollection)views)
		{
			SPView val3 = item;
			if (val3.Url.Equals(text2))
			{
				guid = val3.ID;
				break;
			}
		}
		return url + ResourceFilePath.FixLCID("/_layouts/%LCID%/") + "ViewEdit.aspx?List=" + SPHttpUtility.UrlKeyValueEncode("{" + val2.ID.ToString().ToUpperInvariant() + "}") + "&View=" + SPHttpUtility.UrlKeyValueEncode("{" + guid.ToString().ToUpperInvariant() + "}");
	}
}
