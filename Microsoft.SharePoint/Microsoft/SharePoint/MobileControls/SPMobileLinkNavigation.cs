using System;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI.MobileControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.MobileControls
{
	// Token: 0x02002661 RID: 9825
	[Obsolete("The System.Web.Mobile.dll assembly has been deprecated and should no longer be used. For information about how to develop ASP.NET mobile applications, see http://go.microsoft.com/fwlink/?LinkId=157231.")]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMobileLinkNavigation : SPMobileNavigation
	{
		// Token: 0x170072DF RID: 29407
		// (get) Token: 0x06017CF8 RID: 97528 RVA: 0x00906F9A File Offset: 0x0090519A
		internal int WebTitleLimit
		{
			get
			{
				return SPMobileUtility.GetMobileConfigValueAsInt(this.Web, "mobile_webtitlelimit");
			}
		}

		// Token: 0x170072E0 RID: 29408
		// (get) Token: 0x06017CF9 RID: 97529 RVA: 0x00906FAC File Offset: 0x009051AC
		// (set) Token: 0x06017CFA RID: 97530 RVA: 0x00907027 File Offset: 0x00905227
		public override string Text
		{
			get
			{
				if (this.AppendWebTitleToText && !string.IsNullOrEmpty(base.Text) && this.Web != null)
				{
					CultureInfo invariantCulture = CultureInfo.InvariantCulture;
					string @string = SPResource.GetString("MobileNavigationTextWithWebTitle", new object[0]);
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

		// Token: 0x170072E1 RID: 29409
		// (get) Token: 0x06017CFB RID: 97531 RVA: 0x00907030 File Offset: 0x00905230
		// (set) Token: 0x06017CFC RID: 97532 RVA: 0x00907038 File Offset: 0x00905238
		public virtual bool AppendWebTitleToText { get; set; }

		// Token: 0x170072E2 RID: 29410
		// (get) Token: 0x06017CFD RID: 97533 RVA: 0x00907041 File Offset: 0x00905241
		protected virtual string PageFileName
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170072E3 RID: 29411
		// (get) Token: 0x06017CFE RID: 97534 RVA: 0x00907048 File Offset: 0x00905248
		// (set) Token: 0x06017CFF RID: 97535 RVA: 0x00907069 File Offset: 0x00905269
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

		// Token: 0x06017D00 RID: 97536 RVA: 0x00907072 File Offset: 0x00905272
		protected virtual string GenerateUrl()
		{
			return string.Empty;
		}

		// Token: 0x06017D01 RID: 97537 RVA: 0x0090707C File Offset: 0x0090527C
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void CreateChildControls()
		{
			MobileControl mobileControl = this.AddAccessKey(this.CreateLinkControl());
			if (mobileControl != null)
			{
				this.Controls.Add(mobileControl);
			}
		}

		// Token: 0x06017D02 RID: 97538 RVA: 0x009070A8 File Offset: 0x009052A8
		protected virtual MobileControl CreateLinkControl()
		{
			MobileControl mobileControl = null;
			if (this.DisplayNavigation && !string.IsNullOrEmpty(this.Text))
			{
				if (!string.IsNullOrEmpty(this.Url))
				{
					mobileControl = new Link
					{
						Text = this.TextWithAccessKey,
						NavigateUrl = this.Url,
						BreakAfter = this.BreakAfter,
						Alignment = this.Alignment
					};
				}
				else
				{
					mobileControl = new Label
					{
						Text = this.Text,
						BreakAfter = this.BreakAfter
					};
				}
			}
			return mobileControl;
		}

		// Token: 0x170072E4 RID: 29412
		// (get) Token: 0x06017D03 RID: 97539 RVA: 0x00907134 File Offset: 0x00905334
		protected virtual string ContentTypeUrl
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x0400F318 RID: 62232
		private string m_Url = string.Empty;
	}
}
