using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Controls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class ScriptIncludes : ISolutionComponent, IBinarySerializable
{
	internal enum ScriptFile
	{
		Core,
		NumberOfFiles
	}

	private const string StartXhtmlCommentedScript = "\n<script type=\"text/javascript\"><!--\r\n";

	private const string EndXhtmlCommentedScript = "\r\n//--></script>";

	private BitArray _filesUsed;

	private List<int> _culturesUsed;

	private bool _currentCultureUsed;

	private List<string> _fixedScriptReferences;

	private static readonly string[] FileObjectNameMap = BuildObjectNameMap();

	private static readonly ServerFile[] FileServerFileMap = BuildServerFileMap();

	private BitArray FilesUsed => _filesUsed;

	private List<int> CulturesUsed => _culturesUsed;

	private bool CurrentCultureUsed => _currentCultureUsed;

	private List<string> FixedScriptReferences => _fixedScriptReferences;

	private static string[] BuildObjectNameMap()
	{
		string[] array = new string[1];
		return new string[1] { "Core" };
	}

	private static ServerFile[] BuildServerFileMap()
	{
		return new ServerFile[1] { ServerFile.CoreScript };
	}

	internal ScriptIncludes()
	{
		_filesUsed = new BitArray(1);
		_culturesUsed = new List<int>();
		_currentCultureUsed = true;
		_fixedScriptReferences = new List<string>();
	}

	void ISolutionComponent.Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteBitArray(_filesUsed);
		writer.WriteList(_culturesUsed);
		writer.Write(_currentCultureUsed);
		writer.WriteList(_fixedScriptReferences);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		_filesUsed = reader.ReadBitArray();
		reader.ReadList(_culturesUsed);
		_currentCultureUsed = reader.ReadBoolean();
		reader.ReadList(_fixedScriptReferences);
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}

	internal void AddFileReference(ScriptFile scriptFile)
	{
		_filesUsed[(int)scriptFile] = true;
	}

	internal void AddFixedReference(string filename)
	{
		if (!_fixedScriptReferences.Contains(filename))
		{
			_fixedScriptReferences.Add(filename);
		}
	}

	internal void AddCultureReference(int lcid)
	{
		if (!_culturesUsed.Contains(lcid))
		{
			_culturesUsed.Add(lcid);
		}
	}

	internal void AddCurrentCultureReference()
	{
		_currentCultureUsed = true;
	}

	internal static void Render(Page page, Control ctrl, Document document, bool renderCssLinks, bool ribbonEnabled, bool isDisplayMode)
	{
		ScriptIncludes scriptIncludes = document.CurrentView.ScriptIncludes;
		bool renderedCSSLink = false;
		RenderPre14CompatibilityModeIncludesIfNeeded(page, document.ContextSite);
		foreach (int item in scriptIncludes.CulturesUsed)
		{
			RenderCultureInfoInclude(page, item);
		}
		if (scriptIncludes.CurrentCultureUsed)
		{
			int lCID = CultureInfo.CurrentCulture.LCID;
			if (!scriptIncludes.CulturesUsed.Contains(lCID))
			{
				RenderCultureInfoInclude(page, lCID);
			}
		}
		for (int i = 0; i < 1; i++)
		{
			if (scriptIncludes.FilesUsed[i])
			{
				RenderInclude(page, (ScriptFile)i);
			}
		}
		if (document.CurrentView.RequiresRichTextScript && document.Browser.RootBrowserType == BrowserType.IE && renderCssLinks)
		{
			RenderRichTextCssIncludes(ctrl, document, ribbonEnabled, isDisplayMode, ref renderedCSSLink);
		}
		if (document.CurrentView.RequiresCustomControlsCSS && renderCssLinks && !renderedCSSLink)
		{
			RenderCustomControlsCssIncludes(ctrl, document);
		}
		if (document.Browser.RenderType == RenderType.Strict && renderCssLinks)
		{
			RenderWssCoreCssInclude(ctrl);
		}
		RenderScriptLoadedForUnusedIncludes(ctrl, scriptIncludes);
		RenderFixedIncludes(page, scriptIncludes, isDisplayMode);
		RenderLocalizedIncludes(page);
		RenderViewSpecificInclude(page, document);
		RenderPost14CompatibilityModeIncludesIfNeeded(page, document.ContextSite);
	}

	internal static void RenderCssLinksToHeader(Control ctrl, Document document, bool ribbonEnabled, bool isDisplayMode)
	{
		if (document != null)
		{
			bool flag = false;
			CssRegistration.Register(ctrl, UrlManager.GetConverterGeneratedFilePath(ConverterGeneratedFile.ViewStyles, document));
			if (document.CurrentView.RequiresRichTextScript && document.Browser.RootBrowserType == BrowserType.IE)
			{
				if (document.CurrentView.RichTextLCID == 0)
				{
					InitLayoutsLCID(document);
				}
				string text = "/" + SPUtility.ContextLayoutsFolder + "/" + document.CurrentView.RichTextLCID;
				if (!isDisplayMode)
				{
					if (document.Browser.RenderType == RenderType.Quirks || document.CurrentView.HasBasicRichText || !ribbonEnabled)
					{
						CssRegistration.Register(ctrl, "forms.css");
						flag = true;
					}
					CssRegistration.Register(ctrl, text + "/styles/menu.css");
				}
			}
			if (document.CurrentView.RequiresCustomControlsCSS && !flag)
			{
				if (document.CurrentView.RichTextLCID == 0)
				{
					InitLayoutsLCID(document);
				}
				_ = "/" + SPUtility.ContextLayoutsFolder + "/" + document.CurrentView.RichTextLCID;
				CssRegistration.Register(ctrl, "forms.css");
			}
		}
		CssRegistration.Register(ctrl, UrlManager.GetFilePath(LocalizedServerFile.MainStyles));
		if (document != null && document.Browser.RenderType == RenderType.Strict)
		{
			RenderWssCoreCssInclude(ctrl);
		}
	}

	internal static void Initialize(HtmlHead headControl)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		bool flag = false;
		bool flag2 = false;
		foreach (Control control in headControl.Controls)
		{
			if (control is CssLink)
			{
				flag = true;
				if (flag2)
				{
					break;
				}
			}
			if (control is ScriptLink)
			{
				flag2 = true;
				if (flag)
				{
					break;
				}
			}
		}
		if (!flag)
		{
			headControl.Controls.Add((Control)new CssLink());
		}
		if (!flag2)
		{
			headControl.Controls.Add((Control)new ScriptLink());
		}
	}

	internal static void RegisterScriptLinks(Control ctrl, Page page, Document document, bool ribbonEnabled, bool isList)
	{
		SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
		bool flag = val != null && val.CompatibilityLevel == 14;
		RegisterInitJs(page);
		if (document != null && document.CurrentView.RequiresRichTextScript && document.Browser.RootBrowserType == BrowserType.IE)
		{
			if (document.CurrentView.RichTextLCID == 0)
			{
				InitLayoutsLCID(document);
			}
			SPPageContentManager.RegisterScriptFile(page, "ie55up.js", flag);
			if (val.CompatibilityLevel < 15)
			{
				SPPageContentManager.RegisterScriptFile(page, "msstring.js", true);
			}
			RegisterInitJs(page);
			if (val.CompatibilityLevel >= 15)
			{
				SPPageContentManager.RegisterScriptFile(page, "strings.js", true);
			}
			SPPageContentManager.RegisterScriptFile(page, "form.js", flag);
			if (!isList && (document.Browser.RenderType == RenderType.Quirks || !ribbonEnabled))
			{
				SPPageContentManager.RegisterScriptFile(page, "ows.js", flag);
			}
		}
		if (document != null && document.CurrentView.RequiresCustomControlsCSS)
		{
			ScriptLink.RegisterOnDemand(ctrl, page, "core.js", flag);
			SPPageContentManager.RegisterScriptFile(page, "entityeditor.js", false);
		}
	}

	internal static void RegisterWebPartMinimalScriptLinks(Page page)
	{
		SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
		bool flag = val != null && val.CompatibilityLevel == 14;
		ScriptLink.Register(page, "ie55up.js", flag);
	}

	private static void RenderRichTextCssIncludes(Control ctrl, Document document, bool ribbonEnabled, bool isDisplayMode, ref bool renderedCSSLink)
	{
		if (document.CurrentView.RichTextLCID == 0)
		{
			InitLayoutsLCID(document);
		}
		string text = "/" + SPUtility.ContextLayoutsFolder + "/" + document.CurrentView.RichTextLCID;
		if (!isDisplayMode)
		{
			if (document.Browser.RenderType == RenderType.Quirks || document.CurrentView.HasBasicRichText || !ribbonEnabled)
			{
				CssRegistration.Register(ctrl, "forms.css");
				renderedCSSLink = true;
			}
			CssRegistration.Register(ctrl, text + "/styles/menu.css");
		}
	}

	private static void RenderCustomControlsCssIncludes(Control ctrl, Document document)
	{
		if (document.CurrentView.RichTextLCID == 0)
		{
			InitLayoutsLCID(document);
		}
		CssRegistration.Register(ctrl, "forms.css");
	}

	private static void RenderWssCoreCssInclude(Control ctrl)
	{
		SPWeb val = SiteAndWebCache.Fetch().EnsureRequestWeb();
		if (val.UIVersion == 4)
		{
			CssRegistration.Register(ctrl, "corev4.css");
		}
		else
		{
			CssRegistration.Register(ctrl, "Themable/corev15.css");
		}
	}

	internal static void InitLayoutsLCID(Document document)
	{
		CultureUtils.SetCultureForRequest(HttpContext.Current);
		document.CurrentView.RichTextLCID = CultureInfo.CurrentUICulture.LCID;
	}

	internal static void RenderMinimalIncludes(Page page, Control ctrl, SPSite site, bool renderCssLinks)
	{
		RegisterInitJs(page);
		RenderPre14CompatibilityModeIncludesIfNeeded(page, site);
		RenderInclude(page, ScriptFile.Core);
		RenderLocalizedIncludes(page);
		RenderPost14CompatibilityModeIncludesIfNeeded(page, site);
		if (renderCssLinks && ctrl != null)
		{
			RenderWssCoreCssInclude(ctrl);
		}
	}

	private static void RenderPre14CompatibilityModeIncludesIfNeeded(Page page, SPSite site)
	{
		if (site != null && site.CompatibilityLevel == 14)
		{
			SPPageContentManager.RegisterScriptFile(page, UrlManager.GetFilePath(ServerFile.Core14PreScript), false);
		}
	}

	private static void RenderPost14CompatibilityModeIncludesIfNeeded(Page page, SPSite site)
	{
		if (site != null && site.CompatibilityLevel == 14)
		{
			SPPageContentManager.RegisterScriptFile(page, UrlManager.GetFilePath(ServerFile.Core14PostScript), false);
		}
	}

	private static void RegisterInitJs(Page page)
	{
		SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
		bool flag = val != null && val.CompatibilityLevel == 14;
		SPPageContentManager.RegisterScriptFile(page, "init.js", flag);
	}

	internal static void RenderNoScript(HtmlTextWriter writer, bool isPrintView)
	{
		writer.RenderBeginTag(HtmlTextWriterTag.Noscript);
		writer.AddStyleAttribute(HtmlTextWriterStyle.Position, "absolute");
		writer.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
		writer.AddStyleAttribute(HtmlTextWriterStyle.Top, "0");
		writer.AddStyleAttribute(HtmlTextWriterStyle.Left, "0");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
		writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, "#FFFFFF");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "447px");
		writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "196px");
		writer.AddStyleAttribute(HtmlTextWriterStyle.Margin, "75px");
		writer.AddStyleAttribute(HtmlTextWriterStyle.BackgroundColor, "#FFFFFF");
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
		writer.RenderBeginTag(HtmlTextWriterTag.Tr);
		writer.RenderBeginTag(HtmlTextWriterTag.Td);
		writer.AddAttribute(HtmlTextWriterAttribute.Class, "FinalMessageDialog");
		writer.RenderBeginTag(HtmlTextWriterTag.Div);
		writer.Write(SPHttpUtility.HtmlEncode((!isPrintView) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlFormNoScript) : InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.XmlFormNoScriptPrintView)));
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	internal static string CreateScriptBlock(string scriptBlock)
	{
		return "\n<script type=\"text/javascript\"><!--\r\n" + scriptBlock + "\r\n//--></script>";
	}

	private static void RenderScriptLoadedForUnusedIncludes(Control ctrl, ScriptIncludes scriptIncludes)
	{
		string format = "LoadedScriptFiles.bool{0}Loaded = true;";
		StringBuilder stringBuilder = new StringBuilder();
		if (!scriptIncludes.FilesUsed[0])
		{
			stringBuilder.AppendFormat(format, GetFileObjectName(ScriptFile.Core));
		}
		if (stringBuilder.Length > 0)
		{
			SPPageContentManager.RegisterStartupScript(ctrl, typeof(XmlFormView), "_InfoPathLoadedScript", stringBuilder.ToString());
		}
	}

	private static void RenderFixedIncludes(Page page, ScriptIncludes scriptIncludes, bool isDisplayMode)
	{
		foreach (string fixedScriptReference in scriptIncludes.FixedScriptReferences)
		{
			if (string.Equals(fixedScriptReference, "DatePicker.js", StringComparison.OrdinalIgnoreCase) && !isDisplayMode)
			{
				SPPageContentManager.RegisterScriptFile(page, SPUtility.MakeBrowserCacheSafeLayoutsUrl("DatePicker.js", false), false);
			}
		}
	}

	private static void RenderLocalizedIncludes(Page page)
	{
		SPPageContentManager.RegisterScriptFile(page, UrlManager.GetFilePath(LocalizedServerFile.ResourcesScript), false);
	}

	[Conditional("DEBUG")]
	private static void RenderDebugScriptInclude(Page page)
	{
	}

	private static void RenderViewSpecificInclude(Page page, Document document)
	{
		SPPageContentManager.RegisterScriptFile(page, UrlManager.GetConverterGeneratedFilePath(ConverterGeneratedFile.ViewScript, document), false, true, "javascript", (string)null);
	}

	private static void RenderInclude(Page page, ScriptFile scriptFile)
	{
		SPPageContentManager.RegisterScriptFile(page, UrlManager.GetFilePath(GetFile(scriptFile)), false);
	}

	private static void RenderCultureInfoInclude(Page page, int lcid)
	{
		SPPageContentManager.RegisterScriptFile(page, UrlManager.GetCultureInfoFilePath(lcid), false);
	}

	internal static ServerFile GetFile(ScriptFile scriptFile)
	{
		return FileServerFileMap[(int)scriptFile];
	}

	private static string GetFileObjectName(ScriptFile scriptFile)
	{
		return FileObjectNameMap[(int)scriptFile];
	}
}
