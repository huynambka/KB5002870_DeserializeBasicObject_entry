using System;
using System.Web.UI;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.ApplicationPages;

public class PreloadClassicPage : UnsecuredLayoutsPageBase
{
	private static readonly Guid classicKillSwitch = new Guid("fd344343-3a71-470a-8a69-546a1300bd77");

	private static readonly string[] classicScriptFiles = new string[11]
	{
		"init.js", "blank.js", "start.js", "core.js", "theming.js", "msajaxbundle.js", "SP.js", "SP.Runtime.js", "SP.Core.js", "SP.Init.js",
		"mQuery.js"
	};

	private static readonly string[] classicLocalizedScriptFiles = new string[2] { "initstrings.js", "strings.js" };

	private static readonly string[] classicCssFiles = new string[1] { "corev15.css" };

	protected override void OnPreRender(EventArgs e)
	{
		SetFrameOptionsHeader();
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
	}

	protected override void Render(HtmlTextWriter writer)
	{
		writer.Write("<!DOCTYPE html>");
		if (((UnsecuredLayoutsPageBase)this).Web.RegionalSettings.IsUIRightToLeft)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Dir, "rtl");
		}
		writer.RenderBeginTag("html");
		writer.RenderBeginTag("head");
		writer.RenderBeginTag("title");
		writer.RenderEndTag();
		writer.RenderEndTag();
		writer.RenderBeginTag("body");
		if (!SPKillSwitch.IsActivated(classicKillSwitch, "12/5/2016", "Preload_Classic"))
		{
			PreloadClassicScripts(writer);
			PreloadClassicCss(writer);
		}
		writer.RenderEndTag();
		writer.RenderEndTag();
	}

	private static void RenderScript(string src, HtmlTextWriter writer)
	{
		if (!string.IsNullOrEmpty(src))
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, src);
			writer.RenderBeginTag(HtmlTextWriterTag.Script);
			writer.RenderEndTag();
		}
	}

	private static void RenderCssLink(string src, HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Rel, "stylesheet");
		writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
		writer.AddAttribute(HtmlTextWriterAttribute.Src, src);
		writer.RenderBeginTag(HtmlTextWriterTag.Link);
		writer.RenderEndTag();
	}

	private void PreloadClassicScripts(HtmlTextWriter writer)
	{
		string[] array = classicScriptFiles;
		foreach (string text in array)
		{
			string scriptUrl = ScriptLink.GetScriptUrl(((Control)(object)this).Page, text, false);
			RenderScript(scriptUrl, writer);
		}
		string[] array2 = classicLocalizedScriptFiles;
		foreach (string text2 in array2)
		{
			string scriptUrl2 = ScriptLink.GetScriptUrl(((Control)(object)this).Page, text2, true);
			RenderScript(scriptUrl2, writer);
		}
	}

	private void PreloadClassicCss(HtmlTextWriter writer)
	{
		string[] array = classicCssFiles;
		foreach (string text in array)
		{
			string src = CssLink.MakeCssUrl(((UnsecuredLayoutsPageBase)this).Web, 0, text, false);
			RenderCssLink(src, writer);
		}
	}

	private void SetFrameOptionsHeader()
	{
		if (((Page)this).Response.Headers["X-FRAME-OPTIONS"] == null)
		{
			((Page)this).Response.AddHeader("X-FRAME-OPTIONS", "SAMEORIGIN");
		}
	}
}
