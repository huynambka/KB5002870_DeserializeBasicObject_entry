using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint;

internal class CAMLSortFilter
{
	internal enum SPDataOperationType
	{
		INVALID,
		Logical,
		Comparison,
		FieldRef,
		Value,
		XML
	}

	internal enum SPDataLogicalOp
	{
		None,
		And,
		Or
	}

	internal class OperatorObject
	{
		public SPDataOperationType opType;

		public SPDataCompOp opComp;

		public SPDataLogicalOp opLogic;

		public OperatorObject lhs;

		public OperatorObject rhs;

		public OperatorObject parent;

		public SPField field;

		public SPFieldType fieldType;

		public string value = string.Empty;

		public override string ToString()
		{
			string text = ((opType == SPDataOperationType.Value || opType == SPDataOperationType.FieldRef) ? (opType.ToString() + "<" + fieldType.ToString() + ">") : opType.ToString());
			text += "(";
			switch (opType)
			{
			case SPDataOperationType.FieldRef:
				text += "'";
				text += value;
				text += "'";
				break;
			case SPDataOperationType.Value:
				text += "'";
				text += value;
				text += "'";
				break;
			default:
				if (lhs != null)
				{
					text += lhs.opType;
				}
				if (rhs != null)
				{
					text += ",";
					text += rhs.opType;
				}
				break;
			case SPDataOperationType.XML:
				break;
			}
			return text + ")";
		}
	}

	public class DataTableComparer : IComparer<int>
	{
		private List<object[]> _rows;

		private int _fieldIndex = -1;

		private bool _isAscending = true;

		private SPField _field;

		public DataTableComparer(List<object[]> rows, int fieldIndex, SPField field, bool isAscending)
		{
			_fieldIndex = fieldIndex;
			_isAscending = isAscending;
			_field = field;
			_rows = rows;
		}

		public int Compare(int rowLhs, int rowRhs)
		{
			string text = (string)_rows[rowLhs][_fieldIndex];
			string text2 = (string)_rows[rowRhs][_fieldIndex];
			int num = 0;
			num = ((text != null && text2 != null) ? _field.Compare(text, text2) : ((text != null) ? 1 : (-1)));
			if (!_isAscending)
			{
				num *= -1;
			}
			return num;
		}
	}

	internal static OperatorObject BuildFilterTree(XmlDocument viewXml, SPList list)
	{
		XmlNode xmlNode = viewXml.SelectSingleNode("View/Query/Where");
		if (xmlNode == null)
		{
			return null;
		}
		return BuildFilterClause(xmlNode.FirstChild, list, null);
	}

	private static OperatorObject BuildFilterClause(XmlNode pos, SPList list, OperatorObject parent)
	{
		if (pos == null)
		{
			throw new SPException("Error parsing CAML query - child not found.");
		}
		try
		{
			SPDataLogicalOp op = (SPDataLogicalOp)Enum.Parse(typeof(SPDataLogicalOp), pos.Name);
			return FillInLogicalOperator(pos, list, op, parent);
		}
		catch (ArgumentException)
		{
			try
			{
				SPDataOperationType op2 = (SPDataOperationType)Enum.Parse(typeof(SPDataOperationType), pos.Name);
				return FillInValueOperator(pos, list, op2, parent);
			}
			catch (ArgumentException)
			{
				try
				{
					SPDataCompOp sPDataCompOp = (SPDataCompOp)Enum.Parse(typeof(SPDataCompOp), pos.Name);
					if (sPDataCompOp == SPDataCompOp.IsNull || sPDataCompOp == SPDataCompOp.IsNotNull)
					{
						return FillInUnaryopComperator(pos, list, sPDataCompOp, parent);
					}
					return FillInBinaryopComperator(pos, list, sPDataCompOp, parent);
				}
				catch (ArgumentException)
				{
				}
			}
		}
		throw new SPException("Error parsing CAML query - unknown operation.");
	}

	private static OperatorObject FillInLogicalOperator(XmlNode pos, SPList list, SPDataLogicalOp op, OperatorObject parentObj)
	{
		if (pos == null || pos.ChildNodes.Count != 2)
		{
			throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_FillInLogicalOperator"));
		}
		OperatorObject operatorObject = new OperatorObject();
		operatorObject.opType = SPDataOperationType.Logical;
		operatorObject.opLogic = op;
		operatorObject.parent = parentObj;
		OperatorObject operatorObject2 = operatorObject;
		operatorObject2.lhs = BuildFilterClause(pos.ChildNodes[0], list, operatorObject2);
		operatorObject2.rhs = BuildFilterClause(pos.ChildNodes[1], list, operatorObject2);
		return operatorObject2;
	}

	private static OperatorObject FillInBinaryopComperator(XmlNode pos, SPList list, SPDataCompOp op, OperatorObject parentObj)
	{
		if (pos == null || !pos.HasChildNodes || pos.ChildNodes.Count > 2)
		{
			throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_FillInComparisonOperator_OneChild"));
		}
		if (pos.ChildNodes[1] == null)
		{
			throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_FillInComparisonOperator_TwoChildren"));
		}
		OperatorObject operatorObject = new OperatorObject();
		operatorObject.opComp = op;
		operatorObject.opType = SPDataOperationType.Comparison;
		operatorObject.parent = parentObj;
		OperatorObject operatorObject2 = operatorObject;
		operatorObject2.opComp = (SPDataCompOp)Enum.Parse(typeof(SPDataCompOp), op.ToString());
		operatorObject2.lhs = BuildFilterClause(pos.ChildNodes[0], list, operatorObject2);
		operatorObject2.rhs = BuildFilterClause(pos.ChildNodes[1], list, operatorObject2);
		return operatorObject2;
	}

	private static OperatorObject FillInUnaryopComperator(XmlNode pos, SPList list, SPDataCompOp op, OperatorObject parentObj)
	{
		if (pos == null || !pos.HasChildNodes || pos.ChildNodes.Count > 1)
		{
			throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_FillInComparisonOperator_OneChild"));
		}
		OperatorObject operatorObject = new OperatorObject();
		operatorObject.opComp = op;
		operatorObject.opType = SPDataOperationType.Comparison;
		operatorObject.parent = parentObj;
		OperatorObject operatorObject2 = operatorObject;
		operatorObject2.lhs = BuildFilterClause(pos.ChildNodes[0], list, operatorObject2);
		return operatorObject2;
	}

	private static OperatorObject FillInValueOperator(XmlNode pos, SPList list, SPDataOperationType op, OperatorObject parentObj)
	{
		OperatorObject operatorObject = new OperatorObject();
		operatorObject.opType = op;
		operatorObject.parent = parentObj;
		OperatorObject operatorObject2 = operatorObject;
		if (operatorObject2.opType == SPDataOperationType.FieldRef)
		{
			operatorObject2.value = pos.Attributes["Name"].Value;
			operatorObject2.field = list.Fields.GetFieldByInternalName(operatorObject2.value, bThrowException: true);
			operatorObject2.fieldType = operatorObject2.field.Type;
			if (!operatorObject2.field.IsOperationSupported(parentObj.opComp))
			{
				throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_UnsupportedType") + operatorObject2.opType);
			}
		}
		else
		{
			if (operatorObject2.opType != SPDataOperationType.Value)
			{
				throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_UnsupportedType") + operatorObject2.opType);
			}
			if (pos.Attributes["Type"] != null)
			{
				operatorObject2.fieldType = (SPFieldType)Enum.Parse(typeof(SPFieldType), pos.Attributes["Type"].Value);
			}
			operatorObject2.value = pos.InnerText;
		}
		return operatorObject2;
	}

	internal static string EvaluateValue(OperatorObject obj, object[] row, Dictionary<string, int> columnsUsed, SPList list)
	{
		string result = null;
		if (obj != null)
		{
			switch (obj.opType)
			{
			case SPDataOperationType.INVALID:
				throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_InvalidOperation"));
			case SPDataOperationType.FieldRef:
				result = row[columnsUsed[obj.value]] as string;
				break;
			case SPDataOperationType.Value:
				result = obj.fieldType switch
				{
					SPFieldType.Boolean => SPField.GetBoolValueFromString(obj.value, list.ParentWeb.UICulture.LCID) ? "1" : "0", 
					SPFieldType.Number => (!string.IsNullOrEmpty(obj.value)) ? obj.value : "0", 
					SPFieldType.DateTime => SPFieldDateTime.GetFieldValueInternal(list.ParentWeb, obj.value, SPDateFormat.DateTime, bToUtc: false).ToString("yyyy-MM-dd HH:mm:ss:fff", CultureInfo.InvariantCulture), 
					_ => obj.value, 
				};
				break;
			}
		}
		return result;
	}

	internal static bool EvaluateFilterTree(OperatorObject obj, object[] row, Dictionary<string, int> columnsUsed, SPList list)
	{
		bool result = true;
		if (obj != null)
		{
			switch (obj.opType)
			{
			case SPDataOperationType.INVALID:
				throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_InvalidOperation"));
			case SPDataOperationType.Logical:
				result = obj.opLogic switch
				{
					SPDataLogicalOp.And => EvaluateFilterTree(obj.lhs, row, columnsUsed, list) && EvaluateFilterTree(obj.rhs, row, columnsUsed, list), 
					SPDataLogicalOp.Or => EvaluateFilterTree(obj.lhs, row, columnsUsed, list) || EvaluateFilterTree(obj.rhs, row, columnsUsed, list), 
					_ => throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_InvalidOperation")), 
				};
				break;
			case SPDataOperationType.Comparison:
				switch (obj.opComp)
				{
				case SPDataCompOp.IsNull:
					result = EvaluateValue(obj.lhs, row, columnsUsed, list) == null;
					break;
				case SPDataCompOp.IsNotNull:
					result = EvaluateValue(obj.lhs, row, columnsUsed, list) != null;
					break;
				case SPDataCompOp.BeginsWith:
				case SPDataCompOp.Contains:
				case SPDataCompOp.Eq:
				case SPDataCompOp.Geq:
				case SPDataCompOp.Gt:
				case SPDataCompOp.Leq:
				case SPDataCompOp.Lt:
				case SPDataCompOp.Neq:
					result = EvaluateComparison(obj.lhs.field, EvaluateValue(obj.lhs, row, columnsUsed, list), EvaluateValue(obj.rhs, row, columnsUsed, list), obj.opComp);
					break;
				default:
					throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_InvalidOperation"));
				}
				break;
			}
		}
		return result;
	}

	internal static bool EvaluateComparison(SPField field, string lhs, string rhs, SPDataCompOp op)
	{
		bool result = false;
		int num = -1;
		CultureInfo collationCultureInfo = field.Fields.Web.RegionalSettings.CollationCultureInfo;
		switch (op)
		{
		case SPDataCompOp.BeginsWith:
			result = lhs != null && !string.IsNullOrEmpty(rhs) && collationCultureInfo.CompareInfo.IndexOf(lhs, rhs, CompareOptions.IgnoreCase) == 0;
			break;
		case SPDataCompOp.Contains:
			result = lhs != null && !string.IsNullOrEmpty(rhs) && collationCultureInfo.CompareInfo.IndexOf(lhs, rhs, CompareOptions.IgnoreCase) >= 0;
			break;
		default:
			num = ((field.Type != SPFieldType.DateTime) ? field.Compare(lhs, rhs) : ((SPFieldDateTime)field).Compare(lhs, rhs, SPDateFormat.DateOnly, false));
			switch (op)
			{
			case SPDataCompOp.Eq:
				result = num == 0;
				break;
			case SPDataCompOp.Neq:
				result = num != 0;
				break;
			case SPDataCompOp.Geq:
				result = num >= 0;
				break;
			case SPDataCompOp.Leq:
				result = num <= 0;
				break;
			case SPDataCompOp.Gt:
				result = num > 0;
				break;
			case SPDataCompOp.Lt:
				result = num < 0;
				break;
			}
			break;
		}
		return result;
	}

	internal static bool ContainsOnlyAndOperators(OperatorObject filterTree)
	{
		bool result = true;
		if (filterTree != null && filterTree.opType == SPDataOperationType.Logical)
		{
			switch (filterTree.opLogic)
			{
			case SPDataLogicalOp.Or:
				result = false;
				break;
			case SPDataLogicalOp.None:
				result = true;
				break;
			case SPDataLogicalOp.And:
				result = ContainsOnlyAndOperators(filterTree.lhs) && ContainsOnlyAndOperators(filterTree.rhs);
				break;
			}
		}
		return result;
	}

	internal static void EvaluateSortClauses(XmlDocument viewXml, List<object[]> rows, SPList list, ref Dictionary<string, int> columnsUsed, ref List<int> listItemsRowMap)
	{
		XmlNode xmlNode = viewXml.SelectSingleNode("View/Query/OrderBy");
		if (xmlNode != null)
		{
			for (int num = xmlNode.ChildNodes.Count - 1; num >= 0; num--)
			{
				listItemsRowMap = EvaluateSort(rows, list, listItemsRowMap, xmlNode.ChildNodes[num], ref columnsUsed);
			}
		}
		XmlNode xmlNode2 = viewXml.SelectSingleNode("View/Query/GroupBy");
		if (xmlNode2 != null)
		{
			for (int num2 = xmlNode2.ChildNodes.Count - 1; num2 >= 0; num2--)
			{
				listItemsRowMap = EvaluateSort(rows, list, listItemsRowMap, xmlNode2.ChildNodes[num2], ref columnsUsed);
			}
		}
	}

	private static List<int> EvaluateSort(List<object[]> rows, SPList list, List<int> listItemsRowMap, XmlNode sortNode, ref Dictionary<string, int> columnsUsed)
	{
		if (sortNode == null || sortNode.Attributes == null)
		{
			return listItemsRowMap;
		}
		XmlAttribute xmlAttribute = sortNode.Attributes["Name"];
		if (xmlAttribute == null)
		{
			return listItemsRowMap;
		}
		string value = xmlAttribute.Value;
		SPField fieldByInternalName = list.Fields.GetFieldByInternalName(value, bThrowException: true);
		if (fieldByInternalName == null)
		{
			return listItemsRowMap;
		}
		return Sorts.MergeSort(listItemsRowMap, new DataTableComparer(rows, columnsUsed[fieldByInternalName.InternalName], fieldByInternalName, sortNode.Attributes["Ascending"] == null || !string.Equals(sortNode.Attributes["Ascending"].Value, "FALSE", StringComparison.OrdinalIgnoreCase)));
	}
}
