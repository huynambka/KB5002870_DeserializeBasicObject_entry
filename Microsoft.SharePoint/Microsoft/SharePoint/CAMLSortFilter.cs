using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint
{
	// Token: 0x020012B9 RID: 4793
	internal class CAMLSortFilter
	{
		// Token: 0x0600BDC6 RID: 48582 RVA: 0x004CE1A0 File Offset: 0x004CC3A0
		internal static CAMLSortFilter.OperatorObject BuildFilterTree(XmlDocument viewXml, SPList list)
		{
			XmlNode xmlNode = viewXml.SelectSingleNode("View/Query/Where");
			if (xmlNode == null)
			{
				return null;
			}
			return CAMLSortFilter.BuildFilterClause(xmlNode.FirstChild, list, null);
		}

		// Token: 0x0600BDC7 RID: 48583 RVA: 0x004CE1CC File Offset: 0x004CC3CC
		private static CAMLSortFilter.OperatorObject BuildFilterClause(XmlNode pos, SPList list, CAMLSortFilter.OperatorObject parent)
		{
			if (pos == null)
			{
				throw new SPException("Error parsing CAML query - child not found.");
			}
			try
			{
				CAMLSortFilter.SPDataLogicalOp spdataLogicalOp = (CAMLSortFilter.SPDataLogicalOp)Enum.Parse(typeof(CAMLSortFilter.SPDataLogicalOp), pos.Name);
				return CAMLSortFilter.FillInLogicalOperator(pos, list, spdataLogicalOp, parent);
			}
			catch (ArgumentException)
			{
				try
				{
					CAMLSortFilter.SPDataOperationType spdataOperationType = (CAMLSortFilter.SPDataOperationType)Enum.Parse(typeof(CAMLSortFilter.SPDataOperationType), pos.Name);
					return CAMLSortFilter.FillInValueOperator(pos, list, spdataOperationType, parent);
				}
				catch (ArgumentException)
				{
					try
					{
						SPDataCompOp spdataCompOp = (SPDataCompOp)Enum.Parse(typeof(SPDataCompOp), pos.Name);
						if (spdataCompOp == SPDataCompOp.IsNull || spdataCompOp == SPDataCompOp.IsNotNull)
						{
							return CAMLSortFilter.FillInUnaryopComperator(pos, list, spdataCompOp, parent);
						}
						return CAMLSortFilter.FillInBinaryopComperator(pos, list, spdataCompOp, parent);
					}
					catch (ArgumentException)
					{
					}
				}
			}
			throw new SPException("Error parsing CAML query - unknown operation.");
		}

		// Token: 0x0600BDC8 RID: 48584 RVA: 0x004CE2B8 File Offset: 0x004CC4B8
		private static CAMLSortFilter.OperatorObject FillInLogicalOperator(XmlNode pos, SPList list, CAMLSortFilter.SPDataLogicalOp op, CAMLSortFilter.OperatorObject parentObj)
		{
			if (pos == null || pos.ChildNodes.Count != 2)
			{
				throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_FillInLogicalOperator"));
			}
			CAMLSortFilter.OperatorObject operatorObject = new CAMLSortFilter.OperatorObject
			{
				opType = CAMLSortFilter.SPDataOperationType.Logical,
				opLogic = op,
				parent = parentObj
			};
			operatorObject.lhs = CAMLSortFilter.BuildFilterClause(pos.ChildNodes[0], list, operatorObject);
			operatorObject.rhs = CAMLSortFilter.BuildFilterClause(pos.ChildNodes[1], list, operatorObject);
			return operatorObject;
		}

		// Token: 0x0600BDC9 RID: 48585 RVA: 0x004CE338 File Offset: 0x004CC538
		private static CAMLSortFilter.OperatorObject FillInBinaryopComperator(XmlNode pos, SPList list, SPDataCompOp op, CAMLSortFilter.OperatorObject parentObj)
		{
			if (pos == null || !pos.HasChildNodes || pos.ChildNodes.Count > 2)
			{
				throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_FillInComparisonOperator_OneChild"));
			}
			if (pos.ChildNodes[1] == null)
			{
				throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_FillInComparisonOperator_TwoChildren"));
			}
			CAMLSortFilter.OperatorObject operatorObject = new CAMLSortFilter.OperatorObject
			{
				opComp = op,
				opType = CAMLSortFilter.SPDataOperationType.Comparison,
				parent = parentObj
			};
			operatorObject.opComp = (SPDataCompOp)Enum.Parse(typeof(SPDataCompOp), op.ToString());
			operatorObject.lhs = CAMLSortFilter.BuildFilterClause(pos.ChildNodes[0], list, operatorObject);
			operatorObject.rhs = CAMLSortFilter.BuildFilterClause(pos.ChildNodes[1], list, operatorObject);
			return operatorObject;
		}

		// Token: 0x0600BDCA RID: 48586 RVA: 0x004CE404 File Offset: 0x004CC604
		private static CAMLSortFilter.OperatorObject FillInUnaryopComperator(XmlNode pos, SPList list, SPDataCompOp op, CAMLSortFilter.OperatorObject parentObj)
		{
			if (pos == null || !pos.HasChildNodes || pos.ChildNodes.Count > 1)
			{
				throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_FillInComparisonOperator_OneChild"));
			}
			CAMLSortFilter.OperatorObject operatorObject = new CAMLSortFilter.OperatorObject
			{
				opComp = op,
				opType = CAMLSortFilter.SPDataOperationType.Comparison,
				parent = parentObj
			};
			operatorObject.lhs = CAMLSortFilter.BuildFilterClause(pos.ChildNodes[0], list, operatorObject);
			return operatorObject;
		}

		// Token: 0x0600BDCB RID: 48587 RVA: 0x004CE474 File Offset: 0x004CC674
		private static CAMLSortFilter.OperatorObject FillInValueOperator(XmlNode pos, SPList list, CAMLSortFilter.SPDataOperationType op, CAMLSortFilter.OperatorObject parentObj)
		{
			CAMLSortFilter.OperatorObject operatorObject = new CAMLSortFilter.OperatorObject
			{
				opType = op,
				parent = parentObj
			};
			if (operatorObject.opType == CAMLSortFilter.SPDataOperationType.FieldRef)
			{
				operatorObject.value = pos.Attributes["Name"].Value;
				operatorObject.field = list.Fields.GetFieldByInternalName(operatorObject.value, true);
				operatorObject.fieldType = operatorObject.field.Type;
				if (!operatorObject.field.IsOperationSupported(parentObj.opComp))
				{
					throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_UnsupportedType") + operatorObject.opType);
				}
			}
			else
			{
				if (operatorObject.opType != CAMLSortFilter.SPDataOperationType.Value)
				{
					throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_UnsupportedType") + operatorObject.opType);
				}
				if (pos.Attributes["Type"] != null)
				{
					operatorObject.fieldType = (SPFieldType)Enum.Parse(typeof(SPFieldType), pos.Attributes["Type"].Value);
				}
				operatorObject.value = pos.InnerText;
			}
			return operatorObject;
		}

		// Token: 0x0600BDCC RID: 48588 RVA: 0x004CE594 File Offset: 0x004CC794
		internal static string EvaluateValue(CAMLSortFilter.OperatorObject obj, object[] row, Dictionary<string, int> columnsUsed, SPList list)
		{
			string text = null;
			if (obj != null)
			{
				switch (obj.opType)
				{
				case CAMLSortFilter.SPDataOperationType.INVALID:
					throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_InvalidOperation"));
				case CAMLSortFilter.SPDataOperationType.FieldRef:
					text = row[columnsUsed[obj.value]] as string;
					break;
				case CAMLSortFilter.SPDataOperationType.Value:
				{
					SPFieldType fieldType = obj.fieldType;
					if (fieldType != SPFieldType.DateTime)
					{
						switch (fieldType)
						{
						case SPFieldType.Boolean:
							text = (SPField.GetBoolValueFromString(obj.value, list.ParentWeb.UICulture.LCID) ? "1" : "0");
							break;
						case SPFieldType.Number:
							if (string.IsNullOrEmpty(obj.value))
							{
								text = "0";
							}
							else
							{
								text = obj.value;
							}
							break;
						default:
							text = obj.value;
							break;
						}
					}
					else
					{
						text = SPFieldDateTime.GetFieldValueInternal(list.ParentWeb, obj.value, SPDateFormat.DateTime, false).ToString("yyyy-MM-dd HH:mm:ss:fff", CultureInfo.InvariantCulture);
					}
					break;
				}
				}
			}
			return text;
		}

		// Token: 0x0600BDCD RID: 48589 RVA: 0x004CE690 File Offset: 0x004CC890
		internal static bool EvaluateFilterTree(CAMLSortFilter.OperatorObject obj, object[] row, Dictionary<string, int> columnsUsed, SPList list)
		{
			bool flag = true;
			if (obj != null)
			{
				switch (obj.opType)
				{
				case CAMLSortFilter.SPDataOperationType.INVALID:
					throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_InvalidOperation"));
				case CAMLSortFilter.SPDataOperationType.Logical:
					switch (obj.opLogic)
					{
					case CAMLSortFilter.SPDataLogicalOp.And:
						flag = CAMLSortFilter.EvaluateFilterTree(obj.lhs, row, columnsUsed, list) && CAMLSortFilter.EvaluateFilterTree(obj.rhs, row, columnsUsed, list);
						break;
					case CAMLSortFilter.SPDataLogicalOp.Or:
						flag = CAMLSortFilter.EvaluateFilterTree(obj.lhs, row, columnsUsed, list) || CAMLSortFilter.EvaluateFilterTree(obj.rhs, row, columnsUsed, list);
						break;
					default:
						throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_InvalidOperation"));
					}
					break;
				case CAMLSortFilter.SPDataOperationType.Comparison:
				{
					SPDataCompOp opComp = obj.opComp;
					if (opComp <= SPDataCompOp.Lt)
					{
						if (opComp <= SPDataCompOp.Geq)
						{
							switch (opComp)
							{
							case SPDataCompOp.BeginsWith:
							case SPDataCompOp.Contains:
							case SPDataCompOp.Eq:
								break;
							case (SPDataCompOp)3:
								goto IL_0180;
							default:
								if (opComp != SPDataCompOp.Geq)
								{
									goto IL_0180;
								}
								break;
							}
						}
						else
						{
							switch (opComp)
							{
							case SPDataCompOp.Gt:
							case SPDataCompOp.Leq:
								break;
							default:
								if (opComp != SPDataCompOp.Lt)
								{
									goto IL_0180;
								}
								break;
							}
						}
					}
					else if (opComp <= SPDataCompOp.DateRangesOverlap)
					{
						if (opComp != SPDataCompOp.Neq)
						{
							if (opComp != SPDataCompOp.DateRangesOverlap)
							{
								goto IL_0180;
							}
							goto IL_0180;
						}
					}
					else
					{
						if (opComp == SPDataCompOp.IsNotNull)
						{
							flag = CAMLSortFilter.EvaluateValue(obj.lhs, row, columnsUsed, list) != null;
							break;
						}
						if (opComp == SPDataCompOp.IsNull)
						{
							flag = CAMLSortFilter.EvaluateValue(obj.lhs, row, columnsUsed, list) == null;
							break;
						}
						goto IL_0180;
					}
					flag = CAMLSortFilter.EvaluateComparison(obj.lhs.field, CAMLSortFilter.EvaluateValue(obj.lhs, row, columnsUsed, list), CAMLSortFilter.EvaluateValue(obj.rhs, row, columnsUsed, list), obj.opComp);
					break;
					IL_0180:
					throw new SPException(WebPartPageResource.GetString("CAMLSortFilter_ErrorMsg_InvalidOperation"));
				}
				}
			}
			return flag;
		}

		// Token: 0x0600BDCE RID: 48590 RVA: 0x004CE830 File Offset: 0x004CCA30
		internal static bool EvaluateComparison(SPField field, string lhs, string rhs, SPDataCompOp op)
		{
			bool flag = false;
			CultureInfo collationCultureInfo = field.Fields.Web.RegionalSettings.CollationCultureInfo;
			if (op == SPDataCompOp.BeginsWith)
			{
				flag = lhs != null && !string.IsNullOrEmpty(rhs) && collationCultureInfo.CompareInfo.IndexOf(lhs, rhs, CompareOptions.IgnoreCase) == 0;
			}
			else if (op == SPDataCompOp.Contains)
			{
				flag = lhs != null && !string.IsNullOrEmpty(rhs) && collationCultureInfo.CompareInfo.IndexOf(lhs, rhs, CompareOptions.IgnoreCase) >= 0;
			}
			else
			{
				int num;
				if (field.Type == SPFieldType.DateTime)
				{
					num = ((SPFieldDateTime)field).Compare(lhs, rhs, new object[]
					{
						SPDateFormat.DateOnly,
						false
					});
				}
				else
				{
					num = field.Compare(lhs, rhs, new object[0]);
				}
				if (op <= SPDataCompOp.Geq)
				{
					if (op != SPDataCompOp.Eq)
					{
						if (op == SPDataCompOp.Geq)
						{
							flag = num >= 0;
						}
					}
					else
					{
						flag = num == 0;
					}
				}
				else
				{
					switch (op)
					{
					case SPDataCompOp.Gt:
						flag = num > 0;
						break;
					case SPDataCompOp.Leq:
						flag = num <= 0;
						break;
					default:
						if (op != SPDataCompOp.Lt)
						{
							if (op == SPDataCompOp.Neq)
							{
								flag = num != 0;
							}
						}
						else
						{
							flag = num < 0;
						}
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600BDCF RID: 48591 RVA: 0x004CE954 File Offset: 0x004CCB54
		internal static bool ContainsOnlyAndOperators(CAMLSortFilter.OperatorObject filterTree)
		{
			bool flag = true;
			if (filterTree != null && filterTree.opType == CAMLSortFilter.SPDataOperationType.Logical)
			{
				switch (filterTree.opLogic)
				{
				case CAMLSortFilter.SPDataLogicalOp.None:
					flag = true;
					break;
				case CAMLSortFilter.SPDataLogicalOp.And:
					flag = CAMLSortFilter.ContainsOnlyAndOperators(filterTree.lhs) && CAMLSortFilter.ContainsOnlyAndOperators(filterTree.rhs);
					break;
				case CAMLSortFilter.SPDataLogicalOp.Or:
					flag = false;
					break;
				}
			}
			return flag;
		}

		// Token: 0x0600BDD0 RID: 48592 RVA: 0x004CE9B0 File Offset: 0x004CCBB0
		internal static void EvaluateSortClauses(XmlDocument viewXml, List<object[]> rows, SPList list, ref Dictionary<string, int> columnsUsed, ref List<int> listItemsRowMap)
		{
			XmlNode xmlNode = viewXml.SelectSingleNode("View/Query/OrderBy");
			if (xmlNode != null)
			{
				for (int i = xmlNode.ChildNodes.Count - 1; i >= 0; i--)
				{
					listItemsRowMap = CAMLSortFilter.EvaluateSort(rows, list, listItemsRowMap, xmlNode.ChildNodes[i], ref columnsUsed);
				}
			}
			XmlNode xmlNode2 = viewXml.SelectSingleNode("View/Query/GroupBy");
			if (xmlNode2 != null)
			{
				for (int j = xmlNode2.ChildNodes.Count - 1; j >= 0; j--)
				{
					listItemsRowMap = CAMLSortFilter.EvaluateSort(rows, list, listItemsRowMap, xmlNode2.ChildNodes[j], ref columnsUsed);
				}
			}
		}

		// Token: 0x0600BDD1 RID: 48593 RVA: 0x004CEA40 File Offset: 0x004CCC40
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
			SPField fieldByInternalName = list.Fields.GetFieldByInternalName(value, true);
			if (fieldByInternalName == null)
			{
				return listItemsRowMap;
			}
			return Sorts.MergeSort<int>(listItemsRowMap, new CAMLSortFilter.DataTableComparer(rows, columnsUsed[fieldByInternalName.InternalName], fieldByInternalName, sortNode.Attributes["Ascending"] == null || !string.Equals(sortNode.Attributes["Ascending"].Value, "FALSE", StringComparison.OrdinalIgnoreCase)));
		}

		// Token: 0x020012BA RID: 4794
		internal enum SPDataOperationType
		{
			// Token: 0x04006FAC RID: 28588
			INVALID,
			// Token: 0x04006FAD RID: 28589
			Logical,
			// Token: 0x04006FAE RID: 28590
			Comparison,
			// Token: 0x04006FAF RID: 28591
			FieldRef,
			// Token: 0x04006FB0 RID: 28592
			Value,
			// Token: 0x04006FB1 RID: 28593
			XML
		}

		// Token: 0x020012BB RID: 4795
		internal enum SPDataLogicalOp
		{
			// Token: 0x04006FB3 RID: 28595
			None,
			// Token: 0x04006FB4 RID: 28596
			And,
			// Token: 0x04006FB5 RID: 28597
			Or
		}

		// Token: 0x020012BC RID: 4796
		internal class OperatorObject
		{
			// Token: 0x0600BDD3 RID: 48595 RVA: 0x004CEAE8 File Offset: 0x004CCCE8
			public override string ToString()
			{
				string text;
				if (this.opType != CAMLSortFilter.SPDataOperationType.Value && this.opType != CAMLSortFilter.SPDataOperationType.FieldRef)
				{
					text = this.opType.ToString();
				}
				else
				{
					text = this.opType.ToString() + "<" + this.fieldType.ToString() + ">";
				}
				text += "(";
				switch (this.opType)
				{
				case CAMLSortFilter.SPDataOperationType.FieldRef:
					text += "'";
					text += this.value;
					text += "'";
					break;
				case CAMLSortFilter.SPDataOperationType.Value:
					text += "'";
					text += this.value;
					text += "'";
					break;
				case CAMLSortFilter.SPDataOperationType.XML:
					break;
				default:
					if (this.lhs != null)
					{
						text += this.lhs.opType.ToString();
					}
					if (this.rhs != null)
					{
						text += ",";
						text += this.rhs.opType.ToString();
					}
					break;
				}
				return text + ")";
			}

			// Token: 0x04006FB6 RID: 28598
			public CAMLSortFilter.SPDataOperationType opType;

			// Token: 0x04006FB7 RID: 28599
			public SPDataCompOp opComp;

			// Token: 0x04006FB8 RID: 28600
			public CAMLSortFilter.SPDataLogicalOp opLogic;

			// Token: 0x04006FB9 RID: 28601
			public CAMLSortFilter.OperatorObject lhs;

			// Token: 0x04006FBA RID: 28602
			public CAMLSortFilter.OperatorObject rhs;

			// Token: 0x04006FBB RID: 28603
			public CAMLSortFilter.OperatorObject parent;

			// Token: 0x04006FBC RID: 28604
			public SPField field;

			// Token: 0x04006FBD RID: 28605
			public SPFieldType fieldType;

			// Token: 0x04006FBE RID: 28606
			public string value = string.Empty;
		}

		// Token: 0x020012BD RID: 4797
		public class DataTableComparer : IComparer<int>
		{
			// Token: 0x0600BDD5 RID: 48597 RVA: 0x004CEC35 File Offset: 0x004CCE35
			public DataTableComparer(List<object[]> rows, int fieldIndex, SPField field, bool isAscending)
			{
				this._fieldIndex = fieldIndex;
				this._isAscending = isAscending;
				this._field = field;
				this._rows = rows;
			}

			// Token: 0x0600BDD6 RID: 48598 RVA: 0x004CEC68 File Offset: 0x004CCE68
			public int Compare(int rowLhs, int rowRhs)
			{
				string text = (string)this._rows[rowLhs][this._fieldIndex];
				string text2 = (string)this._rows[rowRhs][this._fieldIndex];
				int num;
				if (text != null && text2 != null)
				{
					num = this._field.Compare(text, text2, new object[0]);
				}
				else if (text == null)
				{
					num = -1;
				}
				else
				{
					num = 1;
				}
				if (!this._isAscending)
				{
					num *= -1;
				}
				return num;
			}

			// Token: 0x04006FBF RID: 28607
			private List<object[]> _rows;

			// Token: 0x04006FC0 RID: 28608
			private int _fieldIndex = -1;

			// Token: 0x04006FC1 RID: 28609
			private bool _isAscending = true;

			// Token: 0x04006FC2 RID: 28610
			private SPField _field;
		}
	}
}
