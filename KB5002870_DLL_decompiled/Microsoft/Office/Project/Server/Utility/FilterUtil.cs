using System;
using System.Globalization;
using System.IO;
using System.Xml;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Library.FilterSchema;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility;

internal static class FilterUtil
{
	private const string NAME_ATTR_ISMULTIVALUE = "ISMULTIVALUE";

	private const string NAME_ATTR_MATCHTYPE = "matchType";

	private static readonly string NAME_MATCHTYPE_MULTIVALUEALL = Enum.GetName(typeof(MatchType), MatchType.MultiValueAll);

	public static bool TryCreateFilterFromXml(string pwaXml, out Microsoft.Office.Project.Server.Library.Filter filter)
	{
		filter = null;
		try
		{
			filter = CreateFilterFromXml(pwaXml);
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(22381509u, ULSCat.msoulscat_PS_ProjectServerGeneral, ULSTraceLevel.Medium, "Failed to load filter. Exception: {0}", ex);
			return false;
		}
	}

	private static Microsoft.Office.Project.Server.Library.Filter CreateFilterFromXml(string pwaXml)
	{
		Microsoft.Office.Project.Server.Library.Filter filter = new Microsoft.Office.Project.Server.Library.Filter();
		if (!string.IsNullOrEmpty(pwaXml))
		{
			string s = TransformPwaToFilterSchema(pwaXml);
			using StringReader input = new StringReader(s);
			using XmlReader xmlReader = XmlReader.Create(input);
			filter.ReadXml(xmlReader);
		}
		return filter;
	}

	private static string TransformPwaToFilterSchema(string pwaFilter)
	{
		using XmlReader reader = XmlReader.Create(new StringReader(pwaFilter.Replace(":pwa", string.Empty)));
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(reader);
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("ns", "http://microsoft.com/ProjectServer/FilterSchema.xsd");
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(string.Format(CultureInfo.InvariantCulture, "//{0}:{1}/{0}:{2}[@{3}='1']", "ns", typeof(FieldOperator).Name, typeof(Microsoft.Office.Project.Server.Library.FilterSchema.CustomField).Name, "ISMULTIVALUE"), xmlNamespaceManager);
		foreach (XmlElement item in xmlNodeList)
		{
			item.RemoveAttribute("ISMULTIVALUE");
			XmlElement xmlElement2 = (XmlElement)item.ParentNode;
			xmlElement2.SetAttribute("matchType", NAME_MATCHTYPE_MULTIVALUEALL);
		}
		return xmlDocument.OuterXml;
	}

	public static bool IsClientFilter(string filterXml)
	{
		try
		{
			GridSerializer.GetFilterFields(filterXml);
			return true;
		}
		catch (ArgumentException)
		{
			return false;
		}
		catch (XmlException)
		{
			return false;
		}
	}

	public static Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum GetFilterPropTypeFromTextConvType(int textConvType)
	{
		switch (textConvType)
		{
		case 1:
		case 2:
		case 3:
		case 5:
		case 12:
		case 13:
		case 14:
		case 25:
		case 29:
		case 37:
			return Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum.NumValue;
		case 4:
		case 23:
		case 27:
			return Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum.DateValue;
		case 6:
		case 7:
		case 28:
			return Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum.DurValue;
		case 8:
		case 9:
		case 10:
		case 11:
		case 15:
		case 18:
		case 20:
		case 24:
		case 41:
			return Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum.NumValue;
		case 16:
		case 17:
			return Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum.FlagValue;
		case 21:
		case 22:
		case 30:
		case 31:
		case 32:
		case 33:
		case 38:
			return Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum.TextValue;
		case 42:
			return Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum.CodeValue;
		default:
			return Microsoft.Office.Project.Server.Library.Filter.PropertyTypeEnum.TextValue;
		}
	}
}
