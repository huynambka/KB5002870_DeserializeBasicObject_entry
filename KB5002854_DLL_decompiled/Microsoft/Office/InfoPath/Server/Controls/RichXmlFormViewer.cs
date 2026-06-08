using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class RichXmlFormViewer : Control
{
	internal enum Status
	{
		Disabled,
		Editing
	}

	private Status _status;

	private string _xmlLocation;

	private string _xsnLocation;

	private string _saveLocation;

	private string _sourceLocation;

	public RichXmlFormViewer()
	{
		_status = Status.Disabled;
	}

	internal void EnableEditing(string xmlLocation, string xsnLocation, string saveLocation, string sourceLocation)
	{
		_xmlLocation = xmlLocation;
		_xsnLocation = xsnLocation;
		_saveLocation = saveLocation;
		_sourceLocation = sourceLocation;
		_status = Status.Editing;
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		HtmlHead header = Page.Header;
		if (header != null)
		{
			ScriptIncludes.Initialize(header);
		}
	}

	protected override void OnPreRender(EventArgs e)
	{
		base.OnPreRender(e);
		CultureUtils.SetCultureForRequest(HttpContext.Current);
		SPSite site = SiteAndWebCache.Fetch().EnsureRequestSite();
		ScriptIncludes.RenderMinimalIncludes(Page, null, site, renderCssLinks: false);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		if (Context.Request.Form["DetectInfoPath"] == "1")
		{
			return;
		}
		using (new GlobalStorageContext("FormControl"))
		{
			if (_status == Status.Editing)
			{
				Browser.DetectBrowserAndVersion(Context, 0, out var browser, out var majorVersion);
				writer.AddAttribute("id", "FormControl");
				writer.AddAttribute("style", "width:100%;");
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
				writer.RenderBeginTag(HtmlTextWriterTag.Head);
				WriteCssReference(writer, UrlManager.GetFilePath(LocalizedServerFile.MainStyles));
				writer.RenderEndTag();
				UserAgentInfo.Render(Page, browser, majorVersion);
				writer.RenderBeginTag(HtmlTextWriterTag.Script);
				ErrorPageRenderer rendererForScriptDisplayedMessage = ErrorPageRenderer.GetRendererForScriptDisplayedMessage(Context);
				rendererForScriptDisplayedMessage.IsFormServerHosted = true;
				rendererForScriptDisplayedMessage.RenderResult(writer, null, null);
				writer.RenderEndTag();
				Page.ClientScript.RegisterStartupScript(typeof(RichXmlFormViewer), "RichClientDetector", BuildDetectionScript(browser));
				WriteHiddenField(writer, "DetectInfoPath", "");
				Dialog.Render(writer, "FormControl", browser.RenderType);
				ScriptIncludes.RenderNoScript(writer, isPrintView: false);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
		}
	}

	internal static void WriteCssReference(HtmlTextWriter writer, string fileUrl)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Rel, "stylesheet");
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
		writer.AddAttribute(HtmlTextWriterAttribute.Href, fileUrl);
		writer.RenderBeginTag(HtmlTextWriterTag.Link);
		writer.RenderEndTag();
	}

	internal static void WriteHiddenField(HtmlTextWriter writer, string fieldId, string value)
	{
		writer.Indent = 0;
		writer.Write("\n");
		writer.AddAttribute(HtmlTextWriterAttribute.Value, value);
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "hidden");
		writer.AddAttribute(HtmlTextWriterAttribute.Id, fieldId);
		writer.AddAttribute(HtmlTextWriterAttribute.Name, fieldId);
		writer.RenderBeginTag(HtmlTextWriterTag.Input);
		writer.RenderEndTag();
	}

	private string CreateRedirectParameter()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		try
		{
			if (!string.IsNullOrEmpty(_sourceLocation))
			{
				SPSite contextSite = SiteAndWebCache.Fetch().EnsureRequestSite(InfoPathResourceManager.Ids.ErrorRequestSiteMissing);
				SPSite val = new SPSite(_sourceLocation);
				try
				{
					if (SiteAndWebCache.VerifyCrossSiteCollection(contextSite, val))
					{
						return _sourceLocation;
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			ULS.SendTraceTag(1831875692u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, "Using the redirect from the XML/XSN instead of the source because the source parameter was a cross site source or the source parameter does not exist");
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(1831875693u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, ex.Message);
		}
		catch (FileNotFoundException ex2)
		{
			ULS.SendTraceTag(1831875694u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Monitorable, ex2.Message);
		}
		return string.Empty;
	}

	private static string GetAbsoluteTruncatedLocation(string location, string extension)
	{
		int num = 0;
		string text = location.ToUpperInvariant();
		if (text.EndsWith(extension, StringComparison.CurrentCultureIgnoreCase))
		{
			num = text.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
			if (num > 0)
			{
				return text.Substring(0, num);
			}
		}
		return string.Empty;
	}

	private string BuildDetectionScript(Browser browser)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<script language=\"javascript\" type=\"text/javascript\"><!--\r\nfunction InfoPathOnLoad() {\n\tif (LoadedScriptFiles.DetectAllScriptsLoaded != null && LoadedScriptFiles.DetectAllScriptsLoaded(false, '");
		stringBuilder.Append("FormControl");
		stringBuilder.Append("'))\n\t\tRichClientDetector.OpenInInfoPath('");
		stringBuilder.Append("FormControl");
		stringBuilder.Append("', \"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_xmlLocation));
		stringBuilder.Append("\",\"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_xsnLocation));
		stringBuilder.Append("\",\"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(_saveLocation));
		stringBuilder.Append("\",\"");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(CreateRedirectParameter()));
		stringBuilder.Append("\");\n\telse {\n\t\tvar el=document.getElementById(\"");
		stringBuilder.Append("__DialogTable");
		stringBuilder.Append("\"); el.style.display=\"block\"; el.innerHTML=\"<span class='ErrorLargeText'>");
		stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.MissingScriptFilesError)));
		stringBuilder.Append("</span>\"; }\n}\n");
		if (browser.RootBrowserType == BrowserType.Safari)
		{
			stringBuilder.Append("var funcFullPagePostBack = function() {\n\tdocument.forms['");
			stringBuilder.Append(SPHttpUtility.EcmaScriptStringLiteralEncode(Page.Form.ClientID));
			stringBuilder.Append("'].submit();\n}");
		}
		else
		{
			stringBuilder.Append("var funcFullPagePostBack = function() {\n\t");
			stringBuilder.Append(Page.ClientScript.GetPostBackEventReference(this, ""));
			stringBuilder.Append(";\n}");
		}
		stringBuilder.Append("\nwindow.onload = InfoPathOnLoad;\r\n");
		stringBuilder.Append("//--></script>");
		return stringBuilder.ToString();
	}
}
