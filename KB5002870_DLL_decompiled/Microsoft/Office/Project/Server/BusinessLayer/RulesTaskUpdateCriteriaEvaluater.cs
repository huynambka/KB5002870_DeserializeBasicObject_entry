using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class RulesTaskUpdateCriteriaEvaluater
{
	private RuleFields _fields;

	private IPlatformContext _ctx;

	private RulesDataSet _rules;

	private StatusTransactionDataSet _approvals;

	private Dictionary<Guid, Guid> _submittedTaskToPublishedTaskUIDMap;

	private DataSet _submittedTasks;

	private DataSet _submittedAssignments;

	private DataSet _publishedTasks;

	private DataSet _publishedAssignments;

	private DataSet _baselineTasks;

	private DataSet _baselineAssignments;

	public RulesTaskUpdateCriteriaEvaluater(IPlatformContext ctx, RulesDataSet rules, StatusTransactionDataSet approvals)
	{
		_ctx = ctx;
		_rules = rules;
		_approvals = approvals;
		_fields = new RuleFields(ctx, 0, buildLookupTable: true);
		_submittedTaskToPublishedTaskUIDMap = new Dictionary<Guid, Guid>();
		PopulateDataSets();
	}

	public bool IsConditionTrue(RulesDataSet.RulesRow ruleRow, StatusTransactionDataSet.StatusTransactionsRow approvalRow)
	{
		object obj = null;
		object obj2 = null;
		if (ruleRow.RULE_CONDITION_TYPE == 0)
		{
			return true;
		}
		if (ruleRow.IsRULE_FIELD1_UIDNull())
		{
			return false;
		}
		if (_fields.SubmittedDictionary.ContainsKey(ruleRow.RULE_FIELD1_UID))
		{
			switch (_fields.SubmittedDictionary[ruleRow.RULE_FIELD1_UID].Source)
			{
			case Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask:
				obj = LookupFieldValue(_fields.SubmittedDictionary, _submittedTasks, new string[2] { "PROJ_UID", "TASK_UID" }, new Guid[2] { approvalRow.PROJ_UID, approvalRow.TASK_UID }, ruleRow.RULE_FIELD1_UID);
				break;
			case Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment:
				obj = LookupFieldValue(_fields.SubmittedDictionary, _submittedAssignments, new string[1] { "ASSN_UID" }, new Guid[1] { approvalRow.ASSN_UID }, ruleRow.RULE_FIELD1_UID);
				break;
			}
		}
		else
		{
			obj = LookupCustomFieldValue(ruleRow.RULE_FIELD1_UID, approvalRow);
		}
		if (ruleRow.RULE_CONDITION_TYPE == 1)
		{
			if (obj == null)
			{
				return false;
			}
			return CompareValues((Microsoft.Office.Project.Server.Library.Rules.ValueType)ruleRow.RULE_VALTYPE, obj, (Microsoft.Office.Project.Server.Library.Rules.OperatorType)ruleRow.RULE_OPERATOR, ReadRuleValue(ruleRow));
		}
		if (ruleRow.IsRULE_FIELD2_UIDNull())
		{
			return false;
		}
		if (_fields.PublishedDictionary.ContainsKey(ruleRow.RULE_FIELD2_UID))
		{
			switch (_fields.PublishedDictionary[ruleRow.RULE_FIELD2_UID].Source)
			{
			case Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask:
				obj2 = LookupFieldValue(_fields.PublishedDictionary, _publishedTasks, new string[2] { "PROJ_UID", "TASK_UID" }, new Guid[2]
				{
					approvalRow.PROJ_UID,
					GetPublishedTaskUID(approvalRow.TASK_UID)
				}, ruleRow.RULE_FIELD2_UID);
				break;
			case Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment:
				obj2 = LookupFieldValue(_fields.PublishedDictionary, _publishedAssignments, new string[1] { "ASSN_UID" }, new Guid[1] { approvalRow.ASSN_UID }, ruleRow.RULE_FIELD2_UID);
				break;
			case Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask:
				obj2 = LookupFieldValue(_fields.PublishedDictionary, _baselineTasks, new string[2] { "PROJ_UID", "TASK_UID" }, new Guid[2]
				{
					approvalRow.PROJ_UID,
					GetPublishedTaskUID(approvalRow.TASK_UID)
				}, ruleRow.RULE_FIELD2_UID);
				break;
			case Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment:
				obj2 = LookupFieldValue(_fields.PublishedDictionary, _baselineAssignments, new string[1] { "ASSN_UID" }, new Guid[1] { approvalRow.ASSN_UID }, ruleRow.RULE_FIELD2_UID);
				break;
			}
		}
		else
		{
			obj2 = LookupCustomFieldValue(ruleRow.RULE_FIELD2_UID, approvalRow);
		}
		if (obj == null || obj2 == null)
		{
			return false;
		}
		return CompareValues((Microsoft.Office.Project.Server.Library.Rules.ValueType)ruleRow.RULE_VALTYPE, obj, (Microsoft.Office.Project.Server.Library.Rules.OperatorType)ruleRow.RULE_OPERATOR, obj2);
	}

	private static bool CompareValues(Microsoft.Office.Project.Server.Library.Rules.ValueType valType, object field1Value, Microsoft.Office.Project.Server.Library.Rules.OperatorType operatorType, object field2Value)
	{
		if (field1Value == null || field2Value == null)
		{
			return false;
		}
		try
		{
			switch (valType)
			{
			case Microsoft.Office.Project.Server.Library.Rules.ValueType.StringType:
				return CompareStrings(field1Value.ToString(), operatorType, field2Value.ToString());
			case Microsoft.Office.Project.Server.Library.Rules.ValueType.IntType:
			{
				int a2 = int.Parse(field1Value.ToString());
				int b2 = int.Parse(field2Value.ToString());
				return CompareInts(a2, operatorType, b2);
			}
			case Microsoft.Office.Project.Server.Library.Rules.ValueType.DateType:
				return CompareDates((DateTime)field1Value, operatorType, (DateTime)field2Value);
			case Microsoft.Office.Project.Server.Library.Rules.ValueType.DoubleType:
			{
				double a = double.Parse(field1Value.ToString());
				double b = double.Parse(field2Value.ToString());
				return CompareDoubles(a, operatorType, b);
			}
			case Microsoft.Office.Project.Server.Library.Rules.ValueType.BoolType:
				return CompareBools(ParseBool(field1Value), operatorType, ParseBool(field2Value));
			}
		}
		catch (Exception)
		{
			return false;
		}
		return false;
	}

	private static bool ParseBool(object val)
	{
		try
		{
			return string.Compare(val.ToString(), "true", StringComparison.OrdinalIgnoreCase) == 0 || int.Parse(val.ToString()) > 0;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private static bool CompareStrings(string a, Microsoft.Office.Project.Server.Library.Rules.OperatorType operatorType, string b)
	{
		return operatorType switch
		{
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.Equal => a == b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.NotEqual => a != b, 
			_ => false, 
		};
	}

	private static bool CompareInts(int a, Microsoft.Office.Project.Server.Library.Rules.OperatorType operatorType, int b)
	{
		return operatorType switch
		{
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.Equal => a == b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.NotEqual => a != b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.LessThan => a < b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.GreaterThan => a > b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.LessThanOrEqual => a <= b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.GreaterThanOrEqual => a >= b, 
			_ => false, 
		};
	}

	private static bool CompareDates(DateTime a, Microsoft.Office.Project.Server.Library.Rules.OperatorType operatorType, DateTime b)
	{
		return operatorType switch
		{
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.Equal => a.Date == b.Date, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.NotEqual => a.Date != b.Date, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.LessThan => a.Date < b.Date, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.GreaterThan => a.Date > b.Date, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.LessThanOrEqual => a.Date <= b.Date, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.GreaterThanOrEqual => a.Date >= b.Date, 
			_ => false, 
		};
	}

	private static bool CompareDoubles(double a, Microsoft.Office.Project.Server.Library.Rules.OperatorType operatorType, double b)
	{
		return operatorType switch
		{
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.Equal => a == b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.NotEqual => a != b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.LessThan => a < b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.GreaterThan => a > b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.LessThanOrEqual => a <= b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.GreaterThanOrEqual => a >= b, 
			_ => false, 
		};
	}

	private static bool CompareBools(bool a, Microsoft.Office.Project.Server.Library.Rules.OperatorType operatorType, bool b)
	{
		return operatorType switch
		{
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.Equal => a == b, 
			Microsoft.Office.Project.Server.Library.Rules.OperatorType.NotEqual => a != b, 
			_ => false, 
		};
	}

	private object LookupCustomFieldValue(Guid fieldUID, StatusTransactionDataSet.StatusTransactionsRow approvalRow)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		object result = null;
		CustomFields customFields = new CustomFields(_ctx);
		CustomFieldDataSet customFieldDataSet = customFields.ReadCustomFieldsByMdPropUids(new Guid[1] { fieldUID }, autoCheckOut: false);
		if (customFieldDataSet != null)
		{
			CustomFieldDataSet.CustomFieldsRow customFieldsRow = customFieldDataSet.CustomFields.FindByMD_PROP_UID(fieldUID);
			if (customFieldsRow != null && !customFieldsRow.IsMD_PROP_UID_SECONDARYNull())
			{
				Guid mD_PROP_UID_SECONDARY = customFieldsRow.MD_PROP_UID_SECONDARY;
				if (mD_PROP_UID_SECONDARY != Guid.Empty)
				{
					byte[] array = (approvalRow.IsASSN_CHANGE_DATANull() ? null : approvalRow.ASSN_CHANGE_DATA);
					if (array != null)
					{
						ChangeLog changeLog = ((array == null) ? null : ChangeLog.FromBytes(new ByteArray(array)));
						foreach (Change item in changeLog)
						{
							if (item.Value is CustomFieldChangeData)
							{
								CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)item.Value;
								if (customFieldChangeData.Pid == mD_PROP_UID_SECONDARY)
								{
									result = customFieldChangeData.Value;
								}
							}
						}
					}
				}
			}
		}
		return result;
	}

	private object LookupFieldValue(Dictionary<Guid, RuleField> dict, DataSet ds, string[] keyNames, Guid[] keyValues, Guid fieldUID)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (ds == null || ds.Tables[0].Rows.Count == 0)
		{
			return null;
		}
		for (int i = 0; i < keyNames.Length; i++)
		{
			if (i != 0)
			{
				stringBuilder.Append(" AND ");
			}
			stringBuilder.Append(keyNames[i]);
			stringBuilder.Append("='");
			stringBuilder.Append(keyValues[i].ToString(string.Empty, CultureInfo.InvariantCulture));
			stringBuilder.Append("'");
		}
		string filterExpression = stringBuilder.ToString();
		DataRow[] array;
		if (dict.ContainsKey(fieldUID))
		{
			string physicalName = dict[fieldUID].PhysicalName;
			array = ds.Tables[0].Select(filterExpression);
			if (array.Length != 1)
			{
				return null;
			}
			try
			{
				return array[0][physicalName];
			}
			catch (Exception)
			{
				return null;
			}
		}
		array = ds.Tables[0].Select(filterExpression);
		if (array.Length != 1)
		{
			return null;
		}
		try
		{
			return ReadCustomFieldValue(array[0]);
		}
		catch (Exception)
		{
			return null;
		}
	}

	private void PopulateDataSets()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		List<string> list3 = new List<string>();
		List<string> list4 = new List<string>();
		List<string> list5 = new List<string>();
		List<string> list6 = new List<string>();
		List<string> list7 = new List<string>();
		List<string> list8 = new List<string>();
		List<string> list9 = new List<string>();
		List<string> list10 = new List<string>();
		Guid key = Guid.Empty;
		foreach (RulesDataSet.RulesRow rule in _rules.Rules)
		{
			Microsoft.Office.Project.Server.Library.Rules.ConditionType rULE_CONDITION_TYPE = (Microsoft.Office.Project.Server.Library.Rules.ConditionType)rule.RULE_CONDITION_TYPE;
			if (rULE_CONDITION_TYPE != Microsoft.Office.Project.Server.Library.Rules.ConditionType.ConditionTypeNone)
			{
				key = rule.RULE_FIELD1_UID;
				if (_fields.SubmittedDictionary.ContainsKey(key))
				{
					RuleField ruleField = _fields.SubmittedDictionary[key];
					switch (ruleField.Source)
					{
					case Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticTask:
						list.Add(ruleField.PhysicalName);
						break;
					case Microsoft.Office.Project.Server.Library.Rules.FieldSource.SubmittedStaticAssignment:
						list2.Add(ruleField.PhysicalName);
						break;
					}
				}
				else
				{
					list7.Add(key.ToString(string.Empty, CultureInfo.InvariantCulture));
				}
			}
			if (rULE_CONDITION_TYPE != Microsoft.Office.Project.Server.Library.Rules.ConditionType.ConditionTypeCompareWithDatabaseColumn)
			{
				continue;
			}
			Guid rULE_FIELD2_UID = rule.RULE_FIELD2_UID;
			if (_fields.PublishedDictionary.ContainsKey(rULE_FIELD2_UID))
			{
				RuleField ruleField2 = _fields.PublishedDictionary[rULE_FIELD2_UID];
				switch (ruleField2.Source)
				{
				case Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticTask:
					list3.Add(ruleField2.PhysicalName);
					break;
				case Microsoft.Office.Project.Server.Library.Rules.FieldSource.PublishedStaticAssignment:
					list6.Add(ruleField2.PhysicalName);
					break;
				case Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticTask:
					list4.Add(ruleField2.PhysicalName);
					break;
				case Microsoft.Office.Project.Server.Library.Rules.FieldSource.BaselineStaticAssignment:
					list5.Add(ruleField2.PhysicalName);
					break;
				}
			}
			else
			{
				list8.Add(key.ToString(string.Empty, CultureInfo.InvariantCulture));
			}
		}
		if (_approvals.StatusTransactions.Rows.Count <= 0)
		{
			return;
		}
		foreach (StatusTransactionDataSet.StatusTransactionsRow statusTransaction in _approvals.StatusTransactions)
		{
			list9.Add(statusTransaction.TASK_UID.ToString(string.Empty, CultureInfo.InvariantCulture));
			list10.Add(statusTransaction.ASSN_UID.ToString(string.Empty, CultureInfo.InvariantCulture));
		}
		list.Add("TASK_PUBLISHED_UID");
		_submittedTasks = _ctx.Dal.Operational.Rules.PopulateDataSetWithStaticFieldValues("MSP_TASKS_SUBMITTED", "TASK_UID", list, list9, null);
		List<string> publishedTaskUIDs = GetPublishedTaskUIDs(_submittedTasks);
		_publishedTasks = _ctx.Dal.Operational.Rules.PopulateDataSetWithStaticFieldValues("MSP_TASKS", "TASK_UID", list3, publishedTaskUIDs, null);
		_submittedAssignments = _ctx.Dal.Operational.Rules.PopulateDataSetWithStaticFieldValues("MSP_ASSIGNMENTS_SUBMITTED", "ASSN_UID", list2, list10, null);
		_publishedAssignments = _ctx.Dal.Operational.Rules.PopulateDataSetWithStaticFieldValues("MSP_ASSIGNMENTS", "ASSN_UID", list6, list10, null);
		_baselineTasks = _ctx.Dal.Operational.Rules.PopulateDataSetWithStaticFieldValues("MSP_TASK_BASELINES", "TASK_UID", list4, publishedTaskUIDs, "TB_BASE_NUM");
		_baselineAssignments = _ctx.Dal.Operational.Rules.PopulateDataSetWithStaticFieldValues("MSP_ASSIGNMENT_BASELINES", "ASSN_UID", list5, list10, "AB_BASE_NUM");
	}

	private List<string> GetPublishedTaskUIDs(DataSet submittedTasks)
	{
		List<string> list = new List<string>();
		if (submittedTasks != null)
		{
			foreach (DataRow row in submittedTasks.Tables["MSP_TASKS_SUBMITTED"].Rows)
			{
				if (!_submittedTaskToPublishedTaskUIDMap.ContainsKey((Guid)row["TASK_UID"]))
				{
					_submittedTaskToPublishedTaskUIDMap.Add((Guid)row["TASK_UID"], (Guid)row["TASK_PUBLISHED_UID"]);
				}
				list.Add(((Guid)row["TASK_PUBLISHED_UID"]).ToString(string.Empty, CultureInfo.InvariantCulture));
			}
		}
		return list;
	}

	private Guid GetPublishedTaskUID(Guid submittedTaskUID)
	{
		return _submittedTaskToPublishedTaskUIDMap[submittedTaskUID];
	}

	private static object ReadRuleValue(RulesDataSet.RulesRow rule)
	{
		switch ((Microsoft.Office.Project.Server.Library.Rules.ValueType)rule.RULE_VALTYPE)
		{
		case Microsoft.Office.Project.Server.Library.Rules.ValueType.StringType:
			return rule.RULE_VARCHAR_VAL;
		case Microsoft.Office.Project.Server.Library.Rules.ValueType.IntType:
		case Microsoft.Office.Project.Server.Library.Rules.ValueType.BoolType:
			return rule.RULE_INT_VAL;
		case Microsoft.Office.Project.Server.Library.Rules.ValueType.DateType:
			return rule.RULE_DATE_VAL;
		case Microsoft.Office.Project.Server.Library.Rules.ValueType.DoubleType:
			return rule.RULE_DECIMAL_VAL;
		default:
			return null;
		}
	}

	private object ReadCustomFieldValue(DataRow row)
	{
		object result = null;
		CustomFieldDataSet customFieldDataSet = new CustomFields(_ctx).ReadCustomFieldsByMdPropUids(new Guid[1] { (Guid)row["MD_PROP_UID"] }, autoCheckOut: false);
		if (customFieldDataSet.CustomFields.Count > 0)
		{
			if (!customFieldDataSet.CustomFields[0].IsMD_LOOKUP_TABLE_UIDNull())
			{
				LookupTableDataSet lookupTableDataSet = new LookupTable(_ctx).ReadLookupTablesByUids(new Guid[1] { customFieldDataSet.CustomFields[0].MD_LOOKUP_TABLE_UID }, autoCheckOut: false, _ctx.LCID);
				if (lookupTableDataSet.LookupTables.Count > 0)
				{
					LookupTableDataSet.LookupTableTreesRow lookupTableTreesRow = lookupTableDataSet.LookupTableTrees.FindByLT_STRUCT_UID((Guid)row["CODE_VALUE"]);
					result = lookupTableTreesRow.LT_VALUE_FULL;
				}
			}
			else
			{
				switch ((CustomField.Type)row["MD_PROP_TYPE_ENUM"])
				{
				case CustomField.Type.TEXT:
					result = row["TEXT_VALUE"];
					break;
				case CustomField.Type.COST:
					result = row["NUM_VALUE"];
					break;
				case CustomField.Type.NUMBER:
					result = row["NUM_VALUE"];
					break;
				case CustomField.Type.DURATION:
					result = row["DUR_VALUE"];
					break;
				case CustomField.Type.FLAG:
					result = row["FLAG_VALUE"];
					break;
				case CustomField.Type.DATE:
					result = row["DATE_VALUE"];
					break;
				}
			}
		}
		return result;
	}
}
