using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200234B RID: 9035
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class MyAlertsButton : FormButton
	{
		// Token: 0x170069A5 RID: 27045
		// (get) Token: 0x0601625F RID: 90719 RVA: 0x0087A3AB File Offset: 0x008785AB
		public override string ButtonID
		{
			get
			{
				if (base.ButtonID == null)
				{
					return "diidIOMyAlerts";
				}
				return base.ButtonID;
			}
		}

		// Token: 0x06016260 RID: 90720 RVA: 0x0087A3C4 File Offset: 0x008785C4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			if (base.Web.CurrentUser == null || base.Web.CurrentUser.ID != base.ItemId)
			{
				this.Visible = false;
			}
			base.OnLoad(e);
			if (this.Visible)
			{
				if (string.IsNullOrEmpty(base.Text))
				{
					base.Text = SPHttpUtility.NoEncode(SPResource.GetString("ButtonTextMyAlerts", new object[0]));
				}
				if (string.IsNullOrEmpty(this.AccessKey))
				{
					this.AccessKey = SPResource.GetString("ButtonTextMyAlertsAK", new object[0]);
				}
				if (string.IsNullOrEmpty(base.OnClientClick) && base.List != null)
				{
					base.NavigateUrl = base.Web.GetServerRelativeUrlFromUrl(SPUtility.ContextLayoutsFolder + "/mysubs.aspx");
				}
			}
		}
	}
}
