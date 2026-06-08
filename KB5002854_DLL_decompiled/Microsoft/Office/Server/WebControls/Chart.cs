using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.DataVisualization.Charting;
using System.Xml;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Internal.Charting.Utilities;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Chart : System.Web.UI.DataVisualization.Charting.Chart
{
	[Browsable(true)]
	[Category("Misc")]
	[DefaultValue(false)]
	[Description("Allow script from the chart's data source to be output to links in the chart's image map. You should only set this to true if you trust the data source and all users who have permission to modify it.")]
	public bool AllowUnsafeImageMapUrls { get; set; }

	[Browsable(true)]
	[Category("Misc")]
	[DefaultValue("Default")]
	[Description("The locale to use when formatting chart values. When set, this property will override the current locale.")]
	public string FormatLocaleOverride { get; set; }

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	protected override void Render(HtmlTextWriter writer)
	{
		RenderChartControl(this, writer);
	}

	protected void RenderChartControl(Control chartToRender, HtmlTextWriter writer)
	{
		if (!StateManager.CanIssueNewSession)
		{
			writer.Write(ResourceHelper.GetMossChartGlobalResource("SessionStateServiceNotFound"));
			return;
		}
		CultureInfo currentCulture = Thread.CurrentThread.CurrentCulture;
		Verify.ArgumentNotNull(chartToRender, "chartToRender", 0u, ULSCat.msoulscat_mosschart);
		Verify.ArgumentNotNull(writer, "writer", 0u, ULSCat.msoulscat_mosschart);
		System.Web.UI.DataVisualization.Charting.Chart chart = chartToRender as System.Web.UI.DataVisualization.Charting.Chart;
		int lCIDFromLocaleDisplayName = ChartDataBindingHelper.GetLCIDFromLocaleDisplayName(FormatLocaleOverride);
		if (lCIDFromLocaleDisplayName != 0)
		{
			try
			{
				Thread.CurrentThread.CurrentCulture = new CultureInfo(lCIDFromLocaleDisplayName);
			}
			catch (ArgumentOutOfRangeException)
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
			catch (ArgumentException)
			{
				Thread.CurrentThread.CurrentCulture = currentCulture;
			}
		}
		string sessionKey;
		try
		{
			sessionKey = ChartWebPartDataStorage.Save(chart, ChartDataBindingHelper.GetCurrentUserCredentials());
		}
		finally
		{
			Thread.CurrentThread.CurrentCulture = currentCulture;
		}
		string text = renderImageMap(writer);
		if (text != null)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Usemap, "#" + text);
		}
		writer.AddAttribute(HtmlTextWriterAttribute.Src, getImageUrl(sessionKey));
		writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
		writer.RenderBeginTag(HtmlTextWriterTag.Img);
		writer.RenderEndTag();
	}

	private string getImageUrl(string sessionKey)
	{
		DateTime now = DateTime.Now;
		return string.Format(CultureInfo.InvariantCulture, Constant.Path.WebUIUrl + "/Controls/ChartPreviewImage.aspx?sk={0}&hash={1}{2}{3}", sessionKey, now.Millisecond, now.Hour, now.Minute);
	}

	private bool hasImageMap()
	{
		if (base.MapAreas != null)
		{
			return base.MapAreas.Count > 0;
		}
		return false;
	}

	private string renderImageMap(HtmlTextWriter writer)
	{
		string text = null;
		if (hasImageMap())
		{
			text = ClientID + "ImageMap";
			string htmlImageMap = GetHtmlImageMap(text);
			if (AllowUnsafeImageMapUrls)
			{
				writer.Write(htmlImageMap);
			}
			else
			{
				writer.Write(FilterImageMapData(htmlImageMap));
			}
		}
		return text;
	}

	private string FilterImageMapData(string imageMapStr)
	{
		if (string.IsNullOrEmpty(imageMapStr))
		{
			return string.Empty;
		}
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.PreserveWhitespace = true;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(imageMapStr)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlElement documentElement = xmlDocument.DocumentElement;
		XmlNodeList xmlNodeList = documentElement.SelectNodes("//area");
		foreach (XmlNode item in xmlNodeList)
		{
			if (!(item is XmlElement xmlElement))
			{
				continue;
			}
			XmlAttribute attributeNode = xmlElement.GetAttributeNode("href");
			if (attributeNode != null)
			{
				string value = attributeNode.Value;
				if (!string.IsNullOrEmpty(value) && !SPUrlUtility.IsProtocolAllowed(value))
				{
					xmlElement.RemoveAttributeNode(attributeNode);
				}
			}
		}
		return xmlDocument.InnerXml;
	}

	public static ChartImageFormat FetchImageFormat(ChartImageType chartImageType)
	{
		return (ChartImageFormat)Enum.Parse(typeof(ChartImageFormat), chartImageType.ToString());
	}
}
