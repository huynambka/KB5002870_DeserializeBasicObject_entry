using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.SharePoint.ApplicationPages.Calendar
{
	// Token: 0x02000D98 RID: 3480
	internal static class WhereQueryModifier
	{
		// Token: 0x060095FD RID: 38397 RVA: 0x00404D0C File Offset: 0x00402F0C
		internal static string GetFilterFromOriginalQuery(string orginalQuery)
		{
			XElement xelement = XElement.Parse("<Query>" + orginalQuery + "</Query>").Element("Where");
			if (xelement != null)
			{
				for (;;)
				{
					IEnumerable<XElement> enumerable = from elem in xelement.Descendants("DateRangesOverlap")
						where elem.Parent.Name == "And" || elem.Parent.Name == "Or"
						select elem;
					if (enumerable.Count<XElement>() == 0)
					{
						break;
					}
					XElement dateRange = enumerable.First<XElement>();
					IEnumerable<XElement> enumerable2 = from elem in dateRange.Parent.Elements()
						where elem != dateRange
						select elem;
					if (enumerable2.Count<XElement>() > 0)
					{
						dateRange.Parent.ReplaceWith(enumerable2.First<XElement>());
					}
					else
					{
						dateRange.Parent.Remove();
					}
				}
				xelement.Descendants("DateRangesOverlap").Remove<XElement>();
				if (xelement.Elements().Count<XElement>() > 0)
				{
					return xelement.Elements().First<XElement>().ToString();
				}
			}
			return null;
		}

		// Token: 0x060095FE RID: 38398 RVA: 0x00404E24 File Offset: 0x00403024
		internal static string ReplaceDateRangeOverlap(string query, DateTime begin, DateTime end, string fieldBegin, string fieldEnd)
		{
			XmlDocument xmlDocument = WhereQueryModifier.CreateQueryDocument(query);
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

		// Token: 0x060095FF RID: 38399 RVA: 0x00404F60 File Offset: 0x00403160
		internal static string ModifyQueryForSingleColumnPossibilities(string query, DateTime begin, DateTime end, string fieldBegin, string fieldEnd)
		{
			XmlDocument doc = WhereQueryModifier.CreateQueryDocument(query);
			XmlNode firstChild = doc.FirstChild.FirstChild;
			XmlNode xmlNode = doc.CreateElement("Or");
			XmlNode xmlNode2 = null;
			bool flag = false;
			if (firstChild.FirstChild.FirstChild.Name == "And")
			{
				XmlNode xmlNode3 = firstChild.FirstChild.LastChild.CloneNode(true);
				xmlNode2 = doc.CreateElement("And");
				xmlNode2.AppendChild(xmlNode3);
				flag = true;
			}
			xmlNode.AppendChild(firstChild.RemoveChild(firstChild.FirstChild));
			firstChild.AppendChild(xmlNode);
			XmlNode xmlNode4 = doc.CreateElement("Or");
			xmlNode.AppendChild(xmlNode4);
			Func<string, string, XmlNode> func = delegate(string nullField, string nonNullField)
			{
				XmlNode xmlNode7 = doc.CreateElement("And");
				XmlNode xmlNode8 = doc.CreateElement("IsNull");
				XmlNode xmlNode9 = doc.CreateElement("FieldRef");
				XmlAttribute xmlAttribute = doc.CreateAttribute("Name");
				xmlAttribute.Value = nullField;
				xmlNode9.Attributes.Append(xmlAttribute);
				xmlNode8.AppendChild(xmlNode9);
				xmlNode7.AppendChild(xmlNode8);
				StringBuilder stringBuilder = new StringBuilder();
				QueryXmlBuilder.BuildDateRegionSection(stringBuilder, begin, end, nonNullField, nonNullField);
				XmlNode xmlNode10 = doc.CreateElement("And");
				xmlNode10.InnerXml = stringBuilder.ToString();
				xmlNode7.AppendChild(xmlNode10);
				return xmlNode7;
			};
			XmlNode xmlNode5;
			XmlNode xmlNode6;
			if (flag)
			{
				xmlNode5 = xmlNode2;
				xmlNode6 = xmlNode2.CloneNode(true);
				xmlNode5.AppendChild(func(fieldBegin, fieldEnd));
				xmlNode6.AppendChild(func(fieldEnd, fieldBegin));
			}
			else
			{
				xmlNode5 = func(fieldBegin, fieldEnd);
				xmlNode6 = func(fieldEnd, fieldBegin);
			}
			xmlNode4.AppendChild(xmlNode5);
			xmlNode4.AppendChild(xmlNode6);
			return doc.DocumentElement.InnerXml;
		}

		// Token: 0x06009600 RID: 38400 RVA: 0x004050C0 File Offset: 0x004032C0
		internal static string AppendEntityFilter(string query, string fieldName, IList<int> ids)
		{
			StringBuilder stringBuilder = new StringBuilder();
			QueryXmlBuilder.BuildInSection(stringBuilder, fieldName, true, ids);
			return WhereQueryModifier.AppendCondition(query, stringBuilder.ToString());
		}

		// Token: 0x06009601 RID: 38401 RVA: 0x004050E8 File Offset: 0x004032E8
		internal static string AppendIDRange(string query, long from, long to)
		{
			StringBuilder stringBuilder = new StringBuilder();
			QueryXmlBuilder.BuildIDRangeSection(stringBuilder, from, to);
			return WhereQueryModifier.AppendCondition(query, stringBuilder.ToString());
		}

		// Token: 0x06009602 RID: 38402 RVA: 0x00405110 File Offset: 0x00403310
		internal static string GenerateExceptionQuery(IList<int> ids)
		{
			StringBuilder stringBuilder = new StringBuilder("<Where>");
			QueryXmlBuilder.BuildExceptionItemSection(stringBuilder, "MasterSeriesItemID", ids);
			stringBuilder.Append("</Where>");
			return stringBuilder.ToString();
		}

		// Token: 0x06009603 RID: 38403 RVA: 0x00405148 File Offset: 0x00403348
		internal static string AppendCondition(string query, string condition)
		{
			XmlDocument xmlDocument = WhereQueryModifier.CreateQueryDocument(query);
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

		// Token: 0x06009604 RID: 38404 RVA: 0x004051E4 File Offset: 0x004033E4
		private static XmlDocument CreateQueryDocument(string query)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.LoadXml("<Query>" + query + "</Query>");
			return xmlDocument;
		}
	}
}
