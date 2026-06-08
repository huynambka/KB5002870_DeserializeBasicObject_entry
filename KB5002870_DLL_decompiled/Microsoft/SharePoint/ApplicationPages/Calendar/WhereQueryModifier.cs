using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.SharePoint.ApplicationPages.Calendar;

internal static class WhereQueryModifier
{
	internal static string GetFilterFromOriginalQuery(string orginalQuery)
	{
		XElement xElement = XElement.Parse("<Query>" + orginalQuery + "</Query>").Element("Where");
		if (xElement != null)
		{
			while (true)
			{
				IEnumerable<XElement> source = from elem in xElement.Descendants("DateRangesOverlap")
					where elem.Parent.Name == "And" || elem.Parent.Name == "Or"
					select elem;
				if (source.Count() == 0)
				{
					break;
				}
				XElement dateRange = source.First();
				IEnumerable<XElement> source2 = from elem in dateRange.Parent.Elements()
					where elem != dateRange
					select elem;
				if (source2.Count() > 0)
				{
					dateRange.Parent.ReplaceWith(source2.First());
				}
				else
				{
					dateRange.Parent.Remove();
				}
			}
			xElement.Descendants("DateRangesOverlap").Remove();
			if (xElement.Elements().Count() > 0)
			{
				return xElement.Elements().First().ToString();
			}
		}
		return null;
	}

	internal static string ReplaceDateRangeOverlap(string query, DateTime begin, DateTime end, string fieldBegin, string fieldEnd)
	{
		XmlDocument xmlDocument = CreateQueryDocument(query);
		XmlAccessor xmlAccessor = new XmlAccessor();
		XmlNode xmlNode = xmlAccessor.SelectSingleNode(xmlDocument.DocumentElement, "//DateRangesOverlap", null);
		if (xmlNode != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			QueryXmlBuilder.BuildDateRegionSection(stringBuilder, begin, end, fieldBegin, fieldEnd);
			XmlNode xmlNode2 = xmlDocument.CreateElement("And");
			xmlNode2.InnerXml = stringBuilder.ToString();
			xmlNode.ParentNode.ReplaceChild(xmlNode2, xmlNode);
		}
		return xmlDocument.DocumentElement.InnerXml;
	}

	internal static string ModifyQueryForSingleColumnPossibilities(string query, DateTime begin, DateTime end, string fieldBegin, string fieldEnd)
	{
		XmlDocument doc = CreateQueryDocument(query);
		XmlNode firstChild = doc.FirstChild.FirstChild;
		XmlNode xmlNode = doc.CreateElement("Or");
		XmlNode xmlNode2 = null;
		bool flag = false;
		if (firstChild.FirstChild.FirstChild.Name == "And")
		{
			XmlNode newChild = firstChild.FirstChild.LastChild.CloneNode(deep: true);
			xmlNode2 = doc.CreateElement("And");
			xmlNode2.AppendChild(newChild);
			flag = true;
		}
		xmlNode.AppendChild(firstChild.RemoveChild(firstChild.FirstChild));
		firstChild.AppendChild(xmlNode);
		XmlNode xmlNode3 = doc.CreateElement("Or");
		xmlNode.AppendChild(xmlNode3);
		Func<string, string, XmlNode> func = delegate(string nullField, string nonNullField)
		{
			XmlNode xmlNode6 = doc.CreateElement("And");
			XmlNode xmlNode7 = doc.CreateElement("IsNull");
			XmlNode xmlNode8 = doc.CreateElement("FieldRef");
			XmlAttribute xmlAttribute = doc.CreateAttribute("Name");
			xmlAttribute.Value = nullField;
			xmlNode8.Attributes.Append(xmlAttribute);
			xmlNode7.AppendChild(xmlNode8);
			xmlNode6.AppendChild(xmlNode7);
			StringBuilder stringBuilder = new StringBuilder();
			QueryXmlBuilder.BuildDateRegionSection(stringBuilder, begin, end, nonNullField, nonNullField);
			XmlNode xmlNode9 = doc.CreateElement("And");
			xmlNode9.InnerXml = stringBuilder.ToString();
			xmlNode6.AppendChild(xmlNode9);
			return xmlNode6;
		};
		XmlNode xmlNode4 = null;
		XmlNode xmlNode5;
		if (flag)
		{
			xmlNode5 = xmlNode2;
			xmlNode4 = xmlNode2.CloneNode(deep: true);
			xmlNode5.AppendChild(func(fieldBegin, fieldEnd));
			xmlNode4.AppendChild(func(fieldEnd, fieldBegin));
		}
		else
		{
			xmlNode5 = func(fieldBegin, fieldEnd);
			xmlNode4 = func(fieldEnd, fieldBegin);
		}
		xmlNode3.AppendChild(xmlNode5);
		xmlNode3.AppendChild(xmlNode4);
		return doc.DocumentElement.InnerXml;
	}

	internal static string AppendEntityFilter(string query, string fieldName, IList<int> ids)
	{
		StringBuilder stringBuilder = new StringBuilder();
		QueryXmlBuilder.BuildInSection(stringBuilder, fieldName, isLookup: true, ids);
		return AppendCondition(query, stringBuilder.ToString());
	}

	internal static string AppendIDRange(string query, long from, long to)
	{
		StringBuilder stringBuilder = new StringBuilder();
		QueryXmlBuilder.BuildIDRangeSection(stringBuilder, from, to);
		return AppendCondition(query, stringBuilder.ToString());
	}

	internal static string GenerateExceptionQuery(IList<int> ids)
	{
		StringBuilder stringBuilder = new StringBuilder("<Where>");
		QueryXmlBuilder.BuildExceptionItemSection(stringBuilder, "MasterSeriesItemID", ids);
		stringBuilder.Append("</Where>");
		return stringBuilder.ToString();
	}

	internal static string AppendCondition(string query, string condition)
	{
		XmlDocument xmlDocument = CreateQueryDocument(query);
		XmlAccessor xmlAccessor = new XmlAccessor();
		XmlNode xmlNode = xmlAccessor.SelectSingleNode(xmlDocument.DocumentElement, "//Where", null);
		if (xmlNode == null)
		{
			xmlNode = xmlDocument.CreateElement("Where");
			xmlDocument.DocumentElement.AppendChild(xmlNode);
		}
		if (xmlNode.ChildNodes.Count > 0)
		{
			XmlNode xmlNode2 = xmlDocument.CreateElement("And");
			xmlNode2.InnerXml = xmlNode.FirstChild.OuterXml + condition;
			xmlNode.ReplaceChild(xmlNode2, xmlNode.FirstChild);
		}
		else
		{
			xmlNode.InnerXml = condition;
		}
		return xmlDocument.DocumentElement.InnerXml;
	}

	private static XmlDocument CreateQueryDocument(string query)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml("<Query>" + query + "</Query>");
		return xmlDocument;
	}
}
