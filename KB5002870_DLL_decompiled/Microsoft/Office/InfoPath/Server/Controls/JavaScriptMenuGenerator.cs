using System.Globalization;
using System.Web.UI.WebControls;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal sealed class JavaScriptMenuGenerator : WebControl
{
	internal enum RenderStyle
	{
		Repeating = 1,
		RepeatingTable,
		Optional,
		RichText,
		FileAttachment,
		Choice
	}

	private JavaScriptMenuGenerator()
	{
	}

	internal static void RenderClientSnippetContent(ScriptWriter writer, IRenderContext renderContext, RenderStyle renderStyle, int paddingTop, int paddingLeft, Direction direction, int tabIndex)
	{
		bool flag = ((direction != Direction.Inherit) ? (direction == Direction.RTL) : (renderContext.CurrentView.ViewControl.Direction == Direction.RTL));
		int num;
		int num2;
		if (renderStyle == RenderStyle.RepeatingTable)
		{
			num = 0;
			num2 = ((!flag) ? (-19) : 0);
		}
		else
		{
			num = -1 * paddingTop - 1;
			num2 = (flag ? 1 : (-1 * paddingLeft - 19));
		}
		int value;
		int num3;
		if (renderContext.Browser.RootBrowserType == BrowserType.IE)
		{
			value = 1;
			num3 = ((!flag) ? 18 : 0);
		}
		else
		{
			value = num + 1;
			num3 = num2;
			if (!flag)
			{
				num3 += 18;
			}
		}
		writer.WriteStartArray();
		writer.WriteValue(value);
		string text = "left";
		if (flag)
		{
			text = "right";
		}
		writer.WriteValue(text + ":" + num3 + "px;");
		writer.WriteValue(num);
		writer.WriteValue(num2);
		writer.WriteValue(tabIndex);
		writer.WriteEndArray();
	}

	internal static void Render(HtmlTemplateWriter writer, Browser browser, RenderStyle renderStyle)
	{
		ServerFile file = renderStyle switch
		{
			RenderStyle.Optional => ServerFile.SelectedOptionalWidgetGray24Image, 
			RenderStyle.RichText => ServerFile.SelectedRichTextWidgetGray24Image, 
			RenderStyle.FileAttachment => ServerFile.SelectedFileAttachmentWidgetGray24Image, 
			RenderStyle.Choice => ServerFile.xReplaceUnselected, 
			_ => ServerFile.SelectedWidgetGray24Image, 
		};
		if (browser.RootBrowserType == BrowserType.IE)
		{
			if (renderStyle != RenderStyle.RichText)
			{
				writer.WriteStartElement(HtmlElement.Div);
				writer.WriteAttribute(HtmlAttribute.Style, "z-index:50;position:absolute;" + browser.WordWrap + ":normal;" + browser.LayoutGridMode + ":none");
				writer.WriteStartElement(HtmlElement.Span);
				writer.WriteStartAttribute(HtmlAttribute.Id);
				writer.WriteSpecialAttributeValue(102);
				writer.WriteAttributeValue("_Widget");
				writer.WriteEndAttribute();
				writer.WriteAttribute(HtmlAttribute.OnClick, "Util.StopEventProprogation(event);");
				writer.WriteStartAttribute(HtmlAttribute.Style);
				writer.WriteAttributeValue("height:54px;z-index:50;position:absolute; left:");
				writer.WriteSpecialAttributeValue(9);
				writer.WriteAttributeValue("px; top:");
				writer.WriteSpecialAttributeValue(8);
				writer.WriteAttributeValue("px; border:0px solid silver");
				writer.WriteEndAttribute();
				writer.WriteStartElement(HtmlElement.A);
				writer.WriteAttribute(HtmlAttribute.Href, "#");
				writer.WriteAttribute(HtmlAttribute.OnClick, "return HoverMenu.HandleWidgetClick(this,event);");
				writer.WriteAttribute(HtmlAttribute.OnKeyPress, "return HoverMenu.HandleWidgetClick(this,event);");
				writer.WriteAttribute(HtmlAttribute.OnFocus, "Container.ShowWidgetOnFocus(this);");
				writer.WriteAttribute(HtmlAttribute.OnBlur, "Container.HideWidgetOnBlur(this);");
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(writer, HtmlAttribute.Tabindex, 11);
				writer.WriteStartElement(HtmlElement.Span);
				if (browser.RootBrowserType == BrowserType.IE && browser.RenderType == RenderType.Strict)
				{
					writer.WriteAttribute(HtmlAttribute.Style, "left:0px;position:absolute;display:none;width:18px;height:18px;padding:0px;border: transparent dotted 1px");
				}
				else
				{
					writer.WriteAttribute(HtmlAttribute.Style, "left:0px;position:absolute;display:none;width:20px;height:20px;padding:0px;border: transparent dotted 1px");
				}
				writer.WriteStartElement(HtmlElement.Span);
				writer.WriteAttribute(HtmlAttribute.Style, string.Format(CultureInfo.InvariantCulture, "cursor:hand;left:-{0};top:-{1};clip:rect({1} {2} {3} {0});position:absolute;", UrlManager.GetImageXOffset(file), UrlManager.GetImageYOffset(file), UrlManager.GetImageRightXOffset(file), UrlManager.GetImageBottomYOffset(file)));
				writer.WriteStartElement(HtmlElement.Img);
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(writer, HtmlAttribute.Title, 12);
				writer.WriteStartAttribute(HtmlAttribute.Src);
				writer.WriteSpecialAttributeValue(105);
				writer.WriteAttributeValue(UrlManager.GetFilePath(file, includeLayouts: false));
				writer.WriteEndAttribute();
				HtmlTemplateWriterUtilities.WriteSpecialAttribute(writer, HtmlAttribute.Alt, 13);
				writer.WriteAttribute(HtmlAttribute.Style, "border-width:0px;border-style:none;");
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteStartElement(HtmlElement.Span);
				writer.WriteStartAttribute(HtmlAttribute.Id);
				writer.WriteSpecialAttributeValue(102);
				writer.WriteAttributeValue("_Widget_Menu");
				writer.WriteEndAttribute();
				writer.WriteStartAttribute(HtmlAttribute.Style);
				writer.WriteAttributeValue("z-index:100;position:absolute;background-color:#F0F0F0;");
				writer.WriteSpecialAttributeValue(7);
				writer.WriteAttributeValue("top:");
				writer.WriteSpecialAttributeValue(6);
				writer.WriteAttributeValue("px; border:solid 1px #BEC1C4; display:none;width: auto;");
				writer.WriteAttributeValue("direction:");
				writer.WriteSpecialAttributeValue(100);
				writer.WriteAttributeValue(";");
				writer.WriteEndAttribute();
				writer.WriteStartElement(HtmlElement.Div);
				writer.WriteAttribute(HtmlAttribute.Style, "position:absolute;");
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteEndElement();
				writer.WriteEndElement();
			}
		}
		else
		{
			writer.WriteStartElement(HtmlElement.Div);
			writer.WriteAttribute(HtmlAttribute.Style, "z-index:50;position:absolute;");
			writer.WriteStartElement(HtmlElement.Span);
			writer.WriteAttribute(HtmlAttribute.OnClick, "Util.StopEventProprogation(event);");
			writer.WriteStartAttribute(HtmlAttribute.Id);
			writer.WriteSpecialAttributeValue(102);
			writer.WriteAttributeValue("_Widget");
			writer.WriteEndAttribute();
			writer.WriteStartAttribute(HtmlAttribute.Style);
			writer.WriteAttributeValue("height:54px;z-index:50;position:absolute;left:");
			writer.WriteSpecialAttributeValue(9);
			writer.WriteAttributeValue("px;top:");
			writer.WriteSpecialAttributeValue(8);
			writer.WriteAttributeValue("px;border:0px solid silver;");
			writer.WriteEndAttribute();
			writer.WriteStartElement(HtmlElement.A);
			writer.WriteAttribute(HtmlAttribute.Href, "#");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(writer, HtmlAttribute.Alt, 13);
			writer.WriteAttribute(HtmlAttribute.OnClick, "return HoverMenu.HandleWidgetClick(this,event);");
			writer.WriteAttribute(HtmlAttribute.OnKeyPress, "return HoverMenu.HandleWidgetClick(this,event);");
			writer.WriteAttribute(HtmlAttribute.OnFocus, "Container.ShowWidgetOnFocus(this);");
			writer.WriteAttribute(HtmlAttribute.OnBlur, "Container.HideWidgetOnBlur(this);");
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(writer, HtmlAttribute.Tabindex, 11);
			writer.WriteStartElement(HtmlElement.Span);
			writer.WriteAttribute(HtmlAttribute.Style, "position:absolute;display:none;width:18px;height:18px;padding:0px;border: transparent dotted 1px; left:0px");
			writer.WriteStartElement(HtmlElement.Span);
			writer.WriteAttribute(HtmlAttribute.Style, string.Format(CultureInfo.InvariantCulture, "cursor:hand;left:-{0};top:-{1};clip:rect({1} {2} {3} {0});position:absolute;", UrlManager.GetImageXOffset(file), UrlManager.GetImageYOffset(file), UrlManager.GetImageRightXOffset(file), UrlManager.GetImageBottomYOffset(file)));
			writer.WriteStartElement(HtmlElement.Img);
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(writer, HtmlAttribute.Title, 12);
			writer.WriteStartAttribute(HtmlAttribute.Src);
			writer.WriteSpecialAttributeValue(105);
			writer.WriteAttributeValue(UrlManager.GetFilePath(file, includeLayouts: false));
			writer.WriteEndAttribute();
			HtmlTemplateWriterUtilities.WriteSpecialAttribute(writer, HtmlAttribute.Alt, 13);
			writer.WriteAttribute(HtmlAttribute.Style, "border-width:0px;border-style:none;");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteStartElement(HtmlElement.Span);
			writer.WriteStartElement(HtmlElement.Span);
			writer.WriteStartAttribute(HtmlAttribute.Id);
			writer.WriteSpecialAttributeValue(102);
			writer.WriteAttributeValue("_Widget_Menu");
			writer.WriteEndAttribute();
			writer.WriteStartAttribute(HtmlAttribute.Style);
			if (renderStyle == RenderStyle.RepeatingTable || browser.RootBrowserType == BrowserType.Netscape)
			{
				writer.WriteAttributeValue("width:300px;z-index:100;position:absolute;background-color:#F0F0F0;");
			}
			else
			{
				writer.WriteAttributeValue("z-index:100;position:absolute;background-color:#F0F0F0;width: auto;max-width: 300px;");
			}
			writer.WriteSpecialAttributeValue(7);
			writer.WriteAttributeValue("top:");
			writer.WriteSpecialAttributeValue(6);
			writer.WriteAttributeValue("px;border:solid 1px #BEC1C4;display:none;");
			writer.WriteAttributeValue("direction:");
			writer.WriteSpecialAttributeValue(100);
			writer.WriteAttributeValue(";");
			writer.WriteEndAttribute();
			writer.WriteStartElement(HtmlElement.Div);
			writer.WriteAttribute(HtmlAttribute.Style, "position:absolute;");
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
			writer.WriteEndElement();
		}
	}
}
