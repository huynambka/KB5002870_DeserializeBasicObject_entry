using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002CA1 RID: 11425
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class HtcMenuOption : HtcMenuItem
	{
		// Token: 0x170090C5 RID: 37061
		// (get) Token: 0x0601BBC9 RID: 113609 RVA: 0x0096E5EA File Offset: 0x0096C7EA
		// (set) Token: 0x0601BBCA RID: 113610 RVA: 0x0096E5F2 File Offset: 0x0096C7F2
		public string PopupText
		{
			get
			{
				return this._popupText;
			}
			set
			{
				this._popupText = value;
			}
		}

		// Token: 0x170090C6 RID: 37062
		// (get) Token: 0x0601BBCB RID: 113611 RVA: 0x0096E5FB File Offset: 0x0096C7FB
		// (set) Token: 0x0601BBCC RID: 113612 RVA: 0x0096E603 File Offset: 0x0096C803
		public string OnClickText
		{
			get
			{
				return this._onClickText;
			}
			set
			{
				this._onClickText = value;
			}
		}

		// Token: 0x0601BBCD RID: 113613 RVA: 0x0096E60C File Offset: 0x0096C80C
		public override void RenderAsPopup(HtmlTextWriter output)
		{
			HtcMenuOption.RenderAsPopup(output, this._displayText, this._description, this._popupText, this._onClickText, this._iconSrc, this._iconAlt);
		}

		// Token: 0x0601BBCE RID: 113614 RVA: 0x0096E638 File Offset: 0x0096C838
		public static void RenderAsPopup(HtmlTextWriter output, string displayText, string description, string popupText, string onClickText, string iconSrc, string iconAlt)
		{
			if (onClickText != null && onClickText.Length > 0)
			{
				output.AddAttribute("onMenuClick", onClickText);
			}
			if (popupText != null && popupText.Length > 0)
			{
				output.AddAttribute(HtmlTextWriterAttribute.Title, popupText);
			}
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
			HtcMenuOption.RenderPopupBeginTag(output);
			HtcMenuOption.RenderPopupEndTag(output);
		}

		// Token: 0x0601BBCF RID: 113615 RVA: 0x0096E6E7 File Offset: 0x0096C8E7
		public static void RenderAsPopup(HtmlTextWriter output, string displayText, string popupText, string onClickText, string iconSrc, string iconAlt)
		{
			HtcMenuOption.RenderAsPopup(output, displayText, null, popupText, onClickText, iconSrc, iconAlt);
		}

		// Token: 0x0601BBD0 RID: 113616 RVA: 0x0096E6F7 File Offset: 0x0096C8F7
		public static void RenderAsPopup(HtmlTextWriter output, string displayText)
		{
			HtcMenuOption.RenderAsPopup(output, displayText, null, null, null, null, null);
		}

		// Token: 0x0601BBD1 RID: 113617 RVA: 0x0096E705 File Offset: 0x0096C905
		public static void RenderPopupBeginTag(HtmlTextWriter output)
		{
			output.AddAttribute("type", "option", false);
			output.RenderBeginTag("ie:menuitem");
		}

		// Token: 0x0601BBD2 RID: 113618 RVA: 0x0096E723 File Offset: 0x0096C923
		public static void RenderPopupEndTag(HtmlTextWriter output)
		{
			output.RenderEndTag();
		}

		// Token: 0x04015244 RID: 86596
		protected string _popupText;

		// Token: 0x04015245 RID: 86597
		protected string _onClickText;
	}
}
