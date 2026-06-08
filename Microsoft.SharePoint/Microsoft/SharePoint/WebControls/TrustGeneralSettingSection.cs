using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x02000F77 RID: 3959
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class TrustGeneralSettingSection : UserControl
	{
		// Token: 0x17003133 RID: 12595
		// (get) Token: 0x0600A146 RID: 41286 RVA: 0x0041653E File Offset: 0x0041473E
		// (set) Token: 0x0600A147 RID: 41287 RVA: 0x00416550 File Offset: 0x00414750
		protected internal string TrustName
		{
			get
			{
				return this.TxtTrustName.Text.Trim();
			}
			set
			{
				this.TxtTrustName.Text = value;
			}
		}

		// Token: 0x17003134 RID: 12596
		// (get) Token: 0x0600A148 RID: 41288 RVA: 0x0041655E File Offset: 0x0041475E
		// (set) Token: 0x0600A149 RID: 41289 RVA: 0x00416589 File Offset: 0x00414789
		protected internal bool IsEdit
		{
			get
			{
				return this.ViewState["IsEdit"] != null && (bool)this.ViewState["IsEdit"];
			}
			set
			{
				this.ViewState["IsEdit"] = value;
			}
		}

		// Token: 0x0600A14A RID: 41290 RVA: 0x004165A1 File Offset: 0x004147A1
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!this.Page.IsPostBack)
			{
				if (!this.IsEdit)
				{
					this.TxtTrustName.Focus();
				}
				this.TxtTrustName.Enabled = !this.IsEdit;
			}
		}

		// Token: 0x0600A14B RID: 41291 RVA: 0x004165E0 File Offset: 0x004147E0
		protected void CustomValidatorTrustName(object sender, ServerValidateEventArgs args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			args.IsValid = true;
			if (!this.IsEdit)
			{
				SPSecurityTokenServiceManager local = SPSecurityTokenServiceManager.Local;
				if (local == null)
				{
					throw new InvalidOperationException();
				}
				if (local.TrustedAccessProviders.GetValue<SPTrustedAccessProvider>(this.TrustName) != null)
				{
					args.IsValid = false;
					return;
				}
				SPTrustedRootAuthorityManager localOrThrow = SPTrustedRootAuthorityManager.LocalOrThrow;
				if (localOrThrow != null && localOrThrow.RootAuthorities.GetValue<SPTrustedRootAuthority>(this.TrustName) != null)
				{
					args.IsValid = false;
				}
			}
		}

		// Token: 0x04005CC5 RID: 23749
		protected TextBox TxtTrustName;

		// Token: 0x04005CC6 RID: 23750
		protected InputFormRequiredFieldValidator ReqValTrustName;
	}
}
