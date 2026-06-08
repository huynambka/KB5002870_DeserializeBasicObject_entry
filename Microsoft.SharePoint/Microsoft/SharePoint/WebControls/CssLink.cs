using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebControls
{
	// Token: 0x0200221F RID: 8735
	[ToolboxData("<{0}:CssLink runat=\"server\" />")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class CssLink : SPControl
	{
		// Token: 0x06015700 RID: 87808 RVA: 0x0083E334 File Offset: 0x0083C534
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnLoad(EventArgs e)
		{
			base.OnLoad(e);
			if (this.m_bOpenWeb)
			{
				this.m_web = SPControl.GetContextWeb(this.Context);
				if (this.m_web != null && !this.m_web.Exists)
				{
					this.m_bOpenWeb = false;
					this.m_web = null;
				}
			}
			this.SetDefaults();
			this.SetupDialogCSS();
			DeltaPage deltaPage = this.Page as DeltaPage;
			if (deltaPage != null && DeltaPage.IsRenderingDelta(this.Page))
			{
				deltaPage.CssLink = this;
			}
		}

		// Token: 0x06015701 RID: 87809 RVA: 0x0083E3B4 File Offset: 0x0083C5B4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.m_web != null && this.m_web.UIVersion <= 4)
			{
				SPPageContentManager.RegisterInlineStyle(this.Page, new CssLink.HideImageBorderStyle(), "img");
			}
			if (this.m_web != null && !SPUtility.UIVersionsAreCompatible(this.m_web.UIVersion, this.UIVersion))
			{
				this.Visible = false;
			}
			if (ThemingUtils.UseClientSideTheming(this.m_web) && this.Page != null)
			{
				ScriptLink.Register(this.Page, "Theming.js", false);
				DeltaPage deltaPage = this.Page as DeltaPage;
				if (deltaPage == null || !DeltaPage.IsRenderingDelta(this.Page))
				{
					SPPageContentManager.RegisterStartupScript(this.Page, typeof(CssLink), "ClientTheming", "window.SPThemeUtils && SPThemeUtils.ApplyCurrentTheme(true);");
				}
			}
		}

		// Token: 0x170065EC RID: 26092
		// (get) Token: 0x06015702 RID: 87810 RVA: 0x0083E47C File Offset: 0x0083C67C
		private bool ShouldRenderAlternateCss
		{
			get
			{
				return !string.IsNullOrEmpty(this.m_alternateCssUrl) && !"none".Equals(this.Context.Items["ThemeOverride"] as string, StringComparison.OrdinalIgnoreCase) && !"none".Equals(this.Context.Request["ThemeOverride"], StringComparison.OrdinalIgnoreCase);
			}
		}

		// Token: 0x06015703 RID: 87811 RVA: 0x0083E4E4 File Offset: 0x0083C6E4
		private void RenderDefaultCssLinks(HtmlTextWriter output)
		{
			if (!string.IsNullOrEmpty(this.m_primaryCssUrl))
			{
				CssLink.RenderSingleCssLink(output, this.m_primaryCssUrl);
			}
			if (!string.IsNullOrEmpty(this.m_defaultUrl))
			{
				CssLink.RenderSingleCssLink(output, this.m_defaultUrl);
			}
			if (this.ShouldRenderAlternateCss)
			{
				CssLink.RenderSingleCssLink(output, this.m_alternateCssUrl);
			}
		}

		// Token: 0x06015704 RID: 87812 RVA: 0x0083E538 File Offset: 0x0083C738
		internal CssRegistrationRecord[] GetPrimaryLinks()
		{
			if (this.pLinks == null)
			{
				CssRegistrationRecord[] array = new CssRegistrationRecord[]
				{
					(!string.IsNullOrEmpty(this.m_primaryCssUrl)) ? new CssRegistrationRecord(this, this.m_primaryCssUrl) : null,
					(!string.IsNullOrEmpty(this.m_defaultUrl)) ? new CssRegistrationRecord(this, this.m_defaultUrl) : null,
					this.ShouldRenderAlternateCss ? new CssRegistrationRecord(this, this.m_alternateCssUrl) : null
				};
				CssRegistrationRecord.UpdateThemableReferences(SPContext.Current.Web, array);
				this.pLinks = array;
			}
			return this.pLinks;
		}

		// Token: 0x06015705 RID: 87813 RVA: 0x0083E5CC File Offset: 0x0083C7CC
		internal IEnumerator<CssRegistrationRecord> GetCssRefEnumerator()
		{
			ICollection<CssRegistrationRecord> collection = SPContext.Current.CssReferences;
			if (collection == null)
			{
				collection = new List<CssRegistrationRecord>(0);
			}
			CssRegistrationRecord.UpdateThemableReferences(SPContext.Current.Web, collection);
			return collection.GetEnumerator();
		}

		// Token: 0x06015706 RID: 87814 RVA: 0x0083E604 File Offset: 0x0083C804
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		protected override void Render(HtmlTextWriter output)
		{
			using (SPControl.NewSPMonitoredScope("CSSLink Control Render"))
			{
				if (this.Context == null)
				{
					return;
				}
				if (SPContext.Current == null)
				{
					this.RenderDefaultCssLinks(output);
					CssLink.RenderSingleCssLink(output, CssLink.MakeLayoutsCssUrl("corev15.css", base.InDesign));
					CssLink.RenderSingleCssLink(output, CssLink.MakeLayoutsCssUrl("error.css", base.InDesign));
					this.RegisterContextCssReferences();
					return;
				}
				IEnumerator<CssRegistrationRecord> cssRefEnumerator = this.GetCssRefEnumerator();
				CssRegistrationRecord cssRegistrationRecord = null;
				bool flag = false;
				bool flag2;
				do
				{
					flag2 = cssRefEnumerator.MoveNext();
					CssRegistrationRecord cssRegistrationRecord2 = cssRefEnumerator.Current;
					if (!flag && (!flag2 || cssRegistrationRecord2.After != null))
					{
						CssRegistrationRecord[] primaryLinks = this.GetPrimaryLinks();
						foreach (CssRegistrationRecord cssRegistrationRecord3 in primaryLinks)
						{
							if (cssRegistrationRecord3 != null)
							{
								CssLink.RenderSingleCssLink(output, cssRegistrationRecord3.ThemedCssReference, null, cssRegistrationRecord3);
							}
						}
						flag = true;
					}
					if (flag2 && !SPUtility.StsCompareStrings(cssRegistrationRecord2.CanonicalCssReference, this.m_primaryCssUrl))
					{
						if (cssRegistrationRecord2.bDelayLoad)
						{
							string text = JsonWriter.EscapeJScriptString(SPHttpUtility.UrlPathEncodeEx(cssRegistrationRecord2.ThemedCssReference, true));
							string text2 = cssRegistrationRecord2.CssReference;
							text2 = text2.Substring(text2.LastIndexOf('/') + 1);
							int num = text2.LastIndexOf('.');
							if (num > 0)
							{
								text2 = text2.Substring(0, num);
							}
							string text3 = string.Format(CultureInfo.InvariantCulture, "RegisterOnDemandCss('{0}', '{1}');\n", new object[]
							{
								JsonWriter.EscapeJScriptString(text2),
								text
							});
							ScriptManager.RegisterStartupScript(this.Page, base.GetType(), this.ClientID + "CSSRegistrationScript" + text2, text3, true);
						}
						else
						{
							if (cssRegistrationRecord == null || !cssRegistrationRecord2.HasSameConditionalGroupAs(cssRegistrationRecord))
							{
								if (cssRegistrationRecord != null && !string.IsNullOrEmpty(cssRegistrationRecord.ConditionalExpression))
								{
									if (cssRegistrationRecord.RevealToNonIE)
									{
										output.Write(CssLink.ShowToNonIEConditionalCommentEnd);
									}
									else
									{
										output.Write(CssLink.HideFromNonIEConditionalCommentEnd);
									}
								}
								if (!string.IsNullOrEmpty(cssRegistrationRecord2.ConditionalExpression))
								{
									if (cssRegistrationRecord2.RevealToNonIE)
									{
										output.Write(string.Format(CultureInfo.InvariantCulture, CssLink.ShowToNonIEConditionalCommentStart, new object[] { cssRegistrationRecord2.ConditionalExpression }));
									}
									else
									{
										output.Write(string.Format(CultureInfo.InvariantCulture, CssLink.HideFromNonIEConditionalCommentStart, new object[] { cssRegistrationRecord2.ConditionalExpression }));
									}
								}
							}
							CssLink.RenderSingleCssLink(output, cssRegistrationRecord2.ThemedCssReference, cssRegistrationRecord2.Id, cssRegistrationRecord2);
							cssRegistrationRecord = cssRegistrationRecord2;
						}
					}
				}
				while (flag2);
				if (cssRegistrationRecord != null && !string.IsNullOrEmpty(cssRegistrationRecord.ConditionalExpression))
				{
					if (cssRegistrationRecord.RevealToNonIE)
					{
						output.Write(CssLink.ShowToNonIEConditionalCommentEnd);
					}
					else
					{
						output.Write(CssLink.HideFromNonIEConditionalCommentEnd);
					}
				}
				if (ThemingUtils.UseClientSideTheming(this.m_web) && this.Page != null && ScriptManager.GetCurrent(this.Page) != null)
				{
					DeltaPage deltaPage = this.Page as DeltaPage;
					if (deltaPage == null || !DeltaPage.IsRenderingDelta(this.Page))
					{
						CssLink.RenderStyleBlock(deltaPage, output, "body {opacity:0 !important}", "SPThemeHideForms");
					}
				}
			}
			this.RegisterContextCssReferences();
			if (this.m_web != null && SPUtility.IsCompatibilityLevel15Up)
			{
				string themedCssFolderUrl = SPUtility.GetThemedCssFolderUrl();
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					{
						"Themed",
						themedCssFolderUrl != null
					},
					{
						"Override",
						themedCssFolderUrl != this.m_web.ThemedCssFolderUrl
					}
				};
				SPReliabilityMonitorBase.WriteSuccessTag(6103833U, "Rendered CSSLink", null, default(Guid), SPLogType.Diagnostic, dictionary, null, null, null, null);
			}
		}

		// Token: 0x06015707 RID: 87815 RVA: 0x0083E9A0 File Offset: 0x0083CBA0
		private static void RenderStyleBlock(Page page, HtmlTextWriter output, string cssText, string id)
		{
			if (!string.IsNullOrEmpty(id))
			{
				HashSet<string> hashSet = SPThreadContext.Get("CssLinkStyleBlockIds") as HashSet<string>;
				if (hashSet == null)
				{
					hashSet = new HashSet<string>();
					SPThreadContext.Set("CssLinkStyleBlockIds", hashSet);
				}
				if (!hashSet.Add(id))
				{
					return;
				}
			}
			DeltaPage deltaPage = page as DeltaPage;
			if (deltaPage != null && deltaPage.RenderDelta)
			{
				deltaPage.RegisterStyleBlock(cssText, id);
				return;
			}
			output.Write("<style ");
			if (!string.IsNullOrEmpty(id))
			{
				output.Write("id=\"" + id + "\" ");
			}
			output.Write("type=\"text/css\">");
			output.Write(cssText);
			output.Write("</style>");
		}

		// Token: 0x06015708 RID: 87816 RVA: 0x0083EA44 File Offset: 0x0083CC44
		internal static void RenderSingleCssLinkFromCssRef(HtmlTextWriter output, SPWeb web, string cssRef, bool bInDesign)
		{
			CssLink.RenderSingleCssLinkFromCssRef(output, web, cssRef, bInDesign, null);
		}

		// Token: 0x06015709 RID: 87817 RVA: 0x0083EA50 File Offset: 0x0083CC50
		internal static void RenderSingleCssLinkFromCssRef(HtmlTextWriter output, SPWeb web, string cssRef, bool bInDesign, string id)
		{
			string text = CssLink.MakeCssUrl(web, cssRef, bInDesign);
			CssLink.RenderSingleCssLink(output, text, id);
		}

		// Token: 0x0601570A RID: 87818 RVA: 0x0083EA6F File Offset: 0x0083CC6F
		private static void RenderSingleCssLink(HtmlTextWriter output, string cssUrl)
		{
			CssLink.RenderSingleCssLink(output, cssUrl, null);
		}

		// Token: 0x0601570B RID: 87819 RVA: 0x0083EA79 File Offset: 0x0083CC79
		private static void RenderSingleCssLink(HtmlTextWriter output, string cssUrl, string id)
		{
			CssLink.RenderSingleCssLink(output, cssUrl, id, null);
		}

		// Token: 0x0601570C RID: 87820 RVA: 0x0083EA84 File Offset: 0x0083CC84
		private static void RenderSingleCssLink(HtmlTextWriter output, string cssUrl, string id, CssRegistrationRecord rec)
		{
			if (!string.IsNullOrEmpty(cssUrl))
			{
				output.Write("<link ");
				if (string.IsNullOrEmpty(id) && ThemingUtils.UseClientSideTheming(null))
				{
					id = "CssLink-" + Guid.NewGuid().ToString("N");
				}
				if (!string.IsNullOrEmpty(id))
				{
					output.Write("id=\"" + id + "\" ");
				}
				output.Write("rel=\"stylesheet\" type=\"text/css\" href=\"");
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(cssUrl, true)));
				output.Write("\"");
				if (!string.Equals(cssUrl, cssUrl, StringComparison.OrdinalIgnoreCase))
				{
					output.Write(" data-original-href=\"");
					output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(cssUrl, false)));
					output.Write("\"");
				}
				output.Write("/>\n");
				List<string> contextCssReferences = CssLink.GetContextCssReferences();
				contextCssReferences.Add(CssLink.GetSerializedCssReference(cssUrl, cssUrl, id, rec));
			}
		}

		// Token: 0x0601570D RID: 87821 RVA: 0x0083EB70 File Offset: 0x0083CD70
		internal static List<string> GetContextCssReferences()
		{
			List<string> list = HttpContext.Current.Items["sp-csscontext"] as List<string>;
			if (list == null)
			{
				list = new List<string>();
				HttpContext.Current.Items["sp-csscontext"] = list;
			}
			return list;
		}

		// Token: 0x0601570E RID: 87822 RVA: 0x0083EBB8 File Offset: 0x0083CDB8
		private void RegisterContextCssReferences()
		{
			if (ThemingUtils.UseClientSideTheming(this.m_web))
			{
				List<string> contextCssReferences = CssLink.GetContextCssReferences();
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				stringBuilder.Append("window.SPThemeUtils && SPThemeUtils.RegisterCssReferences([");
				foreach (string text in contextCssReferences)
				{
					if (!flag)
					{
						stringBuilder.Append(",");
					}
					else
					{
						flag = false;
					}
					stringBuilder.Append("{");
					stringBuilder.Append(text);
					stringBuilder.Append("}");
				}
				stringBuilder.AppendLine("]);");
				SPPageContentManager.RegisterClientScriptBlock(this.Page, base.GetType(), "CssLink_Registration", stringBuilder.ToString());
			}
		}

		// Token: 0x0601570F RID: 87823 RVA: 0x0083EC88 File Offset: 0x0083CE88
		private static string GetSerializedCssReference(string cssUrl, string originalCssUrl, string id, CssRegistrationRecord rec)
		{
			return string.Concat(new string[]
			{
				CssLink.PropertyEncode("Url"),
				":",
				CssLink.PropertyEncode(cssUrl),
				",",
				CssLink.PropertyEncode("OriginalUrl"),
				":",
				CssLink.PropertyEncode(originalCssUrl),
				",",
				CssLink.PropertyEncode("Id"),
				":",
				CssLink.PropertyEncode((!string.IsNullOrEmpty(id)) ? id : string.Empty),
				",",
				CssLink.PropertyEncode("ConditionalExpression"),
				":",
				CssLink.PropertyEncode((rec != null && !string.IsNullOrEmpty(rec.ConditionalExpression)) ? rec.ConditionalExpression : string.Empty),
				",",
				CssLink.PropertyEncode("After"),
				":",
				CssLink.PropertyEncode((rec != null && rec.After != null) ? rec.After.ToString() : string.Empty),
				",",
				CssLink.PropertyEncode("RevealToNonIE"),
				":",
				CssLink.PropertyEncode((rec != null) ? rec.RevealToNonIE.ToString().ToLowerInvariant() : string.Empty)
			});
		}

		// Token: 0x06015710 RID: 87824 RVA: 0x0083EDED File Offset: 0x0083CFED
		private static string PropertyEncode(string property)
		{
			return "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(property) + "\"";
		}

		// Token: 0x06015711 RID: 87825 RVA: 0x0083EE04 File Offset: 0x0083D004
		internal static string MakeCssUrl(SPWeb web, string cssFile, bool bInDesign)
		{
			return CssLink.MakeCssUrl(web, 0, cssFile, bInDesign);
		}

		// Token: 0x06015712 RID: 87826 RVA: 0x0083EE10 File Offset: 0x0083D010
		internal static string MakeCssUrl(SPWeb web, int uiVersion, string cssFile, bool bInDesign)
		{
			string text;
			if (cssFile == "default")
			{
				if (SPUtility.ContextLayoutsFolder.EndsWith("_layouts", StringComparison.OrdinalIgnoreCase))
				{
					text = string.Empty;
					ULS.SendTraceTag(5309312U, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "_layouts/defaultcss.ashx does not exist therefore an empty string will be returned.");
				}
				else
				{
					string serverRelativeUrl = web.ServerRelativeUrl;
					string text2 = ((serverRelativeUrl == "/") ? "" : serverRelativeUrl);
					text = text2 + "/" + SPUtility.ContextLayoutsFolder + "/defaultcss.ashx";
					text = text + "?ctag=" + web.ClientTag;
					if (ThemingUtils.UseClientSideTheming(web))
					{
						text += "&ClientThemed=1";
					}
				}
			}
			else if (cssFile.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				text = cssFile;
			}
			else if (web != null && web.CustomizedCss(cssFile))
			{
				string text3 = web.ServerRelativeUrl;
				if (text3 == "/")
				{
					text3 = string.Empty;
				}
				text = text3 + "/_styles/" + cssFile;
			}
			else
			{
				cssFile = CssLink.NormalizeThemableCssFile(cssFile, (web != null) ? web.UIVersion : ((uiVersion > 0) ? uiVersion : 15));
				text = CssLink.MakeLayoutsCssUrl(cssFile, bInDesign);
			}
			return text;
		}

		// Token: 0x06015713 RID: 87827 RVA: 0x0083EF30 File Offset: 0x0083D130
		private static string NormalizeThemableCssFile(string cssFile, int webUIVersion)
		{
			if (webUIVersion < 4)
			{
				return cssFile;
			}
			string text;
			if (webUIVersion == 4 && !SPUtility.IsCompatibilityLevel15Up && (text = cssFile.ToLowerInvariant()) != null)
			{
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601506e-1 == null)
				{
					<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601506e-1 = new Dictionary<string, int>(17)
					{
						{ "calendarv4.css", 0 },
						{ "corev4.css", 1 },
						{ "datepickerv4.css", 2 },
						{ "discthread.css", 3 },
						{ "forms.css", 4 },
						{ "groupboard.css", 5 },
						{ "help.css", 6 },
						{ "layouts.css", 7 },
						{ "mblrte.css", 8 },
						{ "menu.css", 9 },
						{ "minimalv4.css", 10 },
						{ "mws.css", 11 },
						{ "owsnocr.css", 12 },
						{ "survey.css", 13 },
						{ "themev4.css", 14 },
						{ "wiki.css", 15 },
						{ "wpeditmodev4.css", 16 }
					};
				}
				int num;
				if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x601506e-1.TryGetValue(text, out num))
				{
					switch (num)
					{
					case 0:
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 8:
					case 9:
					case 10:
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
						return "Themable/" + cssFile;
					}
				}
			}
			return cssFile;
		}

		// Token: 0x06015714 RID: 87828 RVA: 0x0083F0B9 File Offset: 0x0083D2B9
		private static string MakeLayoutsCssUrl(string cssFile, bool bInDesign, bool bLocalizable)
		{
			return CssLink.MakeLayoutsCssUrl(cssFile, bInDesign, bLocalizable, 0);
		}

		// Token: 0x06015715 RID: 87829 RVA: 0x0083F0C4 File Offset: 0x0083D2C4
		private static string MakeLayoutsCssUrl(string cssFile, bool bInDesign, bool bLocalizable, int desiredVersion)
		{
			string text = "styles/" + cssFile;
			if (bInDesign)
			{
				return SPUtility.MakeLayoutsUrl(text, null, bLocalizable);
			}
			return SPUtility.MakeBrowserCacheSafeLayoutsUrl(text, null, bLocalizable, desiredVersion);
		}

		// Token: 0x06015716 RID: 87830 RVA: 0x0083F0F2 File Offset: 0x0083D2F2
		private static string MakeLayoutsCssUrl(string cssFile, bool bInDesign)
		{
			return CssLink.MakeLayoutsCssUrl(cssFile, bInDesign, true);
		}

		// Token: 0x170065ED RID: 26093
		// (get) Token: 0x06015717 RID: 87831 RVA: 0x0083F0FC File Offset: 0x0083D2FC
		// (set) Token: 0x06015718 RID: 87832 RVA: 0x0083F144 File Offset: 0x0083D344
		public override int Version
		{
			get
			{
				if (this.m_versionIsSetByUser)
				{
					return base.Version;
				}
				if (this.m_web != null)
				{
					return this.m_web.UIVersion;
				}
				SPWeb contextWeb = SPControl.GetContextWeb(this.Context);
				if (contextWeb != null)
				{
					return contextWeb.UIVersion;
				}
				return 15;
			}
			set
			{
				this.m_versionIsSetByUser = true;
				base.Version = value;
				if (value >= 15)
				{
					this.UIVersion = ">=" + value.ToString(CultureInfo.InvariantCulture);
					return;
				}
				this.UIVersion = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x06015719 RID: 87833 RVA: 0x0083F194 File Offset: 0x0083D394
		private void SetDefaults()
		{
			if (this.Version == 4)
			{
				this.m_primaryCssUrl = CssLink.MakeCssUrl(this.m_web, this.Version, CssLink.CoreV4CssFile, base.InDesign);
			}
			if (this.m_web != null && this.m_bOpenWeb)
			{
				this.m_alternateCssUrl = this.m_web.AlternateCssUrl;
			}
			if (this.m_bUseAlternateUrl != null && this.m_bUseAlternateUrl == true)
			{
				this.m_primaryCssUrl = null;
				this.m_defaultUrl = null;
			}
		}

		// Token: 0x170065EE RID: 26094
		// (get) Token: 0x0601571A RID: 87834 RVA: 0x0083F224 File Offset: 0x0083D424
		// (set) Token: 0x0601571B RID: 87835 RVA: 0x0083F22C File Offset: 0x0083D42C
		public string DefaultUrl
		{
			get
			{
				return this.m_defaultUrl;
			}
			set
			{
				this.m_defaultUrl = value;
			}
		}

		// Token: 0x170065EF RID: 26095
		// (get) Token: 0x0601571C RID: 87836 RVA: 0x0083F235 File Offset: 0x0083D435
		// (set) Token: 0x0601571D RID: 87837 RVA: 0x0083F240 File Offset: 0x0083D440
		public bool? Alternate
		{
			get
			{
				return this.m_bUseAlternateUrl;
			}
			set
			{
				if (value != null)
				{
					this.m_bUseAlternateUrl = new bool?(this.m_bOpenWeb = value.Value);
				}
			}
		}

		// Token: 0x170065F0 RID: 26096
		// (get) Token: 0x0601571E RID: 87838 RVA: 0x0083F271 File Offset: 0x0083D471
		// (set) Token: 0x0601571F RID: 87839 RVA: 0x0083F279 File Offset: 0x0083D479
		public string UIVersion
		{
			get
			{
				return this.m_UIVersion;
			}
			set
			{
				this.m_UIVersion = value;
			}
		}

		// Token: 0x06015720 RID: 87840 RVA: 0x0083F284 File Offset: 0x0083D484
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		private void SetupDialogCSS()
		{
			if (SPContext.Current != null && SPContext.Current.IsPopUI)
			{
				string text = "ms-dialog";
				SPRibbon current = SPRibbon.GetCurrent(this.Page);
				if (current == null || !current.CommandUIVisible || !current.Visible)
				{
					text += " ms-dialog-nr";
				}
				SPHtmlTag sphtmlTag = SPUtility.GetSPHtmlTag(this.Page);
				if (sphtmlTag != null)
				{
					if (string.IsNullOrEmpty(sphtmlTag.Attributes["class"]))
					{
						sphtmlTag.Attributes["class"] = text;
					}
					else
					{
						global::System.Web.UI.AttributeCollection attributes;
						(attributes = sphtmlTag.Attributes)["class"] = attributes["class"] + " " + text;
					}
				}
				else
				{
					SPUtility.ModifyHtmlTagAttribute("html", "class", text, this.Page);
				}
				string text2 = "dlgframe.css";
				CssRegistration.Register(this, CssLink.MakeLayoutsCssUrl(text2, base.InDesign, false));
			}
		}

		// Token: 0x0400DE3C RID: 56892
		private const string DialogV4CssFile = "dlgframe.css";

		// Token: 0x0400DE3D RID: 56893
		private const string ContextRefs = "sp-csscontext";

		// Token: 0x0400DE3E RID: 56894
		private const string JsonPropSeparator = ",";

		// Token: 0x0400DE3F RID: 56895
		private const string JsonNameValueSeparator = ":";

		// Token: 0x0400DE40 RID: 56896
		private const string defaultCssFileHandler = "defaultcss.ashx";

		// Token: 0x0400DE41 RID: 56897
		internal const string ClientThemingOptInParameter = "ClientThemed";

		// Token: 0x0400DE42 RID: 56898
		private static readonly string HideFromNonIEConditionalCommentStart = "<!--[if {0}]>\n";

		// Token: 0x0400DE43 RID: 56899
		private static readonly string HideFromNonIEConditionalCommentEnd = "<![endif]-->\n";

		// Token: 0x0400DE44 RID: 56900
		private static readonly string ShowToNonIEConditionalCommentStart = "<!--[if {0}]><!-->\n";

		// Token: 0x0400DE45 RID: 56901
		private static readonly string ShowToNonIEConditionalCommentEnd = "<!--<![endif]-->\n";

		// Token: 0x0400DE46 RID: 56902
		internal static readonly string CoreV4CssFile = "corev4.css";

		// Token: 0x0400DE47 RID: 56903
		private string m_alternateCssUrl;

		// Token: 0x0400DE48 RID: 56904
		private string m_defaultUrl;

		// Token: 0x0400DE49 RID: 56905
		private string m_primaryCssUrl;

		// Token: 0x0400DE4A RID: 56906
		private bool? m_bUseAlternateUrl;

		// Token: 0x0400DE4B RID: 56907
		private bool m_bOpenWeb = true;

		// Token: 0x0400DE4C RID: 56908
		private SPWeb m_web;

		// Token: 0x0400DE4D RID: 56909
		private string m_UIVersion;

		// Token: 0x0400DE4E RID: 56910
		private CssRegistrationRecord[] pLinks;

		// Token: 0x0400DE4F RID: 56911
		private bool m_versionIsSetByUser;

		// Token: 0x02002220 RID: 8736
		private class HideImageBorderStyle : Style
		{
			// Token: 0x06015723 RID: 87843 RVA: 0x0083F3B2 File Offset: 0x0083D5B2
			protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
			{
				base.FillStyleAttributes(attributes, urlResolver);
				attributes["border"] = "0px";
			}
		}
	}
}
