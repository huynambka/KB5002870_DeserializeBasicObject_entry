using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Web.UI;
using System.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Security.Application;

namespace Microsoft.SharePoint.Spx.WebSite.Controls;

[ToolboxData("<{0}:WeatherControl runat=server />")]
public class WeatherControl : FloatableControl
{
	private static string classId = "WeatherControl";

	private string cultureName;

	private string locationName;

	private string locationCode;

	private string displayName;

	private string unitType;

	private bool showForecast;

	[Category("Misc")]
	[DefaultValue("en-US")]
	[Description("Localizes the results to the specified culture.  The default is en-US and there is a complete list of cultures supported in the weather partner information documentation referenced at the beginning of this document.")]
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
			if (cultureName != null && string.Compare(cultureName, "hi-IN", StringComparison.OrdinalIgnoreCase) == 0)
			{
				cultureName = "en-us";
			}
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This is the weather location name that will be displayed along side the weather conditions and forcast information.  It is an optional attribute and if it is not provided the name associated with the LocationCode parameter will be displayed.")]
	[Localizable(false)]
	public string LocationName
	{
		get
		{
			if (locationName != null)
			{
				return locationName;
			}
			return string.Empty;
		}
		set
		{
			locationName = value;
			if (locationName != null)
			{
				locationName = locationName.Trim();
			}
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This is the weather location code used to determine what weather data is displayed.  The location code is in the form of [provider]:[unique id] (example: wc:USWA0367).  Location codes can be found by using the following site http://weather.msn.com/ to search for locations by name and then copying the wealocations parameter out of the URL line.")]
	[Localizable(false)]
	public string LocationCode
	{
		get
		{
			if (locationCode != null)
			{
				return locationCode;
			}
			return string.Empty;
		}
		set
		{
			locationCode = value;
			if (locationCode != null)
			{
				locationCode = locationCode.Trim();
			}
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This is the user supplied name that will be displayed along side the weather conditions and forcast information.  It is an optional attribute and if it is not provided the LocationName value will be displayed if provided, otherwise the name associated with the LocationCode will be displayed.")]
	[Localizable(false)]
	public string DisplayName
	{
		get
		{
			if (displayName != null)
			{
				return displayName;
			}
			return string.Empty;
		}
		set
		{
			displayName = value;
			if (displayName != null)
			{
				displayName = displayName.Trim();
			}
		}
	}

	[Category("Misc")]
	[DefaultValue(false)]
	[Description("This is a Boolean attribute with valid values of \"True\" and \"False\".  If its value is \"True\" then forecast information will be displayed along with current weather information.  The default value of this attribute is \"False\".")]
	[Localizable(false)]
	public bool ShowForecast
	{
		get
		{
			return showForecast;
		}
		set
		{
			showForecast = value;
		}
	}

	[Category("Misc")]
	[DefaultValue("")]
	[Description("This attribute can be used to specify the units that tempratues and wind speeds are displayed in.  Valid values are \"Metric\" for Celsius and KPH and \"Standard\" for Fahrenheit and MPH.  This is an optional parameter, and the default value is based of the CultureName attribute.")]
	[Localizable(false)]
	public string UnitType
	{
		get
		{
			if (unitType == null || unitType.Length == 0)
			{
				if (CultureName.Equals("en-US", StringComparison.OrdinalIgnoreCase))
				{
					return "Standard";
				}
				return "Metric";
			}
			return unitType;
		}
		set
		{
			if (value == null)
			{
				unitType = value;
				return;
			}
			value = value.Trim();
			if (value.Equals("Standard", StringComparison.OrdinalIgnoreCase))
			{
				unitType = "Standard";
			}
			else if (value.Equals("Metric", StringComparison.OrdinalIgnoreCase))
			{
				unitType = "Metric";
			}
			else
			{
				unitType = null;
			}
		}
	}

	public WeatherControl()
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
		output.RenderBeginTag(HtmlTextWriterTag.Table);
		output.RenderBeginTag(HtmlTextWriterTag.Tr);
		output.RenderBeginTag(HtmlTextWriterTag.Td);
		string text = null;
		try
		{
			if (LocationCode != null && LocationCode.Length != 0)
			{
				text = MsnWeatherService.GetWeatherDataXml(LocationCode, CultureName, UnitType);
			}
			else if (LocationName != null && LocationName.Length != 0)
			{
				string text2 = MsnWeatherService.FindWeatherLocationsXml(LocationName, CultureName, UnitType);
				if (text2 != null)
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.XmlResolver = null;
					using (XmlReader reader = XmlReader.Create(new StringReader(text2)))
					{
						xmlDocument.Load(reader);
					}
					XmlNode node = xmlDocument.SelectSingleNode("descendant::weather");
					string attributeValue = GetAttributeValue(node, "weatherlocationcode");
					if (attributeValue != null && attributeValue.Length != 0)
					{
						string attributeValue2 = GetAttributeValue(node, "searchscore");
						if (attributeValue2 != null && attributeValue2.Length != 0 && double.Parse(attributeValue2, CultureInfo.CurrentUICulture) > 0.1)
						{
							LocationCode = attributeValue;
							text = MsnWeatherService.GetWeatherDataXml(LocationCode, CultureName, UnitType);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1731606895u, ULSCat.msoulscat_spx_website, ULSTraceLevel.Medium, SPXDiagnosticCategory.GetLogFormatString(classId, "RenderContents", "Getting Weather Data Failed. "), SPXDiagnosticCategory.GetExceptionString(ex));
		}
		if (text == null)
		{
			if (LocationCode != null && LocationCode.Length != 0)
			{
				output.WriteEncodedText(FloatableControl.GetString("WeatherControl.ErrMsg.NoDataForLocationCode").Replace("{0}", LocationCode));
			}
			else if (LocationName != null && LocationName.Length != 0)
			{
				output.WriteEncodedText(FloatableControl.GetString("WeatherControl.ErrMsg.NoDataForLocationName").Replace("{0}", LocationName));
			}
			else
			{
				output.WriteEncodedText(FloatableControl.GetString("WeatherControl.ErrMsg.MissingLocation"));
			}
		}
		else
		{
			XmlDocument xmlDocument2 = new XmlDocument();
			xmlDocument2.XmlResolver = null;
			using (XmlReader reader2 = XmlReader.Create(new StringReader(text)))
			{
				xmlDocument2.Load(reader2);
			}
			XmlNode xmlNode = xmlDocument2.SelectSingleNode("descendant::weather");
			string attributeValue3 = GetAttributeValue(xmlNode, "errormessage");
			if (attributeValue3 != null)
			{
				output.WriteEncodedText(attributeValue3);
			}
			else
			{
				string text3 = null;
				if (CultureName.Equals("ja-JP", StringComparison.OrdinalIgnoreCase))
				{
					text3 = GetAttributeValue(xmlNode, "weathercityname");
				}
				if (string.IsNullOrEmpty(text3))
				{
					text3 = GetAttributeValue(xmlNode, "weatherlocationname");
				}
				string attributeValue4 = GetAttributeValue(xmlNode, "url");
				string attributeValue5 = GetAttributeValue(xmlNode, "imagerelativeurl");
				string attributeValue6 = GetAttributeValue(xmlNode, "degreetype");
				string attributeValue7 = GetAttributeValue(xmlNode, "attribution");
				XmlNode node2 = xmlNode.SelectSingleNode("descendant::current");
				string attributeValue8 = GetAttributeValue(node2, "temperature");
				string attributeValue9 = GetAttributeValue(node2, "skycode");
				string attributeValue10 = GetAttributeValue(node2, "skytext");
				string attributeValue11 = GetAttributeValue(node2, "date");
				string attributeValue12 = GetAttributeValue(node2, "observationtime");
				string attributeValue13 = GetAttributeValue(node2, "humidity");
				string attributeValue14 = GetAttributeValue(node2, "windspeed");
				XmlNode node3 = xmlNode.SelectSingleNode("descendant::forecast");
				string attributeValue15 = GetAttributeValue(node3, "low");
				string attributeValue16 = GetAttributeValue(node3, "high");
				string attributeValue17 = GetAttributeValue(node3, "skycodeday");
				string attributeValue18 = GetAttributeValue(node3, "skytextday");
				string attributeValue19 = GetAttributeValue(node3, "day");
				output.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "160%");
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				if (DisplayName == null || DisplayName.Length == 0)
				{
					output.WriteEncodedText(text3);
				}
				else
				{
					output.WriteEncodedText(DisplayName);
				}
				output.RenderEndTag();
				output.WriteBreak();
				RenderObservationTime(output, attributeValue11, attributeValue12, CultureName);
				output.WriteBreak();
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute(HtmlTextWriterAttribute.Src, attributeValue5 + "law/" + attributeValue9 + ".gif");
				output.AddAttribute(HtmlTextWriterAttribute.Alt, attributeValue10);
				output.RenderBeginTag(HtmlTextWriterTag.Img);
				output.RenderEndTag();
				output.WriteBreak();
				output.WriteEncodedText(attributeValue10);
				output.RenderEndTag();
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "250%");
				RenderTemprature(output, attributeValue8, attributeValue6, null);
				output.RenderEndTag();
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, base.BiDiLeft);
				if (!Thread.CurrentThread.CurrentUICulture.TextInfo.IsRightToLeft)
				{
					output.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "10px");
				}
				else
				{
					output.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "10px");
				}
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				RenderLabel(output, FloatableControl.GetString("WeatherControl.HighTemp.Label"));
				output.Write("&nbsp;");
				RenderTemprature(output, attributeValue16, attributeValue6, "red");
				output.WriteBreak();
				RenderLabel(output, FloatableControl.GetString("WeatherControl.LowTemp.Label"));
				output.Write("&nbsp;");
				RenderTemprature(output, attributeValue15, attributeValue6, "blue");
				output.WriteBreak();
				RenderLabel(output, FloatableControl.GetString("WeatherControl.Wind.Label"));
				output.Write("&nbsp;");
				output.WriteEncodedText(attributeValue14);
				output.Write("&nbsp;");
				output.Write(attributeValue6.Equals("C") ? FloatableControl.GetString("WeatherControl.KPH.Label") : FloatableControl.GetString("WeatherControl.MPH.Label"));
				output.WriteBreak();
				RenderLabel(output, FloatableControl.GetString("WeatherControl.Humidity.Label"));
				output.Write("&nbsp;");
				output.WriteEncodedText(attributeValue13);
				output.Write("%");
				output.WriteBreak();
				output.RenderEndTag();
				output.RenderEndTag();
				if (showForecast)
				{
					XmlNodeList xmlNodeList = xmlNode.SelectNodes("descendant::forecast");
					output.RenderBeginTag(HtmlTextWriterTag.Tr);
					output.AddStyleAttribute("border", "0px");
					output.AddStyleAttribute("border-top", "1px");
					output.AddStyleAttribute("border-bottom", "1px");
					output.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, "ridge");
					output.AddAttribute(HtmlTextWriterAttribute.Colspan, "3");
					output.RenderBeginTag(HtmlTextWriterTag.Td);
					output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, "center");
					output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
					output.RenderBeginTag(HtmlTextWriterTag.Table);
					output.RenderBeginTag(HtmlTextWriterTag.Tr);
					for (int i = 1; i <= 4; i++)
					{
						if (i != 1)
						{
							output.AddStyleAttribute("border", "0px");
							output.AddStyleAttribute("border-left", "1px");
							output.AddStyleAttribute("border-right", "1px");
							output.AddStyleAttribute(HtmlTextWriterStyle.BorderStyle, "ridge");
						}
						output.AddStyleAttribute(HtmlTextWriterStyle.PaddingLeft, "5px");
						output.AddStyleAttribute(HtmlTextWriterStyle.PaddingRight, "5px");
						output.RenderBeginTag(HtmlTextWriterTag.Td);
						if (i >= xmlNodeList.Count)
						{
							output.Write("&nbsp;");
						}
						else
						{
							node3 = xmlNodeList[i];
							attributeValue15 = GetAttributeValue(node3, "low");
							attributeValue16 = GetAttributeValue(node3, "high");
							attributeValue17 = GetAttributeValue(node3, "skycodeday");
							if (CultureName.Equals("ja-JP", StringComparison.OrdinalIgnoreCase))
							{
								string attributeValue20 = GetAttributeValue(node3, "jpskycode");
								if (attributeValue20 != null)
								{
									attributeValue17 = attributeValue20;
								}
							}
							attributeValue18 = GetAttributeValue(node3, "skytextday");
							attributeValue19 = GetAttributeValue(node3, "day");
							output.AddAttribute(HtmlTextWriterAttribute.Src, attributeValue5 + "law/" + attributeValue17 + ".gif");
							output.AddAttribute(HtmlTextWriterAttribute.Alt, attributeValue18);
							output.RenderBeginTag(HtmlTextWriterTag.Img);
							output.RenderEndTag();
							output.WriteBreak();
							output.WriteEncodedText(attributeValue19);
							output.WriteBreak();
							RenderTemprature(output, attributeValue16, null, "red");
							output.Write("&nbsp;/&nbsp;");
							RenderTemprature(output, attributeValue15, null, "blue");
						}
						output.RenderEndTag();
					}
					output.RenderEndTag();
					output.RenderEndTag();
					output.RenderEndTag();
					output.RenderEndTag();
				}
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddAttribute(HtmlTextWriterAttribute.Colspan, "3");
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
				output.RenderBeginTag(HtmlTextWriterTag.Table);
				output.RenderBeginTag(HtmlTextWriterTag.Tr);
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, base.BiDiLeft);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddAttribute(HtmlTextWriterAttribute.Href, attributeValue4);
				output.AddAttribute(HtmlTextWriterAttribute.Target, "_blank");
				output.RenderBeginTag(HtmlTextWriterTag.A);
				output.WriteEncodedText(FloatableControl.GetString("WeatherControl.MSN.LinkText"));
				output.RenderEndTag();
				output.RenderEndTag();
				output.AddStyleAttribute(HtmlTextWriterStyle.TextAlign, base.BiDiRight);
				output.RenderBeginTag(HtmlTextWriterTag.Td);
				output.AddStyleAttribute(HtmlTextWriterStyle.Color, "#777777");
				output.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "smaller");
				output.RenderBeginTag(HtmlTextWriterTag.Span);
				if (attributeValue7 != null)
				{
					output.Write(AntiXss.HtmlEncode(attributeValue7).Replace("(R)", "&reg;"));
				}
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
				output.RenderEndTag();
			}
		}
		output.RenderEndTag();
		output.RenderEndTag();
		output.RenderEndTag();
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

	private static void RenderObservationTime(HtmlTextWriter output, string date, string time, string culture)
	{
		if (date != null && date.Length != 0 && time != null && time.Length != 0)
		{
			DateTime dateTime = DateTime.ParseExact(date + " " + time, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
			CultureInfo cultureInfo = new CultureInfo(culture);
			string text = FloatableControl.GetString("WeatherControl.ObservationTime.Text").Replace("{0}", dateTime.ToString("f", cultureInfo));
			output.AddStyleAttribute(HtmlTextWriterStyle.Color, "#777777");
			output.AddStyleAttribute(HtmlTextWriterStyle.FontSize, "smaller");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.WriteEncodedText(text);
			output.RenderEndTag();
		}
	}

	private static void RenderTemprature(HtmlTextWriter output, string temperature, string degreetype, string color)
	{
		if (color != null)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.Color, color);
		}
		output.RenderBeginTag(HtmlTextWriterTag.Span);
		if (temperature == null || temperature.Length == 0)
		{
			output.Write("--");
		}
		else
		{
			output.WriteEncodedText(temperature);
			output.Write("&#176;");
			if (degreetype != null)
			{
				output.WriteEncodedText(degreetype);
			}
		}
		output.RenderEndTag();
	}

	private static void RenderLabel(HtmlTextWriter output, string label)
	{
		if (label != null)
		{
			output.AddStyleAttribute(HtmlTextWriterStyle.FontWeight, "bold");
			output.RenderBeginTag(HtmlTextWriterTag.Span);
			output.WriteEncodedText(label);
			output.RenderEndTag();
		}
	}
}
