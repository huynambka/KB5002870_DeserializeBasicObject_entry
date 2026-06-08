using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002580 RID: 9600
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileListItem : SPMobileComponent
	{
		// Token: 0x170070C4 RID: 28868
		// (get) Token: 0x0601780C RID: 96268 RVA: 0x008F47DD File Offset: 0x008F29DD
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_itemtitlelimit";
			}
		}

		// Token: 0x170070C5 RID: 28869
		// (get) Token: 0x0601780D RID: 96269 RVA: 0x008F47E4 File Offset: 0x008F29E4
		internal string ItemTitle
		{
			get
			{
				if (this.ListItem != null)
				{
					return this.ListItem.DisplayName;
				}
				return string.Empty;
			}
		}

		// Token: 0x170070C6 RID: 28870
		// (get) Token: 0x0601780E RID: 96270 RVA: 0x008F47FF File Offset: 0x008F29FF
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0601780F RID: 96271 RVA: 0x008F4804 File Offset: 0x008F2A04
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			string text = this.ItemTitle;
			if (this.NeedEllipsisRendering)
			{
				text = SPMobileUtility.GetEllipsisString(text, this.TextLengthLimit);
			}
			Label label = new Label();
			label.Text = SPHttpUtility.HtmlEncode(text);
			this.Controls.Add(label);
		}
	}
}
