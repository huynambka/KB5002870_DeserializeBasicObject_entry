using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages;

internal class SmartControl
{
	internal static bool GetIE50UpRender(WebPartManager wpm)
	{
		if (wpm is SPWebPartManager)
		{
			return ((SPWebPartManager)wpm).IE50UpRender;
		}
		return SPWebPartManager.IsIE50UpRender(HttpContext.Current);
	}

	internal static bool GetDownLevelRender(WebPartManager wpm)
	{
		if (wpm is SPWebPartManager)
		{
			return ((SPWebPartManager)wpm).DownLevelRender;
		}
		return SPWebPartManager.IsDownLevelRender(HttpContext.Current);
	}

	internal static BrowserType GetBrowserType(WebPartManager wpm)
	{
		if (wpm is SPWebPartManager)
		{
			return ((SPWebPartManager)wpm).BrowserType;
		}
		return Utility.GetBrowserType(HttpContext.Current);
	}

	internal static void RenderBeginTable(HtmlTextWriter writer, string cssClass, string border)
	{
		AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Class, SPHttpUtility.HtmlEncode(cssClass), needsEncoding: false);
		if (!SPUtility.IsCompatibilityLevel15Up)
		{
			AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Border, border);
			AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Cellpadding, "0");
			AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Cellspacing, "0");
			AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Width, "100%");
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Table);
	}

	internal static void RenderTitle(WebPartManager wpp, HtmlTextWriter writer, string titleEncoded, string captionEncoded, string qualifier)
	{
		BrowserType browserType = GetBrowserType(wpp);
		if (browserType != BrowserType.Type3)
		{
			writer.RenderBeginTag(HtmlTextWriterTag.Nobr);
		}
		else
		{
			writer.Write("&nbsp;");
		}
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		writer.Write(SPHttpUtility.NoEncode(titleEncoded));
		writer.RenderEndTag();
		writer.AddAttribute(HtmlTextWriterAttribute.Id, "WebPartCaption" + qualifier, fEncode: false);
		writer.RenderBeginTag(HtmlTextWriterTag.Span);
		if (captionEncoded != null && captionEncoded.Length > 0)
		{
			writer.Write(" - " + SPHttpUtility.NoEncode(captionEncoded));
		}
		writer.RenderEndTag();
		if (browserType != BrowserType.Type3)
		{
			writer.RenderEndTag();
		}
	}

	internal static void RenderDisplayNone(HtmlTextWriter writer, bool renderDisplayNone)
	{
		if (renderDisplayNone)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Style, "display:none", fEncode: false);
		}
	}

	internal static void RenderTabStop(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", fEncode: false);
	}

	internal static void AddAttributeIfNecessary(HtmlTextWriter writer, HtmlTextWriterAttribute attribute, string val)
	{
		AddAttributeIfNecessary(writer, attribute, val, needsEncoding: true);
	}

	internal static void AddAttributeIfNecessary(HtmlTextWriter writer, HtmlTextWriterAttribute attribute, string val, bool needsEncoding)
	{
		if (val != null)
		{
			if (!needsEncoding)
			{
				writer.AddAttribute(attribute, val, fEncode: false);
			}
			else
			{
				writer.AddAttribute(attribute, val);
			}
		}
	}

	internal static void RenderAccessKey(HtmlTextWriter writer)
	{
		writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, "W", fEncode: false);
	}
}
