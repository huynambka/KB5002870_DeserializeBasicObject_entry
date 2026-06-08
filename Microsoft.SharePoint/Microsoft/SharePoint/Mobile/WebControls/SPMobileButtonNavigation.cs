using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025BB RID: 9659
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileButtonNavigation : SPMobileNavigation
	{
		// Token: 0x17007125 RID: 28965
		// (get) Token: 0x06017931 RID: 96561 RVA: 0x008F8F03 File Offset: 0x008F7103
		// (set) Token: 0x06017932 RID: 96562 RVA: 0x008F8F0B File Offset: 0x008F710B
		public virtual string RedirectUrl { get; set; }

		// Token: 0x17007126 RID: 28966
		// (get) Token: 0x06017933 RID: 96563 RVA: 0x008F8F14 File Offset: 0x008F7114
		protected override bool DisplayNavigation
		{
			get
			{
				bool flag = true;
				switch (this.PageType)
				{
				case PAGETYPE.PAGE_EDITFORM:
					if (!this.AllowEdit(this.ListItem))
					{
						flag = false;
					}
					break;
				case PAGETYPE.PAGE_EDITFORMDIALOG:
					if (!this.AllowDelete(this.ListItem))
					{
						flag = false;
					}
					break;
				case PAGETYPE.PAGE_NEWFORM:
					if (!this.AllowNew(this.List))
					{
						flag = false;
					}
					break;
				}
				return flag;
			}
		}

		// Token: 0x06017934 RID: 96564 RVA: 0x008F8F78 File Offset: 0x008F7178
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			Control control = this.CreateButtonControl();
			if (control != null)
			{
				this.Controls.Add(control);
			}
		}

		// Token: 0x06017935 RID: 96565 RVA: 0x008F8F9C File Offset: 0x008F719C
		protected virtual Control CreateButtonControl()
		{
			Control control = null;
			if (this.DisplayNavigation && !string.IsNullOrEmpty(this.Text))
			{
				this.CommandControl.Text = this.Text;
				this.CommandControl.Click += this.OnClick;
				control = this.CommandControl;
			}
			return control;
		}

		// Token: 0x06017936 RID: 96566 RVA: 0x008F8FF1 File Offset: 0x008F71F1
		protected virtual void OnClick(object sender, EventArgs e)
		{
			SPMobileUtility.Redirect(this.RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}

		// Token: 0x17007127 RID: 28967
		// (get) Token: 0x06017937 RID: 96567 RVA: 0x008F9007 File Offset: 0x008F7207
		public virtual LinkButton CommandControl
		{
			get
			{
				if (this.commandControl == null)
				{
					this.commandControl = new LinkButton();
					this.commandControl.CausesValidation = false;
				}
				return this.commandControl;
			}
		}

		// Token: 0x0400F25F RID: 62047
		private LinkButton commandControl;
	}
}
