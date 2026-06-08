using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002628 RID: 9768
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileListItem : SPMobileComponent
	{
		// Token: 0x17007290 RID: 29328
		// (get) Token: 0x06017C18 RID: 97304 RVA: 0x00903E2D File Offset: 0x0090202D
		protected override string TextLengthLimitKey
		{
			get
			{
				return "mobile_itemtitlelimit";
			}
		}

		// Token: 0x17007291 RID: 29329
		// (get) Token: 0x06017C19 RID: 97305 RVA: 0x00903E34 File Offset: 0x00902034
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

		// Token: 0x17007292 RID: 29330
		// (get) Token: 0x06017C1A RID: 97306 RVA: 0x00903E4F File Offset: 0x0090204F
		protected override bool IsEllipsisRenderingText
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06017C1B RID: 97307 RVA: 0x00903E54 File Offset: 0x00902054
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
			label.Text = text;
			label.BreakAfter = this.BreakAfter;
			this.Controls.Add(label);
		}
	}
}
