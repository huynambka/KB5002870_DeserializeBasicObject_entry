using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Mobile.WebControls
{
	// Token: 0x020025AF RID: 9647
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLinkNavigation : SPMobileNavigation
	{
		// Token: 0x1700710B RID: 28939
		// (get) Token: 0x060178F7 RID: 96503 RVA: 0x008F86E4 File Offset: 0x008F68E4
		internal int WebTitleLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, "mobile_webtitlelimit");
			}
		}

		// Token: 0x1700710C RID: 28940
		// (get) Token: 0x060178F8 RID: 96504 RVA: 0x008F86F8 File Offset: 0x008F68F8
		// (set) Token: 0x060178F9 RID: 96505 RVA: 0x008F8778 File Offset: 0x008F6978
		public override string Text
		{
			get
			{
				if (this.AppendWebTitleToText && !string.IsNullOrEmpty(base.Text) && this.Web != null)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "MobileNavigationTextWithWebTitle", new object[0]);
					string ellipsisString = SPMobileUtility.GetEllipsisString(this.Web.Title, this.WebTitleLimit);
					return string.Format(invariantCulture, @string, new object[] { base.Text, ellipsisString });
				}
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x1700710D RID: 28941
		// (get) Token: 0x060178FA RID: 96506 RVA: 0x008F8781 File Offset: 0x008F6981
		// (set) Token: 0x060178FB RID: 96507 RVA: 0x008F8789 File Offset: 0x008F6989
		public virtual string CssStyle
		{
			get
			{
				return this.m_CssStyle;
			}
			set
			{
				this.m_CssStyle = value;
			}
		}

		// Token: 0x1700710E RID: 28942
		// (get) Token: 0x060178FC RID: 96508 RVA: 0x008F8792 File Offset: 0x008F6992
		// (set) Token: 0x060178FD RID: 96509 RVA: 0x008F879A File Offset: 0x008F699A
		public virtual bool AppendWebTitleToText { get; set; }

		// Token: 0x1700710F RID: 28943
		// (get) Token: 0x060178FE RID: 96510 RVA: 0x008F87A3 File Offset: 0x008F69A3
		protected virtual string PageFileName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17007110 RID: 28944
		// (get) Token: 0x060178FF RID: 96511 RVA: 0x008F87AA File Offset: 0x008F69AA
		// (set) Token: 0x06017900 RID: 96512 RVA: 0x008F87CB File Offset: 0x008F69CB
		public virtual string Url
		{
			get
			{
				if (string.IsNullOrEmpty(this.m_Url))
				{
					this.m_Url = this.GenerateUrl();
				}
				return this.m_Url;
			}
			set
			{
				this.m_Url = value;
			}
		}

		// Token: 0x06017901 RID: 96513 RVA: 0x008F87D4 File Offset: 0x008F69D4
		protected virtual string GenerateUrl()
		{
			return string.Empty;
		}

		// Token: 0x06017902 RID: 96514 RVA: 0x008F87DC File Offset: 0x008F69DC
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			Control control = this.CreateLinkControl();
			if (control != null)
			{
				this.Controls.Add(control);
				this.Controls.Add(new LiteralControl("<br/>"));
			}
		}

		// Token: 0x06017903 RID: 96515 RVA: 0x008F8814 File Offset: 0x008F6A14
		protected virtual Control CreateLinkControl()
		{
			Control control = null;
			if (this.DisplayNavigation && !string.IsNullOrEmpty(this.Text))
			{
				if (!string.IsNullOrEmpty(this.Url))
				{
					HyperLink hyperLink = new HyperLink();
					hyperLink.Text = this.Text;
					hyperLink.NavigateUrl = this.Url;
					hyperLink.CssClass = this.CssClass;
					if (!string.IsNullOrEmpty(this.CssStyle))
					{
						hyperLink.Attributes.Add("style", this.CssStyle);
					}
					control = hyperLink;
				}
				else
				{
					Label label = new Label();
					label.Text = this.Text;
					label.CssClass = this.CssClass;
					if (!string.IsNullOrEmpty(this.CssStyle))
					{
						label.Attributes.Add("style", this.CssStyle);
					}
					control = label;
				}
			}
			return control;
		}

		// Token: 0x17007111 RID: 28945
		// (get) Token: 0x06017904 RID: 96516 RVA: 0x008F88E0 File Offset: 0x008F6AE0
		protected virtual string ContentTypeUrl
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0400F259 RID: 62041
		private string m_CssStyle = string.Empty;

		// Token: 0x0400F25A RID: 62042
		private string m_Url = string.Empty;
	}
}
