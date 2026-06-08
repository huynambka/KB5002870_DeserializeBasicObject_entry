using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;

namespace Microsoft.Office.Project.DataEdit.NodeConsistencyChanges;

internal class NodeConsistencyChanges
{
	private class PinnedFieldInfo
	{
		public uint TextPropertyId { get; set; }

		public uint ObjectPropertyId { get; set; }

		public uint SchedulePropertyId { get; set; }

		public Func<ITaskData, string> GetTextValue { get; set; }

		public Func<ITaskData, object> GetObjectValue { get; set; }
	}

	private static readonly IDictionary<uint, string> _taskPropertyIdDataColumnNameMap = new Dictionary<uint, string>
	{
		{ 184549403u, "TASK_NAME" },
		{ 184549421u, "TASK_IS_MARKED" },
		{ 184549443u, "TASK_SCHED_DUR" },
		{ 184549450u, "TASK_SCHED_DUR_FMT" },
		{ 184549407u, "TASK_REM_DUR" },
		{ 184549441u, "TASK_SCHED_START" },
		{ 184549379u, "TASK_CONSTRAINT_TYPE" },
		{ 184549393u, "TASK_CONSTRAINT_DATE" },
		{ 184549442u, "TASK_SCHED_FINISH" },
		{ 184549390u, "TASK_ACT_START" },
		{ 184549391u, "TASK_ACT_FINISH" },
		{ 184549411u, "TASK_PCT_WORK_COMP" },
		{ 184549417u, "TASK_TYPE" },
		{ 184549402u, "TASK_FIXED_COST_ACCRUAL" },
		{ 184549394u, "TASK_DEADLINE" },
		{ 184549380u, "TASK_WORK" },
		{ 184549384u, "TASK_ACT_WORK" },
		{ 184549382u, "TASK_REM_WORK" },
		{ 184549395u, "TASK_COST" },
		{ 184549401u, "TASK_FIXED_COST" },
		{ 184549399u, "TASK_ACT_COST" },
		{ 184549412u, "TASK_PHY_PCT_COMP" },
		{ 184549423u, "TASK_OUTLINE_LEVEL" },
		{ 184549429u, "TASK_WBS" },
		{ 184549415u, "TASK_REG_WORK" },
		{ 184549410u, "TASK_PCT_COMP" },
		{ 184549406u, "TASK_ACT_DUR" },
		{ 184549388u, "TASK_STOP_DATE" },
		{ 184549389u, "TASK_RESUME_DATE" },
		{ 184549397u, "TASK_REM_COST" },
		{ 184549381u, "TASK_OVT_WORK" },
		{ 184549383u, "TASK_REM_OVT_WORK" },
		{ 184549385u, "TASK_ACT_OVT_WORK" },
		{ 184549392u, "TASK_LEVELING_DELAY" },
		{ 184549396u, "TASK_OVT_COST" },
		{ 184549398u, "TASK_REM_OVT_COST" },
		{ 184549400u, "TASK_ACT_OVT_COST" },
		{ 184549404u, "TASK_OPTINDX" },
		{ 184549420u, "TASK_PARENT_UID" },
		{ 184549424u, "TASK_OUTLINE_NUM" },
		{ 184549426u, "TASK_BUDGET_WORK" },
		{ 184549427u, "TASK_BUDGET_COST" },
		{ 184549430u, "TASK_IS_MILESTONE" },
		{ 184549431u, "TASK_IS_EFFORT_DRIVEN" },
		{ 184549433u, "TASK_LEVELING_DELAY" },
		{ 184549435u, "TASK_LEVELING_ADJUSTS_ASSN" },
		{ 184549437u, "TASK_PRIORITY" },
		{ 184549448u, "TASK_IS_ROLLED_UP" },
		{ 184549447u, "TASK_IS_SUMMARY" },
		{ 184549405u, "TASK_DUR" },
		{ 184549408u, "TASK_DUR_FMT" },
		{ 184549446u, "TASK_DUR_TXT" },
		{ 184549387u, "TASK_FINISH_DATE" },
		{ 184549445u, "TASK_FINISH_TXT" },
		{ 184549386u, "TASK_START_DATE" },
		{ 184549444u, "TASK_START_TXT" },
		{ 184549440u, "TASK_IS_MANUAL" },
		{ 184549439u, "TASK_IS_ACTIVE" }
	};

	private Dictionary<Guid, ISvrDocEdit> projectDocumentList = new Dictionary<Guid, ISvrDocEdit>(1);

	private ISvrDataAccess srvDataAccess;

	private bool _actualsAreProtected;

	private static IDictionary<string, PinnedFieldInfo> PinnedFields = new Dictionary<string, PinnedFieldInfo>
	{
		{
			"TASK_START_VALUE",
			new PinnedFieldInfo
			{
				TextPropertyId = 184549444u,
				ObjectPropertyId = 184549386u,
				SchedulePropertyId = 184549441u,
				GetTextValue = (ITaskData data) => data.freeformStartString,
				GetObjectValue = (ITaskData data) => data.fFreeform ? data.dtFreeformStart : data.dtStart
			}
		},
		{
			"TASK_FINISH_VALUE",
			new PinnedFieldInfo
			{
				TextPropertyId = 184549445u,
				ObjectPropertyId = 184549387u,
				SchedulePropertyId = 184549442u,
				GetTextValue = (ITaskData data) => data.freeformFinishString,
				GetObjectValue = (ITaskData data) => data.fFreeform ? data.dtFreeformFinish : data.dtFinish
			}
		},
		{
			"TASK_DUR_VALUE",
			new PinnedFieldInfo
			{
				TextPropertyId = 184549446u,
				ObjectPropertyId = 184549405u,
				SchedulePropertyId = 184549443u,
				GetTextValue = (ITaskData data) => data.freeformDurationString,
				GetObjectValue = (ITaskData data) => data.fFreeform ? RelTime.op_Implicit(data.durFreeform) : RelTime.op_Implicit(data.durTotal)
			}
		}
	};

	private static Tuple<string, uint>[] taskDateAndDurationFields = new Tuple<string, uint>[18]
	{
		new Tuple<string, uint>("TASK_SCHED_DUR", 184549443u),
		new Tuple<string, uint>("TASK_SCHED_DUR_FMT", 184549450u),
		new Tuple<string, uint>("TASK_REM_DUR", 184549407u),
		new Tuple<string, uint>("TASK_SCHED_START", 184549441u),
		new Tuple<string, uint>("TASK_CONSTRAINT_DATE", 184549393u),
		new Tuple<string, uint>("TASK_SCHED_FINISH", 184549442u),
		new Tuple<string, uint>("TASK_ACT_START", 184549390u),
		new Tuple<string, uint>("TASK_ACT_FINISH", 184549391u),
		new Tuple<string, uint>("TASK_ACT_DUR", 184549406u),
		new Tuple<string, uint>("TASK_STOP_DATE", 184549388u),
		new Tuple<string, uint>("TASK_RESUME_DATE", 184549389u),
		new Tuple<string, uint>("TASK_DUR", 184549405u),
		new Tuple<string, uint>("TASK_DUR_FMT", 184549408u),
		new Tuple<string, uint>("TASK_DUR_TXT", 184549446u),
		new Tuple<string, uint>("TASK_FINISH_DATE", 184549387u),
		new Tuple<string, uint>("TASK_FINISH_TXT", 184549445u),
		new Tuple<string, uint>("TASK_START_DATE", 184549386u),
		new Tuple<string, uint>("TASK_START_TXT", 184549444u)
	};

	private static HashSet<uint> protectedActualsProperties = AssnCntr.ProtectedActualsProperties.ToSet();

	public NodeConsistencyStateQuerier Querier { get; set; }

	public Action<NodeConsistencyChangesErrorInfo> ErrorAction { get; set; }

	internal NodeConsistencyChanges(ISvrDocEdit doc)
	{
		projectDocumentList = new Dictionary<Guid, ISvrDocEdit>();
		projectDocumentList.Add(doc.GetProjData().projGuid, doc);
	}

	internal NodeConsistencyChanges(Dictionary<Guid, ISvrDocEdit> docs, ISvrDataAccess srvDataAccess, bool actualsAreProtected)
	{
		projectDocumentList = docs;
		this.srvDataAccess = srvDataAccess;
		_actualsAreProtected = actualsAreProtected;
	}

	internal NodeConsistencyChangesInfo GetNodeConsistencyChanges()
	{
		return GetNodeConsistencyChanges(forceDatesAndDurations: false);
	}

	internal NodeConsistencyChangesInfo GetNodeConsistencyChanges(bool forceDatesAndDurations)
	{
		NodeConsistencyChangesErrorCollection errorCollection = new NodeConsistencyChangesErrorCollection(ErrorAction);
		NodeConsistencyChangesInfo nodeConsistencyChangesInfo = new NodeConsistencyChangesInfo(new ProjectUpdatesDataSet(), errorCollection);
		ProjectUpdatesDataSet updatesDataSet = nodeConsistencyChangesInfo.UpdatesDataSet;
		updatesDataSet.EnforceConstraints = false;
		NodeConsistencyChangesUtil.SetReadOnlyColumns(updatesDataSet, setReadOnly: false);
		int changeCounter = 1;
		Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects = GetDeletedObjects();
		Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects = GetCreatedObjects();
		CheckAssignmentErrors(errorCollection);
		AddDeletedTasks(updatesDataSet, ref changeCounter);
		AddDeletedAssignments(updatesDataSet, ref changeCounter);
		AddDeletedResources(updatesDataSet, ref changeCounter);
		AddDeletedLinks(updatesDataSet, ref changeCounter);
		AddDeletedEngagements(updatesDataSet, ref changeCounter);
		AddCreatedTasks(updatesDataSet, ref changeCounter, createdObjects);
		AddCreatedAssignments(updatesDataSet, ref changeCounter, createdObjects);
		AddCreatedResources(updatesDataSet, ref changeCounter, createdObjects);
		AddCreatedLinks(updatesDataSet, ref changeCounter, createdObjects);
		AddCreatedEngagements(updatesDataSet, ref changeCounter, createdObjects);
		AddUpdatedTasks(updatesDataSet, ref changeCounter, deletedObjects, createdObjects, forceDatesAndDurations);
		AddUpdatedLinks(updatesDataSet, ref changeCounter, deletedObjects, createdObjects);
		AddUpdatedAssignments(updatesDataSet, ref changeCounter, deletedObjects, createdObjects);
		AddUpdatedResources(updatesDataSet, ref changeCounter, deletedObjects, createdObjects);
		AddUpdatedEngagements(updatesDataSet, ref changeCounter, deletedObjects, createdObjects);
		AddUpdatedProjects(updatesDataSet, ref changeCounter, deletedObjects, createdObjects);
		GetCustomFieldChanges(updatesDataSet, ref changeCounter, deletedObjects, createdObjects);
		NodeConsistencyChangesUtil.SetReadOnlyColumns(updatesDataSet, setReadOnly: true);
		updatesDataSet.EnforceConstraints = true;
		return nodeConsistencyChangesInfo;
	}

	internal ProjectUpdatesDataSet GetCustomFieldChanges()
	{
		int changeCounter = 1;
		return GetCustomFieldChanges(new ProjectUpdatesDataSet(), ref changeCounter, new Dictionary<Guid, Dictionary<int, HashSet<Guid>>>(), new Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>>());
	}

	internal ProjectUpdatesDataSet GetCustomFieldChanges(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		AddUpdatedProjectCustomFields(ds, ref changeCounter);
		AddUpdatedTaskCustomFields(ds, ref changeCounter, deletedObjects, createdObjects);
		AddUpdatedAssignmentCustomFields(ds, ref changeCounter, deletedObjects, createdObjects);
		return ds;
	}

	private void CheckAssignmentErrors(NodeConsistencyChangesErrorCollection errorCollection)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(3);
			if (allEntitiesChanged != null && allEntitiesChanged.Count > 0)
			{
				for (int i = 0; i < allEntitiesChanged.Count; i++)
				{
					IAssnData assnData = (IAssnData)allEntitiesChanged[i];
					uint[] allPropertiesChanged = svrDocEdit.GetAllPropertiesChanged(3, assnData.assnGuid);
					CheckResourceTypeForAssignment(key, assnData.assnGuid, assnData.rscGuid, allPropertiesChanged, errorCollection);
					if (_actualsAreProtected && ProtectActualsForResource(key, assnData.rscGuid))
					{
						CheckModifiedActuals(assnData.assnGuid, allPropertiesChanged, errorCollection);
					}
				}
			}
			if (!_actualsAreProtected)
			{
				continue;
			}
			IEnumerable<object> allEntitiesDeleted = svrDocEdit.GetAllEntitiesDeleted(3);
			if (allEntitiesDeleted == null || !allEntitiesDeleted.Any())
			{
				continue;
			}
			foreach (IAssnData item in allEntitiesDeleted)
			{
				if (item.dtActualStart != WinConst.s_bad_date && ProtectActualsForResource(key, item.rscGuid))
				{
					errorCollection.AddError(new AssignmentActualsModifiedError(item.assnGuid));
				}
			}
		}
	}

	private bool ProtectActualsForResource(Guid projUid, Guid resUid)
	{
		IRscData dataForResource = srvDataAccess.GetDataForResource(projUid, resUid);
		if (dataForResource.type != 0)
		{
			return false;
		}
		if (dataForResource.isEnt)
		{
			return resUid != WinConst.s_unassigned_guid;
		}
		return false;
	}

	private Dictionary<Guid, Dictionary<int, HashSet<Guid>>> GetDeletedObjects()
	{
		Dictionary<Guid, Dictionary<int, HashSet<Guid>>> dictionary = new Dictionary<Guid, Dictionary<int, HashSet<Guid>>>();
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesDeleted = svrDocEdit.GetGuidsOfAllEntitiesDeleted(1);
			if (guidsOfAllEntitiesDeleted == null || guidsOfAllEntitiesDeleted.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesDeleted)
			{
				if (dictionary.ContainsKey(key))
				{
					if (dictionary[key].ContainsKey(1))
					{
						dictionary[key][1].Add(item);
						continue;
					}
					HashSet<Guid> hashSet = new HashSet<Guid>();
					hashSet.Add(item);
					dictionary[key].Add(1, hashSet);
				}
				else
				{
					HashSet<Guid> hashSet2 = new HashSet<Guid>();
					hashSet2.Add(item);
					Dictionary<int, HashSet<Guid>> dictionary2 = new Dictionary<int, HashSet<Guid>>();
					dictionary2.Add(1, hashSet2);
					dictionary.Add(key, dictionary2);
				}
			}
		}
		foreach (Guid key2 in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit2 = projectDocumentList[key2];
			List<Guid> guidsOfAllEntitiesDeleted2 = svrDocEdit2.GetGuidsOfAllEntitiesDeleted(3);
			if (guidsOfAllEntitiesDeleted2 == null || guidsOfAllEntitiesDeleted2.Count <= 0)
			{
				continue;
			}
			foreach (Guid item2 in guidsOfAllEntitiesDeleted2)
			{
				if (dictionary.ContainsKey(key2))
				{
					if (dictionary[key2].ContainsKey(3))
					{
						dictionary[key2][3].Add(item2);
						continue;
					}
					HashSet<Guid> hashSet3 = new HashSet<Guid>();
					hashSet3.Add(item2);
					dictionary[key2].Add(3, hashSet3);
				}
				else
				{
					HashSet<Guid> hashSet4 = new HashSet<Guid>();
					hashSet4.Add(item2);
					Dictionary<int, HashSet<Guid>> dictionary3 = new Dictionary<int, HashSet<Guid>>();
					dictionary3.Add(3, hashSet4);
					dictionary.Add(key2, dictionary3);
				}
			}
		}
		foreach (Guid key3 in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit3 = projectDocumentList[key3];
			List<Guid> guidsOfAllEntitiesDeleted3 = svrDocEdit3.GetGuidsOfAllEntitiesDeleted(2);
			if (guidsOfAllEntitiesDeleted3 == null || guidsOfAllEntitiesDeleted3.Count <= 0)
			{
				continue;
			}
			foreach (Guid item3 in guidsOfAllEntitiesDeleted3)
			{
				if (dictionary.ContainsKey(key3))
				{
					if (dictionary[key3].ContainsKey(2))
					{
						dictionary[key3][2].Add(item3);
						continue;
					}
					HashSet<Guid> hashSet5 = new HashSet<Guid>();
					hashSet5.Add(item3);
					dictionary[key3].Add(2, hashSet5);
				}
				else
				{
					HashSet<Guid> hashSet6 = new HashSet<Guid>();
					hashSet6.Add(item3);
					Dictionary<int, HashSet<Guid>> dictionary4 = new Dictionary<int, HashSet<Guid>>();
					dictionary4.Add(2, hashSet6);
					dictionary.Add(key3, dictionary4);
				}
			}
		}
		foreach (Guid key4 in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit4 = projectDocumentList[key4];
			List<Guid> guidsOfAllEntitiesDeleted4 = svrDocEdit4.GetGuidsOfAllEntitiesDeleted(6);
			if (guidsOfAllEntitiesDeleted4 == null || guidsOfAllEntitiesDeleted4.Count <= 0)
			{
				continue;
			}
			foreach (Guid item4 in guidsOfAllEntitiesDeleted4)
			{
				if (dictionary.ContainsKey(key4))
				{
					if (dictionary[key4].ContainsKey(6))
					{
						if (!dictionary[key4][6].Contains(item4))
						{
							dictionary[key4][6].Add(item4);
						}
					}
					else
					{
						HashSet<Guid> hashSet7 = new HashSet<Guid>();
						hashSet7.Add(item4);
						dictionary[key4].Add(6, hashSet7);
					}
				}
				else
				{
					HashSet<Guid> hashSet8 = new HashSet<Guid>();
					hashSet8.Add(item4);
					Dictionary<int, HashSet<Guid>> dictionary5 = new Dictionary<int, HashSet<Guid>>();
					dictionary5.Add(6, hashSet8);
					dictionary.Add(key4, dictionary5);
				}
			}
		}
		foreach (Guid key5 in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit5 = projectDocumentList[key5];
			List<Guid> guidsOfAllEntitiesDeleted5 = svrDocEdit5.GetGuidsOfAllEntitiesDeleted(8);
			if (guidsOfAllEntitiesDeleted5 == null || guidsOfAllEntitiesDeleted5.Count <= 0)
			{
				continue;
			}
			foreach (Guid item5 in guidsOfAllEntitiesDeleted5)
			{
				if (dictionary.ContainsKey(key5))
				{
					if (dictionary[key5].ContainsKey(8))
					{
						if (!dictionary[key5][8].Contains(item5))
						{
							dictionary[key5][8].Add(item5);
						}
					}
					else
					{
						HashSet<Guid> hashSet9 = new HashSet<Guid>();
						hashSet9.Add(item5);
						dictionary[key5].Add(8, hashSet9);
					}
				}
				else
				{
					HashSet<Guid> hashSet10 = new HashSet<Guid>();
					hashSet10.Add(item5);
					Dictionary<int, HashSet<Guid>> dictionary6 = new Dictionary<int, HashSet<Guid>>();
					dictionary6.Add(8, hashSet10);
					dictionary.Add(key5, dictionary6);
				}
			}
		}
		return dictionary;
	}

	private Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> GetCreatedObjects()
	{
		Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> dictionary = new Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>>();
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesCreated = svrDocEdit.GetGuidsOfAllEntitiesCreated(1);
			if (guidsOfAllEntitiesCreated == null || guidsOfAllEntitiesCreated.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesCreated)
			{
				if (dictionary.ContainsKey(key))
				{
					if (dictionary[key].ContainsKey(1))
					{
						dictionary[key][1].Add(item, svrDocEdit.GetDataForTask(item));
						continue;
					}
					Dictionary<Guid, object> dictionary2 = new Dictionary<Guid, object>();
					dictionary2.Add(item, svrDocEdit.GetDataForTask(item));
					dictionary[key].Add(1, dictionary2);
				}
				else
				{
					Dictionary<Guid, object> dictionary3 = new Dictionary<Guid, object>();
					dictionary3.Add(item, svrDocEdit.GetDataForTask(item));
					Dictionary<int, Dictionary<Guid, object>> dictionary4 = new Dictionary<int, Dictionary<Guid, object>>();
					dictionary4.Add(1, dictionary3);
					dictionary.Add(key, dictionary4);
				}
			}
		}
		foreach (Guid key2 in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit2 = projectDocumentList[key2];
			List<Guid> guidsOfAllEntitiesCreated2 = svrDocEdit2.GetGuidsOfAllEntitiesCreated(3);
			if (guidsOfAllEntitiesCreated2 == null || guidsOfAllEntitiesCreated2.Count <= 0)
			{
				continue;
			}
			foreach (Guid item2 in guidsOfAllEntitiesCreated2)
			{
				if (dictionary.ContainsKey(key2))
				{
					if (dictionary[key2].ContainsKey(3))
					{
						dictionary[key2][3].Add(item2, svrDocEdit2.GetDataForAssignment(item2));
						continue;
					}
					Dictionary<Guid, object> dictionary5 = new Dictionary<Guid, object>();
					dictionary5.Add(item2, svrDocEdit2.GetDataForAssignment(item2));
					dictionary[key2].Add(3, dictionary5);
				}
				else
				{
					Dictionary<Guid, object> dictionary6 = new Dictionary<Guid, object>();
					dictionary6.Add(item2, svrDocEdit2.GetDataForAssignment(item2));
					Dictionary<int, Dictionary<Guid, object>> dictionary7 = new Dictionary<int, Dictionary<Guid, object>>();
					dictionary7.Add(3, dictionary6);
					dictionary.Add(key2, dictionary7);
				}
			}
		}
		foreach (Guid key3 in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit3 = projectDocumentList[key3];
			List<Guid> guidsOfAllEntitiesCreated3 = svrDocEdit3.GetGuidsOfAllEntitiesCreated(2);
			if (guidsOfAllEntitiesCreated3 == null || guidsOfAllEntitiesCreated3.Count <= 0)
			{
				continue;
			}
			foreach (Guid item3 in guidsOfAllEntitiesCreated3)
			{
				if (dictionary.ContainsKey(key3))
				{
					if (dictionary[key3].ContainsKey(2))
					{
						dictionary[key3][2].Add(item3, svrDocEdit3.GetDataForResource(item3));
						continue;
					}
					Dictionary<Guid, object> dictionary8 = new Dictionary<Guid, object>();
					dictionary8.Add(item3, svrDocEdit3.GetDataForResource(item3));
					dictionary[key3].Add(2, dictionary8);
				}
				else
				{
					Dictionary<Guid, object> dictionary9 = new Dictionary<Guid, object>();
					dictionary9.Add(item3, svrDocEdit3.GetDataForResource(item3));
					Dictionary<int, Dictionary<Guid, object>> dictionary10 = new Dictionary<int, Dictionary<Guid, object>>();
					dictionary10.Add(2, dictionary9);
					dictionary.Add(key3, dictionary10);
				}
			}
		}
		foreach (Guid key4 in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit4 = projectDocumentList[key4];
			List<Guid> guidsOfAllEntitiesCreated4 = svrDocEdit4.GetGuidsOfAllEntitiesCreated(6);
			if (guidsOfAllEntitiesCreated4 == null || guidsOfAllEntitiesCreated4.Count <= 0)
			{
				continue;
			}
			foreach (Guid item4 in guidsOfAllEntitiesCreated4)
			{
				if (dictionary.ContainsKey(key4))
				{
					if (dictionary[key4].ContainsKey(6))
					{
						dictionary[key4][6].Add(item4, svrDocEdit4.GetDataForLink(item4));
						continue;
					}
					Dictionary<Guid, object> dictionary11 = new Dictionary<Guid, object>();
					dictionary11.Add(item4, svrDocEdit4.GetDataForLink(item4));
					dictionary[key4].Add(6, dictionary11);
				}
				else
				{
					Dictionary<Guid, object> dictionary12 = new Dictionary<Guid, object>();
					dictionary12.Add(item4, svrDocEdit4.GetDataForLink(item4));
					Dictionary<int, Dictionary<Guid, object>> dictionary13 = new Dictionary<int, Dictionary<Guid, object>>();
					dictionary13.Add(6, dictionary12);
					dictionary.Add(key4, dictionary13);
				}
			}
		}
		foreach (Guid key5 in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit5 = projectDocumentList[key5];
			List<Guid> guidsOfAllEntitiesCreated5 = svrDocEdit5.GetGuidsOfAllEntitiesCreated(8);
			if (guidsOfAllEntitiesCreated5 == null || guidsOfAllEntitiesCreated5.Count <= 0)
			{
				continue;
			}
			foreach (Guid item5 in guidsOfAllEntitiesCreated5)
			{
				if (dictionary.ContainsKey(key5))
				{
					if (dictionary[key5].ContainsKey(8))
					{
						dictionary[key5][8].Add(item5, svrDocEdit5.GetDataForEngagement(item5));
						continue;
					}
					Dictionary<Guid, object> dictionary14 = new Dictionary<Guid, object>();
					dictionary14.Add(item5, svrDocEdit5.GetDataForEngagement(item5));
					dictionary[key5].Add(8, dictionary14);
				}
				else
				{
					Dictionary<Guid, object> dictionary15 = new Dictionary<Guid, object>();
					dictionary15.Add(item5, svrDocEdit5.GetDataForEngagement(item5));
					Dictionary<int, Dictionary<Guid, object>> dictionary16 = new Dictionary<int, Dictionary<Guid, object>>();
					dictionary16.Add(8, dictionary15);
					dictionary.Add(key5, dictionary16);
				}
			}
		}
		return dictionary;
	}

	private void AddDeletedTasks(ProjectUpdatesDataSet ds, ref int changeCounter)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesDeleted = svrDocEdit.GetGuidsOfAllEntitiesDeleted(1);
			if (guidsOfAllEntitiesDeleted == null || guidsOfAllEntitiesDeleted.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesDeleted)
			{
				ProjectUpdatesDataSet.TaskRow taskRow = ds.Task.NewTaskRow();
				taskRow.PROJ_UID = key;
				taskRow.TASK_UID = item;
				taskRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.Task.AddTaskRow(taskRow);
				taskRow.AcceptChanges();
				taskRow.Delete();
			}
		}
	}

	private void AddDeletedAssignments(ProjectUpdatesDataSet ds, ref int changeCounter)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesDeleted = svrDocEdit.GetGuidsOfAllEntitiesDeleted(3);
			if (guidsOfAllEntitiesDeleted == null || guidsOfAllEntitiesDeleted.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesDeleted)
			{
				ProjectUpdatesDataSet.AssignmentRow assignmentRow = ds.Assignment.NewAssignmentRow();
				assignmentRow.PROJ_UID = key;
				assignmentRow.ASSN_UID = item;
				assignmentRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.Assignment.AddAssignmentRow(assignmentRow);
				assignmentRow.AcceptChanges();
				assignmentRow.Delete();
			}
		}
	}

	private void AddDeletedResources(ProjectUpdatesDataSet ds, ref int changeCounter)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesDeleted = svrDocEdit.GetGuidsOfAllEntitiesDeleted(2);
			if (guidsOfAllEntitiesDeleted == null || guidsOfAllEntitiesDeleted.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesDeleted)
			{
				ProjectUpdatesDataSet.ProjectResourceRow projectResourceRow = ds.ProjectResource.NewProjectResourceRow();
				projectResourceRow.PROJ_UID = key;
				projectResourceRow.RES_UID = item;
				projectResourceRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.ProjectResource.AddProjectResourceRow(projectResourceRow);
				projectResourceRow.AcceptChanges();
				projectResourceRow.Delete();
			}
		}
	}

	private void AddDeletedLinks(ProjectUpdatesDataSet ds, ref int changeCounter)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			IEnumerable<object> allEntitiesDeleted = svrDocEdit.GetAllEntitiesDeleted(6);
			if (allEntitiesDeleted == null || !allEntitiesDeleted.Any())
			{
				continue;
			}
			foreach (ILinkData item in allEntitiesDeleted)
			{
				ProjectUpdatesDataSet.DependencyRow dependencyRow = ds.Dependency.NewDependencyRow();
				dependencyRow.PROJ_UID = key;
				dependencyRow.LINK_UID = item.linkGuid;
				dependencyRow.LINK_PRED_UID = item.predecessorTaskGuid;
				dependencyRow.LINK_SUCC_UID = item.successorTaskGuid;
				dependencyRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.Dependency.AddDependencyRow(dependencyRow);
				dependencyRow.AcceptChanges();
				dependencyRow.Delete();
				if (Querier != null && Querier.LinkDeletedQuerier != null)
				{
					Querier.LinkDeletedQuerier(new LinkUpdateInfo
					{
						Link = new LinkData
						{
							Uid = item.linkGuid,
							Type = item.linkLag,
							Lag = item.linkLag,
							LagFormat = item.linkLagFormat,
							PredTaskUid = item.predecessorTaskGuid,
							SuccTaskUid = item.successorTaskGuid
						},
						SequenceNumber = changeCounter - 1,
						QueryInterface = new NodeConsistencyQueryInterface(key, svrDocEdit, srvDataAccess)
					});
				}
			}
		}
	}

	private void AddDeletedEngagements(ProjectUpdatesDataSet ds, ref int changeCounter)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			IEnumerable<object> allEntitiesDeleted = svrDocEdit.GetAllEntitiesDeleted(8);
			if (allEntitiesDeleted == null || !allEntitiesDeleted.Any())
			{
				continue;
			}
			foreach (IEngagementData item in allEntitiesDeleted)
			{
				ProjectUpdatesDataSet.EngagementsRow engagementsRow = ds.Engagements.NewEngagementsRow();
				engagementsRow.EGMT_UID = item.engagementGuid;
				engagementsRow.PROJ_UID = key;
				engagementsRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.Engagements.AddEngagementsRow(engagementsRow);
				engagementsRow.AcceptChanges();
				engagementsRow.Delete();
			}
		}
	}

	private void AddCreatedTasks(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_061d: Unknown result type (might be due to invalid IL or missing references)
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			IProjData projData = svrDocEdit.GetProjData();
			List<Guid> guidsOfAllEntitiesCreated = svrDocEdit.GetGuidsOfAllEntitiesCreated(1);
			if (guidsOfAllEntitiesCreated == null || guidsOfAllEntitiesCreated.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesCreated)
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				ITaskData taskData = (ITaskData)createdObjects[key][1][item];
				ProjectUpdatesDataSet.TaskRow taskRow = ds.Task.NewTaskRow();
				taskRow.PROJ_UID = key;
				taskRow.TASK_UID = item;
				taskRow.TASK_ACT_COST = taskData.costActual;
				AppendColumnName(stringBuilder, "TASK_ACT_COST");
				taskRow.TASK_ACT_DUR = RelTime.op_Implicit(taskData.durActual);
				AppendColumnName(stringBuilder, "TASK_ACT_DUR");
				taskRow.TASK_ACT_FINISH = taskData.dtActualFinish;
				AppendColumnName(stringBuilder, "TASK_ACT_FINISH");
				taskRow.TASK_ACT_OVT_COST = taskData.costActualOvt;
				AppendColumnName(stringBuilder, "TASK_ACT_OVT_COST");
				taskRow.TASK_ACT_OVT_WORK = taskData.wrkActualOvt;
				AppendColumnName(stringBuilder, "TASK_ACT_OVT_WORK");
				taskRow.TASK_ACT_START = taskData.dtActualStart;
				AppendColumnName(stringBuilder, "TASK_ACT_START");
				taskRow.TASK_ACT_WORK = taskData.wrkActual;
				AppendColumnName(stringBuilder, "TASK_ACT_WORK");
				taskRow.TASK_BUDGET_COST = taskData.costBudget;
				AppendColumnName(stringBuilder, "TASK_BUDGET_COST");
				taskRow.TASK_BUDGET_WORK = taskData.workBudget;
				AppendColumnName(stringBuilder, "TASK_BUDGET_WORK");
				taskRow.TASK_CAL_UID = taskData.calGuid;
				AppendColumnName(stringBuilder, "TASK_CAL_UID");
				taskRow.TASK_CONSTRAINT_DATE = taskData.dtConstraint;
				AppendColumnName(stringBuilder, "TASK_CONSTRAINT_DATE");
				taskRow.TASK_CONSTRAINT_TYPE = taskData.consType;
				AppendColumnName(stringBuilder, "TASK_CONSTRAINT_TYPE");
				taskRow.TASK_COST = taskData.costTotal;
				AppendColumnName(stringBuilder, "TASK_COST");
				taskRow.TASK_DEADLINE = taskData.dtDeadline;
				AppendColumnName(stringBuilder, "TASK_DEADLINE");
				taskRow.TASK_FIXED_COST = taskData.fixedCost;
				AppendColumnName(stringBuilder, "TASK_FIXED_COST");
				taskRow.TASK_FIXED_COST_ACCRUAL = taskData.fixedCostAccrual;
				AppendColumnName(stringBuilder, "TASK_FIXED_COST_ACCRUAL");
				taskRow.TASK_IGNORES_RES_CAL = taskData.fIgnoreResourceCalendar;
				AppendColumnName(stringBuilder, "TASK_IGNORES_RES_CAL");
				taskRow.TASK_IS_EFFORT_DRIVEN = taskData.EffortDriven;
				AppendColumnName(stringBuilder, "TASK_IS_EFFORT_DRIVEN");
				taskRow.TASK_IS_EXTERNAL = taskData.External;
				AppendColumnName(stringBuilder, "TASK_IS_EXTERNAL");
				taskRow.TASK_IS_MARKED = taskData.fIsMarked;
				AppendColumnName(stringBuilder, "TASK_IS_MARKED");
				taskRow.TASK_IS_MILESTONE = taskData.fMilestone;
				AppendColumnName(stringBuilder, "TASK_IS_MILESTONE");
				taskRow.TASK_IS_NULL = taskData.fNull;
				AppendColumnName(stringBuilder, "TASK_IS_NULL");
				taskRow.TASK_IS_ROLLED_UP = taskData.Rolledup;
				AppendColumnName(stringBuilder, "TASK_IS_ROLLED_UP");
				taskRow.TASK_IS_SUBPROJ = taskData.fSubProj;
				AppendColumnName(stringBuilder, "TASK_IS_SUBPROJ");
				taskRow.TASK_IS_SUMMARY = taskData.fSummary;
				AppendColumnName(stringBuilder, "TASK_IS_SUMMARY");
				taskRow.TASK_LEVELING_ADJUSTS_ASSN = taskData.LevelingAdjustsAssignment;
				AppendColumnName(stringBuilder, "TASK_LEVELING_ADJUSTS_ASSN");
				if (taskData.name != null)
				{
					taskRow.TASK_NAME = taskData.name;
					AppendColumnName(stringBuilder, "TASK_NAME");
				}
				taskRow.TASK_OUTLINE_LEVEL = taskData.outlineLevel;
				AppendColumnName(stringBuilder, "TASK_OUTLINE_LEVEL");
				taskRow.TASK_OPTINDX = taskData.optindx;
				AppendColumnName(stringBuilder, "TASK_OPTINDX");
				taskRow.TASK_OVT_COST = taskData.costOvt;
				AppendColumnName(stringBuilder, "TASK_OVT_COST");
				taskRow.TASK_OVT_WORK = taskData.wrkOvt;
				AppendColumnName(stringBuilder, "TASK_OVT_WORK");
				taskRow.TASK_PARENT_UID = taskData.parentGuid;
				AppendColumnName(stringBuilder, "TASK_PARENT_UID");
				taskRow.TASK_PCT_COMP = (int)taskData.pctComplete;
				AppendColumnName(stringBuilder, "TASK_PCT_COMP");
				taskRow.TASK_PCT_WORK_COMP = (int)taskData.pctWrkComplete;
				AppendColumnName(stringBuilder, "TASK_PCT_WORK_COMP");
				taskRow.TASK_PHY_PCT_COMP = (int)taskData.phyPctComplete;
				AppendColumnName(stringBuilder, "TASK_PHY_PCT_COMP");
				taskRow.TASK_PRIORITY = taskData.Priority;
				AppendColumnName(stringBuilder, "TASK_PRIORITY");
				taskRow.TASK_REG_WORK = taskData.wrkRegular;
				AppendColumnName(stringBuilder, "TASK_REG_WORK");
				taskRow.TASK_REM_COST = taskData.costRemaining;
				AppendColumnName(stringBuilder, "TASK_REM_COST");
				taskRow.TASK_REM_DUR = RelTime.op_Implicit(taskData.durRemaining);
				AppendColumnName(stringBuilder, "TASK_REM_DUR");
				taskRow.TASK_REM_OVT_COST = taskData.costRemainingOvt;
				AppendColumnName(stringBuilder, "TASK_REM_OVT_COST");
				taskRow.TASK_REM_OVT_WORK = taskData.wrkRemainingOvt;
				AppendColumnName(stringBuilder, "TASK_REM_OVT_WORK");
				taskRow.TASK_REM_WORK = taskData.wrkRemaining;
				AppendColumnName(stringBuilder, "TASK_REM_WORK");
				taskRow.TASK_RESUME_DATE = taskData.dtResume;
				AppendColumnName(stringBuilder, "TASK_RESUME_DATE");
				taskRow.TASK_STOP_DATE = taskData.dtStop;
				AppendColumnName(stringBuilder, "TASK_STOP_DATE");
				taskRow.TASK_TYPE = taskData.type;
				AppendColumnName(stringBuilder, "TASK_TYPE");
				taskRow.TASK_WORK = taskData.wrkRegular;
				AppendColumnName(stringBuilder, "TASK_WORK");
				taskRow.TASK_IS_MANUAL = taskData.fFreeform;
				AppendColumnName(stringBuilder, "TASK_IS_MANUAL");
				taskRow.TASK_START_DATE = (taskData.fFreeform ? taskData.dtFreeformStart : taskData.dtStart);
				AppendColumnName(stringBuilder, "TASK_START_DATE");
				taskRow.TASK_SCHED_START = taskRow.TASK_START_DATE;
				AppendColumnName(stringBuilder, "TASK_SCHED_START");
				taskRow.TASK_FINISH_DATE = (taskData.fFreeform ? taskData.dtFreeformFinish : taskData.dtFinish);
				AppendColumnName(stringBuilder, "TASK_FINISH_DATE");
				taskRow.TASK_SCHED_FINISH = taskRow.TASK_FINISH_DATE;
				AppendColumnName(stringBuilder, "TASK_SCHED_FINISH");
				taskRow.TASK_DUR = RelTime.op_Implicit(taskData.fFreeform ? taskData.durFreeform : taskData.durTotal);
				AppendColumnName(stringBuilder, "TASK_DUR");
				taskRow.TASK_SCHED_DUR = taskRow.TASK_DUR;
				AppendColumnName(stringBuilder, "TASK_SCHED_DUR");
				taskRow.TASK_DUR_FMT = (taskData.fFreeform ? taskData.durFreeformFormat : taskData.durFormat);
				AppendColumnName(stringBuilder, "TASK_DUR_FMT");
				taskRow.TASK_SCHED_DUR_FMT = taskRow.TASK_DUR_FMT;
				AppendColumnName(stringBuilder, "TASK_SCHED_DUR_FMT");
				if (taskData.fFreeform)
				{
					if (taskData.freeformStartString != null)
					{
						taskRow.TASK_START_TXT = taskData.freeformStartString;
						AppendColumnName(stringBuilder, "TASK_START_TXT");
					}
					if (taskData.freeformFinishString != null)
					{
						taskRow.TASK_FINISH_TXT = taskData.freeformFinishString;
						AppendColumnName(stringBuilder, "TASK_FINISH_TXT");
					}
					if (taskData.freeformDurationString != null)
					{
						taskRow.TASK_DUR_TXT = taskData.freeformDurationString;
						AppendColumnName(stringBuilder, "TASK_DUR_TXT");
					}
				}
				TryAppendValueColumn(svrDocEdit, taskData, "TASK_START_VALUE", taskRow, stringBuilder, forceAppend: true);
				TryAppendValueColumn(svrDocEdit, taskData, "TASK_FINISH_VALUE", taskRow, stringBuilder, forceAppend: true);
				TryAppendValueColumn(svrDocEdit, taskData, "TASK_DUR_VALUE", taskRow, stringBuilder, forceAppend: true);
				taskRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
				taskRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				CopyDefaultSchedulingFieldsIntoRow(projData, taskRow);
				ds.Task.AddTaskRow(taskRow);
				taskRow.AcceptChanges();
				taskRow.SetAdded();
			}
		}
	}

	private static void CopyDefaultSchedulingFieldsIntoRow(IProjData projData, ProjectUpdatesDataSet.TaskRow taskRow)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		StringBuilder stringBuilder = new StringBuilder();
		if (!taskRow.IsUPDATE_COLUMN_NAMESNull())
		{
			stringBuilder.Append(taskRow.UPDATE_COLUMN_NAMES);
		}
		ITask defaultValues = TaskRow.GetDefaultValues(projData);
		taskRow.TASK_DUR_IS_EST = defaultValues.Estimated;
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_DUR_IS_EST");
		taskRow.TASK_EARLY_FINISH = AbsDateTime.op_Implicit(defaultValues.EarlyFinish);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_EARLY_FINISH");
		taskRow.TASK_EARLY_START = AbsDateTime.op_Implicit(defaultValues.EarlyStart);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_EARLY_START");
		taskRow.TASK_FINISH_SLACK = RelTime.op_Implicit(defaultValues.FinishSlack);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_FINISH_SLACK");
		taskRow.TASK_FREE_SLACK = RelTime.op_Implicit(defaultValues.FreeSlack);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_FREE_SLACK");
		taskRow.TASK_IS_CRITICAL = defaultValues.IsCritical;
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_IS_CRITICAL");
		taskRow.TASK_IS_OVERALLOCATED = defaultValues.IsOverallocated;
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_IS_OVERALLOCATED");
		taskRow.TASK_LATE_FINISH = AbsDateTime.op_Implicit(defaultValues.LateFinish);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_LATE_FINISH");
		taskRow.TASK_LATE_START = AbsDateTime.op_Implicit(defaultValues.LateStart);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_LATE_START");
		taskRow.TASK_LEVELING_DELAY = RelTime.op_Implicit(defaultValues.LevelingDelay);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_LEVELING_DELAY");
		taskRow.TASK_PRELEVELED_FINISH = AbsDateTime.op_Implicit(defaultValues.PreleveledFinish);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_PRELEVELED_FINISH");
		taskRow.TASK_PRELEVELED_START = AbsDateTime.op_Implicit(defaultValues.PreleveledStart);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_PRELEVELED_START");
		taskRow.TASK_START_SLACK = RelTime.op_Implicit(defaultValues.StartSlack);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_START_SLACK");
		taskRow.TASK_TOTAL_SLACK = RelTime.op_Implicit(defaultValues.TotalSlack);
		NodeConsistencyChangesUtil.AppendColumnName(stringBuilder, "TASK_TOTAL_SLACK");
		taskRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
	}

	private void AddCreatedAssignments(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesCreated = svrDocEdit.GetGuidsOfAllEntitiesCreated(3);
			if (guidsOfAllEntitiesCreated == null || guidsOfAllEntitiesCreated.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesCreated)
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				IAssnData assnData = (IAssnData)createdObjects[key][3][item];
				ProjectUpdatesDataSet.AssignmentRow assignmentRow = ds.Assignment.NewAssignmentRow();
				assignmentRow.PROJ_UID = key;
				assignmentRow.ASSN_UID = item;
				assignmentRow.TASK_UID = assnData.taskGuid;
				AppendColumnName(stringBuilder, "TASK_UID");
				assignmentRow.RES_UID = assnData.rscGuid;
				AppendColumnName(stringBuilder, "RES_UID");
				assignmentRow.ASSN_START_DATE = assnData.dtStart;
				AppendColumnName(stringBuilder, "ASSN_START_DATE");
				assignmentRow.ASSN_FINISH_DATE = assnData.dtFinish;
				AppendColumnName(stringBuilder, "ASSN_FINISH_DATE");
				assignmentRow.ASSN_WORK = assnData.wrkTotal;
				AppendColumnName(stringBuilder, "ASSN_WORK");
				assignmentRow.ASSN_REM_WORK = assnData.wrkRemaining;
				AppendColumnName(stringBuilder, "ASSN_REM_WORK");
				assignmentRow.ASSN_PCT_WORK_COMPLETE = (int)assnData.pctWrkComplete;
				AppendColumnName(stringBuilder, "ASSN_PCT_WORK_COMPLETE");
				assignmentRow.TASK_NAME = assnData.name;
				AppendColumnName(stringBuilder, "TASK_NAME");
				assignmentRow.ASSN_STOP_DATE = assnData.dtStop;
				AppendColumnName(stringBuilder, "ASSN_STOP_DATE");
				assignmentRow.ASSN_RESUME_DATE = assnData.dtResume;
				AppendColumnName(stringBuilder, "ASSN_RESUME_DATE");
				assignmentRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
				assignmentRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.Assignment.AddAssignmentRow(assignmentRow);
				assignmentRow.AcceptChanges();
				assignmentRow.SetAdded();
				if (Querier != null && Querier.AssignmentCreatedQuerier != null)
				{
					Querier.AssignmentCreatedQuerier(new EntityCreatedInfo
					{
						EntityType = 3,
						EntityUid = item,
						SequenceNumber = changeCounter - 1,
						QueryInterface = new NodeConsistencyQueryInterface(key, svrDocEdit, srvDataAccess)
					});
				}
			}
		}
	}

	private void AddCreatedResources(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesCreated = svrDocEdit.GetGuidsOfAllEntitiesCreated(2);
			if (guidsOfAllEntitiesCreated == null || guidsOfAllEntitiesCreated.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesCreated)
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				IRscData rscData = (IRscData)createdObjects[key][2][item];
				ProjectUpdatesDataSet.ProjectResourceRow projectResourceRow = ds.ProjectResource.NewProjectResourceRow();
				projectResourceRow.PROJ_UID = key;
				projectResourceRow.RES_UID = item;
				projectResourceRow.RES_NAME = rscData.name;
				AppendColumnName(stringBuilder, "RES_NAME");
				projectResourceRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
				projectResourceRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.ProjectResource.AddProjectResourceRow(projectResourceRow);
				projectResourceRow.AcceptChanges();
				projectResourceRow.SetAdded();
			}
		}
	}

	private void AddCreatedLinks(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesCreated = svrDocEdit.GetGuidsOfAllEntitiesCreated(6);
			if (guidsOfAllEntitiesCreated == null || guidsOfAllEntitiesCreated.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesCreated)
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				ILinkData linkData = (ILinkData)createdObjects[key][6][item];
				ProjectUpdatesDataSet.DependencyRow dependencyRow = ds.Dependency.NewDependencyRow();
				dependencyRow.PROJ_UID = key;
				dependencyRow.LINK_UID = item;
				dependencyRow.LINK_PRED_UID = linkData.predecessorTaskGuid;
				AppendColumnName(stringBuilder, "LINK_PRED_UID");
				dependencyRow.LINK_SUCC_UID = linkData.successorTaskGuid;
				AppendColumnName(stringBuilder, "LINK_SUCC_UID");
				dependencyRow.LINK_TYPE = linkData.linkType;
				AppendColumnName(stringBuilder, "LINK_TYPE");
				dependencyRow.LINK_LAG_FMT = linkData.linkLagFormat;
				AppendColumnName(stringBuilder, "LINK_LAG_FMT");
				dependencyRow.LINK_LAG = linkData.linkLag;
				AppendColumnName(stringBuilder, "LINK_LAG");
				dependencyRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
				dependencyRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.Dependency.AddDependencyRow(dependencyRow);
				dependencyRow.AcceptChanges();
				dependencyRow.SetAdded();
			}
		}
	}

	private void AddCreatedEngagements(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			List<Guid> guidsOfAllEntitiesCreated = svrDocEdit.GetGuidsOfAllEntitiesCreated(8);
			if (guidsOfAllEntitiesCreated == null || guidsOfAllEntitiesCreated.Count <= 0)
			{
				continue;
			}
			foreach (Guid item in guidsOfAllEntitiesCreated)
			{
				StringBuilder stringBuilder = new StringBuilder(1024);
				IEngagementData engagementData = (IEngagementData)createdObjects[key][8][item];
				ProjectUpdatesDataSet.EngagementsRow engagementsRow = ds.Engagements.NewEngagementsRow();
				engagementsRow.EGMT_UID = item;
				engagementsRow.PROJ_UID = key;
				engagementsRow.EGMT_NAME = engagementData.engagementName;
				AppendColumnName(stringBuilder, "EGMT_NAME");
				engagementsRow.PROJ_NAME = engagementData.projectName;
				AppendColumnName(stringBuilder, "PROJ_NAME");
				engagementsRow.RES_UID = engagementData.resourceGuid;
				AppendColumnName(stringBuilder, "RES_UID");
				engagementsRow.RES_NAME = engagementData.resourceName;
				AppendColumnName(stringBuilder, "RES_NAME");
				engagementsRow.LAST_MODIFIED_BY_RES_UID = engagementData.lastModifiedByResourceGuid;
				AppendColumnName(stringBuilder, "LAST_MODIFIED_BY_RES_UID");
				engagementsRow.LAST_MODIFIED_BY_RES_NAME = engagementData.lastModifiedByResourceName;
				AppendColumnName(stringBuilder, "LAST_MODIFIED_BY_RES_NAME");
				engagementsRow.SUBMITTER_RES_UID = engagementData.submitterResourceGuid;
				AppendColumnName(stringBuilder, "SUBMITTER_RES_UID");
				engagementsRow.SUBMITTER_RES_NAME = engagementData.submitterResourceName;
				AppendColumnName(stringBuilder, "SUBMITTER_RES_NAME");
				engagementsRow.REVIEWER_RES_UID = engagementData.reviewerResourceGuid;
				AppendColumnName(stringBuilder, "REVIEWER_RES_UID");
				engagementsRow.REVIEWER_RES_NAME = engagementData.reviewerResourceName;
				AppendColumnName(stringBuilder, "REVIEWER_RES_NAME");
				engagementsRow.CREATED_DATE = engagementData.createdDate;
				AppendColumnName(stringBuilder, "CREATED_DATE");
				engagementsRow.SUBMITTED_DATE = engagementData.submittedDate;
				AppendColumnName(stringBuilder, "SUBMITTED_DATE");
				engagementsRow.REVIEWED_DATE = engagementData.reviewedDate;
				AppendColumnName(stringBuilder, "REVIEWED_DATE");
				engagementsRow.LAST_MODIFIED_DATE = engagementData.lastModifiedDate;
				AppendColumnName(stringBuilder, "LAST_MODIFIED_DATE");
				engagementsRow.DRAFT_START_DATE = engagementData.draftStartDate;
				AppendColumnName(stringBuilder, "DRAFT_START_DATE");
				engagementsRow.DRAFT_FINISH_DATE = engagementData.draftFinishDate;
				AppendColumnName(stringBuilder, "DRAFT_FINISH_DATE");
				engagementsRow.DRAFT_MAX_UNITS = (decimal)engagementData.draftMaxUnits;
				AppendColumnName(stringBuilder, "DRAFT_MAX_UNITS");
				engagementsRow.DRAFT_WORK = (decimal)engagementData.draftWork;
				AppendColumnName(stringBuilder, "DRAFT_WORK");
				engagementsRow.PROPOSED_START_DATE = engagementData.proposedStartDate;
				AppendColumnName(stringBuilder, "PROPOSED_START_DATE");
				engagementsRow.PROPOSED_FINISH_DATE = engagementData.proposedFinishDate;
				AppendColumnName(stringBuilder, "PROPOSED_FINISH_DATE");
				engagementsRow.PROPOSED_MAX_UNITS = (decimal)engagementData.proposedMaxUnits;
				AppendColumnName(stringBuilder, "PROPOSED_MAX_UNITS");
				engagementsRow.PROPOSED_WORK = (decimal)engagementData.proposedWork;
				AppendColumnName(stringBuilder, "PROPOSED_WORK");
				engagementsRow.COMMITTED_START_DATE = engagementData.committedStartDate;
				AppendColumnName(stringBuilder, "COMMITTED_START_DATE");
				engagementsRow.COMMITTED_FINISH_DATE = engagementData.committedFinishDate;
				AppendColumnName(stringBuilder, "COMMITTED_FINISH_DATE");
				engagementsRow.COMMITTED_MAX_UNITS = (decimal)engagementData.committedMaxUnits;
				AppendColumnName(stringBuilder, "COMMITTED_MAX_UNITS");
				engagementsRow.COMMITTED_WORK = (decimal)engagementData.committedWork;
				AppendColumnName(stringBuilder, "COMMITTED_WORK");
				engagementsRow.STATUS = (byte)engagementData.status;
				AppendColumnName(stringBuilder, "STATUS");
				engagementsRow.DRAFT_REV_COUNTER = engagementData.draftRevisionCounter;
				AppendColumnName(stringBuilder, "DRAFT_REV_COUNTER");
				engagementsRow.PROPOSED_REV_COUNTER = engagementData.proposedRevisionCounter;
				AppendColumnName(stringBuilder, "PROPOSED_REV_COUNTER");
				engagementsRow.COMMITTED_REV_COUNTER = engagementData.committedRevisionCounter;
				AppendColumnName(stringBuilder, "COMMITTED_REV_COUNTER");
				engagementsRow.EGMT_COMMITTED_CUSTOM_CONTOUR = engagementData.committedCustomContour;
				AppendColumnName(stringBuilder, "EGMT_COMMITTED_CUSTOM_CONTOUR");
				engagementsRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
				engagementsRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
				ds.Engagements.AddEngagementsRow(engagementsRow);
				engagementsRow.AcceptChanges();
				engagementsRow.SetAdded();
			}
		}
	}

	internal static bool TryAppendValueColumn(Func<uint, bool> fnHasPropertyOnTaskChanged, ITaskData data, string valueColumnName, ProjectUpdatesDataSet.TaskRow row, StringBuilder updateColumnsString, bool forceAppend)
	{
		bool result = false;
		PinnedFieldInfo pinnedFieldInfo = PinnedFields[valueColumnName];
		bool flag = fnHasPropertyOnTaskChanged(184549440u);
		bool flag2 = fnHasPropertyOnTaskChanged(pinnedFieldInfo.TextPropertyId);
		bool flag3 = fnHasPropertyOnTaskChanged(pinnedFieldInfo.ObjectPropertyId) || (!data.fFreeform && fnHasPropertyOnTaskChanged(pinnedFieldInfo.SchedulePropertyId));
		string text = pinnedFieldInfo.GetTextValue(data);
		object obj = pinnedFieldInfo.GetObjectValue(data);
		if (forceAppend || (flag && (flag2 || flag3 || (!data.fFreeform && string.IsNullOrEmpty(text)))) || (data.fFreeform && (flag2 || (text == null && flag3))) || (!data.fFreeform && flag3))
		{
			string text2 = (data.fFreeform ? text : null);
			row[valueColumnName] = ((text2 != null) ? text2 : obj);
			AppendColumnName(updateColumnsString, valueColumnName);
			result = true;
		}
		return result;
	}

	private static bool TryAppendValueColumn(ISvrDocEdit doc, ITaskData data, string valueColumnName, ProjectUpdatesDataSet.TaskRow row, StringBuilder updateColumnsString, bool forceAppend)
	{
		return TryAppendValueColumn((uint propId) => doc.IsPropertyChanged(1, data.taskGuid, propId), data, valueColumnName, row, updateColumnsString, forceAppend);
	}

	private void AddUpdatedTasks(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects, bool forceDatesAndDurations)
	{
		//IL_05c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			NodeConsistencyQueryInterface queryInterface = ((Querier != null) ? new NodeConsistencyQueryInterface(key, svrDocEdit, srvDataAccess) : null);
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(1);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				ITaskData taskData = (ITaskData)allEntitiesChanged[i];
				Guid taskGuid = taskData.taskGuid;
				bool flag = false;
				bool flag2 = false;
				bool flag3 = false;
				if ((deletedObjects.ContainsKey(key) && deletedObjects[key].ContainsKey(1) && deletedObjects[key][1].Contains(taskGuid)) || (createdObjects.ContainsKey(key) && createdObjects[key].ContainsKey(1) && createdObjects[key][1].ContainsKey(taskGuid)))
				{
					continue;
				}
				uint[] allPropertiesChanged = svrDocEdit.GetAllPropertiesChanged(1, taskGuid);
				if (allPropertiesChanged == null || allPropertiesChanged.Length <= 0)
				{
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder(256);
				ProjectUpdatesDataSet.TaskRow taskRow = ds.Task.NewTaskRow();
				taskRow.PROJ_UID = key;
				taskRow.TASK_UID = taskGuid;
				taskRow.TASK_NAME = taskData.name;
				for (int j = 0; j < allPropertiesChanged.Length; j++)
				{
					if (!_taskPropertyIdDataColumnNameMap.ContainsKey(allPropertiesChanged[j]))
					{
						continue;
					}
					AppendColumnName(stringBuilder, _taskPropertyIdDataColumnNameMap[allPropertiesChanged[j]]);
					switch (allPropertiesChanged[j])
					{
					case 184549403u:
						taskRow.TASK_NAME = taskData.name;
						break;
					case 184549421u:
						taskRow.TASK_IS_MARKED = taskData.fIsMarked;
						break;
					case 184549443u:
						taskRow.TASK_SCHED_DUR = RelTime.op_Implicit(taskData.durTotal);
						AppendColumnName(stringBuilder, "TASK_SCHED_DUR_FMT");
						taskRow.TASK_SCHED_DUR_FMT = taskData.durFormat;
						if (!flag)
						{
							if (TryAppendValueColumn(svrDocEdit, taskData, "TASK_DUR_VALUE", taskRow, stringBuilder, forceAppend: false))
							{
								AppendColumnName(stringBuilder, "TASK_DUR_FMT");
								taskRow.TASK_DUR_FMT = taskData.durFormat;
							}
							flag = true;
						}
						break;
					case 184549450u:
						taskRow.TASK_SCHED_DUR_FMT = taskData.durFormat;
						break;
					case 184549407u:
						taskRow.TASK_REM_DUR = RelTime.op_Implicit(taskData.durRemaining);
						break;
					case 184549441u:
						taskRow.TASK_SCHED_START = taskData.dtStart;
						if (!flag2)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_START_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag2 = true;
						}
						break;
					case 184549379u:
						taskRow.TASK_CONSTRAINT_TYPE = taskData.consType;
						break;
					case 184549393u:
						taskRow.TASK_CONSTRAINT_DATE = taskData.dtConstraint;
						break;
					case 184549442u:
						taskRow.TASK_SCHED_FINISH = taskData.dtFinish;
						if (!flag3)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_FINISH_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag3 = true;
						}
						break;
					case 184549390u:
						taskRow.TASK_ACT_START = taskData.dtActualStart;
						break;
					case 184549391u:
						taskRow.TASK_ACT_FINISH = taskData.dtActualFinish;
						break;
					case 184549411u:
						taskRow.TASK_PCT_WORK_COMP = (int)taskData.pctWrkComplete;
						break;
					case 184549417u:
						taskRow.TASK_TYPE = taskData.type;
						break;
					case 184549402u:
						taskRow.TASK_FIXED_COST_ACCRUAL = taskData.fixedCostAccrual;
						break;
					case 184549394u:
						taskRow.TASK_DEADLINE = taskData.dtDeadline;
						break;
					case 184549380u:
						taskRow.TASK_WORK = taskData.wrkTotal;
						break;
					case 184549384u:
						taskRow.TASK_ACT_WORK = taskData.wrkActual;
						break;
					case 184549382u:
						taskRow.TASK_REM_WORK = taskData.wrkRemaining;
						break;
					case 184549395u:
						taskRow.TASK_COST = taskData.costTotal;
						break;
					case 184549401u:
						taskRow.TASK_FIXED_COST = taskData.fixedCost;
						break;
					case 184549399u:
						taskRow.TASK_ACT_COST = taskData.costActual;
						break;
					case 184549412u:
						taskRow.TASK_PHY_PCT_COMP = (int)taskData.phyPctComplete;
						break;
					case 184549423u:
						taskRow.TASK_OUTLINE_LEVEL = taskData.outlineLevel;
						break;
					case 184549429u:
						taskRow.TASK_WBS = taskData.wbs;
						break;
					case 184549415u:
						taskRow.TASK_REG_WORK = taskData.wrkRegular;
						break;
					case 184549410u:
						taskRow.TASK_PCT_COMP = (int)taskData.pctComplete;
						break;
					case 184549406u:
						taskRow.TASK_ACT_DUR = RelTime.op_Implicit(taskData.durActual);
						break;
					case 184549388u:
						taskRow.TASK_STOP_DATE = taskData.dtStop;
						break;
					case 184549389u:
						taskRow.TASK_RESUME_DATE = taskData.dtResume;
						break;
					case 184549397u:
						taskRow.TASK_REM_COST = taskData.costRemaining;
						break;
					case 184549381u:
						taskRow.TASK_OVT_WORK = taskData.wrkOvt;
						break;
					case 184549383u:
						taskRow.TASK_REM_OVT_WORK = taskData.wrkRemainingOvt;
						break;
					case 184549385u:
						taskRow.TASK_ACT_OVT_WORK = taskData.wrkActualOvt;
						break;
					case 184549392u:
						taskRow.TASK_LEVELING_DELAY = RelTime.op_Implicit(taskData.durDelay);
						break;
					case 184549396u:
						taskRow.TASK_OVT_COST = taskData.costOvt;
						break;
					case 184549398u:
						taskRow.TASK_REM_OVT_COST = taskData.costRemainingOvt;
						break;
					case 184549400u:
						taskRow.TASK_ACT_OVT_COST = taskData.costActualOvt;
						break;
					case 184549404u:
						taskRow.TASK_OPTINDX = taskData.optindx;
						break;
					case 184549420u:
						taskRow.TASK_PARENT_UID = taskData.parentGuid;
						break;
					case 184549424u:
						taskRow.TASK_OUTLINE_NUM = taskData.outlineNumber;
						break;
					case 184549426u:
						taskRow.TASK_BUDGET_WORK = taskData.workBudget;
						break;
					case 184549427u:
						taskRow.TASK_BUDGET_COST = taskData.costBudget;
						break;
					case 184549430u:
						taskRow.TASK_IS_MILESTONE = taskData.fMilestone;
						break;
					case 184549431u:
						taskRow.TASK_IS_EFFORT_DRIVEN = taskData.EffortDriven;
						break;
					case 184549433u:
						taskRow.TASK_LEVELING_DELAY = RelTime.op_Implicit(taskData.durDelay);
						break;
					case 184549435u:
						taskRow.TASK_LEVELING_ADJUSTS_ASSN = taskData.LevelingAdjustsAssignment;
						break;
					case 184549437u:
						taskRow.TASK_PRIORITY = taskData.Priority;
						break;
					case 184549448u:
						taskRow.TASK_IS_ROLLED_UP = taskData.Rolledup;
						break;
					case 184549447u:
						taskRow.TASK_IS_SUMMARY = taskData.fSummary;
						break;
					case 184549405u:
						taskRow.TASK_DUR = RelTime.op_Implicit(taskData.durFreeform);
						AppendColumnName(stringBuilder, "TASK_DUR_FMT");
						taskRow.TASK_DUR_FMT = taskData.durFreeformFormat;
						if (!flag)
						{
							if (TryAppendValueColumn(svrDocEdit, taskData, "TASK_DUR_VALUE", taskRow, stringBuilder, forceAppend: false))
							{
								AppendColumnName(stringBuilder, "TASK_DUR_FMT");
							}
							flag = true;
						}
						break;
					case 184549408u:
						taskRow.TASK_DUR_FMT = taskData.durFreeformFormat;
						break;
					case 184549446u:
						taskRow.TASK_DUR_TXT = taskData.freeformDurationString;
						if (!flag)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_DUR_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag = true;
						}
						break;
					case 184549387u:
						taskRow.TASK_FINISH_DATE = taskData.dtFreeformFinish;
						if (!flag3)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_FINISH_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag3 = true;
						}
						break;
					case 184549445u:
						taskRow.TASK_FINISH_TXT = taskData.freeformFinishString;
						if (!flag3)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_FINISH_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag3 = true;
						}
						break;
					case 184549386u:
						taskRow.TASK_START_DATE = taskData.dtFreeformStart;
						if (!flag2)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_START_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag2 = true;
						}
						break;
					case 184549444u:
						taskRow.TASK_START_TXT = taskData.freeformStartString;
						if (!flag2)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_START_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag2 = true;
						}
						break;
					case 184549440u:
						taskRow.TASK_IS_MANUAL = taskData.fFreeform;
						if (!flag3)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_FINISH_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag3 = true;
						}
						if (!flag2)
						{
							TryAppendValueColumn(svrDocEdit, taskData, "TASK_START_VALUE", taskRow, stringBuilder, forceAppend: false);
							flag2 = true;
						}
						if (!flag && TryAppendValueColumn(svrDocEdit, taskData, "TASK_DUR_VALUE", taskRow, stringBuilder, forceAppend: false))
						{
							AppendColumnName(stringBuilder, "TASK_DUR_FMT");
							taskRow.TASK_DUR_FMT = taskData.durFormat;
							flag = true;
						}
						break;
					case 184549439u:
						taskRow.TASK_IS_ACTIVE = taskData.fActive;
						break;
					}
					if (Querier != null && Querier.FieldUpdatedQuerier != null)
					{
						Querier.FieldUpdatedQuerier(new FieldUpdateInfo
						{
							EntityUid = taskGuid,
							Field = _taskPropertyIdDataColumnNameMap[allPropertiesChanged[j]],
							QueryInterface = queryInterface,
							SequenceNumber = changeCounter,
							EntityType = 1
						});
					}
				}
				if (stringBuilder.Length > 0)
				{
					if (forceDatesAndDurations)
					{
						AddDatesAndDurationFields(svrDocEdit, taskData, taskRow, stringBuilder);
					}
					svrDocEdit.GetPctCompleteDate(taskData.taskGuid, out var pctCompDate);
					taskRow.TASK_COMPLETE_THROUGH = pctCompDate;
					AppendColumnName(stringBuilder, "TASK_COMPLETE_THROUGH");
					taskRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
					taskRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
					ds.Task.AddTaskRow(taskRow);
					taskRow.AcceptChanges();
					taskRow.SetModified();
				}
			}
		}
	}

	private void AddDatesAndDurationFields(ISvrDocEdit doc, ITaskData taskData, ProjectUpdatesDataSet.TaskRow taskRow, StringBuilder updateColumnsStr)
	{
		HashSet<string> hashSet = updateColumnsStr.ToString().Split(',').ToSet();
		Tuple<string, uint>[] array = taskDateAndDurationFields;
		foreach (Tuple<string, uint> tuple in array)
		{
			if (!hashSet.Contains(tuple.Item1))
			{
				AppendColumnName(updateColumnsStr, tuple.Item1);
				taskRow[tuple.Item1] = doc.GetData(1, taskRow.TASK_UID, tuple.Item2);
			}
		}
		if (!hashSet.Contains("TASK_FINISH_VALUE"))
		{
			TryAppendValueColumn(doc, taskData, "TASK_FINISH_VALUE", taskRow, updateColumnsStr, forceAppend: true);
		}
		if (!hashSet.Contains("TASK_START_VALUE"))
		{
			TryAppendValueColumn(doc, taskData, "TASK_START_VALUE", taskRow, updateColumnsStr, forceAppend: true);
		}
		if (!hashSet.Contains("TASK_DUR_VALUE"))
		{
			TryAppendValueColumn(doc, taskData, "TASK_DUR_VALUE", taskRow, updateColumnsStr, forceAppend: true);
		}
	}

	private void AddUpdatedLinks(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(6);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				ILinkData linkData = (ILinkData)allEntitiesChanged[i];
				Guid linkGuid = linkData.linkGuid;
				if ((deletedObjects.ContainsKey(key) && deletedObjects[key].ContainsKey(6) && deletedObjects[key][6].Contains(linkGuid)) || (createdObjects.ContainsKey(key) && createdObjects[key].ContainsKey(6) && createdObjects[key][6].ContainsKey(linkGuid)))
				{
					continue;
				}
				uint[] allPropertiesChanged = svrDocEdit.GetAllPropertiesChanged(6, linkGuid);
				if (allPropertiesChanged == null || allPropertiesChanged.Length <= 0)
				{
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder(256);
				ProjectUpdatesDataSet.DependencyRow dependencyRow = ds.Dependency.NewDependencyRow();
				dependencyRow.PROJ_UID = key;
				dependencyRow.LINK_UID = linkGuid;
				for (int j = 0; j < allPropertiesChanged.Length; j++)
				{
					switch (allPropertiesChanged[j])
					{
					case 234881026u:
						dependencyRow.LINK_PRED_UID = linkData.predecessorTaskGuid;
						AppendColumnName(stringBuilder, "LINK_PRED_UID");
						break;
					case 234881027u:
						dependencyRow.LINK_SUCC_UID = linkData.successorTaskGuid;
						AppendColumnName(stringBuilder, "LINK_SUCC_UID");
						break;
					case 234881028u:
						dependencyRow.LINK_TYPE = linkData.linkType;
						AppendColumnName(stringBuilder, "LINK_TYPE");
						break;
					case 234881030u:
						dependencyRow.LINK_LAG_FMT = linkData.linkLagFormat;
						AppendColumnName(stringBuilder, "LINK_LAG_FMT");
						break;
					case 234881029u:
						dependencyRow.LINK_LAG = linkData.linkLag;
						AppendColumnName(stringBuilder, "LINK_LAG");
						break;
					}
				}
				if (stringBuilder.Length > 0)
				{
					dependencyRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
					dependencyRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
					ds.Dependency.AddDependencyRow(dependencyRow);
					dependencyRow.AcceptChanges();
					dependencyRow.SetModified();
				}
			}
		}
	}

	private void AddUpdatedEngagements(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(8);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				IEngagementData engagementData = (IEngagementData)allEntitiesChanged[i];
				Guid engagementGuid = engagementData.engagementGuid;
				if ((deletedObjects.ContainsKey(key) && deletedObjects[key].ContainsKey(8) && deletedObjects[key][8].Contains(engagementGuid)) || (createdObjects.ContainsKey(key) && createdObjects[key].ContainsKey(8) && createdObjects[key][8].ContainsKey(engagementGuid)))
				{
					continue;
				}
				uint[] allPropertiesChanged = svrDocEdit.GetAllPropertiesChanged(8, engagementGuid);
				if (allPropertiesChanged == null || allPropertiesChanged.Length <= 0)
				{
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder(256);
				ProjectUpdatesDataSet.EngagementsRow engagementsRow = ds.Engagements.NewEngagementsRow();
				engagementsRow.EGMT_UID = engagementGuid;
				engagementsRow.PROJ_UID = key;
				engagementsRow.RES_UID = engagementData.resourceGuid;
				for (int j = 0; j < allPropertiesChanged.Length; j++)
				{
					switch (allPropertiesChanged[j])
					{
					case 436207618u:
						engagementsRow.EGMT_NAME = engagementData.engagementName;
						AppendColumnName(stringBuilder, "EGMT_NAME");
						break;
					case 436207620u:
						engagementsRow.PROJ_NAME = engagementData.projectName;
						AppendColumnName(stringBuilder, "PROJ_NAME");
						break;
					case 436207621u:
						engagementsRow.RES_UID = engagementData.resourceGuid;
						AppendColumnName(stringBuilder, "RES_UID");
						break;
					case 436207622u:
						engagementsRow.RES_NAME = engagementData.resourceName;
						AppendColumnName(stringBuilder, "RES_NAME");
						break;
					case 436207623u:
						engagementsRow.LAST_MODIFIED_BY_RES_UID = engagementData.lastModifiedByResourceGuid;
						AppendColumnName(stringBuilder, "LAST_MODIFIED_BY_RES_UID");
						break;
					case 436207624u:
						engagementsRow.LAST_MODIFIED_BY_RES_NAME = engagementData.lastModifiedByResourceName;
						AppendColumnName(stringBuilder, "LAST_MODIFIED_BY_RES_NAME");
						break;
					case 436207625u:
						engagementsRow.SUBMITTER_RES_UID = engagementData.submitterResourceGuid;
						AppendColumnName(stringBuilder, "SUBMITTER_RES_UID");
						break;
					case 436207626u:
						engagementsRow.SUBMITTER_RES_NAME = engagementData.submitterResourceName;
						AppendColumnName(stringBuilder, "SUBMITTER_RES_NAME");
						break;
					case 436207627u:
						engagementsRow.REVIEWER_RES_UID = engagementData.reviewerResourceGuid;
						AppendColumnName(stringBuilder, "REVIEWER_RES_UID");
						break;
					case 436207628u:
						engagementsRow.REVIEWER_RES_NAME = engagementData.reviewerResourceName;
						AppendColumnName(stringBuilder, "REVIEWER_RES_NAME");
						break;
					case 436207629u:
						engagementsRow.CREATED_DATE = engagementData.createdDate;
						AppendColumnName(stringBuilder, "CREATED_DATE");
						break;
					case 436207630u:
						engagementsRow.SUBMITTED_DATE = engagementData.submittedDate;
						AppendColumnName(stringBuilder, "SUBMITTED_DATE");
						break;
					case 436207631u:
						engagementsRow.REVIEWED_DATE = engagementData.reviewedDate;
						AppendColumnName(stringBuilder, "REVIEWED_DATE");
						break;
					case 436207632u:
						engagementsRow.LAST_MODIFIED_DATE = engagementData.lastModifiedDate;
						AppendColumnName(stringBuilder, "LAST_MODIFIED_DATE");
						break;
					case 436207633u:
						engagementsRow.DRAFT_START_DATE = engagementData.draftStartDate;
						AppendColumnName(stringBuilder, "DRAFT_START_DATE");
						break;
					case 436207634u:
						engagementsRow.DRAFT_FINISH_DATE = engagementData.draftFinishDate;
						AppendColumnName(stringBuilder, "DRAFT_FINISH_DATE");
						break;
					case 436207635u:
						engagementsRow.DRAFT_MAX_UNITS = (decimal)engagementData.draftMaxUnits;
						AppendColumnName(stringBuilder, "DRAFT_MAX_UNITS");
						break;
					case 436207636u:
						engagementsRow.DRAFT_WORK = (decimal)engagementData.draftWork;
						AppendColumnName(stringBuilder, "DRAFT_WORK");
						break;
					case 436207637u:
						engagementsRow.PROPOSED_START_DATE = engagementData.proposedStartDate;
						AppendColumnName(stringBuilder, "PROPOSED_START_DATE");
						break;
					case 436207638u:
						engagementsRow.PROPOSED_FINISH_DATE = engagementData.proposedFinishDate;
						AppendColumnName(stringBuilder, "PROPOSED_FINISH_DATE");
						break;
					case 436207639u:
						engagementsRow.PROPOSED_MAX_UNITS = (decimal)engagementData.proposedMaxUnits;
						AppendColumnName(stringBuilder, "PROPOSED_MAX_UNITS");
						break;
					case 436207640u:
						engagementsRow.PROPOSED_WORK = (decimal)engagementData.proposedWork;
						AppendColumnName(stringBuilder, "PROPOSED_WORK");
						break;
					case 436207641u:
						engagementsRow.COMMITTED_START_DATE = engagementData.committedStartDate;
						AppendColumnName(stringBuilder, "COMMITTED_START_DATE");
						break;
					case 436207642u:
						engagementsRow.COMMITTED_FINISH_DATE = engagementData.committedFinishDate;
						AppendColumnName(stringBuilder, "COMMITTED_FINISH_DATE");
						break;
					case 436207643u:
						engagementsRow.COMMITTED_MAX_UNITS = (decimal)engagementData.committedMaxUnits;
						AppendColumnName(stringBuilder, "COMMITTED_MAX_UNITS");
						break;
					case 436207644u:
						engagementsRow.COMMITTED_WORK = (decimal)engagementData.committedWork;
						AppendColumnName(stringBuilder, "COMMITTED_WORK");
						break;
					case 436207645u:
						engagementsRow.STATUS = (byte)engagementData.status;
						AppendColumnName(stringBuilder, "STATUS");
						break;
					case 436207646u:
						engagementsRow.DRAFT_REV_COUNTER = engagementData.draftRevisionCounter;
						AppendColumnName(stringBuilder, "DRAFT_REV_COUNTER");
						break;
					case 436207647u:
						engagementsRow.PROPOSED_REV_COUNTER = engagementData.proposedRevisionCounter;
						AppendColumnName(stringBuilder, "PROPOSED_REV_COUNTER");
						break;
					case 436207648u:
						engagementsRow.COMMITTED_REV_COUNTER = engagementData.committedRevisionCounter;
						AppendColumnName(stringBuilder, "COMMITTED_REV_COUNTER");
						break;
					case 436207654u:
						engagementsRow.EGMT_COMMITTED_CUSTOM_CONTOUR = engagementData.committedCustomContour;
						AppendColumnName(stringBuilder, "EGMT_COMMITTED_CUSTOM_CONTOUR");
						break;
					}
				}
				if (stringBuilder.Length > 0)
				{
					engagementsRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
					engagementsRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
					ds.Engagements.AddEngagementsRow(engagementsRow);
					engagementsRow.AcceptChanges();
					engagementsRow.SetModified();
				}
			}
		}
	}

	private void AddUpdatedAssignments(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(3);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				IAssnData assnData = (IAssnData)allEntitiesChanged[i];
				Guid assnGuid = assnData.assnGuid;
				if ((deletedObjects.ContainsKey(key) && deletedObjects[key].ContainsKey(3) && deletedObjects[key][3].Contains(assnGuid)) || (createdObjects.ContainsKey(key) && createdObjects[key].ContainsKey(3) && createdObjects[key][3].ContainsKey(assnGuid)))
				{
					continue;
				}
				uint[] allPropertiesChanged = svrDocEdit.GetAllPropertiesChanged(3, assnGuid);
				if (allPropertiesChanged == null || allPropertiesChanged.Length <= 0)
				{
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder(256);
				ProjectUpdatesDataSet.AssignmentRow assignmentRow = ds.Assignment.NewAssignmentRow();
				assignmentRow.PROJ_UID = key;
				assignmentRow.ASSN_UID = assnGuid;
				assignmentRow.TASK_UID = assnData.taskGuid;
				assignmentRow.RES_UID = assnData.rscGuid;
				for (int j = 0; j < allPropertiesChanged.Length; j++)
				{
					switch (allPropertiesChanged[j])
					{
					case 251658256u:
						assignmentRow.ASSN_ACT_START = assnData.dtActualStart;
						AppendColumnName(stringBuilder, "ASSN_ACT_START");
						break;
					case 251658257u:
						assignmentRow.ASSN_ACT_FINISH = assnData.dtActualFinish;
						AppendColumnName(stringBuilder, "ASSN_ACT_FINISH");
						break;
					case 251658272u:
						assignmentRow.ASSN_COST_RATE_TABLE = assnData.rateTable;
						AppendColumnName(stringBuilder, "ASSN_COST_RATE_TABLE");
						break;
					case 251658275u:
						assignmentRow.ASSN_UNITS = assnData.units;
						AppendColumnName(stringBuilder, "ASSN_UNITS");
						break;
					case 251658250u:
						assignmentRow.ASSN_ACT_WORK = assnData.wrkActual;
						AppendColumnName(stringBuilder, "ASSN_ACT_WORK");
						break;
					case 251658282u:
						assignmentRow.ASSN_REG_WORK = assnData.wrkRegular;
						AppendColumnName(stringBuilder, "ASSN_REG_WORK");
						break;
					case 251658247u:
						assignmentRow.ASSN_OVT_WORK = assnData.wrkOvt;
						AppendColumnName(stringBuilder, "ASSN_OVT_WORK");
						break;
					case 251658248u:
						assignmentRow.ASSN_REM_WORK = assnData.wrkRemaining;
						AppendColumnName(stringBuilder, "ASSN_REM_WORK");
						break;
					case 251658251u:
						assignmentRow.ASSN_ACT_OVT_WORK = assnData.wrkActualOvt;
						AppendColumnName(stringBuilder, "ASSN_ACT_OVT_WORK");
						break;
					case 251658249u:
						assignmentRow.ASSN_REM_OVT_WORK = assnData.wrkRemainingOvt;
						AppendColumnName(stringBuilder, "ASSN_REM_OVT_WORK");
						break;
					case 251658259u:
						assignmentRow.ASSN_COST = assnData.costTotal;
						AppendColumnName(stringBuilder, "ASSN_COST");
						break;
					case 251658263u:
						assignmentRow.ASSN_ACT_COST = assnData.costActual;
						AppendColumnName(stringBuilder, "ASSN_ACT_COST");
						break;
					case 251658264u:
						assignmentRow.ASSN_ACT_OVT_COST = assnData.costActualOvt;
						AppendColumnName(stringBuilder, "ASSN_ACT_OVT_COST");
						break;
					case 251658274u:
						assignmentRow.ASSN_PCT_WORK_COMPLETE = (int)assnData.pctWrkComplete;
						AppendColumnName(stringBuilder, "ASSN_PCT_WORK_COMPLETE");
						break;
					case 251658294u:
						assignmentRow.WASSN_LOCKDOWN_BY_MANAGER = assnData.fLockedByMgr;
						AppendColumnName(stringBuilder, "WASSN_LOCKDOWN_BY_MANAGER");
						break;
					case 251658252u:
						assignmentRow.ASSN_START_DATE = assnData.dtStart;
						AppendColumnName(stringBuilder, "ASSN_START_DATE");
						break;
					case 251658253u:
						assignmentRow.ASSN_FINISH_DATE = assnData.dtFinish;
						AppendColumnName(stringBuilder, "ASSN_FINISH_DATE");
						break;
					case 251658246u:
						assignmentRow.ASSN_WORK = assnData.wrkTotal;
						AppendColumnName(stringBuilder, "ASSN_WORK");
						break;
					case 251658245u:
						assignmentRow.RES_UID_OWNER = assnData.mgrGuid;
						AppendColumnName(stringBuilder, "RES_UID_OWNER");
						break;
					case 251658289u:
						assignmentRow.WASSN_IS_NEW_ASSN = assnData.fIsNew;
						AppendColumnName(stringBuilder, "WASSN_IS_NEW_ASSN");
						break;
					case 251658286u:
						assignmentRow.ASSN_UPDATE_NEEDED = assnData.fIsUpdated;
						AppendColumnName(stringBuilder, "ASSN_UPDATE_NEEDED");
						break;
					case 251658273u:
						assignmentRow.TASK_NAME = assnData.name;
						AppendColumnName(stringBuilder, "TASK_NAME");
						break;
					case 251658254u:
						assignmentRow.ASSN_STOP_DATE = assnData.dtStop;
						AppendColumnName(stringBuilder, "ASSN_STOP_DATE");
						break;
					case 251658255u:
						assignmentRow.ASSN_RESUME_DATE = assnData.dtResume;
						AppendColumnName(stringBuilder, "ASSN_RESUME_DATE");
						break;
					}
				}
				if (stringBuilder.Length > 0)
				{
					assignmentRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
					assignmentRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
					ds.Assignment.AddAssignmentRow(assignmentRow);
					assignmentRow.AcceptChanges();
					assignmentRow.SetModified();
				}
			}
		}
	}

	private void AddUpdatedResources(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(2);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				IRscData rscData = (IRscData)allEntitiesChanged[i];
				Guid rscGuid = rscData.rscGuid;
				if ((deletedObjects.ContainsKey(key) && deletedObjects[key].ContainsKey(2) && deletedObjects[key][2].Contains(rscGuid)) || (createdObjects.ContainsKey(key) && createdObjects[key].ContainsKey(2) && createdObjects[key][2].ContainsKey(rscGuid)))
				{
					continue;
				}
				uint[] allPropertiesChanged = svrDocEdit.GetAllPropertiesChanged(2, rscGuid);
				if (allPropertiesChanged == null || allPropertiesChanged.Length <= 0)
				{
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder(256);
				ProjectUpdatesDataSet.ProjectResourceRow projectResourceRow = ds.ProjectResource.NewProjectResourceRow();
				projectResourceRow.PROJ_UID = key;
				projectResourceRow.RES_UID = rscGuid;
				projectResourceRow.RES_NAME = rscData.name;
				for (int j = 0; j < allPropertiesChanged.Length; j++)
				{
					switch (allPropertiesChanged[j])
					{
					case 201326619u:
						projectResourceRow.RES_STD_RATE = rscData.rateStd;
						AppendColumnName(stringBuilder, "RES_STD_RATE");
						break;
					case 201326620u:
						projectResourceRow.RES_OVT_RATE = rscData.rateOvt;
						AppendColumnName(stringBuilder, "RES_OVT_RATE");
						break;
					case 201326621u:
						projectResourceRow.RES_COST_PER_USE = rscData.costPerUse;
						AppendColumnName(stringBuilder, "RES_COST_PER_USE");
						break;
					}
				}
				if (stringBuilder.Length > 0)
				{
					projectResourceRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
					projectResourceRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
					ds.ProjectResource.AddProjectResourceRow(projectResourceRow);
					projectResourceRow.AcceptChanges();
					projectResourceRow.SetModified();
				}
			}
		}
	}

	private void AddUpdatedProjects(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(7);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				IProjData projData = (IProjData)allEntitiesChanged[i];
				Guid projGuid = projData.projGuid;
				if ((deletedObjects.ContainsKey(key) && deletedObjects[key].ContainsKey(7) && deletedObjects[key][7].Contains(projGuid)) || (createdObjects.ContainsKey(key) && createdObjects[key].ContainsKey(7) && createdObjects[key][7].ContainsKey(projGuid)))
				{
					continue;
				}
				uint[] allPropertiesChanged = svrDocEdit.GetAllPropertiesChanged(7, projGuid);
				if (allPropertiesChanged == null || allPropertiesChanged.Length <= 0)
				{
					continue;
				}
				StringBuilder stringBuilder = new StringBuilder(256);
				ProjectUpdatesDataSet.ProjectRow projectRow = ds.Project.NewProjectRow();
				projectRow.PROJ_UID = key;
				foreach (uint num in allPropertiesChanged)
				{
					if (num == 33554437)
					{
						projectRow.CAL_UID = projData.projCalendar;
						AppendColumnName(stringBuilder, "CAL_UID");
					}
				}
				if (stringBuilder.Length > 0)
				{
					projectRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
					projectRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
					ds.Project.AddProjectRow(projectRow);
					projectRow.AcceptChanges();
					projectRow.SetModified();
				}
			}
		}
	}

	private void AddUpdatedProjectCustomFields(ProjectUpdatesDataSet ds, ref int changeCounter)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(7);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				IProjData projData = (IProjData)allEntitiesChanged[i];
				Guid projGuid = projData.projGuid;
				List<Guid> customFieldsChanged = svrDocEdit.GetCustomFieldsChanged(7, projGuid);
				if (customFieldsChanged == null || customFieldsChanged.Count <= 0)
				{
					continue;
				}
				foreach (Guid item in customFieldsChanged)
				{
					StringBuilder stringBuilder = new StringBuilder(256);
					object customFieldData = svrDocEdit.GetCustomFieldData(7, projGuid, item);
					if (svrDocEdit.GetCustomFieldType(7, item, out var cfType) != 0)
					{
						throw new NodeConsistencyChangesException(PSErrorID.CustomFieldInvalidUID.ToString(), PSErrorID.CustomFieldInvalidUID);
					}
					if (customFieldData is List<LookupTableValueData> list)
					{
						foreach (LookupTableValueData item2 in list)
						{
							ProjectUpdatesDataSet.ProjectCustomFieldsRow projectCustomFieldsRow = ds.ProjectCustomFields.NewProjectCustomFieldsRow();
							projectCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
							projectCustomFieldsRow.PROJ_UID = key;
							projectCustomFieldsRow.MD_PROP_UID = item;
							projectCustomFieldsRow.FIELD_TYPE_ENUM = (byte)cfType;
							projectCustomFieldsRow.CODE_VALUE = item2.LTGuid;
							projectCustomFieldsRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
							projectCustomFieldsRow.UPDATE_COLUMN_NAMES = "CODE_VALUE";
							ds.ProjectCustomFields.AddProjectCustomFieldsRow(projectCustomFieldsRow);
							projectCustomFieldsRow.AcceptChanges();
							projectCustomFieldsRow.SetModified();
						}
						continue;
					}
					ProjectUpdatesDataSet.ProjectCustomFieldsRow projectCustomFieldsRow2 = ds.ProjectCustomFields.NewProjectCustomFieldsRow();
					projectCustomFieldsRow2.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
					projectCustomFieldsRow2.PROJ_UID = key;
					projectCustomFieldsRow2.MD_PROP_UID = item;
					projectCustomFieldsRow2.FIELD_TYPE_ENUM = (byte)cfType;
					if (customFieldData is LookupTableValueData)
					{
						projectCustomFieldsRow2.CODE_VALUE = ((LookupTableValueData)customFieldData).LTGuid;
						AppendColumnName(stringBuilder, "CODE_VALUE");
					}
					else if (customFieldData != null)
					{
						switch (cfType)
						{
						case CustomField.LocalType.Date:
						case CustomField.LocalType.FinishDate:
						case CustomField.LocalType.StartDate:
							projectCustomFieldsRow2.DATE_VALUE = (DateTime)customFieldData;
							AppendColumnName(stringBuilder, "DATE_VALUE");
							break;
						case CustomField.LocalType.Duration:
							projectCustomFieldsRow2.DUR_FMT = 7;
							projectCustomFieldsRow2.DUR_VALUE = (int)customFieldData;
							AppendColumnName(stringBuilder, "DUR_VALUE");
							break;
						case CustomField.LocalType.Flag:
							projectCustomFieldsRow2.FLAG_VALUE = (bool)customFieldData;
							AppendColumnName(stringBuilder, "FLAG_VALUE");
							break;
						case CustomField.LocalType.Cost:
						case CustomField.LocalType.Number:
							projectCustomFieldsRow2.NUM_VALUE = (decimal)customFieldData;
							AppendColumnName(stringBuilder, "NUM_VALUE");
							break;
						case CustomField.LocalType.Text:
							projectCustomFieldsRow2.TEXT_VALUE = (string)customFieldData;
							AppendColumnName(stringBuilder, "TEXT_VALUE");
							break;
						default:
							throw new NodeConsistencyChangesException(PSErrorID.CustomFieldInvalidType.ToString(), PSErrorID.CustomFieldInvalidType);
						}
					}
					if (stringBuilder.Length > 0 || customFieldData == null)
					{
						projectCustomFieldsRow2.UPDATE_SEQUENCE_NUMBER = changeCounter++;
						projectCustomFieldsRow2.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
						ds.ProjectCustomFields.AddProjectCustomFieldsRow(projectCustomFieldsRow2);
						projectCustomFieldsRow2.AcceptChanges();
						if (customFieldData == null)
						{
							projectCustomFieldsRow2.Delete();
						}
						else
						{
							projectCustomFieldsRow2.SetModified();
						}
					}
				}
			}
		}
	}

	private void AddUpdatedTaskCustomFields(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(1);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				ITaskData taskData = (ITaskData)allEntitiesChanged[i];
				Guid taskGuid = taskData.taskGuid;
				if (deletedObjects.ContainsKey(key) && deletedObjects[key].ContainsKey(1) && deletedObjects[key][1].Contains(taskGuid))
				{
					continue;
				}
				List<Guid> customFieldsChanged = svrDocEdit.GetCustomFieldsChanged(1, taskGuid);
				if (customFieldsChanged == null || customFieldsChanged.Count <= 0)
				{
					continue;
				}
				foreach (Guid item in customFieldsChanged)
				{
					StringBuilder stringBuilder = new StringBuilder(256);
					object customFieldData = svrDocEdit.GetCustomFieldData(1, taskGuid, item);
					if (svrDocEdit.GetCustomFieldType(1, item, out var cfType) != 0)
					{
						throw new NodeConsistencyChangesException(PSErrorID.CustomFieldInvalidUID.ToString(), PSErrorID.CustomFieldInvalidUID);
					}
					if (customFieldData is List<LookupTableValueData> list)
					{
						if (list.Any())
						{
							foreach (LookupTableValueData item2 in list)
							{
								CreateTaskLTCustomFieldValueRow(ds, ref changeCounter, key, taskGuid, item, cfType, item2.LTGuid);
							}
						}
						else
						{
							CreateTaskLTCustomFieldValueRow(ds, ref changeCounter, key, taskGuid, item, cfType, Guid.Empty);
						}
						continue;
					}
					ProjectUpdatesDataSet.TaskCustomFieldsRow taskCustomFieldsRow = ds.TaskCustomFields.NewTaskCustomFieldsRow();
					taskCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
					taskCustomFieldsRow.PROJ_UID = key;
					taskCustomFieldsRow.TASK_UID = taskGuid;
					taskCustomFieldsRow.MD_PROP_UID = item;
					taskCustomFieldsRow.FIELD_TYPE_ENUM = (byte)cfType;
					if (customFieldData is LookupTableValueData)
					{
						taskCustomFieldsRow.CODE_VALUE = ((LookupTableValueData)customFieldData).LTGuid;
						AppendColumnName(stringBuilder, "CODE_VALUE");
					}
					else if (customFieldData != null)
					{
						switch (cfType)
						{
						case CustomField.LocalType.Date:
						case CustomField.LocalType.FinishDate:
						case CustomField.LocalType.StartDate:
							taskCustomFieldsRow.DATE_VALUE = (DateTime)customFieldData;
							AppendColumnName(stringBuilder, "DATE_VALUE");
							break;
						case CustomField.LocalType.Duration:
							taskCustomFieldsRow.DUR_FMT = 7;
							taskCustomFieldsRow.DUR_VALUE = (int)customFieldData;
							AppendColumnName(stringBuilder, "DUR_VALUE");
							break;
						case CustomField.LocalType.Flag:
							taskCustomFieldsRow.FLAG_VALUE = (bool)customFieldData;
							AppendColumnName(stringBuilder, "FLAG_VALUE");
							break;
						case CustomField.LocalType.Cost:
						case CustomField.LocalType.Number:
							taskCustomFieldsRow.NUM_VALUE = (decimal)customFieldData;
							AppendColumnName(stringBuilder, "NUM_VALUE");
							break;
						case CustomField.LocalType.Text:
							taskCustomFieldsRow.TEXT_VALUE = (string)customFieldData;
							AppendColumnName(stringBuilder, "TEXT_VALUE");
							break;
						default:
							throw new NodeConsistencyChangesException(PSErrorID.CustomFieldInvalidType.ToString(), PSErrorID.CustomFieldInvalidType);
						}
					}
					if (stringBuilder.Length > 0 || customFieldData == null)
					{
						taskCustomFieldsRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
						taskCustomFieldsRow.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
						ds.TaskCustomFields.AddTaskCustomFieldsRow(taskCustomFieldsRow);
						taskCustomFieldsRow.AcceptChanges();
						if (customFieldData == null)
						{
							taskCustomFieldsRow.Delete();
						}
						else
						{
							taskCustomFieldsRow.SetModified();
						}
					}
				}
			}
		}
	}

	private static void CreateTaskLTCustomFieldValueRow(ProjectUpdatesDataSet ds, ref int changeCounter, Guid projGuid, Guid taskGuid, Guid customFieldPropGuid, CustomField.LocalType cfType, Guid ltValue)
	{
		ProjectUpdatesDataSet.TaskCustomFieldsRow taskCustomFieldsRow = ds.TaskCustomFields.NewTaskCustomFieldsRow();
		taskCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
		taskCustomFieldsRow.PROJ_UID = projGuid;
		taskCustomFieldsRow.TASK_UID = taskGuid;
		taskCustomFieldsRow.MD_PROP_UID = customFieldPropGuid;
		taskCustomFieldsRow.FIELD_TYPE_ENUM = (byte)cfType;
		taskCustomFieldsRow.CODE_VALUE = ltValue;
		taskCustomFieldsRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
		taskCustomFieldsRow.UPDATE_COLUMN_NAMES = "CODE_VALUE";
		ds.TaskCustomFields.AddTaskCustomFieldsRow(taskCustomFieldsRow);
		taskCustomFieldsRow.AcceptChanges();
		taskCustomFieldsRow.SetModified();
	}

	private void AddUpdatedAssignmentCustomFields(ProjectUpdatesDataSet ds, ref int changeCounter, Dictionary<Guid, Dictionary<int, HashSet<Guid>>> deletedObjects, Dictionary<Guid, Dictionary<int, Dictionary<Guid, object>>> createdObjects)
	{
		foreach (Guid key in projectDocumentList.Keys)
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[key];
			ArrayList allEntitiesChanged = svrDocEdit.GetAllEntitiesChanged(3);
			if (allEntitiesChanged == null || allEntitiesChanged.Count <= 0)
			{
				continue;
			}
			for (int i = 0; i < allEntitiesChanged.Count; i++)
			{
				IAssnData assnData = (IAssnData)allEntitiesChanged[i];
				Guid assnGuid = assnData.assnGuid;
				if (deletedObjects.ContainsKey(key) && deletedObjects[key].ContainsKey(3) && deletedObjects[key][3].Contains(assnGuid))
				{
					continue;
				}
				List<Guid> customFieldsChanged = svrDocEdit.GetCustomFieldsChanged(3, assnGuid);
				if (customFieldsChanged == null || customFieldsChanged.Count <= 0)
				{
					continue;
				}
				foreach (Guid item in customFieldsChanged)
				{
					StringBuilder stringBuilder = new StringBuilder(256);
					object customFieldData = svrDocEdit.GetCustomFieldData(3, assnGuid, item);
					if (svrDocEdit.GetCustomFieldType(3, item, out var cfType) != 0)
					{
						throw new NodeConsistencyChangesException(PSErrorID.CustomFieldInvalidUID.ToString(), PSErrorID.CustomFieldInvalidUID);
					}
					if (customFieldData is List<LookupTableValueData> list)
					{
						foreach (LookupTableValueData item2 in list)
						{
							ProjectUpdatesDataSet.AssignmentCustomFieldsRow assignmentCustomFieldsRow = ds.AssignmentCustomFields.NewAssignmentCustomFieldsRow();
							assignmentCustomFieldsRow.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
							assignmentCustomFieldsRow.PROJ_UID = key;
							assignmentCustomFieldsRow.ASSN_UID = assnGuid;
							assignmentCustomFieldsRow.MD_PROP_UID = item;
							assignmentCustomFieldsRow.FIELD_TYPE_ENUM = (byte)cfType;
							assignmentCustomFieldsRow.CODE_VALUE = item2.LTGuid;
							assignmentCustomFieldsRow.UPDATE_SEQUENCE_NUMBER = changeCounter++;
							assignmentCustomFieldsRow.UPDATE_COLUMN_NAMES = "CODE_VALUE";
							ds.AssignmentCustomFields.AddAssignmentCustomFieldsRow(assignmentCustomFieldsRow);
							assignmentCustomFieldsRow.AcceptChanges();
							assignmentCustomFieldsRow.SetModified();
						}
						continue;
					}
					ProjectUpdatesDataSet.AssignmentCustomFieldsRow assignmentCustomFieldsRow2 = ds.AssignmentCustomFields.NewAssignmentCustomFieldsRow();
					assignmentCustomFieldsRow2.CUSTOM_FIELD_UID = PSUtility.NewSequentialUid();
					assignmentCustomFieldsRow2.PROJ_UID = key;
					assignmentCustomFieldsRow2.ASSN_UID = assnGuid;
					assignmentCustomFieldsRow2.MD_PROP_UID = item;
					assignmentCustomFieldsRow2.FIELD_TYPE_ENUM = (byte)cfType;
					if (customFieldData is LookupTableValueData)
					{
						assignmentCustomFieldsRow2.CODE_VALUE = ((LookupTableValueData)customFieldData).LTGuid;
						AppendColumnName(stringBuilder, "CODE_VALUE");
					}
					else if (customFieldData != null)
					{
						switch (cfType)
						{
						case CustomField.LocalType.Date:
						case CustomField.LocalType.FinishDate:
						case CustomField.LocalType.StartDate:
							assignmentCustomFieldsRow2.DATE_VALUE = (DateTime)customFieldData;
							AppendColumnName(stringBuilder, "DATE_VALUE");
							break;
						case CustomField.LocalType.Duration:
							assignmentCustomFieldsRow2.DUR_FMT = 7;
							assignmentCustomFieldsRow2.DUR_VALUE = (int)customFieldData;
							AppendColumnName(stringBuilder, "DUR_VALUE");
							break;
						case CustomField.LocalType.Flag:
							assignmentCustomFieldsRow2.FLAG_VALUE = (bool)customFieldData;
							AppendColumnName(stringBuilder, "FLAG_VALUE");
							break;
						case CustomField.LocalType.Cost:
						case CustomField.LocalType.Number:
							assignmentCustomFieldsRow2.NUM_VALUE = decimal.Parse(customFieldData.ToString(), CultureInfo.InvariantCulture);
							AppendColumnName(stringBuilder, "NUM_VALUE");
							break;
						case CustomField.LocalType.Text:
							assignmentCustomFieldsRow2.TEXT_VALUE = (string)customFieldData;
							AppendColumnName(stringBuilder, "TEXT_VALUE");
							break;
						default:
							throw new NodeConsistencyChangesException(PSErrorID.CustomFieldInvalidType.ToString(), PSErrorID.CustomFieldInvalidType);
						}
					}
					if (stringBuilder.Length > 0 || customFieldData == null)
					{
						assignmentCustomFieldsRow2.UPDATE_SEQUENCE_NUMBER = changeCounter++;
						assignmentCustomFieldsRow2.UPDATE_COLUMN_NAMES = stringBuilder.ToString();
						ds.AssignmentCustomFields.AddAssignmentCustomFieldsRow(assignmentCustomFieldsRow2);
						assignmentCustomFieldsRow2.AcceptChanges();
						if (customFieldData == null)
						{
							assignmentCustomFieldsRow2.Delete();
						}
						else
						{
							assignmentCustomFieldsRow2.SetModified();
						}
					}
				}
			}
		}
	}

	private static void AppendColumnName(StringBuilder builder, string columnName)
	{
		if (builder.Length > 0)
		{
			builder.Append(',');
		}
		builder.Append(columnName);
	}

	internal static object GetTaskPropertyValue(ITaskData taskData, uint propertyId)
	{
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		object result = null;
		switch (propertyId)
		{
		case 184549403u:
			result = taskData.name;
			break;
		case 184549421u:
			result = taskData.fIsMarked;
			break;
		case 184549443u:
			result = taskData.durTotal;
			break;
		case 184549450u:
			result = taskData.durFormat;
			break;
		case 184549407u:
			result = taskData.durRemaining;
			break;
		case 184549441u:
			result = taskData.dtStart;
			break;
		case 184549379u:
			result = taskData.consType;
			break;
		case 184549393u:
			result = taskData.dtConstraint;
			break;
		case 184549442u:
			result = taskData.dtFinish;
			break;
		case 184549390u:
			result = taskData.dtActualStart;
			break;
		case 184549391u:
			result = taskData.dtActualFinish;
			break;
		case 184549411u:
			result = taskData.pctWrkComplete;
			break;
		case 184549417u:
			result = taskData.type;
			break;
		case 184549402u:
			result = taskData.fixedCostAccrual;
			break;
		case 184549394u:
			result = taskData.dtDeadline;
			break;
		case 184549380u:
			result = taskData.wrkTotal;
			break;
		case 184549384u:
			result = taskData.wrkActual;
			break;
		case 184549382u:
			result = taskData.wrkRemaining;
			break;
		case 184549395u:
			result = taskData.costTotal;
			break;
		case 184549401u:
			result = taskData.fixedCost;
			break;
		case 184549399u:
			result = taskData.costActual;
			break;
		case 184549412u:
			result = taskData.phyPctComplete;
			break;
		case 184549423u:
			result = taskData.outlineLevel;
			break;
		case 184549429u:
			result = taskData.wbs;
			break;
		case 184549415u:
			result = taskData.wrkRegular;
			break;
		case 184549410u:
			result = taskData.pctComplete;
			break;
		case 184549406u:
			result = taskData.durActual;
			break;
		case 184549388u:
			result = taskData.dtStop;
			break;
		case 184549389u:
			result = taskData.dtResume;
			break;
		case 184549397u:
			result = taskData.costRemaining;
			break;
		case 184549381u:
			result = taskData.wrkOvt;
			break;
		case 184549383u:
			result = taskData.wrkRemainingOvt;
			break;
		case 184549385u:
			result = taskData.wrkActualOvt;
			break;
		case 184549392u:
			result = taskData.durDelay;
			break;
		case 184549396u:
			result = taskData.costOvt;
			break;
		case 184549398u:
			result = taskData.costRemainingOvt;
			break;
		case 184549400u:
			result = taskData.costActualOvt;
			break;
		case 184549404u:
			result = taskData.optindx;
			break;
		case 184549409u:
			result = taskData.fCostIsValid;
			break;
		case 184549413u:
			result = taskData.fAssnRollup;
			break;
		case 184549414u:
			result = taskData.fElapsed;
			break;
		case 184549416u:
			result = taskData.costRegular;
			break;
		case 184549418u:
			result = taskData.publishedNotes;
			break;
		case 184549419u:
			result = taskData.publishedGuid;
			break;
		case 184549420u:
			result = taskData.parentGuid;
			break;
		case 184549422u:
			result = taskData.fNewTask;
			break;
		case 184549424u:
			result = taskData.outlineNumber;
			break;
		case 184549425u:
			result = taskData.displayId;
			break;
		case 184549426u:
			result = taskData.workBudget;
			break;
		case 184549427u:
			result = taskData.costBudget;
			break;
		case 184549428u:
			result = taskData.winprojUniqueId;
			break;
		case 184549430u:
			result = taskData.fMilestone;
			break;
		case 184549431u:
			result = taskData.EffortDriven;
			break;
		case 184549433u:
			result = taskData.durDelay;
			break;
		case 184549435u:
			result = taskData.LevelingAdjustsAssignment;
			break;
		case 184549437u:
			result = taskData.Priority;
			break;
		case 184549448u:
			result = taskData.Rolledup;
			break;
		case 184549447u:
			result = taskData.fSummary;
			break;
		case 184549405u:
			result = taskData.durFreeform;
			break;
		case 184549408u:
			result = taskData.durFreeformFormat;
			break;
		case 184549446u:
			result = taskData.freeformDurationString;
			break;
		case 184549387u:
			result = taskData.dtFreeformFinish;
			break;
		case 184549445u:
			result = taskData.freeformFinishString;
			break;
		case 184549386u:
			result = taskData.dtFreeformStart;
			break;
		case 184549444u:
			result = taskData.freeformStartString;
			break;
		case 184549440u:
			result = taskData.fFreeform;
			break;
		case 184549439u:
			result = taskData.fActive;
			break;
		}
		return result;
	}

	internal static object GetAssignmentPropertyValue(IAssnData assnData, uint propertyId)
	{
		object result = null;
		switch (propertyId)
		{
		case 251658243u:
			result = assnData.rscGuid;
			break;
		case 251658242u:
			result = assnData.taskGuid;
			break;
		}
		return result;
	}

	internal static object GetResourcePropertyValue(IRscData resData, uint propertyId)
	{
		object result = null;
		switch (propertyId)
		{
		case 201326632u:
			result = resData.materialLabel;
			break;
		case 201326623u:
			result = resData.name;
			break;
		case 201326628u:
			result = resData.bookingType;
			break;
		case 201326640u:
			result = resData.type;
			break;
		}
		return result;
	}

	private void CheckResourceTypeForAssignment(Guid projUid, Guid assnUid, Guid resUid, uint[] changedProperties, NodeConsistencyChangesErrorCollection errorCollection)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		if (changedProperties.Any((uint pid) => pid != 251658273))
		{
			ISvrDocEdit svrDocEdit = projectDocumentList[projUid];
			ResourceType val = (ResourceType)svrDocEdit.GetDataForResource(resUid).type;
			if ((int)val == 2)
			{
				errorCollection.AddError(new CostAssignmentModifiedError(assnUid));
			}
			else if ((int)val == 1)
			{
				errorCollection.AddError(new MaterialAssignmentModifiedError(assnUid));
			}
		}
	}

	private static void CheckModifiedActuals(Guid assnGuid, uint[] changedProperties, NodeConsistencyChangesErrorCollection errorCollection)
	{
		foreach (uint item in changedProperties)
		{
			if (protectedActualsProperties.Contains(item))
			{
				errorCollection.AddError(new AssignmentActualsModifiedError(assnGuid));
				break;
			}
		}
	}
}
