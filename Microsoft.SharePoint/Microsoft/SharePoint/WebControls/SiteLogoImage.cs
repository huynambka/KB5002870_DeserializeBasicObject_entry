using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;
using System.Security.Permissions;
using System.Web;
using System.Web.UI;
using Microsoft.SharePoint.Administration.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x020023E4 RID: 9188
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public sealed class SiteLogoImage : ImageRegistration
	{
		// Token: 0x06016922 RID: 92450 RVA: 0x008A1647 File Offset: 0x0089F847
		internal static SiteLogoImage GetFirstInstanceOnPage(Page page)
		{
			return page.Items[typeof(SiteLogoImage)] as SiteLogoImage;
		}

		// Token: 0x06016923 RID: 92451 RVA: 0x008A1664 File Offset: 0x0089F864
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (!DeltaPage.IsStartPage && this.Page.Items[typeof(SiteLogoImage)] == null)
			{
				this.Page.Items[typeof(SiteLogoImage)] = this;
			}
			this.Initialize();
			this.EnableViewState = false;
		}

		// Token: 0x17006C38 RID: 27704
		// (get) Token: 0x06016924 RID: 92452 RVA: 0x008A16C3 File Offset: 0x0089F8C3
		// (set) Token: 0x06016925 RID: 92453 RVA: 0x008A16CB File Offset: 0x0089F8CB
		[Editor("System.Web.UI.Design.ImageUrlEditor, System.Web.UI.Design.dll", typeof(UITypeEditor))]
		public string LogoImageUrl
		{
			get
			{
				return this.m_strLogoImageUrl;
			}
			set
			{
				this.m_strLogoImageUrl = value;
			}
		}

		// Token: 0x17006C39 RID: 27705
		// (get) Token: 0x06016926 RID: 92454 RVA: 0x008A16D4 File Offset: 0x0089F8D4
		// (set) Token: 0x06016927 RID: 92455 RVA: 0x008A16DC File Offset: 0x0089F8DC
		public bool DisableTheming { get; set; }

		// Token: 0x17006C3A RID: 27706
		// (get) Token: 0x06016928 RID: 92456 RVA: 0x008A16E5 File Offset: 0x0089F8E5
		// (set) Token: 0x06016929 RID: 92457 RVA: 0x008A16ED File Offset: 0x0089F8ED
		public string ThemeKey { get; set; }

		// Token: 0x0601692A RID: 92458 RVA: 0x008A16F8 File Offset: 0x0089F8F8
		private void Initialize()
		{
			SPWeb spweb;
			if (this.Context != null)
			{
				spweb = SPControl.GetContextWeb(this.Context);
			}
			else
			{
				spweb = SPControl.GetContextWeb(HttpContext.Current);
			}
			if (spweb != null)
			{
				string siteLogoUrl = spweb.SiteLogoUrl;
				if (string.IsNullOrEmpty(siteLogoUrl))
				{
					if (string.IsNullOrEmpty(this.LogoImageUrl))
					{
						this.ImageUrl = "/" + SPUtility.ContextLayoutsFolder + "/images/blank.gif";
					}
					else
					{
						this.ImageUrl = this.GetThemedLogoIfApplicable(this.LogoImageUrl);
					}
				}
				else
				{
					this.ImageUrl = this.GetThemedLogoIfApplicable(siteLogoUrl);
				}
				if (string.IsNullOrEmpty(spweb.SiteLogoDescription))
				{
					if (string.IsNullOrEmpty(this.AlternateText))
					{
						if (string.IsNullOrEmpty(spweb.Title))
						{
							this.GenerateEmptyAlternateText = true;
							return;
						}
						this.AlternateText = spweb.Title;
						return;
					}
				}
				else
				{
					this.AlternateText = spweb.SiteLogoDescription;
				}
			}
		}

		// Token: 0x0601692B RID: 92459 RVA: 0x008A17D0 File Offset: 0x0089F9D0
		private string GetThemedLogoIfApplicable(string logoUrl)
		{
			if (!SPUtility.IsCompatibilityLevel15Up || this.DisableTheming)
			{
				return logoUrl;
			}
			int num = logoUrl.IndexOf("?", StringComparison.OrdinalIgnoreCase);
			string text = ((num >= 0) ? logoUrl.Substring(0, num) : logoUrl);
			int num2 = text.IndexOf("#", StringComparison.OrdinalIgnoreCase);
			text = ((num2 >= 0) ? text.Substring(0, num2) : text);
			if (SiteLogoImage.s_themableLogoWhitelist.ContainsKey(text))
			{
				return SPUtility.GetThemedImageUrl(logoUrl, SiteLogoImage.s_themableLogoWhitelist[text]);
			}
			if (!string.IsNullOrEmpty(this.ThemeKey))
			{
				return SPUtility.GetThemedImageUrl(logoUrl, this.ThemeKey);
			}
			return logoUrl;
		}

		// Token: 0x17006C3B RID: 27707
		// (get) Token: 0x0601692C RID: 92460 RVA: 0x008A1862 File Offset: 0x0089FA62
		internal string DefaultLogoImageUrl
		{
			get
			{
				return this.GetThemedLogoIfApplicable(this.LogoImageUrl);
			}
		}

		// Token: 0x0601692D RID: 92461 RVA: 0x008A1870 File Offset: 0x0089FA70
		protected override void OnPreRender(EventArgs e)
		{
			if (string.IsNullOrEmpty(this.ImageUrl))
			{
				this.Initialize();
			}
			string text = SPHttpUtility.EcmaScriptStringLiteralEncode(this.ImageUrl);
			string text2 = SPHttpUtility.EcmaScriptStringLiteralEncode(this.AlternateText);
			MdsChromeControl.RegisterPageUpdateJson(string.Concat(new string[] { "{\r\n  \"ImageUrl\" : \"", text, "\", \r\n  \"AlternateText\" : \"", text2, "\" \r\n}" }), this);
			MdsChromeControl.RegisterPageUpdateFunction("SiteLogoImagePageUpdate(ctrl, data);", this);
			base.OnPreRender(e);
		}

		// Token: 0x0601692E RID: 92462 RVA: 0x008A18F0 File Offset: 0x0089FAF0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			if (string.IsNullOrEmpty(this.ImageUrl))
			{
				this.Initialize();
			}
			try
			{
				base.Render(output);
			}
			catch (HttpException ex)
			{
				ULS.SendTraceTag(2167129U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, string.Format(CultureInfo.CurrentCulture, "Failed to load Site Logo Image from URL {0}. {1}", new object[] { this.ImageUrl, ex.Message }), new object[0]);
				this.ImageUrl = "/null.png";
				base.Render(output);
			}
		}

		// Token: 0x0400E6C8 RID: 59080
		private string m_strLogoImageUrl = "";

		// Token: 0x0400E6C9 RID: 59081
		private static readonly Dictionary<string, string> s_themableLogoWhitelist = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
		{
			{
				SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "siteicon.png"),
				"siteicon"
			},
			{
				SPUrlUtility.CombineUrl(SPUtility.ContextImagesRoot, "siteicon-sbw.png"),
				"siteicon-sbw"
			},
			{
				SPUrlUtility.CombineUrl("/", SPUrlUtility.CombineUrl(SPUtility.ContextLayoutsFolder, "/inc/pwa/images/SiteIcon.png")),
				"pwasiteicon"
			}
		};
	}
}
