using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002CA3 RID: 11427
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public class HtcSubMenu : HtcMenuItem
	{
		// Token: 0x170090C7 RID: 37063
		// (get) Token: 0x0601BBD7 RID: 113623 RVA: 0x0096E750 File Offset: 0x0096C950
		// (set) Token: 0x0601BBD8 RID: 113624 RVA: 0x0096E758 File Offset: 0x0096C958
		public HtcMenu ChildMenu
		{
			get
			{
				return this._menu;
			}
			set
			{
				this._menu = value;
			}
		}

		// Token: 0x0601BBD9 RID: 113625 RVA: 0x0096E764 File Offset: 0x0096C964
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void AddParsedSubObject(object obj)
		{
			HtcMenuItem htcMenuItem = obj as HtcMenuItem;
			if (htcMenuItem != null)
			{
				this._menu.AddChild(htcMenuItem);
			}
		}

		// Token: 0x0601BBDA RID: 113626 RVA: 0x0096E787 File Offset: 0x0096C987
		public override void RenderAsPopup(HtmlTextWriter output)
		{
			HtcSubMenu.RenderAsPopup(output, this._menu, this._iconSrc, this._iconAlt, this._displayText, this._description);
		}

		// Token: 0x0601BBDB RID: 113627 RVA: 0x0096E7AD File Offset: 0x0096C9AD
		public static void RenderAsPopup(HtmlTextWriter output, HtcMenu menu, string iconSrc, string displayText)
		{
			HtcSubMenu.RenderAsPopup(output, menu, iconSrc, null, displayText, null);
		}

		// Token: 0x0601BBDC RID: 113628 RVA: 0x0096E7BA File Offset: 0x0096C9BA
		public static void RenderAsPopup(HtmlTextWriter output, HtcMenu menu, string iconSrc, string iconAlt, string displayText, string description)
		{
			HtcSubMenu.RenderPopupBeginTag(output, iconSrc, iconAlt, displayText, description);
			menu.RenderAsPopup(output, true);
			HtcSubMenu.RenderPopupEndTag(output);
		}

		// Token: 0x0601BBDD RID: 113629 RVA: 0x0096E7D6 File Offset: 0x0096C9D6
		public static void RenderAsPopup(HtmlTextWriter output, HtcMenu menu, string iconSrc, string iconAlt, string displayText)
		{
			HtcSubMenu.RenderAsPopup(output, menu, iconSrc, iconAlt, displayText, null);
		}

		// Token: 0x0601BBDE RID: 113630 RVA: 0x0096E7E4 File Offset: 0x0096C9E4
		public static void RenderPopupBeginTag(HtmlTextWriter output, string iconSrc, string iconAlt, string displayText, string description)
		{
			if (iconAlt != null && iconAlt.Length > 0)
			{
				output.AddAttribute("iconAltText", iconAlt);
			}
			if (iconSrc != null && iconSrc.Length > 0)
			{
				output.AddAttribute("iconSrc", iconSrc);
			}
			if (description != null && description.Length > 0)
			{
				output.AddAttribute("description", description);
			}
			if (displayText != null && displayText.Length > 0)
			{
				output.AddAttribute("text", displayText);
			}
			output.AddAttribute("type", "submenu", false);
			output.RenderBeginTag("ie:menuitem");
			output.AddAttribute("type", "label", false);
			output.RenderBeginTag("ie:menuitem");
			output.RenderEndTag();
		}

		// Token: 0x0601BBDF RID: 113631 RVA: 0x0096E892 File Offset: 0x0096CA92
		public static void RenderPopupBeginTag(HtmlTextWriter output, string iconSrc, string iconAlt, string displayText)
		{
			HtcSubMenu.RenderPopupBeginTag(output, iconSrc, iconAlt, displayText, null);
		}

		// Token: 0x0601BBE0 RID: 113632 RVA: 0x0096E89E File Offset: 0x0096CA9E
		public static void RenderPopupBeginTag(HtmlTextWriter output, string displayText)
		{
			HtcSubMenu.RenderPopupBeginTag(output, null, null, displayText, null);
		}

		// Token: 0x0601BBE1 RID: 113633 RVA: 0x0096E8AA File Offset: 0x0096CAAA
		public static void RenderPopupEndTag(HtmlTextWriter output)
		{
			output.RenderEndTag();
		}

		// Token: 0x04015246 RID: 86598
		protected HtcMenu _menu = new HtcMenu();
	}
}
