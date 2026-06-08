using System;
using System.Security.Permissions;
using System.Web;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x0200263D RID: 9789
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileItemValidationFailedMessage : SPMobileComponent
	{
		// Token: 0x170072AD RID: 29357
		// (get) Token: 0x06017C6C RID: 97388 RVA: 0x00904EC7 File Offset: 0x009030C7
		public override bool Visible
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return this.IsForm && this.PageType != PAGETYPE.PAGE_DISPLAYFORM && null != this.SharePointContext.FormContext.ItemValidationFailure;
			}
		}

		// Token: 0x06017C6D RID: 97389 RVA: 0x00904EF2 File Offset: 0x009030F2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			this.Controls.Clear();
			this.Controls.Add(this.ErrorLabel);
		}

		// Token: 0x06017C6E RID: 97390 RVA: 0x00904F10 File Offset: 0x00903110
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this.ErrorLabel.Text = this.SharePointContext.FormContext.ItemValidationFailure.Message;
		}

		// Token: 0x170072AE RID: 29358
		// (get) Token: 0x06017C6F RID: 97391 RVA: 0x00904F3C File Offset: 0x0090313C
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

		// Token: 0x0400F2ED RID: 62189
		private SPMobileLabel m_errorLabel;
	}
}
