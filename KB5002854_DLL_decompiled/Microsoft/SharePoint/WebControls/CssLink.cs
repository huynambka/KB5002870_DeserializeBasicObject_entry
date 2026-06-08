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

namespace Microsoft.SharePoint.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[ToolboxData("<{0}:CssLink runat=\"server\" />")]
public class CssLink : SPControl
{
	private class HideImageBorderStyle : Style
	{
		protected override void FillStyleAttributes(CssStyleCollection attributes, IUrlResolutionService urlResolver)
		{
			base.FillStyleAttributes(attributes, urlResolver);
			attributes["border"] = "0px";
		}
	}

	private const string DialogV4CssFile = "dlgframe.css";

	private const string ContextRefs = "sp-csscontext";

	private const string JsonPropSeparator = ",";

	private const string JsonNameValueSeparator = ":";

	private const string defaultCssFileHandler = "defaultcss.ashx";

	internal const string ClientThemingOptInParameter = "ClientThemed";

	private static readonly string HideFromNonIEConditionalCommentStart = "<!--[if {0}]>\n";

	private static readonly string HideFromNonIEConditionalCommentEnd = "<![endif]-->\n";

	private static readonly string ShowToNonIEConditionalCommentStart = "<!--[if {0}]><!-->\n";

	private static readonly string ShowToNonIEConditionalCommentEnd = "<!--<![endif]-->\n";

	internal static readonly string CoreV4CssFile = "corev4.css";

	private string m_alternateCssUrl;

	private string m_defaultUrl;

	private string m_primaryCssUrl;

	private bool? m_bUseAlternateUrl;

	private bool m_bOpenWeb = true;

	private SPWeb m_web;

	private string m_UIVersion;

	private CssRegistrationRecord[] pLinks;

	private bool m_versionIsSetByUser;

	private bool ShouldRenderAlternateCss
	{
		get
		{
			if (!string.IsNullOrEmpty(m_alternateCssUrl) && !"none".Equals(Context.Items["ThemeOverride"] as string, StringComparison.OrdinalIgnoreCase))
			{
				return !"none".Equals(Context.Request["ThemeOverride"], StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
	}

	public override int Version
	{
		get
		{
			if (m_versionIsSetByUser)
			{
				return base.Version;
			}
			if (m_web != null)
			{
				return m_web.UIVersion;
			}
			return SPControl.GetContextWeb(Context)?.UIVersion ?? 15;
		}
		set
		{
			m_versionIsSetByUser = true;
			base.Version = value;
			if (value >= 15)
			{
				UIVersion = ">=" + value.ToString(CultureInfo.InvariantCulture);
			}
			else
			{
				UIVersion = value.ToString(CultureInfo.InvariantCulture);
			}
		}
	}

	public string DefaultUrl
	{
		get
		{
			return m_defaultUrl;
		}
		set
		{
			m_defaultUrl = value;
		}
	}

	public bool? Alternate
	{
		get
		{
			return m_bUseAlternateUrl;
		}
		set
		{
			if (value.HasValue)
			{
				m_bUseAlternateUrl = (m_bOpenWeb = value.Value);
			}
		}
	}

	public string UIVersion
	{
		get
		{
			return m_UIVersion;
		}
		set
		{
			m_UIVersion = value;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		if (m_bOpenWeb)
		{
			m_web = SPControl.GetContextWeb(Context);
			if (m_web != null && !m_web.Exists)
			{
				m_bOpenWeb = false;
				m_web = null;
			}
		}
		SetDefaults();
		SetupDialogCSS();
		if (Page is DeltaPage deltaPage && DeltaPage.IsRenderingDelta(Page))
		{
			deltaPage.CssLink = this;
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		if (m_web != null && m_web.UIVersion <= 4)
		{
			SPPageContentManager.RegisterInlineStyle(Page, new HideImageBorderStyle(), "img");
		}
		if (m_web != null && !SPUtility.UIVersionsAreCompatible(m_web.UIVersion, UIVersion))
		{
			Visible = false;
		}
		if (ThemingUtils.UseClientSideTheming(m_web) && Page != null)
		{
			ScriptLink.Register(Page, "Theming.js", localizable: false);
			if (!(Page is DeltaPage) || !DeltaPage.IsRenderingDelta(Page))
			{
				SPPageContentManager.RegisterStartupScript(Page, typeof(CssLink), "ClientTheming", "window.SPThemeUtils && SPThemeUtils.ApplyCurrentTheme(true);");
			}
		}
	}

	private void RenderDefaultCssLinks(HtmlTextWriter output)
	{
		if (!string.IsNullOrEmpty(m_primaryCssUrl))
		{
			RenderSingleCssLink(output, m_primaryCssUrl);
		}
		if (!string.IsNullOrEmpty(m_defaultUrl))
		{
			RenderSingleCssLink(output, m_defaultUrl);
		}
		if (ShouldRenderAlternateCss)
		{
			RenderSingleCssLink(output, m_alternateCssUrl);
		}
	}

	internal CssRegistrationRecord[] GetPrimaryLinks()
	{
		if (pLinks == null)
		{
			CssRegistrationRecord[] references = new CssRegistrationRecord[3]
			{
				(!string.IsNullOrEmpty(m_primaryCssUrl)) ? new CssRegistrationRecord(this, m_primaryCssUrl) : null,
				(!string.IsNullOrEmpty(m_defaultUrl)) ? new CssRegistrationRecord(this, m_defaultUrl) : null,
				ShouldRenderAlternateCss ? new CssRegistrationRecord(this, m_alternateCssUrl) : null
			};
			CssRegistrationRecord.UpdateThemableReferences(SPContext.Current.Web, references);
			pLinks = references;
		}
		return pLinks;
	}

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

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter output)
	{
		using (SPControl.NewSPMonitoredScope("CSSLink Control Render"))
		{
			if (Context == null)
			{
				return;
			}
			if (SPContext.Current == null)
			{
				RenderDefaultCssLinks(output);
				RenderSingleCssLink(output, MakeLayoutsCssUrl("corev15.css", base.InDesign));
				RenderSingleCssLink(output, MakeLayoutsCssUrl("error.css", base.InDesign));
				RegisterContextCssReferences();
				return;
			}
			IEnumerator<CssRegistrationRecord> cssRefEnumerator = GetCssRefEnumerator();
			CssRegistrationRecord cssRegistrationRecord = null;
			bool flag = false;
			bool flag2 = false;
			do
			{
				flag2 = cssRefEnumerator.MoveNext();
				CssRegistrationRecord current = cssRefEnumerator.Current;
				if (!flag && (!flag2 || current.After != null))
				{
					CssRegistrationRecord[] primaryLinks = GetPrimaryLinks();
					CssRegistrationRecord[] array = primaryLinks;
					foreach (CssRegistrationRecord cssRegistrationRecord2 in array)
					{
						if (cssRegistrationRecord2 != null)
						{
							RenderSingleCssLink(output, cssRegistrationRecord2.ThemedCssReference, null, cssRegistrationRecord2);
						}
					}
					flag = true;
				}
				if (!flag2 || SPUtility.StsCompareStrings(current.CanonicalCssReference, m_primaryCssUrl))
				{
					continue;
				}
				if (current.bDelayLoad)
				{
					string text = JsonWriter.EscapeJScriptString(SPHttpUtility.UrlPathEncodeEx(current.ThemedCssReference, allowHashParameter: true));
					string cssReference = current.CssReference;
					cssReference = cssReference.Substring(cssReference.LastIndexOf('/') + 1);
					int num = cssReference.LastIndexOf('.');
					if (num > 0)
					{
						cssReference = cssReference.Substring(0, num);
					}
					string script = string.Format(CultureInfo.InvariantCulture, "RegisterOnDemandCss('{0}', '{1}');\n", new object[2]
					{
						JsonWriter.EscapeJScriptString(cssReference),
						text
					});
					ScriptManager.RegisterStartupScript(Page, GetType(), ClientID + "CSSRegistrationScript" + cssReference, script, addScriptTags: true);
					continue;
				}
				if (cssRegistrationRecord == null || !current.HasSameConditionalGroupAs(cssRegistrationRecord))
				{
					if (cssRegistrationRecord != null && !string.IsNullOrEmpty(cssRegistrationRecord.ConditionalExpression))
					{
						if (cssRegistrationRecord.RevealToNonIE)
						{
							output.Write(ShowToNonIEConditionalCommentEnd);
						}
						else
						{
							output.Write(HideFromNonIEConditionalCommentEnd);
						}
					}
					if (!string.IsNullOrEmpty(current.ConditionalExpression))
					{
						if (current.RevealToNonIE)
						{
							output.Write(string.Format(CultureInfo.InvariantCulture, ShowToNonIEConditionalCommentStart, new object[1] { current.ConditionalExpression }));
						}
						else
						{
							output.Write(string.Format(CultureInfo.InvariantCulture, HideFromNonIEConditionalCommentStart, new object[1] { current.ConditionalExpression }));
						}
					}
				}
				RenderSingleCssLink(output, current.ThemedCssReference, current.Id, current);
				cssRegistrationRecord = current;
			}
			while (flag2);
			if (cssRegistrationRecord != null && !string.IsNullOrEmpty(cssRegistrationRecord.ConditionalExpression))
			{
				if (cssRegistrationRecord.RevealToNonIE)
				{
					output.Write(ShowToNonIEConditionalCommentEnd);
				}
				else
				{
					output.Write(HideFromNonIEConditionalCommentEnd);
				}
			}
			if (ThemingUtils.UseClientSideTheming(m_web) && Page != null && ScriptManager.GetCurrent(Page) != null)
			{
				DeltaPage deltaPage = Page as DeltaPage;
				if (deltaPage == null || !DeltaPage.IsRenderingDelta(Page))
				{
					RenderStyleBlock(deltaPage, output, "body {opacity:0 !important}", "SPThemeHideForms");
				}
			}
		}
		RegisterContextCssReferences();
		if (m_web != null && SPUtility.IsCompatibilityLevel15Up)
		{
			string themedCssFolderUrl = SPUtility.GetThemedCssFolderUrl();
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Themed", themedCssFolderUrl != null);
			dictionary.Add("Override", themedCssFolderUrl != m_web.ThemedCssFolderUrl);
			Dictionary<string, object> properties = dictionary;
			SPReliabilityMonitorBase.WriteSuccessTag(6103833u, "Rendered CSSLink", null, default(Guid), SPLogType.Diagnostic, properties);
		}
	}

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
		if (page is DeltaPage { RenderDelta: not false } deltaPage)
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

	internal static void RenderSingleCssLinkFromCssRef(HtmlTextWriter output, SPWeb web, string cssRef, bool bInDesign)
	{
		RenderSingleCssLinkFromCssRef(output, web, cssRef, bInDesign, null);
	}

	internal static void RenderSingleCssLinkFromCssRef(HtmlTextWriter output, SPWeb web, string cssRef, bool bInDesign, string id)
	{
		string cssUrl = MakeCssUrl(web, cssRef, bInDesign);
		RenderSingleCssLink(output, cssUrl, id);
	}

	private static void RenderSingleCssLink(HtmlTextWriter output, string cssUrl)
	{
		RenderSingleCssLink(output, cssUrl, null);
	}

	private static void RenderSingleCssLink(HtmlTextWriter output, string cssUrl, string id)
	{
		RenderSingleCssLink(output, cssUrl, id, null);
	}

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
			output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncodeEx(cssUrl, allowHashParameter: true)));
			output.Write("\"");
			if (!string.Equals(cssUrl, cssUrl, StringComparison.OrdinalIgnoreCase))
			{
				output.Write(" data-original-href=\"");
				output.Write(SPHttpUtility.HtmlUrlAttributeEncode(SPHttpUtility.UrlPathEncode(cssUrl, allowHashParameter: false)));
				output.Write("\"");
			}
			output.Write("/>\n");
			List<string> contextCssReferences = GetContextCssReferences();
			contextCssReferences.Add(GetSerializedCssReference(cssUrl, cssUrl, id, rec));
		}
	}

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

	private void RegisterContextCssReferences()
	{
		if (!ThemingUtils.UseClientSideTheming(m_web))
		{
			return;
		}
		List<string> contextCssReferences = GetContextCssReferences();
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = true;
		stringBuilder.Append("window.SPThemeUtils && SPThemeUtils.RegisterCssReferences([");
		foreach (string item in contextCssReferences)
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
			stringBuilder.Append(item);
			stringBuilder.Append("}");
		}
		stringBuilder.AppendLine("]);");
		SPPageContentManager.RegisterClientScriptBlock(Page, GetType(), "CssLink_Registration", stringBuilder.ToString());
	}

	private static string GetSerializedCssReference(string cssUrl, string originalCssUrl, string id, CssRegistrationRecord rec)
	{
		return PropertyEncode("Url") + ":" + PropertyEncode(cssUrl) + "," + PropertyEncode("OriginalUrl") + ":" + PropertyEncode(originalCssUrl) + "," + PropertyEncode("Id") + ":" + PropertyEncode((!string.IsNullOrEmpty(id)) ? id : string.Empty) + "," + PropertyEncode("ConditionalExpression") + ":" + PropertyEncode((rec != null && !string.IsNullOrEmpty(rec.ConditionalExpression)) ? rec.ConditionalExpression : string.Empty) + "," + PropertyEncode("After") + ":" + PropertyEncode((rec != null && rec.After != null) ? rec.After.ToString() : string.Empty) + "," + PropertyEncode("RevealToNonIE") + ":" + PropertyEncode((rec != null) ? rec.RevealToNonIE.ToString().ToLowerInvariant() : string.Empty);
	}

	private static string PropertyEncode(string property)
	{
		return "\"" + SPHttpUtility.EcmaScriptStringLiteralEncode(property) + "\"";
	}

	internal static string MakeCssUrl(SPWeb web, string cssFile, bool bInDesign)
	{
		return MakeCssUrl(web, 0, cssFile, bInDesign);
	}

	internal static string MakeCssUrl(SPWeb web, int uiVersion, string cssFile, bool bInDesign)
	{
		string text = null;
		if (cssFile == "default")
		{
			if (SPUtility.ContextLayoutsFolder.EndsWith("_layouts", StringComparison.OrdinalIgnoreCase))
			{
				text = string.Empty;
				ULS.SendTraceTag(5309312u, ULSCat.msoulscat_WSS_WebControls, ULSTraceLevel.Medium, "_layouts/defaultcss.ashx does not exist therefore an empty string will be returned.");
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
			cssFile = NormalizeThemableCssFile(cssFile, web?.UIVersion ?? ((uiVersion > 0) ? uiVersion : 15));
			text = MakeLayoutsCssUrl(cssFile, bInDesign);
		}
		return text;
	}

	private static string NormalizeThemableCssFile(string cssFile, int webUIVersion)
	{
		if (webUIVersion < 4)
		{
			return cssFile;
		}
		if (webUIVersion == 4 && !SPUtility.IsCompatibilityLevel15Up)
		{
			switch (cssFile.ToLowerInvariant())
			{
			case "calendarv4.css":
			case "corev4.css":
			case "datepickerv4.css":
			case "discthread.css":
			case "forms.css":
			case "groupboard.css":
			case "help.css":
			case "layouts.css":
			case "mblrte.css":
			case "menu.css":
			case "minimalv4.css":
			case "mws.css":
			case "owsnocr.css":
			case "survey.css":
			case "themev4.css":
			case "wiki.css":
			case "wpeditmodev4.css":
				return "Themable/" + cssFile;
			}
		}
		return cssFile;
	}

	private static string MakeLayoutsCssUrl(string cssFile, bool bInDesign, bool bLocalizable)
	{
		return MakeLayoutsCssUrl(cssFile, bInDesign, bLocalizable, 0);
	}

	private static string MakeLayoutsCssUrl(string cssFile, bool bInDesign, bool bLocalizable, int desiredVersion)
	{
		string text = "styles/" + cssFile;
		if (bInDesign)
		{
			return SPUtility.MakeLayoutsUrl(text, null, bLocalizable);
		}
		return SPUtility.MakeBrowserCacheSafeLayoutsUrl(text, null, bLocalizable, desiredVersion);
	}

	private static string MakeLayoutsCssUrl(string cssFile, bool bInDesign)
	{
		return MakeLayoutsCssUrl(cssFile, bInDesign, bLocalizable: true);
	}

	private void SetDefaults()
	{
		if (Version == 4)
		{
			m_primaryCssUrl = MakeCssUrl(m_web, Version, CoreV4CssFile, base.InDesign);
		}
		if (m_web != null && m_bOpenWeb)
		{
			m_alternateCssUrl = m_web.AlternateCssUrl;
		}
		if (m_bUseAlternateUrl.HasValue && m_bUseAlternateUrl == true)
		{
			m_primaryCssUrl = null;
			m_defaultUrl = null;
		}
	}

	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	private void SetupDialogCSS()
	{
		if (SPContext.Current == null || !SPContext.Current.IsPopUI)
		{
			return;
		}
		string text = "ms-dialog";
		SPRibbon current = SPRibbon.GetCurrent(Page);
		if (current == null || !current.CommandUIVisible || !current.Visible)
		{
			text += " ms-dialog-nr";
		}
		SPHtmlTag sPHtmlTag = SPUtility.GetSPHtmlTag(Page);
		if (sPHtmlTag != null)
		{
			if (string.IsNullOrEmpty(sPHtmlTag.Attributes["class"]))
			{
				sPHtmlTag.Attributes["class"] = text;
			}
			else
			{
				System.Web.UI.AttributeCollection attributes;
				(attributes = sPHtmlTag.Attributes)["class"] = attributes["class"] + " " + text;
			}
		}
		else
		{
			SPUtility.ModifyHtmlTagAttribute("html", "class", text, Page);
		}
		string cssFile = "dlgframe.css";
		CssRegistration.Register(this, MakeLayoutsCssUrl(cssFile, base.InDesign, bLocalizable: false));
	}
}
