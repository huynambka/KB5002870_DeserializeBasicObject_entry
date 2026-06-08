using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;

internal class TaskFieldsCalculator
{
	private WinProjTraceContext _wpTraceContext;

	private DataStoreEnum _store;

	private Guid _projGuid;

	private SProcCommandBatch _dbChangesBatch;

	private WinProjDal _winProjDal;

	internal TaskFieldsCalculator(WinProjTraceContext wpTraceContext, DataStoreEnum store, Guid projGuid)
	{
		_wpTraceContext = wpTraceContext;
		_store = store;
		_projGuid = projGuid;
		_winProjDal = WinProjUtility.GetWinProjDal(_wpTraceContext, _store);
		_dbChangesBatch = new SProcCommandBatch(wpTraceContext.Context, _winProjDal);
	}

	internal void Calculate()
	{
		string projectWBSPrefix = GetProjectWBSPrefix(_winProjDal);
		Dictionary<int, string> wBSLevelSeparators = GetWBSLevelSeparators(_winProjDal);
		DataSet projectTasksForFieldCalculations = _winProjDal.GetProjectTasksForFieldCalculations(_projGuid);
		if (projectTasksForFieldCalculations != null && projectTasksForFieldCalculations.Tables != null && 0 < projectTasksForFieldCalculations.Tables.Count)
		{
			DataTable dataTable = projectTasksForFieldCalculations.Tables[0];
			if (dataTable != null && dataTable.Rows != null && 0 < dataTable.Rows.Count)
			{
				int num = 0;
				Dictionary<Guid, string> dictionary = new Dictionary<Guid, string>();
				Dictionary<Guid, string> dictionary2 = new Dictionary<Guid, string>();
				Dictionary<Guid, int> dictionary3 = new Dictionary<Guid, int>();
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					DataRow dataRow = dataTable.Rows[i];
					Guid guid = (Guid)dataRow["TASK_UID"];
					Guid guid2 = ((!dataRow.IsNull("TASK_PARENT_UID")) ? ((Guid)dataRow["TASK_PARENT_UID"]) : Guid.Empty);
					string text = ((!dataRow.IsNull("TASK_WBS_RIGHTMOST_LEVEL")) ? ((string)dataRow["TASK_WBS_RIGHTMOST_LEVEL"]) : null);
					short num2 = (short)(dataRow.IsNull("TASK_OUTLINE_LEVEL") ? 1 : ((short)dataRow["TASK_OUTLINE_LEVEL"]));
					bool flag = !dataRow.IsNull("TASK_IS_SUMMARY") && (bool)dataRow["TASK_IS_SUMMARY"];
					int num3 = ((!dataRow.IsNull("TASK_ID")) ? ((int)dataRow["TASK_ID"]) : 0);
					string text2 = (dataRow.IsNull("TASK_OUTLINE_NUM") ? "" : ((string)dataRow["TASK_OUTLINE_NUM"]));
					string text3 = (dataRow.IsNull("TASK_WBS") ? "" : ((string)dataRow["TASK_WBS"]));
					string text4 = null;
					string text5 = null;
					if (Guid.Empty != guid2)
					{
						if (num2 == 0)
						{
							text4 = "0";
							text5 = ((projectWBSPrefix != null) ? projectWBSPrefix : text4);
						}
						else if (1 == num2)
						{
							int num4 = 1;
							if (dictionary3.ContainsKey(guid2))
							{
								num4 += dictionary3[guid2];
							}
							dictionary3[guid2] = num4;
							text4 = string.Concat(num4);
							text5 = ((text == null) ? text4 : ((projectWBSPrefix == null) ? text : (projectWBSPrefix + text)));
						}
						else
						{
							int num5 = 1;
							if (dictionary3.ContainsKey(guid2))
							{
								num5 += dictionary3[guid2];
							}
							dictionary3[guid2] = num5;
							text4 = "";
							if (dictionary.ContainsKey(guid2))
							{
								text4 = dictionary[guid2] + "." + num5;
							}
							else
							{
								if (_wpTraceContext.ShouldTraceUnexpected)
								{
									_wpTraceContext.Context.Error.SendTraceTag(959801142u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("parent task ", guid2, " has no outline number?")));
								}
								text4 = string.Concat(num5);
							}
							if (text != null)
							{
								string text6 = ".";
								if (wBSLevelSeparators.ContainsKey(num2 - 1))
								{
									text6 = wBSLevelSeparators[num2 - 1];
								}
								if (dictionary2.ContainsKey(guid2))
								{
									text5 = dictionary2[guid2] + text6 + text;
								}
								else
								{
									if (_wpTraceContext.ShouldTraceUnexpected)
									{
										_wpTraceContext.Context.Error.SendTraceTag(959801143u, _wpTraceContext.TraceCategory, ULSTraceLevel.Unexpected, _wpTraceContext.GetTraceMessage(string.Concat("parent task ", guid2, " has no wbs?")));
									}
									text5 = text;
								}
							}
							else
							{
								text5 = text4;
							}
						}
					}
					if (num3 != num || text2 != text4 || text3 != text5)
					{
						AddToBatch(guid, num, text4, text5);
					}
					if (flag)
					{
						dictionary2[guid] = text5;
						dictionary[guid] = text4;
					}
					num++;
				}
			}
		}
		FlushDBChangesBatch();
	}

	private Dictionary<int, string> GetWBSLevelSeparators(WinProjDal winProjDal)
	{
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		DataSet projectWBSLevelSeparators = winProjDal.GetProjectWBSLevelSeparators(_projGuid);
		if (projectWBSLevelSeparators != null && projectWBSLevelSeparators.Tables != null && 0 < projectWBSLevelSeparators.Tables.Count)
		{
			DataTable dataTable = projectWBSLevelSeparators.Tables[0];
			if (dataTable != null && dataTable.Rows != null && 0 < dataTable.Rows.Count)
			{
				for (int i = 0; i < dataTable.Rows.Count; i++)
				{
					DataRow dataRow = dataTable.Rows[i];
					if (dataRow != null && !dataRow.IsNull("LT_MASK_STRUCT_LEVEL") && !dataRow.IsNull("LT_MASK_VALUE_SEPARATOR"))
					{
						dictionary[(int)dataRow["LT_MASK_STRUCT_LEVEL"]] = (string)dataRow["LT_MASK_VALUE_SEPARATOR"];
					}
				}
			}
		}
		return dictionary;
	}

	private string GetProjectWBSPrefix(WinProjDal winProjDal)
	{
		string result = null;
		DataSet projectWBSPrefix = winProjDal.GetProjectWBSPrefix(_projGuid);
		if (projectWBSPrefix != null && projectWBSPrefix.Tables != null && 0 < projectWBSPrefix.Tables.Count)
		{
			DataTable dataTable = projectWBSPrefix.Tables[0];
			if (dataTable != null && dataTable.Rows != null && 0 < dataTable.Rows.Count)
			{
				DataRow dataRow = dataTable.Rows[0];
				if (dataRow != null && !dataRow.IsNull("PROJ_WBS_PREFIX"))
				{
					result = (string)dataRow["PROJ_WBS_PREFIX"];
				}
			}
		}
		return result;
	}

	private void AddToBatch(Guid taskGuid, int taskId, object outlineNum, object wbs)
	{
		string spName = "MSP_WINPROJ_UPDATE_TASK_CALCULATED_FIELDS";
		List<SProcCommand.Parameter> list = new List<SProcCommand.Parameter>(5);
		if (outlineNum == null)
		{
			outlineNum = DBNull.Value;
		}
		if (wbs == null)
		{
			wbs = DBNull.Value;
		}
		SProcCommand.Parameter item = new SProcCommand.Parameter("@PROJ_UID", _projGuid, DbType.Guid);
		list.Add(item);
		SProcCommand.Parameter item2 = new SProcCommand.Parameter("@TASK_UID", taskGuid, DbType.Guid);
		list.Add(item2);
		SProcCommand.Parameter item3 = new SProcCommand.Parameter("@TASK_ID", taskId, DbType.Int32);
		list.Add(item3);
		SProcCommand.Parameter item4 = new SProcCommand.Parameter("@TASK_OUTLINE_NUM", outlineNum, DbType.String);
		list.Add(item4);
		SProcCommand.Parameter item5 = new SProcCommand.Parameter("@TASK_WBS", wbs, DbType.String);
		list.Add(item5);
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
