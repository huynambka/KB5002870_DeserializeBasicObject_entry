using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002686 RID: 9862
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPMobilePaginateNavigation : MobileControl
	{
		// Token: 0x06017D98 RID: 97688 RVA: 0x00908A69 File Offset: 0x00906C69
		private void OnFirstPageLinkClick(object sender, EventArgs e)
		{
			base.MobilePage.ActiveForm.CurrentPage = 1;
		}

		// Token: 0x17007324 RID: 29476
		// (get) Token: 0x06017D99 RID: 97689 RVA: 0x00908A7C File Offset: 0x00906C7C
		internal SPMobileButtonNavigation FirstPageLinkControl
		{
			get
			{
				if (this.firstPageLinkControl == null)
				{
					this.firstPageLinkControl = new SPMobileButtonNavigation();
					this.firstPageLinkControl.BreakAfter = false;
					this.firstPageLinkControl.ButtonFormat = CommandFormat.Link;
					this.firstPageLinkControl.CommandControl.Click += this.OnFirstPageLinkClick;
				}
				return this.firstPageLinkControl;
			}
		}

		// Token: 0x17007325 RID: 29477
		// (get) Token: 0x06017D9A RID: 97690 RVA: 0x00908AD6 File Offset: 0x00906CD6
		// (set) Token: 0x06017D9B RID: 97691 RVA: 0x00908AE3 File Offset: 0x00906CE3
		public string FirstPageText
		{
			get
			{
				return this.FirstPageLinkControl.Text;
			}
			set
			{
				this.FirstPageLinkControl.Text = value;
			}
		}

		// Token: 0x17007326 RID: 29478
		// (get) Token: 0x06017D9C RID: 97692 RVA: 0x00908AF1 File Offset: 0x00906CF1
		// (set) Token: 0x06017D9D RID: 97693 RVA: 0x00908AFE File Offset: 0x00906CFE
		public string FirstPageAccessKey
		{
			get
			{
				return this.FirstPageLinkControl.AccessKey;
			}
			set
			{
				this.FirstPageLinkControl.AccessKey = value;
			}
		}

		// Token: 0x17007327 RID: 29479
		// (get) Token: 0x06017D9E RID: 97694 RVA: 0x00908B0C File Offset: 0x00906D0C
		internal string LastPageIndexKey
		{
			get
			{
				return base.MobilePage.ActiveForm.UniqueID + "_LastPage";
			}
		}

		// Token: 0x17007328 RID: 29480
		// (get) Token: 0x06017D9F RID: 97695 RVA: 0x00908B28 File Offset: 0x00906D28
		// (set) Token: 0x06017DA0 RID: 97696 RVA: 0x00908B5C File Offset: 0x00906D5C
		internal int LastPageIndex
		{
			get
			{
				object obj = base.MobilePage.HiddenVariables[this.LastPageIndexKey];
				if (obj != null)
				{
					return Convert.ToInt32(obj, CultureInfo.InvariantCulture);
				}
				return -1;
			}
			set
			{
				string text = Convert.ToString(value, CultureInfo.InvariantCulture);
				base.MobilePage.HiddenVariables[this.LastPageIndexKey] = text;
			}
		}

		// Token: 0x06017DA1 RID: 97697 RVA: 0x00908B8C File Offset: 0x00906D8C
		private void OnLastPageLinkClick(object sender, EventArgs e)
		{
			base.MobilePage.ActiveForm.CurrentPage = this.LastPageIndex;
		}

		// Token: 0x17007329 RID: 29481
		// (get) Token: 0x06017DA2 RID: 97698 RVA: 0x00908BA4 File Offset: 0x00906DA4
		internal SPMobileButtonNavigation LastPageLinkControl
		{
			get
			{
				if (this.lastPageLinkControl == null)
				{
					this.lastPageLinkControl = new SPMobileButtonNavigation();
					this.lastPageLinkControl.BreakAfter = this.BreakAfter;
					this.lastPageLinkControl.ButtonFormat = CommandFormat.Link;
					this.lastPageLinkControl.CommandControl.Click += this.OnLastPageLinkClick;
				}
				return this.lastPageLinkControl;
			}
		}

		// Token: 0x1700732A RID: 29482
		// (get) Token: 0x06017DA3 RID: 97699 RVA: 0x00908C03 File Offset: 0x00906E03
		// (set) Token: 0x06017DA4 RID: 97700 RVA: 0x00908C10 File Offset: 0x00906E10
		public string LastPageText
		{
			get
			{
				return this.LastPageLinkControl.Text;
			}
			set
			{
				this.LastPageLinkControl.Text = value;
			}
		}

		// Token: 0x1700732B RID: 29483
		// (get) Token: 0x06017DA5 RID: 97701 RVA: 0x00908C1E File Offset: 0x00906E1E
		// (set) Token: 0x06017DA6 RID: 97702 RVA: 0x00908C2B File Offset: 0x00906E2B
		public string LastPageAccessKey
		{
			get
			{
				return this.LastPageLinkControl.AccessKey;
			}
			set
			{
				this.LastPageLinkControl.AccessKey = value;
			}
		}

		// Token: 0x1700732C RID: 29484
		// (get) Token: 0x06017DA7 RID: 97703 RVA: 0x00908C39 File Offset: 0x00906E39
		internal Label WhiteSpaceControl
		{
			get
			{
				if (this.m_WhiteSpaceControl == null)
				{
					this.m_WhiteSpaceControl = new Label();
					this.m_WhiteSpaceControl.Text = " ";
					this.m_WhiteSpaceControl.BreakAfter = false;
				}
				return this.m_WhiteSpaceControl;
			}
		}

		// Token: 0x06017DA8 RID: 97704 RVA: 0x00908C70 File Offset: 0x00906E70
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Controls.Add(this.FirstPageLinkControl);
			this.Controls.Add(this.WhiteSpaceControl);
			this.Controls.Add(this.LastPageLinkControl);
		}

		// Token: 0x06017DA9 RID: 97705 RVA: 0x00908CAC File Offset: 0x00906EAC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			if (this.LastPageIndex == -1)
			{
				this.LastPageIndex = base.MobilePage.ActiveForm.PageCount;
			}
			int currentPage = base.MobilePage.ActiveForm.CurrentPage;
			this.FirstPageLinkControl.Visible = currentPage != 1;
			this.WhiteSpaceControl.Visible = currentPage != 1;
			this.LastPageLinkControl.Visible = currentPage != this.LastPageIndex;
		}

		// Token: 0x0400F327 RID: 62247
		private SPMobileButtonNavigation firstPageLinkControl;

		// Token: 0x0400F328 RID: 62248
		private SPMobileButtonNavigation lastPageLinkControl;

		// Token: 0x0400F329 RID: 62249
		private Label m_WhiteSpaceControl;
	}
}
