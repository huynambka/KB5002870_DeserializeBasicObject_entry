using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages;

internal static class SqlMethods
{
	internal static bool SqlQueryToXml(string in_command, out XmlDocument out_doc)
	{
		out_doc = null;
		ParseContext parseContext = new ParseContext(new SubString(in_command));
		SQLPParser.parseSqlStmt(parseContext);
		if (!parseContext.errorLogged())
		{
			out_doc = parseContext.ParentDoc;
		}
		return out_doc != null;
	}

	internal static bool XmlToSqlQuery(XmlDocument in_doc, out string out_result)
	{
		out_result = null;
		WriteContext writeContext = new WriteContext(in_doc.DocumentElement);
		SQLPWriter.writeSqlStmt(writeContext);
		if (writeContext.errorLogged())
		{
			return false;
		}
		out_result = writeContext.output();
		return true;
	}

	internal static XmlDocument BuildSimpleTopString(int rowCount, bool bPercent, bool bWithTies)
	{
		return BuildSimpleTopString(rowCount.ToString(CultureInfo.InvariantCulture), bPercent, bWithTies);
	}

	internal static XmlDocument BuildSimpleTopString(string rowCount, bool bPercent, bool bWithTies)
	{
		if (string.IsNullOrEmpty(rowCount))
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "root", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlDocument.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Top", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode.AppendChild(xmlNode2);
		XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "N", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode3.InnerText = rowCount;
		xmlNode2.AppendChild(xmlNode3);
		if (bPercent)
		{
			XmlNode newChild = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Pct", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode2.AppendChild(newChild);
		}
		if (bWithTies)
		{
			XmlNode newChild2 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "WithTies", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode2.AppendChild(newChild2);
		}
		return xmlDocument;
	}

	internal static XmlDocument BuildSimpleWhereString(string filterField, Parameter param)
	{
		return BuildSimpleWhereRelopString(filterField, param, "Eq");
	}

	private static string CanonicalizeFieldName(string fieldName)
	{
		return '[' + XmlConvert.DecodeName(fieldName) + ']';
	}

	internal static XmlDocument BuildSimpleWhereRelopString(string filterField, Parameter param, string filterOperation)
	{
		if (param == null || param.DefaultValue == null)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "root", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlDocument.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Where", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode.AppendChild(xmlNode2);
		if (string.IsNullOrEmpty(filterField))
		{
			return xmlDocument;
		}
		XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Predicate", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode2.AppendChild(xmlNode3);
		XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Left", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode3.AppendChild(xmlNode4);
		XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "ColumnRef", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode4.AppendChild(xmlNode5);
		XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Column", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode6.InnerText = CanonicalizeFieldName(filterField);
		xmlNode5.AppendChild(xmlNode6);
		XmlNode xmlNode7 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Relop", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode3.AppendChild(xmlNode7);
		XmlNode newChild = xmlDocument.CreateNode(XmlNodeType.Element, "ot", filterOperation, "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode7.AppendChild(newChild);
		XmlNode xmlNode8 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Right", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode3.AppendChild(xmlNode8);
		XmlNode xmlNode9 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Param", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode8.AppendChild(xmlNode9);
		XmlNode xmlNode10 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Name", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode10.InnerText = param.Name;
		xmlNode9.AppendChild(xmlNode10);
		return xmlDocument;
	}

	internal static XmlDocument BuildSimpleOrderByString(string orderByField, string sortdir)
	{
		if (string.IsNullOrEmpty(orderByField))
		{
			return null;
		}
		string name = "Desc";
		if (sortdir == "ascending")
		{
			name = "Asc";
		}
		XmlDocument xmlDocument = new XmlDocument();
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlDocument.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, "root", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlDocument.AppendChild(xmlNode);
		XmlNode xmlNode2 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "OrderBy", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode.AppendChild(xmlNode2);
		XmlNode xmlNode3 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "List", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode2.AppendChild(xmlNode3);
		XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "ColumnRef", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode3.AppendChild(xmlNode4);
		XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Column", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode5.InnerText = CanonicalizeFieldName(orderByField);
		xmlNode4.AppendChild(xmlNode5);
		XmlNode newChild = xmlDocument.CreateNode(XmlNodeType.Element, "ot", name, "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		xmlNode3.AppendChild(newChild);
		return xmlDocument;
	}

	internal static bool IsSelectStatement(XmlDocument xmlQueryDoc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt/Query/From", xmlNamespaceManager);
		return xmlNode != null;
	}

	internal static bool HasTopStatement(XmlDocument xmlQueryDoc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt/Query/Top", xmlNamespaceManager);
		return xmlNode != null;
	}

	internal static bool SetDistinct(XmlDocument xmlQueryDoc, string fieldName)
	{
		if (xmlQueryDoc == null)
		{
			return false;
		}
		XmlNode documentElement = xmlQueryDoc.DocumentElement;
		XmlNamespaceManager nsmgr = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		XmlNode xmlNode = documentElement.SelectSingleNode("//*[local-name()='Query']", nsmgr);
		XmlNode xmlNode2 = xmlNode.SelectSingleNode("*[local-name()='Selection']", nsmgr);
		XmlNode newChild = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "Selection", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		newChild = xmlNode.InsertBefore(newChild, (xmlNode2 == null) ? xmlNode.FirstChild : xmlNode2);
		XmlNode xmlNode3 = null;
		if (xmlNode2 != null)
		{
			xmlNode3 = xmlNode2.SelectSingleNode("preceding::*[local-name()='Distinct']", nsmgr);
			if (xmlNode3 != null)
			{
				xmlNode.RemoveChild(newChild);
				newChild = xmlNode2;
			}
			else
			{
				xmlNode.RemoveChild(xmlNode2);
			}
		}
		if (xmlNode3 == null)
		{
			xmlNode3 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "Distinct", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode3 = xmlNode.InsertBefore(xmlNode3, newChild);
		}
		XmlNode newChild2 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "Field", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		newChild2 = newChild.AppendChild(newChild2);
		XmlNode newChild3 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "ColumnRef", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		newChild3 = newChild2.AppendChild(newChild3);
		XmlNode newChild4 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "Column", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		newChild4 = newChild3.AppendChild(newChild4);
		if (!string.IsNullOrEmpty(fieldName) && fieldName[0] == '@')
		{
			fieldName = fieldName.Substring(1);
		}
		newChild4.InnerText = CanonicalizeFieldName(fieldName);
		XmlNode xmlNode4 = xmlQueryDoc.SelectSingleNode("//SelectStmt/OrderBy", nsmgr);
		xmlNode4?.ParentNode.RemoveChild(xmlNode4);
		return true;
	}

	internal static bool SetWhere(XmlDocument xmlQueryDoc, XmlDocument xmlWhereClause)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlQueryDoc.DocumentElement.SelectSingleNode("//*[local-name()='Where']", xmlNamespaceManager);
		XmlNode xmlNode2 = null;
		XmlNode xmlNode3 = null;
		if (xmlWhereClause != null)
		{
			xmlNode2 = xmlWhereClause.DocumentElement;
			xmlNode2 = xmlQueryDoc.ImportNode(xmlNode2, deep: true);
			if (xmlNode2 == null)
			{
				return false;
			}
			xmlNode3 = xmlNode2.SelectSingleNode("//ot:Where", xmlNamespaceManager);
			xmlNode3 = xmlQueryDoc.ImportNode(xmlNode3, deep: true);
		}
		if (xmlNode3 != null && xmlNode3.HasChildNodes)
		{
			if (xmlNode != null)
			{
				XmlNode newChild = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "And", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
				newChild = xmlNode.AppendChild(newChild);
				newChild.AppendChild(xmlNode.FirstChild);
				newChild.AppendChild(xmlNode3.FirstChild);
			}
			else
			{
				XmlNode xmlNode4 = xmlQueryDoc.SelectSingleNode("//SelectStmt/Query/From", xmlNamespaceManager);
				if (xmlNode4 == null)
				{
					return false;
				}
				XmlNode nextSibling = xmlNode4.NextSibling;
				if (nextSibling == null)
				{
					xmlNode4.ParentNode.AppendChild(xmlNode3);
				}
				else
				{
					xmlNode4.ParentNode.InsertBefore(xmlNode3, nextSibling);
				}
			}
		}
		return true;
	}

	internal static bool RemoveWhere(XmlDocument xmlQueryDoc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlQueryDoc.DocumentElement.SelectSingleNode("//SelectStmt/Where", xmlNamespaceManager);
		if (xmlNode != null)
		{
			xmlNode.ParentNode.RemoveChild(xmlNode);
			return true;
		}
		return false;
	}

	internal static bool Canonicalize(XmlDocument xmlQueryDoc)
	{
		if (xmlQueryDoc == null)
		{
			return false;
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt/OrderBy", xmlNamespaceManager);
		if (xmlNode == null)
		{
			return true;
		}
		XmlNodeList xmlNodeList = xmlNode.SelectNodes("List/*[local-name()='ColumnRef']", xmlNamespaceManager);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (XmlNode item in xmlNodeList)
		{
			XmlNode firstChild = item.FirstChild;
			if (firstChild == null)
			{
				return false;
			}
			string innerText = firstChild.InnerText;
			if (dictionary.ContainsKey(innerText))
			{
				XmlNode nextSibling = item.NextSibling;
				if (nextSibling != null && nextSibling.LocalName != "ColumnRef")
				{
					nextSibling.ParentNode.RemoveChild(nextSibling);
				}
				item.ParentNode.RemoveChild(item);
			}
			else
			{
				dictionary.Add(innerText, null);
			}
		}
		return true;
	}

	internal static bool SetOrderBy(XmlDocument xmlQueryDoc, XmlDocument xmlOrderByClause)
	{
		if (xmlOrderByClause == null)
		{
			return false;
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt/OrderBy", xmlNamespaceManager);
		XmlNode firstChild = xmlOrderByClause.DocumentElement.FirstChild;
		firstChild = xmlQueryDoc.ImportNode(firstChild, deep: true);
		if (xmlNode != null)
		{
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("List", xmlNamespaceManager);
			if (xmlNode2 == null)
			{
				xmlNode2 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "List", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
				xmlNode2 = xmlNode.AppendChild(xmlNode2);
			}
			if (xmlNode2 != null)
			{
				firstChild = firstChild.FirstChild;
				int count = firstChild.ChildNodes.Count;
				for (int i = 0; i < count; i++)
				{
					xmlNode2.AppendChild(firstChild.ChildNodes[0]);
				}
			}
		}
		else
		{
			xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt", xmlNamespaceManager);
			if (xmlNode == null)
			{
				return false;
			}
			xmlNode.AppendChild(firstChild);
		}
		return true;
	}

	internal static bool RemoveOrderBy(XmlDocument xmlQueryDoc)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt/OrderBy", xmlNamespaceManager);
		if (xmlNode != null)
		{
			xmlNode.ParentNode.RemoveChild(xmlNode);
			return true;
		}
		return false;
	}

	internal static bool SetTop(XmlDocument xmlQueryDoc, XmlDocument xmlTopClause)
	{
		if (xmlTopClause == null)
		{
			return false;
		}
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
		xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
		XmlNode xmlNode = xmlQueryDoc.DocumentElement.SelectSingleNode("//SelectStmt/Query", xmlNamespaceManager);
		if (xmlNode == null)
		{
			return false;
		}
		XmlNode firstChild = xmlTopClause.DocumentElement.FirstChild;
		firstChild = xmlQueryDoc.ImportNode(firstChild, deep: true);
		xmlNode.InsertBefore(firstChild, xmlNode.FirstChild);
		return true;
	}
}
