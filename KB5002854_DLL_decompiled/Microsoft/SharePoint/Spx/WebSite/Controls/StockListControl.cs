using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[DefaultProperty("Symbols")]
[ParseChildren(true, "Symbols")]
[PersistChildren(false)]
[ToolboxData("<{0}:StockListControl runat=server></{0}:StockListControl>")]
public class StockListControl : FloatableControl
{
	private static string classId = "StockListControl";

	private static CultureInfo xmlNumberFormatCI = new CultureInfo("en-US");

	private string cultureName;

	private StockListItemList symbols;

	[Category("Misc")]
	[DefaultValue("en-US")]
	[Description("Localizes the results to the specified culture.")]
	[Localizable(false)]
	public string CultureName
	{
		get
		{
			if (cultureName != null && cultureName.Length != 0)
			{
				return cultureName;
			}
			return "en-US";
		}
		set
		{
			cultureName = value;
		}
	}

	[Category("Misc")]
	[DefaultValue(null)]
	[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
	[MergableProperty(false)]
	[PersistenceMode(PersistenceMode.InnerDefaultProperty)]
	public virtual StockListItemList Symbols
	{
		get
		{
			if (symbols == null)
			{
				symbols = new StockListItemList();
			}
			return symbols;
		}
	}

	public StockListControl()
		: base(HtmlTextWriterTag.Span)
	{
	}

	protected override void AddAttributesToRender(HtmlTextWriter writer)
	{
		base.AddAttributesToRender(writer);
		if (!base.DesignMode && Page != null && Page.Request.Browser.Browser.Contains("Firefox"))
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "-moz-inline-box");
			writer.AddStyleAttribute(HtmlTextWriterStyle.VerticalAlign, "text-bottom");
		}
		else
		{
			writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "inline-block");
		}
	}

	protected override void RenderContents(HtmlTextWriter output)
	{
		if (Symbols.Count == 0)
		{
			output.WriteEncodedText(FloatableControl.GetString("StockListConrol.ErrMsg.NoSymbolsSpecified"));
			return;
		}
		CultureInfo cultureInfo = CultureInfo.GetCultureInfo(CultureName);
		bool flag = true;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < Symbols.Count; i++)
		{
			if (!Symbols[i].Symbol.StartsWith("jp:", StringComparison.OrdinalIgnoreCase))
			{
				if (flag)
				{
					flag = false;
				}
				else
				{
					stringBuilder.Append(",");
				}
				stringBuilder.Append(Symbols[i].Symbol);
			}
		}
		string text = null;
		try
		{
			text = MsnStockService.GetStockQuotesXml(stringBuilder.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606892u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(classId, "RenderContents", "Getting Stock Quotes Failed. "), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		try
		{
			if (text == null)
			{
				output.WriteEncodedText(FloatableControl.GetString("StockListConrol.ErrMsg.FailedToGetQuotes"));
				return;
			}
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.XmlResolver = null;
			using (XmlReader reader = XmlReader.Create(new StringReader(text)))
			{
				xmlDocument.Load(reader);
			}
			XmlNode xmlNode = xmlDocument.SelectSingleNode("descendant::quotesdata");
			if (xmlNode == null)
			{
				output.WriteEncodedText(FloatableControl.GetString("StockListConrol.ErrMsg.FailedToGetQuotes"));
				return;
			}
			XmlNodeList xmlNodeList = xmlNode.SelectNodes("descendant::ticker");
			if (xmlNodeList == null || xmlNodeList.Count == 0)
			{
				ULS.SendTraceTag(1731606893u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(classId, "RenderContents", "Rendering Stock Quotes Failed XML=" + text), string.Empty);
				output.WriteEncodedText(FloatableControl.GetString("StockListConrol.ErrMsg.FailedToGetQuotes"));
				return;
			}
			output.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "4px");
			output.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "4px");
			output.RenderBeginTag(HtmlTextWriterTag.Table);
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "left");
			output.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
			output.RenderBeginTag(HtmlTextWriterTag.Th);
			output.WriteEncodedText(FloatableControl.GetString("StockListControl.Title.Symbol"));
			output.RenderEndTag();
			output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "right");
			output.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
			output.RenderBeginTag(HtmlTextWriterTag.Th);
			output.WriteEncodedText(FloatableControl.GetString("StockListControl.Title.Price"));
			output.RenderEndTag();
			output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "right");
			output.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
			output.RenderBeginTag(HtmlTextWriterTag.Th);
			output.WriteEncodedText(FloatableControl.GetString("StockListControl.Title.Change"));
			output.RenderEndTag();
			output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "right");
			output.AddAttribute(HtmlTextWriterAttribute.Scope, "col");
			output.RenderBeginTag(HtmlTextWriterTag.Th);
			output.WriteEncodedText(FloatableControl.GetString("StockListControl.Title.PercentChange"));
			output.RenderEndTag();
			output.RenderEndTag();
			for (int j = 0; j < xmlNodeList.Count; j++)
			{
				XmlNode node = xmlNodeList[j];
				string attributeValue = GetAttributeValue(node, "symbol");
				string text2 = GetAttributeValue(node, "last");
				string text3 = GetAttributeValue(node, "change");
				string text4 = GetAttributeValue(node, "percentchange");
				string value = FloatableControl.GetString("StockListContorl.Style.NeutralChange");
				try
				{
					double num = double.Parse(text3, xmlNumberFormatCI);
					if (num > 0.0)
					{
						value = FloatableControl.GetString("StockListContorl.Style.PositiveChange");
					}
					else if (num < 0.0)
					{
						value = FloatableControl.GetString("StockListContorl.Style.NegitiveChange");
					}
				}
				catch (FormatException)
				{
				}
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "left");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				if (attributeValue != null)
				{
					output.AddAttribute(HtmlTextWriterAttribute.Target, "_blank");
					output.AddAttribute(HtmlTextWriterAttribute.Href, FloatableControl.GetString("StockListControl.Money.URL").Replace("{0}", AntiXss.UrlEncode(attributeValue)));
					output.RenderBeginTag(HtmlTextWriterTag.A);
					output.WriteEncodedText(attributeValue);
					output.RenderEndTag();
				}
				else
				{
					output.Write("&nbsp;");
				}
				output.RenderEndTag();
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "right");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				if (text2 != null)
				{
					try
					{
						text2 = double.Parse(text2, xmlNumberFormatCI).ToString("###,###,##0.00", cultureInfo);
					}
					catch (FormatException)
					{
					}
					output.WriteEncodedText(text2);
				}
				else
				{
					output.Write("&nbsp;");
				}
				output.RenderEndTag();
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "right");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				if (text3 != null)
				{
					try
					{
						text3 = double.Parse(text3, xmlNumberFormatCI).ToString("0.00", cultureInfo);
					}
					catch (FormatException)
					{
					}
					output.AddStyleAttribute(HtmlTextWriterStyle.Color, value);
					output.RenderBeginTag(HtmlTextWriterTag.Span);
					output.WriteEncodedText(text3);
					output.RenderEndTag();
				}
				else
				{
					output.Write("&nbsp;");
				}
				output.RenderEndTag();
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "right");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				if (text4 != null)
				{
					try
					{
						text4 = (double.Parse(text4.Remove(text4.LastIndexOf('%')), xmlNumberFormatCI) / 100.0).ToString("0.00%", cultureInfo);
					}
					catch (FormatException)
					{
					}
					output.AddStyleAttribute(HtmlTextWriterStyle.Color, value);
					output.RenderBeginTag(HtmlTextWriterTag.Span);
					output.WriteEncodedText(text4);
					output.RenderEndTag();
				}
				else
				{
					output.Write("&nbsp;");
				}
				output.RenderEndTag();
				output.RenderEndTag();
			}
			output.RenderBeginTag(HtmlTextWriterTag.Tr);
			output.AddAttribute(HtmlTextWriterAttribute.Colspan, "4");
			output.RenderBeginTag(HtmlTextWriterTag.Td);
			output.AddStyleAttribute(HtmlTextWriterStyle.Color, "#777777");
			output.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "smaller");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.WriteEncodedText(FloatableControl.GetString("StockListControl.Attribution.Stock"));
			output.WriteBreak();
			output.WriteEncodedText(FloatableControl.GetString("StockListControl.Attribution.Funds"));
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
			output.RenderEndTag();
		}
		catch (Exception ex6)
		{
			ULS.SendTraceTag(1731606894u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(classId, "RenderContents", "Rendering Stock Quotes Failed XML=" + text), SPXDiagnosticCategory.GetExceptionString(ex6));
		}
	}

	private static string GetAttributeValue(XmlNode node, string attribute)
	{
		if (node != null)
		{
			XmlAttribute xmlAttribute = (XmlAttribute)node.Attributes.GetNamedItem(attribute);
			if (xmlAttribute != null)
			{
				return xmlAttribute.Value;
			}
		}
		return null;
	}
}
