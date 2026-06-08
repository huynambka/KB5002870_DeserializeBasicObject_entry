using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web.UI.WebControls;
using System.Xml;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002F3D RID: 12093
	internal static class SqlMethods
	{
		// Token: 0x0601D563 RID: 120163 RVA: 0x00A0D3E8 File Offset: 0x00A0B5E8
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

		// Token: 0x0601D564 RID: 120164 RVA: 0x00A0D424 File Offset: 0x00A0B624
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

		// Token: 0x0601D565 RID: 120165 RVA: 0x00A0D459 File Offset: 0x00A0B659
		internal static XmlDocument BuildSimpleTopString(int rowCount, bool bPercent, bool bWithTies)
		{
			return SqlMethods.BuildSimpleTopString(rowCount.ToString(CultureInfo.InvariantCulture), bPercent, bWithTies);
		}

		// Token: 0x0601D566 RID: 120166 RVA: 0x00A0D470 File Offset: 0x00A0B670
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
				XmlNode xmlNode4 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Pct", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
				xmlNode2.AppendChild(xmlNode4);
			}
			if (bWithTies)
			{
				XmlNode xmlNode5 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "WithTies", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
				xmlNode2.AppendChild(xmlNode5);
			}
			return xmlDocument;
		}

		// Token: 0x0601D567 RID: 120167 RVA: 0x00A0D554 File Offset: 0x00A0B754
		internal static XmlDocument BuildSimpleWhereString(string filterField, Parameter param)
		{
			return SqlMethods.BuildSimpleWhereRelopString(filterField, param, "Eq");
		}

		// Token: 0x0601D568 RID: 120168 RVA: 0x00A0D562 File Offset: 0x00A0B762
		private static string CanonicalizeFieldName(string fieldName)
		{
			return '[' + XmlConvert.DecodeName(fieldName) + ']';
		}

		// Token: 0x0601D569 RID: 120169 RVA: 0x00A0D580 File Offset: 0x00A0B780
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
			xmlNode6.InnerText = SqlMethods.CanonicalizeFieldName(filterField);
			xmlNode5.AppendChild(xmlNode6);
			XmlNode xmlNode7 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Relop", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode3.AppendChild(xmlNode7);
			XmlNode xmlNode8 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", filterOperation, "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode7.AppendChild(xmlNode8);
			XmlNode xmlNode9 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Right", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode3.AppendChild(xmlNode9);
			XmlNode xmlNode10 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Param", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode9.AppendChild(xmlNode10);
			XmlNode xmlNode11 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", "Name", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode11.InnerText = param.Name;
			xmlNode10.AppendChild(xmlNode11);
			return xmlDocument;
		}

		// Token: 0x0601D56A RID: 120170 RVA: 0x00A0D748 File Offset: 0x00A0B948
		internal static XmlDocument BuildSimpleOrderByString(string orderByField, string sortdir)
		{
			if (string.IsNullOrEmpty(orderByField))
			{
				return null;
			}
			string text = "Desc";
			if (sortdir == "ascending")
			{
				text = "Asc";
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
			xmlNode5.InnerText = SqlMethods.CanonicalizeFieldName(orderByField);
			xmlNode4.AppendChild(xmlNode5);
			XmlNode xmlNode6 = xmlDocument.CreateNode(XmlNodeType.Element, "ot", text, "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode3.AppendChild(xmlNode6);
			return xmlDocument;
		}

		// Token: 0x0601D56B RID: 120171 RVA: 0x00A0D868 File Offset: 0x00A0BA68
		internal static bool IsSelectStatement(XmlDocument xmlQueryDoc)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
			xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			XmlNode xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt/Query/From", xmlNamespaceManager);
			return xmlNode != null;
		}

		// Token: 0x0601D56C RID: 120172 RVA: 0x00A0D8A8 File Offset: 0x00A0BAA8
		internal static bool HasTopStatement(XmlDocument xmlQueryDoc)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
			xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			XmlNode xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt/Query/Top", xmlNamespaceManager);
			return xmlNode != null;
		}

		// Token: 0x0601D56D RID: 120173 RVA: 0x00A0D8E8 File Offset: 0x00A0BAE8
		internal static bool SetDistinct(XmlDocument xmlQueryDoc, string fieldName)
		{
			if (xmlQueryDoc == null)
			{
				return false;
			}
			XmlNode documentElement = xmlQueryDoc.DocumentElement;
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
			XmlNode xmlNode = documentElement.SelectSingleNode("//*[local-name()='Query']", xmlNamespaceManager);
			XmlNode xmlNode2 = xmlNode.SelectSingleNode("*[local-name()='Selection']", xmlNamespaceManager);
			XmlNode xmlNode3 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "Selection", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode3 = xmlNode.InsertBefore(xmlNode3, (xmlNode2 == null) ? xmlNode.FirstChild : xmlNode2);
			XmlNode xmlNode4 = null;
			if (xmlNode2 != null)
			{
				xmlNode4 = xmlNode2.SelectSingleNode("preceding::*[local-name()='Distinct']", xmlNamespaceManager);
				if (xmlNode4 != null)
				{
					xmlNode.RemoveChild(xmlNode3);
					xmlNode3 = xmlNode2;
				}
				else
				{
					xmlNode.RemoveChild(xmlNode2);
				}
			}
			if (xmlNode4 == null)
			{
				xmlNode4 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "Distinct", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
				xmlNode4 = xmlNode.InsertBefore(xmlNode4, xmlNode3);
			}
			XmlNode xmlNode5 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "Field", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode5 = xmlNode3.AppendChild(xmlNode5);
			XmlNode xmlNode6 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "ColumnRef", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode6 = xmlNode5.AppendChild(xmlNode6);
			XmlNode xmlNode7 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "Column", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			xmlNode7 = xmlNode6.AppendChild(xmlNode7);
			if (!string.IsNullOrEmpty(fieldName) && fieldName[0] == '@')
			{
				fieldName = fieldName.Substring(1);
			}
			xmlNode7.InnerText = SqlMethods.CanonicalizeFieldName(fieldName);
			XmlNode xmlNode8 = xmlQueryDoc.SelectSingleNode("//SelectStmt/OrderBy", xmlNamespaceManager);
			if (xmlNode8 != null)
			{
				xmlNode8.ParentNode.RemoveChild(xmlNode8);
			}
			return true;
		}

		// Token: 0x0601D56E RID: 120174 RVA: 0x00A0DA60 File Offset: 0x00A0BC60
		internal static bool SetWhere(XmlDocument xmlQueryDoc, XmlDocument xmlWhereClause)
		{
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
			xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			XmlNode xmlNode = xmlQueryDoc.DocumentElement.SelectSingleNode("//*[local-name()='Where']", xmlNamespaceManager);
			XmlNode xmlNode2 = null;
			if (xmlWhereClause != null)
			{
				XmlNode xmlNode3 = xmlWhereClause.DocumentElement;
				xmlNode3 = xmlQueryDoc.ImportNode(xmlNode3, true);
				if (xmlNode3 == null)
				{
					return false;
				}
				xmlNode2 = xmlNode3.SelectSingleNode("//ot:Where", xmlNamespaceManager);
				xmlNode2 = xmlQueryDoc.ImportNode(xmlNode2, true);
			}
			if (xmlNode2 != null && xmlNode2.HasChildNodes)
			{
				if (xmlNode != null)
				{
					XmlNode xmlNode4 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "And", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
					xmlNode4 = xmlNode.AppendChild(xmlNode4);
					xmlNode4.AppendChild(xmlNode.FirstChild);
					xmlNode4.AppendChild(xmlNode2.FirstChild);
				}
				else
				{
					XmlNode xmlNode5 = xmlQueryDoc.SelectSingleNode("//SelectStmt/Query/From", xmlNamespaceManager);
					if (xmlNode5 == null)
					{
						return false;
					}
					XmlNode nextSibling = xmlNode5.NextSibling;
					if (nextSibling == null)
					{
						xmlNode5.ParentNode.AppendChild(xmlNode2);
					}
					else
					{
						xmlNode5.ParentNode.InsertBefore(xmlNode2, nextSibling);
					}
				}
			}
			return true;
		}

		// Token: 0x0601D56F RID: 120175 RVA: 0x00A0DB64 File Offset: 0x00A0BD64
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

		// Token: 0x0601D570 RID: 120176 RVA: 0x00A0DBB4 File Offset: 0x00A0BDB4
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
			foreach (object obj in xmlNodeList)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				XmlNode firstChild = xmlNode2.FirstChild;
				if (firstChild == null)
				{
					return false;
				}
				string innerText = firstChild.InnerText;
				if (dictionary.ContainsKey(innerText))
				{
					XmlNode nextSibling = xmlNode2.NextSibling;
					if (nextSibling != null && nextSibling.LocalName != "ColumnRef")
					{
						nextSibling.ParentNode.RemoveChild(nextSibling);
					}
					xmlNode2.ParentNode.RemoveChild(xmlNode2);
				}
				else
				{
					dictionary.Add(innerText, null);
				}
			}
			return true;
		}

		// Token: 0x0601D571 RID: 120177 RVA: 0x00A0DCC8 File Offset: 0x00A0BEC8
		internal static bool SetOrderBy(XmlDocument xmlQueryDoc, XmlDocument xmlOrderByClause)
		{
			if (xmlOrderByClause == null)
			{
				return false;
			}
			XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(xmlQueryDoc.NameTable);
			xmlNamespaceManager.AddNamespace("ot", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
			XmlNode xmlNode = xmlQueryDoc.SelectSingleNode("//SelectStmt/OrderBy", xmlNamespaceManager);
			XmlNode xmlNode2 = xmlOrderByClause.DocumentElement.FirstChild;
			xmlNode2 = xmlQueryDoc.ImportNode(xmlNode2, true);
			if (xmlNode != null)
			{
				XmlNode xmlNode3 = xmlNode.SelectSingleNode("List", xmlNamespaceManager);
				if (xmlNode3 == null)
				{
					xmlNode3 = xmlQueryDoc.CreateNode(XmlNodeType.Element, "ot", "List", "http://schemas.microsoft.com/frontpage/sqlparse/outputtag");
					xmlNode3 = xmlNode.AppendChild(xmlNode3);
				}
				if (xmlNode3 != null)
				{
					xmlNode2 = xmlNode2.FirstChild;
					int count = xmlNode2.ChildNodes.Count;
					for (int i = 0; i < count; i++)
					{
						xmlNode3.AppendChild(xmlNode2.ChildNodes[0]);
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
				xmlNode.AppendChild(xmlNode2);
			}
			return true;
		}

		// Token: 0x0601D572 RID: 120178 RVA: 0x00A0DDA4 File Offset: 0x00A0BFA4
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

		// Token: 0x0601D573 RID: 120179 RVA: 0x00A0DDF0 File Offset: 0x00A0BFF0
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
			XmlNode xmlNode2 = xmlTopClause.DocumentElement.FirstChild;
			xmlNode2 = xmlQueryDoc.ImportNode(xmlNode2, true);
			xmlNode.InsertBefore(xmlNode2, xmlNode.FirstChild);
			return true;
		}
	}
}
