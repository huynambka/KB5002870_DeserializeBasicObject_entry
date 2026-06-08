using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls.WebParts;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002EDD RID: 11997
	internal class SmartControl
	{
		// Token: 0x0601D020 RID: 118816 RVA: 0x009EDA2E File Offset: 0x009EBC2E
		internal static bool GetIE50UpRender(WebPartManager wpm)
		{
			if (wpm is SPWebPartManager)
			{
				return ((SPWebPartManager)wpm).IE50UpRender;
			}
			return SPWebPartManager.IsIE50UpRender(HttpContext.Current);
		}

		// Token: 0x0601D021 RID: 118817 RVA: 0x009EDA4E File Offset: 0x009EBC4E
		internal static bool GetDownLevelRender(WebPartManager wpm)
		{
			if (wpm is SPWebPartManager)
			{
				return ((SPWebPartManager)wpm).DownLevelRender;
			}
			return SPWebPartManager.IsDownLevelRender(HttpContext.Current);
		}

		// Token: 0x0601D022 RID: 118818 RVA: 0x009EDA6E File Offset: 0x009EBC6E
		internal static BrowserType GetBrowserType(WebPartManager wpm)
		{
			if (wpm is SPWebPartManager)
			{
				return ((SPWebPartManager)wpm).BrowserType;
			}
			return Utility.GetBrowserType(HttpContext.Current);
		}

		// Token: 0x0601D023 RID: 118819 RVA: 0x009EDA90 File Offset: 0x009EBC90
		internal static void RenderBeginTable(HtmlTextWriter writer, string cssClass, string border)
		{
			SmartControl.AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Class, SPHttpUtility.HtmlEncode(cssClass), false);
			if (!SPUtility.IsCompatibilityLevel15Up)
			{
				SmartControl.AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Border, border);
				SmartControl.AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Cellpadding, "0");
				SmartControl.AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Cellspacing, "0");
				SmartControl.AddAttributeIfNecessary(writer, HtmlTextWriterAttribute.Width, "100%");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
		}

		// Token: 0x0601D024 RID: 118820 RVA: 0x009EDAE8 File Offset: 0x009EBCE8
		internal static void RenderTitle(WebPartManager wpp, HtmlTextWriter writer, string titleEncoded, string captionEncoded, string qualifier)
		{
			BrowserType browserType = SmartControl.GetBrowserType(wpp);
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
			writer.AddAttribute(HtmlTextWriterAttribute.Id, "WebPartCaption" + qualifier, false);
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

		// Token: 0x0601D025 RID: 118821 RVA: 0x009EDB7E File Offset: 0x009EBD7E
		internal static void RenderDisplayNone(HtmlTextWriter writer, bool renderDisplayNone)
		{
			if (renderDisplayNone)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Style, "display:none", false);
			}
		}

		// Token: 0x0601D026 RID: 118822 RVA: 0x009EDB91 File Offset: 0x009EBD91
		internal static void RenderTabStop(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Tabindex, "0", false);
		}

		// Token: 0x0601D027 RID: 118823 RVA: 0x009EDBA1 File Offset: 0x009EBDA1
		internal static void AddAttributeIfNecessary(HtmlTextWriter writer, HtmlTextWriterAttribute attribute, string val)
		{
			SmartControl.AddAttributeIfNecessary(writer, attribute, val, true);
		}

		// Token: 0x0601D028 RID: 118824 RVA: 0x009EDBAC File Offset: 0x009EBDAC
		internal static void AddAttributeIfNecessary(HtmlTextWriter writer, HtmlTextWriterAttribute attribute, string val, bool needsEncoding)
		{
			if (val != null)
			{
				if (!needsEncoding)
				{
					writer.AddAttribute(attribute, val, false);
					return;
				}
				writer.AddAttribute(attribute, val);
			}
		}

		// Token: 0x0601D029 RID: 118825 RVA: 0x009EDBC6 File Offset: 0x009EBDC6
		internal static void RenderAccessKey(HtmlTextWriter writer)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, "W", false);
		}
	}
}
