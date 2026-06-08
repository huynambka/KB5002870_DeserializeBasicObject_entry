using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint
{
	// Token: 0x02001508 RID: 5384
	internal static class SPListItemEntityCollectionCamlQueryBuilderUtilities
	{
		// Token: 0x0600DBAA RID: 56234 RVA: 0x0056711C File Offset: 0x0056531C
		internal static void SetOrderBy<T>(XmlWriter writer, IList<EdmParserNode> orderBys, SPListItemEntityCollectionCamlQueryBuilderUtilities.SetFieldRefDelegate<T> setFieldRef)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (setFieldRef == null)
			{
				throw new ArgumentNullException("setFieldRef");
			}
			if (orderBys == null || orderBys.Count == 0)
			{
				return;
			}
			writer.WriteStartElement("OrderBy");
			writer.WriteAttributeString("Override", "TRUE");
			foreach (EdmParserNode edmParserNode in orderBys)
			{
				string orderByInc = "TRUE";
				if (edmParserNode.TokenType == Tokens.Desc)
				{
					orderByInc = "FALSE";
				}
				EdmParserNode exp = edmParserNode.Exp1;
				if (exp.NodeType != EdmParserNodeType.Id)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
				}
				setFieldRef(writer, exp.TokenValue, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.OrderBy, delegate(XmlWriter w)
				{
					w.WriteAttributeString("Ascending", orderByInc);
				});
			}
			writer.WriteEndElement();
		}

		// Token: 0x0600DBAB RID: 56235 RVA: 0x00567238 File Offset: 0x00565438
		internal static void SetWhere<T>(XmlWriter writer, EdmParserNode parseNode, SPListItemEntityCollectionCamlQueryBuilderUtilities.SetFieldRefDelegate<T> setFieldRef, SPListItemEntityCollectionCamlQueryBuilderUtilities.SetValueDelegate<T> setValue, SPListItemEntityCollectionCamlQueryBuilderUtilities.GetConvertedValueDelegate getConvertedValue = null)
		{
			SPListItemEntityCollectionCamlQueryBuilderUtilities.GetConvertedValueDelegate getConvertedValueDelegate = null;
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			if (setFieldRef == null)
			{
				throw new ArgumentNullException("setFieldRef");
			}
			if (setValue == null)
			{
				throw new ArgumentNullException("setValue");
			}
			if (parseNode == null)
			{
				return;
			}
			SPListItemEntityCollectionCamlQueryBuilderUtilities.GetConvertedValueDelegate getConvertedValueDelegate2;
			if (getConvertedValue == null)
			{
				if (getConvertedValueDelegate == null)
				{
					getConvertedValueDelegate = (string field, EdmParserNode node) => node.Value;
				}
				getConvertedValueDelegate2 = getConvertedValueDelegate;
			}
			else
			{
				getConvertedValueDelegate2 = (string field, EdmParserNode node) => getConvertedValue(field, node) ?? "";
			}
			writer.WriteStartElement("Where");
			SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhereInternal<T>(writer, parseNode, setFieldRef, setValue, getConvertedValueDelegate2);
			writer.WriteEndElement();
		}

		// Token: 0x0600DBAC RID: 56236 RVA: 0x005672D0 File Offset: 0x005654D0
		private static void SetWhereInternal<T>(XmlWriter writer, EdmParserNode parseNode, SPListItemEntityCollectionCamlQueryBuilderUtilities.SetFieldRefDelegate<T> setFieldRef, SPListItemEntityCollectionCamlQueryBuilderUtilities.SetValueDelegate<T> setValue, SPListItemEntityCollectionCamlQueryBuilderUtilities.GetConvertedValueDelegate getConvertedValue)
		{
			switch (parseNode.NodeType)
			{
			case EdmParserNodeType.Id:
				writer.WriteStartElement("Eq");
				setFieldRef(writer, parseNode.Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where, null);
				writer.WriteStartElement("Value");
				writer.WriteAttributeString("Type", "Boolean");
				writer.WriteValue("TRUE");
				writer.WriteEndElement();
				writer.WriteEndElement();
				return;
			case EdmParserNodeType.MethodCall:
				if (parseNode.NodeList.Count != 2)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidFunction", new object[] { parseNode.Value }));
				}
				if (parseNode.Value == "substringof")
				{
					if (parseNode.NodeList[0].NodeType != EdmParserNodeType.Literal || parseNode.NodeList[0].TokenType != Tokens.String || parseNode.NodeList[1].NodeType != EdmParserNodeType.Id)
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidFunction", new object[] { parseNode.Value }));
					}
					writer.WriteStartElement("Contains");
					setFieldRef(writer, parseNode.NodeList[1].Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where, null);
					writer.WriteStartElement("Value");
					writer.WriteAttributeString("Type", "Text");
					writer.WriteValue(parseNode.NodeList[0].Value);
					writer.WriteEndElement();
					writer.WriteEndElement();
					return;
				}
				else
				{
					if (!(parseNode.Value == "startswith"))
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidFunction", new object[] { parseNode.Value }));
					}
					if (parseNode.NodeList[0].NodeType != EdmParserNodeType.Id || parseNode.NodeList[1].NodeType != EdmParserNodeType.Literal || parseNode.NodeList[1].TokenType != Tokens.String)
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidFunction", new object[] { parseNode.Value }));
					}
					writer.WriteStartElement("BeginsWith");
					setFieldRef(writer, parseNode.NodeList[0].Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where, null);
					writer.WriteStartElement("Value");
					writer.WriteAttributeString("Type", "Text");
					writer.WriteValue(getConvertedValue(parseNode.NodeList[0].Value, parseNode.NodeList[1]));
					writer.WriteEndElement();
					writer.WriteEndElement();
					return;
				}
				break;
			case EdmParserNodeType.UnaryOp:
				if (parseNode.TokenType == Tokens.Not)
				{
					writer.WriteStartElement("Eq");
					SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhereInternal<T>(writer, parseNode.Exp1, setFieldRef, setValue, getConvertedValue);
					writer.WriteStartElement("Value");
					writer.WriteAttributeString("Type", "Boolean");
					writer.WriteValue("TRUE");
					writer.WriteEndElement();
					writer.WriteEndElement();
					return;
				}
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
			case EdmParserNodeType.BinaryOp:
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhereBinaryOp<T>(writer, parseNode, setFieldRef, setValue, getConvertedValue);
				return;
			default:
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
			}
		}

		// Token: 0x0600DBAD RID: 56237 RVA: 0x005675F4 File Offset: 0x005657F4
		private static void SetWhereBinaryOp<T>(XmlWriter writer, EdmParserNode parseNode, SPListItemEntityCollectionCamlQueryBuilderUtilities.SetFieldRefDelegate<T> setFieldRef, SPListItemEntityCollectionCamlQueryBuilderUtilities.SetValueDelegate<T> setValue, SPListItemEntityCollectionCamlQueryBuilderUtilities.GetConvertedValueDelegate getConvertedValue)
		{
			if (parseNode.TokenType == Tokens.And || parseNode.TokenType == Tokens.Or)
			{
				writer.WriteStartElement((parseNode.TokenType == Tokens.And) ? "And" : "Or");
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhereInternal<T>(writer, parseNode.Exp1, setFieldRef, setValue, getConvertedValue);
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhereInternal<T>(writer, parseNode.Exp2, setFieldRef, setValue, getConvertedValue);
				writer.WriteEndElement();
				return;
			}
			if (parseNode.Exp1.NodeType == EdmParserNodeType.Id)
			{
				if (parseNode.Exp2.TokenType == Tokens.Null)
				{
					SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhereIsNullOp<T>(writer, parseNode.Exp1.Value, parseNode.TokenType, false, setFieldRef);
					return;
				}
				string camlBinaryOperator = SPListItemEntityCollectionCamlQueryBuilderUtilities.GetCamlBinaryOperator(parseNode.TokenType, false);
				writer.WriteStartElement(camlBinaryOperator);
				T t = setFieldRef(writer, parseNode.Exp1.Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where, null);
				if (parseNode.Exp2.NodeType == EdmParserNodeType.Id)
				{
					setFieldRef(writer, parseNode.Exp2.Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where, null);
				}
				else
				{
					if (parseNode.Exp2.NodeType != EdmParserNodeType.Literal)
					{
						throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
					}
					setValue(writer, parseNode.Exp2, t);
				}
				writer.WriteEndElement();
				return;
			}
			else
			{
				if (parseNode.Exp1.NodeType != EdmParserNodeType.Literal || parseNode.Exp2.NodeType != EdmParserNodeType.Id)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
				}
				if (parseNode.Exp1.TokenType == Tokens.Null)
				{
					SPListItemEntityCollectionCamlQueryBuilderUtilities.SetWhereIsNullOp<T>(writer, parseNode.Exp2.Value, parseNode.TokenType, true, setFieldRef);
					return;
				}
				string camlBinaryOperator2 = SPListItemEntityCollectionCamlQueryBuilderUtilities.GetCamlBinaryOperator(parseNode.TokenType, true);
				writer.WriteStartElement(camlBinaryOperator2);
				T t2 = setFieldRef(writer, parseNode.Exp2.Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where, null);
				setValue(writer, parseNode.Exp1, t2);
				writer.WriteEndElement();
				return;
			}
		}

		// Token: 0x0600DBAE RID: 56238 RVA: 0x005677B0 File Offset: 0x005659B0
		private static string GetCamlBinaryOperator(Tokens tokenType, bool reverseOrder)
		{
			switch (tokenType)
			{
			case Tokens.Eq:
				return "Eq";
			case Tokens.Ne:
				return "Neq";
			case Tokens.Lt:
				if (!reverseOrder)
				{
					return "Lt";
				}
				return "Gt";
			case Tokens.Le:
				if (!reverseOrder)
				{
					return "Leq";
				}
				return "Geq";
			case Tokens.Gt:
				if (!reverseOrder)
				{
					return "Gt";
				}
				return "Lt";
			case Tokens.Ge:
				if (!reverseOrder)
				{
					return "Geq";
				}
				return "Leq";
			default:
				throw new SPException();
			}
		}

		// Token: 0x0600DBAF RID: 56239 RVA: 0x00567830 File Offset: 0x00565A30
		private static void SetWhereIsNullOp<T>(XmlWriter writer, string fieldPath, Tokens tokenType, bool reverseOrder, SPListItemEntityCollectionCamlQueryBuilderUtilities.SetFieldRefDelegate<T> setFieldRef)
		{
			if (reverseOrder)
			{
				switch (tokenType)
				{
				case Tokens.Lt:
					tokenType = Tokens.Gt;
					break;
				case Tokens.Le:
					tokenType = Tokens.Ge;
					break;
				case Tokens.Gt:
					tokenType = Tokens.Lt;
					break;
				case Tokens.Ge:
					tokenType = Tokens.Le;
					break;
				}
			}
			switch (tokenType)
			{
			case Tokens.Eq:
			case Tokens.Le:
			case Tokens.Ge:
				writer.WriteStartElement("IsNull");
				setFieldRef(writer, fieldPath, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.WhereIsNull, null);
				writer.WriteEndElement();
				return;
			case Tokens.Ne:
				writer.WriteStartElement("IsNotNull");
				setFieldRef(writer, fieldPath, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.WhereIsNull, null);
				writer.WriteEndElement();
				return;
			case Tokens.Lt:
			case Tokens.Gt:
				SPListItemEntityCollectionCamlQueryBuilderUtilities.SetFalsePredicate(writer);
				return;
			default:
				ULS.SendTraceTag(3410083U, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "Unknown operator {0}", new object[] { tokenType });
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery", new object[0]));
			}
		}

		// Token: 0x0600DBB0 RID: 56240 RVA: 0x00567918 File Offset: 0x00565B18
		private static void SetFalsePredicate(XmlWriter xwriter)
		{
			xwriter.WriteStartElement("Eq");
			xwriter.WriteStartElement("FieldRef");
			xwriter.WriteAttributeString("Name", "ID");
			xwriter.WriteEndElement();
			xwriter.WriteStartElement("Value");
			xwriter.WriteAttributeString("Type", "Counter");
			xwriter.WriteValue("-1");
			xwriter.WriteEndElement();
			xwriter.WriteEndElement();
		}

		// Token: 0x04008ABE RID: 35518
		private const string EdmFunctionSubstringOf = "substringof";

		// Token: 0x04008ABF RID: 35519
		private const string EdmFunctionStartsWith = "startswith";

		// Token: 0x02001509 RID: 5385
		// (Invoke) Token: 0x0600DBB3 RID: 56243
		internal delegate T SetFieldRefDelegate<T>(XmlWriter writer, string fieldPath, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage fieldRefUsage, Action<XmlWriter> attributeAction = null);

		// Token: 0x0200150A RID: 5386
		// (Invoke) Token: 0x0600DBB7 RID: 56247
		internal delegate void SetValueDelegate<T>(XmlWriter writer, EdmParserNode parseNode, T fieldType);

		// Token: 0x0200150B RID: 5387
		// (Invoke) Token: 0x0600DBBB RID: 56251
		internal delegate string GetConvertedValueDelegate(string fieldPath, EdmParserNode parseNode);
	}
}
