using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.SvrDataEdit;

internal interface ISvrDocEdit
{
	bool ShouldUseTaskCalendars { get; }

	bool LoggingEnabled { get; set; }

	bool ApplyLogOnLoad { get; set; }

	bool LoadChangeLogOnLoad { get; set; }

	IProjData GetProjData();

	int SetProjData(IProjData projData);

	int DeleteData(int entityType, Guid guid);

	int DeleteCustomFieldData(int entityType, Guid guid, Guid propertyID);

	int DeleteCustomFieldDataMultiValue(int entityType, Guid guid, Guid propertyID, Guid codeValue);

	ITaskData CreateTask(Guid guid, Guid parentGuid);

	IRscData CreateResource(Guid guid);

	IAssnData CreateAssignmentForStatusing(Guid guid, Guid taskGuid, Guid rscGuid, Guid projGuid);

	ILinkData CreateLink(Guid linkGuid, Guid predecessorTaskGuid, Guid successorTaskGuid);

	IEngagementData CreateEngagement(Guid engagementGuid, Guid resourceGuid, Guid projectGuid);

	Guid[] DelegateAssignment(Guid guid, DateTime dtFrom, Guid[] rgRsc, Guid[] newRgAssn, int[] rgDist);

	void CreateTask(ITaskData taskData);

	void CreateResource(IRscData rscData);

	void CreateAssignment(IAssnData assnData);

	void CreateLink(ILinkData linkData);

	void CreateEngagement(IEngagementData engagementData);

	void SetCreated(int entityType, Guid guid);

	int SetData(int entityType, Guid guid, uint propertyID, object obj);

	int SetData(int entityType, Guid guid, uint[] propertyID, object[] obj, out uint failedPid);

	int SetPeriodData(int entityType, Guid guid, uint propertyID, DateTime dtStart, DateTime dtEnd, object obj, bool fRollup, bool fDisableSlowTaskRecompution);

	int SetCustomFieldData(int entityType, Guid guid, Guid propertyID, object obj);

	int SetCustomFieldData(int entityType, Guid guid, Guid propertyID, object obj, bool isMultiValued);

	int SetCustomFieldName(int entityType, Guid propertyID, string name);

	int SetCustomFieldType(int entityType, Guid propertyID, CustomField.LocalType cfType);

	int GetCustomFieldName(int entityType, Guid propertyID, out string name);

	int GetCustomFieldType(int entityType, Guid propertyID, out CustomField.LocalType cfType);

	object GetData(int entityType, Guid guid, uint propertyID);

	object GetCustomFieldData(int entityType, Guid guid, Guid propertyID);

	object GetPeriodData(int entityType, Guid guid, uint propertyID, DateTime dtStart, DateTime dtEnd);

	void DoesChangeAffectTask(uint propertyID, out bool fRecomputeWork, out bool fRecomputeDur);

	void RecomputeTask(Guid taskGuid, bool fRecomputeWork, bool fRecomputeDur, bool bSetDirty, bool fAssignmentsChanging);

	ITaskData GetDataForTask(Guid guidTask);

	IRscData GetDataForResource(Guid guidRsc);

	ICalData GetDataForCalendar(Guid calGuid);

	IAssnData GetDataForAssignment(Guid guidAssn);

	ILinkData GetDataForLink(Guid guidLink);

	IEngagementData GetDataForEngagement(Guid guidEngagement);

	IProjData GetDataForDoc(Guid guidDoc);

	void GetDataForTask(Guid guidTask, ITaskData taskData);

	void GetDataForResource(Guid guidRsc, IRscData rscData);

	void GetDataForCalendar(Guid calGuid, ICalData calData);

	void GetDataForAssignment(Guid guidAssn, IAssnData assnData);

	void GetDataForLink(Guid guidLink, ILinkData linkData);

	void GetDataForEngagement(Guid guidEngagement, IEngagementData engagementData);

	void GetDataForDoc(Guid guidDoc, IProjData docData);

	ArrayList GetAllLoadedData(int entityID);

	int SetDirty(int entityId, Guid guid, bool fDirty);

	void LoadTask(Guid guidTask);

	void LoadResource(Guid guidRsc);

	void LoadAssignment(Guid guidAssn);

	int SetDataForTask(Guid guidTask, ITaskData taskData);

	int SetDataForResource(Guid guidRsc, IRscData rscData);

	int SetDataForAssignment(Guid guidAssn, IAssnData assnData);

	int SetDataForCalendar(Guid guidCal, ICalData calData);

	bool HasChanges();

	bool HasChanges(int entityID, Guid guid);

	bool IsPropertyChanged(int entityID, Guid guid, uint propertyID);

	uint[] GetAllPropertiesChanged(int entityID, Guid guid);

	ArrayList GetAllEntitiesChanged(int entityID);

	List<Guid> GetGuidsOfAllEntitiesChanged(int entityID);

	List<Guid> GetGuidsOfAllEntitiesDeleted(int entityID);

	List<Guid> GetGuidsOfAllEntitiesCreated(int entityID);

	IEnumerable<object> GetAllEntitiesDeleted(int entityID);

	void ClearAllPropertiesForEntity(int entityID, Guid guid);

	void ClearAllDocProperties();

	ChangeLog GetChangeLog(int entityID, Guid guid);

	void ClearChangeLog(int entityID, Guid guid);

	void ClearAllChangeLogs();

	ChangeLogApplyResult Apply(int entityID, Guid guid, ChangeLog log);

	List<Guid> GetCustomFieldsChanged(int entityType, Guid guid);

	void SetAssignmentGuidGenerator(Func<Guid, Guid> CreateNewAssignmentGuidForTask);

	void RollupTaskWork(Guid guid, ITaskData taskData, bool fRollupChildren);

	ITaskData RollupTaskWork(Guid guid, bool fRollupChildren);

	void RollupRscWork(Guid guid, IRscData rscData);

	IRscData RollupRscWork(Guid guid);

	RelTime GetWorktimeBetween(Guid guid, DateTime dtStart, DateTime dtEnd);

	void ComputeCosts(int entityID, Guid guid);

	void RollupAssignmentCosts(Guid taskGuid);

	int IndentTask(Guid taskGuid, bool indentOut);

	int GetPctCompleteDate(Guid taskGuid, out DateTime pctCompDate);

	void Release();
}
