using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Mobile.Controls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025A0 RID: 9632
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPMobileDeleteMessageLabel : SPMobileComponent
	{
		// Token: 0x060178A8 RID: 96424 RVA: 0x008F6DB8 File Offset: 0x008F4FB8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			string text = string.Empty;
			if (base.RecycleBinEnabled)
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileRecycleConfirmation", new object[0]);
			}
			else
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileDeleteConfirmation", new object[0]);
			}
			this.LabelControl.Text = text;
			this.Controls.Add(this.LabelControl);
		}

		// Token: 0x170070F0 RID: 28912
		// (get) Token: 0x060178A9 RID: 96425 RVA: 0x008F6E29 File Offset: 0x008F5029
		internal Label LabelControl
		{
			get
			{
				if (this.m_Label == null)
				{
					this.m_Label = new Label();
				}
				return this.m_Label;
			}
		}

		// Token: 0x0400F22F RID: 61999
		private Label m_Label;
	}
}
