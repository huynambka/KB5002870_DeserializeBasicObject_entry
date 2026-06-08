using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class LookupTableFullValueCalculator
{
	private const string DefaultSeparator = ".";

	private WinProjTraceContext _wpTraceContext;

	private DataStoreEnum _store;

	private Guid _projGuid;

	private int _modRevCounter;

	private DateTime _modDate;

	private SProcCommandBatch _dbChangesBatch;

	private WinProjDal _winProjDal;

	internal LookupTableFullValueCalculator(WinProjTraceContext wpTraceContext, DataStoreEnum store, Guid projGuid, int modRevCounter, DateTime modDate)
	{
		_wpTraceContext = wpTraceContext;
		_store = store;
		_projGuid = projGuid;
		_modRevCounter = modRevCounter;
		_modDate = modDate;
		_winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, _store);
		_dbChangesBatch = new SProcCommandBatch(wpTraceContext.Context, _winProjDal);
	}

	internal void Calculate()
	{
		Dictionary<Guid, Dictionary<int, string>> multiLevelProjectLookupTableSeparators = GetMultiLevelProjectLookupTableSeparators();
		if (0 >= multiLevelProjectLookupTableSeparators.Count)
		{
			return;
		}
		DataSet multiLevelProjectLookupTableValues = _winProjDal.GetMultiLevelProjectLookupTableValues(_projGuid);
		if (multiLevelProjectLookupTableValues == null || multiLevelProjectLookupTableValues.Tables == null || 0 >= multiLevelProjectLookupTableValues.Tables.Count || multiLevelProjectLookupTableValues.Tables[0] == null || multiLevelProjectLookupTableValues.Tables[0].Rows == null || 0 >= multiLevelProjectLookupTableValues.Tables[0].Rows.Count)
		{
			return;
		}
		DataTable dataTable = multiLevelProjectLookupTableValues.Tables[0];
		Dictionary<Guid, Dictionary<Guid, int>> levels = new Dictionary<Guid, Dictionary<Guid, int>>();
		Dictionary<Guid, Dictionary<Guid, string>> fullValues = new Dictionary<Guid, Dictionary<Guid, string>>();
		for (int i = 0; i < dataTable.Rows.Count; i++)
		{
			DataRow dataRow = dataTable.Rows[i];
			Guid guid = (Guid)dataRow["LT_UID"];
			Guid guid2 = (Guid)dataRow["LT_STRUCT_UID"];
			Guid guid3 = ((!dataRow.IsNull("LT_PARENT_STRUCT_UID")) ? ((Guid)dataRow["LT_PARENT_STRUCT_UID"]) : Guid.Empty);
			if (!multiLevelProjectLookupTableSeparators.ContainsKey(guid))
			{
				continue;
			}
			if (Guid.Empty.Equals(guid3) || !HaveLevel(levels, guid, guid3))
			{
				string fullValue = "";
				if (dataRow.IsNull("LT_VALUE_FULL"))
				{
					if (_wpTraceContext.ShouldTraceUnexpected)
					{
						_wpTraceContext.Context.Error.SendTraceTag(959801144u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("lt value ", guid2, " has no full value?")));
					}
				}
				else
				{
					fullValue = (string)dataRow["LT_VALUE_FULL"];
				}
				AddToLevels(levels, guid, guid2, 1);
				AddToFullValues(fullValues, guid, guid2, fullValue);
			}
			else if (HaveLevel(levels, guid, guid3))
			{
				int level = GetLevel(levels, guid, guid3);
				string separator = GetSeparator(multiLevelProjectLookupTableSeparators, guid, level);
				string text = ((!dataRow.IsNull("LT_VALUE_TEXT")) ? ((string)dataRow["LT_VALUE_TEXT"]) : "");
				string text2 = GetFullValue(fullValues, guid, guid3) + separator + text;
				AddToLevels(levels, guid, guid2, level + 1);
				AddToFullValues(fullValues, guid, guid2, text2);
				string text3 = ((!dataRow.IsNull("LT_VALUE_FULL")) ? ((string)dataRow["LT_VALUE_FULL"]) : "");
				if (text2 != text3)
				{
					AddToBatch(guid, guid2, text2);
				}
			}
			else if (_wpTraceContext.ShouldTraceUnexpected)
			{
				_wpTraceContext.Context.Error.SendTraceTag(959801145u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("parent lt value ", guid3, " has no full value?")));
			}
		}
		FlushDBChangesBatch();
	}

	private static bool HaveLevel(Dictionary<Guid, Dictionary<Guid, int>> levels, Guid ltGuid, Guid ltStructGuid)
	{
		if (!levels.ContainsKey(ltGuid))
		{
			return false;
		}
		return levels[ltGuid].ContainsKey(ltStructGuid);
	}

	private static void AddToLevels(Dictionary<Guid, Dictionary<Guid, int>> levels, Guid ltGuid, Guid ltStructGuid, int level)
	{
		if (!levels.ContainsKey(ltGuid))
		{
			Dictionary<Guid, int> value = new Dictionary<Guid, int>();
			levels[ltGuid] = value;
		}
		levels[ltGuid][ltStructGuid] = level;
	}

	private static void AddToFullValues(Dictionary<Guid, Dictionary<Guid, string>> fullValues, Guid ltGuid, Guid ltStructGuid, string fullValue)
	{
		if (!fullValues.ContainsKey(ltGuid))
		{
			Dictionary<Guid, string> value = new Dictionary<Guid, string>();
			fullValues[ltGuid] = value;
		}
		fullValues[ltGuid][ltStructGuid] = fullValue;
	}

	private static int GetLevel(Dictionary<Guid, Dictionary<Guid, int>> levels, Guid ltGuid, Guid ltStructGuid)
	{
		return levels[ltGuid][ltStructGuid];
	}

	private static string GetFullValue(Dictionary<Guid, Dictionary<Guid, string>> fullValues, Guid ltGuid, Guid ltStructGuid)
	{
		return fullValues[ltGuid][ltStructGuid];
	}

	private static string GetSeparator(Dictionary<Guid, Dictionary<int, string>> separators, Guid ltGuid, int level)
	{
		Dictionary<int, string> dictionary = separators[ltGuid];
		if (dictionary.ContainsKey(level))
		{
			return dictionary[level];
		}
		return ".";
	}

	private Dictionary<Guid, Dictionary<int, string>> GetMultiLevelProjectLookupTableSeparators()
	{
		Dictionary<Guid, Dictionary<int, string>> dictionary = new Dictionary<Guid, Dictionary<int, string>>();
		DataSet dataSet = _winProjDal.ReadProjectLookupTableMasks(_projGuid);
		if (dataSet != null && dataSet.Tables != null && 0 < dataSet.Tables.Count)
		{
			DataTable dataTable = dataSet.Tables[0];
			if (dataTable != null && dataTable.Rows != null && 0 < dataTable.Rows.Count)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					DataRow dataRow = dataTable.Rows[i];
					if (dataRow != null && !dataRow.IsNull("LT_UID") && !dataRow.IsNull("LT_MASK_STRUCT_LEVEL") && !dataRow.IsNull("LT_MASK_VALUE_SEPARATOR") && !dataRow.IsNull("LT_MASK_STRUCT_TYPE_ENUM") && LookupTables.IsTextMaskSequence((LookupTables.MaskSequence)(byte)dataRow["LT_MASK_STRUCT_TYPE_ENUM"]))
					{
						Guid key = (Guid)dataRow["LT_UID"];
						if (!dictionary.ContainsKey(key))
						{
							Dictionary<int, string> value = new Dictionary<int, string>();
							dictionary.Add(key, value);
						}
						dictionary[key][(int)dataRow["LT_MASK_STRUCT_LEVEL"]] = (string)dataRow["LT_MASK_VALUE_SEPARATOR"];
					}
				}
			}
		}
		return dictionary;
	}

	private void AddToBatch(Guid ltGuid, Guid ltStructGuid, string fullValue)
	{
		string spName = "MSP_WINPROJ_UPDATE_PROJECT_LOOKUP_TABLE_FULL_VALUE";
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>(6);
		SProcCommand.Parameter item = new SProcCommand.Parameter("@PROJ_UID", _projGuid, DbType.Guid);
		list.Add(item);
		SProcCommand.Parameter item2 = new SProcCommand.Parameter("@LT_UID", ltGuid, DbType.Guid);
		list.Add(item2);
		SProcCommand.Parameter item3 = new SProcCommand.Parameter("@LT_STRUCT_UID", ltStructGuid, DbType.Guid);
		list.Add(item3);
		SProcCommand.Parameter item4 = new SProcCommand.Parameter("@LT_VALUE_FULL", fullValue, DbType.String);
		list.Add(item4);
		SProcCommand.Parameter item5 = new SProcCommand.Parameter("@MOD_DATE", _modDate, DbType.DateTime);
		list.Add(item5);
		SProcCommand.Parameter item6 = new SProcCommand.Parameter("@MOD_REV_COUNTER", _modRevCounter, DbType.Int32);
		list.Add(item6);
		AddToBatch(new SProcCommand(spName, list));
	}

	private void AddToBatch(SProcCommand batchItem)
	{
		_dbChangesBatch.AddItem(batchItem, isTransactional: false);
	}

	private void FlushDBChangesBatch()
	{
		_dbChangesBatch.ProcessRequest();
	}
}
