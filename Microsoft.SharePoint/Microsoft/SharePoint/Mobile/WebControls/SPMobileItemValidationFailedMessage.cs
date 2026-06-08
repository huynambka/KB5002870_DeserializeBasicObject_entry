using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x02002592 RID: 9618
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileItemValidationFailedMessage : SPMobileComponent
	{
		// Token: 0x170070E4 RID: 28900
		// (get) Token: 0x06017876 RID: 96374 RVA: 0x008F6466 File Offset: 0x008F4666
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM && null != this.SharePointContext.FormContext.ItemValidationFailure;
			}
		}

		// Token: 0x06017877 RID: 96375 RVA: 0x008F6491 File Offset: 0x008F4691
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.Controls.Add(this.ErrorLabel);
		}

		// Token: 0x06017878 RID: 96376 RVA: 0x008F64AF File Offset: 0x008F46AF
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.ErrorLabel.Text = this.SharePointContext.FormContext.ItemValidationFailure.Message;
		}

		// Token: 0x170070E5 RID: 28901
		// (get) Token: 0x06017879 RID: 96377 RVA: 0x008F64D8 File Offset: 0x008F46D8
		private SPMobileLabel ErrorLabel
		{
			get
			{
				if (this.m_errorLabel == null)
				{
					this.m_errorLabel = new SPMobileLabel
					{
						StyleReference = "error"
					};
				}
				return this.m_errorLabel;
			}
		}

		// Token: 0x0400F226 RID: 61990
		private SPMobileLabel m_errorLabel;
	}
}
