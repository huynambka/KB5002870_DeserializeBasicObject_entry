using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02002CA0 RID: 11424
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public abstract class HtcMenuItem : Control
	{
		// Token: 0x170090C1 RID: 37057
		// (get) Token: 0x0601BBBE RID: 113598 RVA: 0x0096E588 File Offset: 0x0096C788
		// (set) Token: 0x0601BBBF RID: 113599 RVA: 0x0096E590 File Offset: 0x0096C790
		public string DisplayText
		{
			get
			{
				return this._displayText;
			}
			set
			{
				this._displayText = value;
			}
		}

		// Token: 0x170090C2 RID: 37058
		// (get) Token: 0x0601BBC0 RID: 113600 RVA: 0x0096E599 File Offset: 0x0096C799
		// (set) Token: 0x0601BBC1 RID: 113601 RVA: 0x0096E5A1 File Offset: 0x0096C7A1
		public string Description
		{
			get
			{
				return this._description;
			}
			set
			{
				this._description = value;
			}
		}

		// Token: 0x170090C3 RID: 37059
		// (get) Token: 0x0601BBC2 RID: 113602 RVA: 0x0096E5AA File Offset: 0x0096C7AA
		// (set) Token: 0x0601BBC3 RID: 113603 RVA: 0x0096E5B2 File Offset: 0x0096C7B2
		public string IconAlt
		{
			get
			{
				return this._iconAlt;
			}
			set
			{
				this._iconAlt = value;
			}
		}

		// Token: 0x170090C4 RID: 37060
		// (get) Token: 0x0601BBC4 RID: 113604 RVA: 0x0096E5BB File Offset: 0x0096C7BB
		// (set) Token: 0x0601BBC5 RID: 113605 RVA: 0x0096E5C3 File Offset: 0x0096C7C3
		public string IconSrc
		{
			get
			{
				return this._iconSrc;
			}
			set
			{
				this._iconSrc = value;
			}
		}

		// Token: 0x0601BBC6 RID: 113606 RVA: 0x0096E5CC File Offset: 0x0096C7CC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (HtcMenu.FMenuSupportedOnBrowser(this.Context))
			{
				this.RenderAsPopup(output);
			}
		}

		// Token: 0x0601BBC7 RID: 113607
		public abstract void RenderAsPopup(HtmlTextWriter output);

		// Token: 0x04015240 RID: 86592
		protected string _displayText;

		// Token: 0x04015241 RID: 86593
		protected string _description;

		// Token: 0x04015242 RID: 86594
		protected string _iconAlt;

		// Token: 0x04015243 RID: 86595
		protected string _iconSrc;
	}
}
