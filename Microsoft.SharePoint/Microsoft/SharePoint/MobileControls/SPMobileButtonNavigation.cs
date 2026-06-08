using System;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002667 RID: 9831
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileButtonNavigation : SPMobileNavigation
	{
		// Token: 0x170072ED RID: 29421
		// (get) Token: 0x06017D18 RID: 97560 RVA: 0x0090740F File Offset: 0x0090560F
		// (set) Token: 0x06017D19 RID: 97561 RVA: 0x00907417 File Offset: 0x00905617
		public virtual string RedirectUrl { get; set; }

		// Token: 0x170072EE RID: 29422
		// (get) Token: 0x06017D1A RID: 97562 RVA: 0x00907420 File Offset: 0x00905620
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

		// Token: 0x170072EF RID: 29423
		// (get) Token: 0x06017D1B RID: 97563 RVA: 0x00907481 File Offset: 0x00905681
		// (set) Token: 0x06017D1C RID: 97564 RVA: 0x00907489 File Offset: 0x00905689
		public virtual CommandFormat ButtonFormat
		{
			get
			{
				return this.m_buttonFormat;
			}
			set
			{
				this.m_buttonFormat = value;
			}
		}

		// Token: 0x06017D1D RID: 97565 RVA: 0x00907494 File Offset: 0x00905694
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			MobileControl mobileControl = this.AddAccessKey(this.CreateButtonControl());
			if (mobileControl != null)
			{
				this.Controls.Add(mobileControl);
			}
		}

		// Token: 0x06017D1E RID: 97566 RVA: 0x009074C0 File Offset: 0x009056C0
		protected virtual MobileControl CreateButtonControl()
		{
			MobileControl mobileControl = null;
			if (this.DisplayNavigation && !string.IsNullOrEmpty(this.Text))
			{
				this.CommandControl.Text = this.TextWithAccessKey;
				this.CommandControl.Format = this.ButtonFormat;
				this.CommandControl.Click += this.OnClick;
				this.CommandControl.BreakAfter = this.BreakAfter;
				mobileControl = this.CommandControl;
			}
			return mobileControl;
		}

		// Token: 0x06017D1F RID: 97567 RVA: 0x00907538 File Offset: 0x00905738
		[Obsolete("Use SPMobileUtility.Redirect instead.")]
		protected virtual void Redirect()
		{
			if (!string.IsNullOrEmpty(this.RedirectUrl) && base.Capability != null)
			{
				string text = "requires303Redirect";
				string text2 = base.Capability[text];
				bool flag = false;
				bool flag2 = bool.TryParse(text2, out flag);
				if (flag2 && flag)
				{
					int num = 303;
					string text3 = "See Other";
					this.Context.Response.Clear();
					this.Context.Response.StatusCode = num;
					this.Context.Response.StatusDescription = text3;
					this.Context.Response.RedirectLocation = this.RedirectUrl;
					this.Context.Response.End();
					return;
				}
				SPUtility.Redirect(this.RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
			}
		}

		// Token: 0x06017D20 RID: 97568 RVA: 0x00907601 File Offset: 0x00905801
		protected virtual void OnClick(object sender, EventArgs e)
		{
			SPMobileUtility.Redirect(this.RedirectUrl, SPRedirectFlags.DoNotEncodeUrl, this.Context);
		}

		// Token: 0x170072F0 RID: 29424
		// (get) Token: 0x06017D21 RID: 97569 RVA: 0x00907617 File Offset: 0x00905817
		public virtual Command CommandControl
		{
			get
			{
				if (this.commandControl == null)
				{
					this.commandControl = new Command();
				}
				return this.commandControl;
			}
		}

		// Token: 0x0400F31A RID: 62234
		private CommandFormat m_buttonFormat;

		// Token: 0x0400F31B RID: 62235
		private Command commandControl;
	}
}
