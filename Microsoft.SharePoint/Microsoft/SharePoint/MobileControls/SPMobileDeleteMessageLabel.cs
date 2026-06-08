using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002648 RID: 9800
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobileDeleteMessageLabel : SPMobileComponent
	{
		// Token: 0x06017C8E RID: 97422 RVA: 0x00905424 File Offset: 0x00903624
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			string text = string.Empty;
			if (base.RecycleBinEnabled)
			{
				text = SPResource.GetString("MobileRecycleConfirmation", new object[0]);
			}
			else
			{
				text = SPResource.GetString("MobileDeleteConfirmation", new object[0]);
			}
			this.LabelControl.Text = text;
			this.Controls.Add(this.LabelControl);
		}

		// Token: 0x170072B6 RID: 29366
		// (get) Token: 0x06017C8F RID: 97423 RVA: 0x0090548B File Offset: 0x0090368B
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

		// Token: 0x0400F2F2 RID: 62194
		private Label m_Label;
	}
}
