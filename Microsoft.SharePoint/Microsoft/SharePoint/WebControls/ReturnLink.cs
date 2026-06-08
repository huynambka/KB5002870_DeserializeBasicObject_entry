using System;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200221B RID: 8731
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ReturnLink : SPControl
	{
		// Token: 0x170065E2 RID: 26082
		// (get) Token: 0x060156E2 RID: 87778 RVA: 0x0083DE1C File Offset: 0x0083C01C
		// (set) Token: 0x060156E3 RID: 87779 RVA: 0x0083DE24 File Offset: 0x0083C024
		public string Text { get; set; }

		// Token: 0x170065E3 RID: 26083
		// (get) Token: 0x060156E4 RID: 87780 RVA: 0x0083DE2D File Offset: 0x0083C02D
		// (set) Token: 0x060156E5 RID: 87781 RVA: 0x0083DE35 File Offset: 0x0083C035
		public string Icon { get; set; }

		// Token: 0x170065E4 RID: 26084
		// (get) Token: 0x060156E6 RID: 87782 RVA: 0x0083DE3E File Offset: 0x0083C03E
		// (set) Token: 0x060156E7 RID: 87783 RVA: 0x0083DE46 File Offset: 0x0083C046
		public string IconHover { get; set; }

		// Token: 0x170065E5 RID: 26085
		// (get) Token: 0x060156E8 RID: 87784 RVA: 0x0083DE4F File Offset: 0x0083C04F
		// (set) Token: 0x060156E9 RID: 87785 RVA: 0x0083DE57 File Offset: 0x0083C057
		public string Alt { get; set; }

		// Token: 0x170065E6 RID: 26086
		// (get) Token: 0x060156EA RID: 87786 RVA: 0x0083DE60 File Offset: 0x0083C060
		// (set) Token: 0x060156EB RID: 87787 RVA: 0x0083DE68 File Offset: 0x0083C068
		public string CssClass { get; set; }

		// Token: 0x170065E7 RID: 26087
		// (get) Token: 0x060156EC RID: 87788 RVA: 0x0083DE71 File Offset: 0x0083C071
		protected virtual string AtagCssClass
		{
			get
			{
				return "ms-calloutLink";
			}
		}

		// Token: 0x060156ED RID: 87789 RVA: 0x0083DE78 File Offset: 0x0083C078
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("ReturnLink Control Render"))
			{
				this.SetUrl();
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = false;
				if (!string.IsNullOrEmpty(this.Icon))
				{
					stringBuilder.Append(string.Format(CultureInfo.InvariantCulture, "<img src=\"{0}\" id=\"{1}\" alt=\"{2}\" />", new object[]
					{
						SPHttpUtility.HtmlEncode(this.Icon),
						SPHttpUtility.HtmlEncode(this.ClientID + "-image"),
						SPHttpUtility.HtmlEncode(this.Alt)
					}));
					flag = true;
				}
				if (!string.IsNullOrEmpty(this.Text))
				{
					if (flag)
					{
						stringBuilder.Append(" ");
					}
					stringBuilder.Append(SPHttpUtility.HtmlEncode(this.Text));
				}
				string text = stringBuilder.ToString();
				string text2 = "";
				if (!string.IsNullOrEmpty(this.IconHover))
				{
					text2 = string.Format(CultureInfo.InvariantCulture, " onmouseover=\"SwapImage('{0}', '{1}');\" onmouseout=\"SwapImage('{0}', '{2}');\"", new object[]
					{
						SPHttpUtility.HtmlEncode(this.ClientID + "-image"),
						this.IconHover,
						this.Icon
					});
				}
				if (SPContext.Current != null && SPContext.Current.IsPopUI)
				{
					text2 += string.Format(CultureInfo.InvariantCulture, " onclick=\"window.frameElement.cancelPopUp(); return false;\"", new object[0]);
				}
				output.Write("<a href=\"{0}\" class='{1}' id=\"{2}\"{3}>{4}</a>", new object[]
				{
					SPHttpUtility.HtmlUrlAttributeEncode(this.m_url),
					SPHttpUtility.HtmlEncode(string.IsNullOrEmpty(this.CssClass) ? this.AtagCssClass : this.CssClass),
					SPHttpUtility.NoEncode(this.ClientID),
					text2,
					text
				});
			}
		}

		// Token: 0x060156EE RID: 87790 RVA: 0x0083E050 File Offset: 0x0083C250
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected virtual void SetUrl()
		{
			try
			{
				this.m_url = SPControl.GetContextWeb(HttpContext.Current).ServerRelativeUrl;
			}
			catch
			{
				try
				{
					this.m_url = SPControl.GetContextSite(HttpContext.Current).ServerRelativeUrl;
				}
				catch
				{
					this.m_url = "/";
				}
			}
		}

		// Token: 0x0400DE33 RID: 56883
		protected string m_url;
	}
}
