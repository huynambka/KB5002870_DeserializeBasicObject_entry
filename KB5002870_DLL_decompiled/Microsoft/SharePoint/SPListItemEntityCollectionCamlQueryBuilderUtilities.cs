using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.SharePoint.Client.Rest;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint;

internal static class SPListItemEntityCollectionCamlQueryBuilderUtilities
{
	internal delegate T SetFieldRefDelegate<T>(XmlWriter writer, string fieldPath, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage fieldRefUsage, Action<XmlWriter> attributeAction = null);

	internal delegate void SetValueDelegate<T>(XmlWriter writer, EdmParserNode parseNode, T fieldType);

	internal delegate string GetConvertedValueDelegate(string fieldPath, EdmParserNode parseNode);

	private const string EdmFunctionSubstringOf = "substringof";

	private const string EdmFunctionStartsWith = "startswith";

	internal static void SetOrderBy<T>(XmlWriter writer, IList<EdmParserNode> orderBys, SetFieldRefDelegate<T> setFieldRef)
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
		foreach (EdmParserNode orderBy in orderBys)
		{
			string orderByInc = "TRUE";
			if (orderBy.TokenType == Tokens.Desc)
			{
				orderByInc = "FALSE";
			}
			EdmParserNode exp = orderBy.Exp1;
			if (exp.NodeType != EdmParserNodeType.Id)
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
			}
			setFieldRef(writer, exp.TokenValue, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.OrderBy, delegate(XmlWriter w)
			{
				w.WriteAttributeString("Ascending", orderByInc);
			});
		}
		writer.WriteEndElement();
	}

	internal static void SetWhere<T>(XmlWriter writer, EdmParserNode parseNode, SetFieldRefDelegate<T> setFieldRef, SetValueDelegate<T> setValue, GetConvertedValueDelegate getConvertedValue = null)
	{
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
		if (parseNode != null)
		{
			GetConvertedValueDelegate getConvertedValue2 = ((getConvertedValue != null) ? ((GetConvertedValueDelegate)((string field, EdmParserNode node) => getConvertedValue(field, node) ?? "")) : ((GetConvertedValueDelegate)((string field, EdmParserNode node) => node.Value)));
			writer.WriteStartElement("Where");
			SetWhereInternal(writer, parseNode, setFieldRef, setValue, getConvertedValue2);
			writer.WriteEndElement();
		}
	}

	private static void SetWhereInternal<T>(XmlWriter writer, EdmParserNode parseNode, SetFieldRefDelegate<T> setFieldRef, SetValueDelegate<T> setValue, GetConvertedValueDelegate getConvertedValue)
	{
		switch (parseNode.NodeType)
		{
		case EdmParserNodeType.BinaryOp:
			SetWhereBinaryOp(writer, parseNode, setFieldRef, setValue, getConvertedValue);
			break;
		case EdmParserNodeType.UnaryOp:
			if (parseNode.TokenType == Tokens.Not)
			{
				writer.WriteStartElement("Eq");
				SetWhereInternal(writer, parseNode.Exp1, setFieldRef, setValue, getConvertedValue);
				writer.WriteStartElement("Value");
				writer.WriteAttributeString("Type", "Boolean");
				writer.WriteValue("TRUE");
				writer.WriteEndElement();
				writer.WriteEndElement();
				break;
			}
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
		case EdmParserNodeType.Id:
			writer.WriteStartElement("Eq");
			setFieldRef(writer, parseNode.Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where);
			writer.WriteStartElement("Value");
			writer.WriteAttributeString("Type", "Boolean");
			writer.WriteValue("TRUE");
			writer.WriteEndElement();
			writer.WriteEndElement();
			break;
		case EdmParserNodeType.MethodCall:
			if (parseNode.NodeList.Count != 2)
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidFunction", parseNode.Value));
			}
			if (parseNode.Value == "substringof")
			{
				if (parseNode.NodeList[0].NodeType != EdmParserNodeType.Literal || parseNode.NodeList[0].TokenType != Tokens.String || parseNode.NodeList[1].NodeType != EdmParserNodeType.Id)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidFunction", parseNode.Value));
				}
				writer.WriteStartElement("Contains");
				setFieldRef(writer, parseNode.NodeList[1].Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where);
				writer.WriteStartElement("Value");
				writer.WriteAttributeString("Type", "Text");
				writer.WriteValue(parseNode.NodeList[0].Value);
				writer.WriteEndElement();
				writer.WriteEndElement();
				break;
			}
			if (parseNode.Value == "startswith")
			{
				if (parseNode.NodeList[0].NodeType != EdmParserNodeType.Id || parseNode.NodeList[1].NodeType != EdmParserNodeType.Literal || parseNode.NodeList[1].TokenType != Tokens.String)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidFunction", parseNode.Value));
				}
				writer.WriteStartElement("BeginsWith");
				setFieldRef(writer, parseNode.NodeList[0].Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where);
				writer.WriteStartElement("Value");
				writer.WriteAttributeString("Type", "Text");
				writer.WriteValue(getConvertedValue(parseNode.NodeList[0].Value, parseNode.NodeList[1]));
				writer.WriteEndElement();
				writer.WriteEndElement();
				break;
			}
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidFunction", parseNode.Value));
		default:
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
		}
	}

	private static void SetWhereBinaryOp<T>(XmlWriter writer, EdmParserNode parseNode, SetFieldRefDelegate<T> setFieldRef, SetValueDelegate<T> setValue, GetConvertedValueDelegate getConvertedValue)
	{
		if (parseNode.TokenType == Tokens.And || parseNode.TokenType == Tokens.Or)
		{
			writer.WriteStartElement((parseNode.TokenType == Tokens.And) ? "And" : "Or");
			SetWhereInternal(writer, parseNode.Exp1, setFieldRef, setValue, getConvertedValue);
			SetWhereInternal(writer, parseNode.Exp2, setFieldRef, setValue, getConvertedValue);
			writer.WriteEndElement();
		}
		else if (parseNode.Exp1.NodeType == EdmParserNodeType.Id)
		{
			if (parseNode.Exp2.TokenType == Tokens.Null)
			{
				SetWhereIsNullOp(writer, parseNode.Exp1.Value, parseNode.TokenType, reverseOrder: false, setFieldRef);
				return;
			}
			string camlBinaryOperator = GetCamlBinaryOperator(parseNode.TokenType, reverseOrder: false);
			writer.WriteStartElement(camlBinaryOperator);
			T fieldType = setFieldRef(writer, parseNode.Exp1.Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where);
			if (parseNode.Exp2.NodeType == EdmParserNodeType.Id)
			{
				setFieldRef(writer, parseNode.Exp2.Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where);
			}
			else
			{
				if (parseNode.Exp2.NodeType != EdmParserNodeType.Literal)
				{
					throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
				}
				setValue(writer, parseNode.Exp2, fieldType);
			}
			writer.WriteEndElement();
		}
		else
		{
			if (parseNode.Exp1.NodeType != EdmParserNodeType.Literal || parseNode.Exp2.NodeType != EdmParserNodeType.Id)
			{
				throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
			}
			if (parseNode.Exp1.TokenType == Tokens.Null)
			{
				SetWhereIsNullOp(writer, parseNode.Exp2.Value, parseNode.TokenType, reverseOrder: true, setFieldRef);
				return;
			}
			string camlBinaryOperator2 = GetCamlBinaryOperator(parseNode.TokenType, reverseOrder: true);
			writer.WriteStartElement(camlBinaryOperator2);
			T fieldType2 = setFieldRef(writer, parseNode.Exp2.Value, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.Where);
			setValue(writer, parseNode.Exp1, fieldType2);
			writer.WriteEndElement();
		}
	}

	private static string GetCamlBinaryOperator(Tokens tokenType, bool reverseOrder)
	{
		switch (tokenType)
		{
		case Tokens.Eq:
			return "Eq";
		case Tokens.Ne:
			return "Neq";
		case Tokens.Le:
			if (!reverseOrder)
			{
				return "Leq";
			}
			return "Geq";
		case Tokens.Lt:
			if (!reverseOrder)
			{
				return "Lt";
			}
			return "Gt";
		case Tokens.Ge:
			if (!reverseOrder)
			{
				return "Geq";
			}
			return "Leq";
		case Tokens.Gt:
			if (!reverseOrder)
			{
				return "Gt";
			}
			return "Lt";
		default:
			throw new SPException();
		}
	}

	private static void SetWhereIsNullOp<T>(XmlWriter writer, string fieldPath, Tokens tokenType, bool reverseOrder, SetFieldRefDelegate<T> setFieldRef)
	{
		if (reverseOrder)
		{
			switch (tokenType)
			{
			case Tokens.Le:
				tokenType = Tokens.Ge;
				break;
			case Tokens.Lt:
				tokenType = Tokens.Gt;
				break;
			case Tokens.Ge:
				tokenType = Tokens.Le;
				break;
			case Tokens.Gt:
				tokenType = Tokens.Lt;
				break;
			}
		}
		switch (tokenType)
		{
		case Tokens.Lt:
		case Tokens.Gt:
			SetFalsePredicate(writer);
			break;
		case Tokens.Eq:
		case Tokens.Le:
		case Tokens.Ge:
			writer.WriteStartElement("IsNull");
			setFieldRef(writer, fieldPath, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.WhereIsNull);
			writer.WriteEndElement();
			break;
		case Tokens.Ne:
			writer.WriteStartElement("IsNotNull");
			setFieldRef(writer, fieldPath, SPListItemEntityCollectionCamlQueryBuilder.FieldRefUsage.WhereIsNull);
			writer.WriteEndElement();
			break;
		default:
			ULS.SendTraceTag(3410083u, ULSCat.msoulscat_WSS_RESTfulListData, ULSTraceLevel.Medium, "Unknown operator {0}", tokenType);
			throw SPListItemEntityMetadata.CreateInvalidQueryException(SPResource.GetString("REST_GenericInvalidQuery"));
		}
	}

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
}
