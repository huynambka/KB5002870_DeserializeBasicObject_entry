using System;
using System.Globalization;
using System.Web;
using System.Xml;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Spx.WebSite.ApplicationPages;

internal class PropertyConfig
{
	public static readonly PropertyConfig Instance = new PropertyConfig();

	private XmlDocument propertyValues;

	private PropertyConfig()
	{
		propertyValues = new XmlDocument();
		try
		{
			string url = HttpContext.Current.Server.MapPath("/" + SPUtility.ContextLayoutsFolder + "/WH/Editor/XML/PropertySizes.xml");
			using XmlTextReader xmlTextReader = new XmlTextReader(url);
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			propertyValues.Load(xmlTextReader);
		}
		catch
		{
		}
	}

	public int GetPropertyLimit(string propertyName)
	{
		XmlNode xmlNode = propertyValues.SelectSingleNode("//" + propertyName.ToLowerInvariant() + "/size");
		if (xmlNode == null)
		{
			return 0;
		}
		return Convert.ToInt32(xmlNode.InnerText, CultureInfo.InvariantCulture);
	}
}
