using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Office.Project.Constants;
using Microsoft.Office.Project.DataEdit.Assignments;
using Microsoft.Office.Project.DataEdit.Dal;
using Microsoft.Office.Project.DataEdit.Document;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Scheduling;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer.PcsEngine;
using Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;
using Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility;
using Microsoft.Office.Project.Server.DataAccessLayer;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Events;
using Microsoft.Office.Project.Server.Interfaces;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.Office.Project.SvrDataEdit;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class StatusApprovalMessageHandler : IDisposable
{
	private class StatusApprovalTaskNote
	{
		public Guid TaskUID { get; private set; }

		public Guid ResUID { get; private set; }

		public string Note { get; private set; }

		public StatusApprovalTaskNote(Guid resUid, Guid taskUid, string note)
		{
			TaskUID = taskUid;
			ResUID = resUid;
			Note = note;
		}
	}

	private const string generalErrorType = "Statusing";

	private const string submitNoteResourceNameBegin = "[";

	private const string submitNoteResourceNameEnd = "]";

	private const int c_maxUpdatesPerPcsRequest = 100;

	private bool _checkInCheckOut;

	private IPlatformContext _context;

	private SchedulingDataAccess _data;

	private SchedulingDalDataAccess _dataAccess;

	private bool _enableEvents;

	private bool _enableNotifications;

	private bool _enableUpdate;

	private Project _project;

	private bool _readBaselines;

	private List<Guid> _taskCustomFieldID;

	private bool _disposed;

	public bool CheckInCheckOut
	{
		get
		{
			return _checkInCheckOut;
		}
		set
		{
			_checkInCheckOut = value;
		}
	}

	public bool EventsEnabled
	{
		get
		{
			return _enableEvents;
		}
		set
		{
			_enableEvents = value;
		}
	}

	public bool NotificationsEnabled
	{
		get
		{
			return _enableNotifications;
		}
		set
		{
			_enableNotifications = value;
		}
	}

	public bool ReadBaselines
	{
		get
		{
			return _readBaselines;
		}
		set
		{
			_readBaselines = value;
		}
	}

	public SchedulingDalDataAccess SchedulingDalDataAccess => _dataAccess;

	public SchedulingDataAccess SchedulingDataAccess => _data;

	public bool UpdateEnabled
	{
		get
		{
			return _enableUpdate;
		}
		set
		{
			_enableUpdate = value;
		}
	}

	public StatusApprovalMessageHandler(IPlatformContext context)
		: this(context, DataStoreEnum.WorkingStore)
	{
	}

	private StatusApprovalMessageHandler(IPlatformContext context, DataStoreEnum dataStore)
	{
		_context = context;
		EnsureSchedulingDataAccess();
		CustomFields customFields = new CustomFields(context);
		_project = new Project(context);
		_taskCustomFieldID = new List<Guid>(0);
		_dataAccess = new SchedulingDalDataAccess(_context, dataStore, _data, customFields, _project);
		if (dataStore == DataStoreEnum.WorkingStore)
		{
			_checkInCheckOut = true;
			_enableEvents = true;
			_enableNotifications = true;
			_enableUpdate = true;
		}
		else
		{
			ULS.ShipAssertTag(926365298u, ULSCat.msoulscat_PS_ProjectStatus, dataStore == DataStoreEnum.PublishedStore, "DataStoreEnum not supported.");
			_checkInCheckOut = false;
			_enableEvents = false;
			_enableNotifications = false;
			_enableUpdate = true;
		}
	}

	private void AddSubmitNotesToTaskNotes(CalcServiceProxy calcServiceProxy, Guid projectID, string sessionToken, StatusApprovalTaskNote taskNoteChange, Dictionary<Guid, string> resourceNames)
	{
		string value = string.Empty;
		resourceNames.TryGetValue(taskNoteChange.ResUID, out value);
		byte[] currentValue = null;
		DataSet dataSet = _context.Dal.Operational.Statusing.ReadTaskPublishedNote(taskNoteChange.TaskUID);
		if (dataSet.Tables[0].Rows.Count > 0)
		{
			DataRow dataRow = dataSet.Tables[0].Rows[0];
			if (dataRow[1] is byte[])
			{
				currentValue = (byte[])dataRow[1];
			}
			int length = taskNoteChange.Note.Length + 2 + ((!string.IsNullOrEmpty(value)) ? (3 + value.Length) : 0);
			string data = BuildTaskRtfNote(currentValue, value, length, taskNoteChange.Note);
			calcServiceProxy.ApplyChange(sessionToken, EntityType.Task, taskNoteChange.TaskUID, new BatchDataChange(188743695u, new StringValue(data)), 0);
		}
		else
		{
			_context.SendTraceTag(2380291u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Failed to find task {0} when updating notes", taskNoteChange.TaskUID);
		}
	}

	private static string BuildTaskRtfNote(byte[] currentValue, string resourceName, int length, string valueToAppend)
	{
		StringBuilder stringBuilder = new StringBuilder(length);
		if (currentValue != null && currentValue.Length > 0)
		{
			stringBuilder.Append(Environment.NewLine);
		}
		if (stringBuilder.Length > 0)
		{
			stringBuilder.Append(Environment.NewLine);
		}
		if (!string.IsNullOrEmpty(resourceName))
		{
			stringBuilder.Append("[");
			stringBuilder.Append(resourceName);
			stringBuilder.Append("]");
			stringBuilder.Append(Environment.NewLine);
		}
		stringBuilder.Append(valueToAppend);
		stringBuilder.Append(Environment.NewLine);
		UTF8Encoding uTF8Encoding = new UTF8Encoding();
		RichTextBox richTextBox = new RichTextBox();
		if (currentValue != null && currentValue.Length > 0)
		{
			string rtf = uTF8Encoding.GetString(currentValue);
			richTextBox.Rtf = rtf;
		}
		richTextBox.AppendText(stringBuilder.ToString());
		string s = richTextBox.Rtf + '\0';
		currentValue = uTF8Encoding.GetBytes(s);
		return Encoding.Unicode.GetString(currentValue);
	}

	public static StatusTransactionDataSet ReadTransactions(IPlatformContext context, Guid[] updateID, StatusTransactionState state)
	{
		return ReadTransactions(context, updateID, new List<int> { (int)state });
	}

	public static StatusTransactionDataSet ReadTransaction(IPlatformContext context, Guid transactionID)
	{
		StatusTransactionDataSet statusTransactionDataSet = null;
		DAL dal = context.Dal;
		statusTransactionDataSet = dal.Operational.Statusing.ReadTransaction(transactionID);
		if (statusTransactionDataSet != null && statusTransactionDataSet.Tables.Count > 0)
		{
			statusTransactionDataSet.Tables[0].Columns.Add("ApplyStatus", typeof(StatusApprovalErrorStatus));
		}
		return statusTransactionDataSet;
	}

	public static StatusTransactionDataSet ReadTransactionsForApply(IPlatformContext context, Guid[] updateID, StatusTransactionState state)
	{
		ULS.ShipAssertTag(926365306u, ULSCat.msoulscat_PS_ProjectStatus, updateID != null);
		StatusTransactionDataSet statusTransactionDataSet = null;
		DAL dal = context.Dal;
		return dal.Operational.Statusing.ReadTransactionsForApply(PSDBUtility.GuidArrayToCommaDelimitedString(updateID), System.Convert.ToInt16(state));
	}

	public static StatusTransactionDataSet ReadTransactions(IPlatformContext context, Guid[] updateID, IEnumerable<int> assignmentTransState)
	{
		ULS.ShipAssertTag(926365537u, ULSCat.msoulscat_PS_ProjectStatus, updateID != null);
		StatusTransactionDataSet statusTransactionDataSet = null;
		DAL dal = context.Dal;
		statusTransactionDataSet = dal.Operational.Statusing.ReadTransactionsByAssnUids(updateID.ToSet(), assignmentTransState);
		if (statusTransactionDataSet != null && statusTransactionDataSet.Tables.Count > 0)
		{
			statusTransactionDataSet.Tables[0].Columns.Add("ApplyStatus", typeof(StatusApprovalErrorStatus));
		}
		return statusTransactionDataSet;
	}

	public static StatusTransactionDataSet ReadTransactionsForProject(IPlatformContext context, Guid projectID, StatusTransactionState stateAllowed)
	{
		ULS.ShipAssertTag(926365538u, ULSCat.msoulscat_PS_ProjectStatus, projectID != Guid.Empty);
		StatusTransactionDataSet statusTransactionDataSet = null;
		DAL dal = context.Dal;
		statusTransactionDataSet = dal.Operational.Statusing.ReadTransactionsForProject(projectID, System.Convert.ToInt16(stateAllowed));
		if (statusTransactionDataSet != null && statusTransactionDataSet.Tables.Count > 0)
		{
			statusTransactionDataSet.Tables[0].Columns.Add("ApplyStatus", typeof(StatusApprovalErrorStatus));
		}
		return statusTransactionDataSet;
	}

	public static StatusTransactionDataSet ReadTransactionsForManager(IPlatformContext context, Guid resourceID, StatusTransactionState stateAllowed)
	{
		return ReadTransactionsForManager(context, resourceID, Guid.Empty, stateAllowed);
	}

	public static StatusTransactionDataSet ReadTransactionsForManager(IPlatformContext context, Guid resourceID, Guid projectID, StatusTransactionState stateAllowed)
	{
		ULS.ShipAssertTag(926365539u, ULSCat.msoulscat_PS_ProjectStatus, resourceID != Guid.Empty);
		DAL dal = context.Dal;
		return dal.Operational.Statusing.ReadTransactionsForManager(resourceID, projectID, System.Convert.ToInt16(stateAllowed));
	}

	public static bool RebuildStatusingInformation(IPlatformContext context, Guid projectID, bool fullPublish, Guid[] updateID, StatusTransactionState transactionState)
	{
		using StatusApprovalMessageHandler statusApprovalMessageHandler = new StatusApprovalMessageHandler(context, DataStoreEnum.PublishedStore);
		return statusApprovalMessageHandler.ProcessRebuildStatusingInformation(projectID, fullPublish, updateID, transactionState);
	}

	public static bool UsesChangeLog(StatusUpdateType type)
	{
		if (type != StatusUpdateType.CreateTask && type != StatusUpdateType.CreateAssignment)
		{
			return type == StatusUpdateType.Update;
		}
		return true;
	}

	public StatusApprovalMessageHandlerResult Process(StatusApprovalMessage message)
	{
		StatusApprovalApplyResult result;
		return Process(message, StatusTransactionState.InProcess, string.Empty, out result);
	}

	public StatusApprovalMessageHandlerResult ProcessWithExistingPCSSession(StatusApprovalMessage message, string sessionToken, out StatusApprovalApplyResult result)
	{
		return Process(message, StatusTransactionState.Submitted, sessionToken, out result);
	}

	private StatusApprovalMessageHandlerResult Process(StatusApprovalMessage message, StatusTransactionState expectedState, string existingSessionIdToken, out StatusApprovalApplyResult result)
	{
		result = null;
		StatusApprovalMessageHandlerResult statusApprovalMessageHandlerResult = StatusApprovalMessageHandlerResult.Success;
		if (message != null && message.Accepted.Length + message.Rejected.Length > 0)
		{
			result = new StatusApprovalApplyResult(message);
			try
			{
				statusApprovalMessageHandlerResult = ProcessCore(result, existingSessionIdToken, expectedState);
			}
			catch (Exception ex)
			{
				statusApprovalMessageHandlerResult = StatusApprovalMessageHandlerResult.InternalError;
				_context.Error.AddGeneralErrorTag(1635137899u, ULSCat.msoulscat_PS_ProjectStatus, "Status approval internal error", PSErrorID.StatusingInternalError, ex);
			}
			finally
			{
				ProcessingComplete(result, statusApprovalMessageHandlerResult);
			}
		}
		return statusApprovalMessageHandlerResult;
	}

	public StatusApprovalMessageHandlerResult ApplyInProcessStatusApprovalsForProject(Guid projectID)
	{
		StatusTransactionDataSet statusTransactionDataSet = ReadTransactionsForProject(_context, projectID, StatusTransactionState.InProcess);
		if (statusTransactionDataSet == null || statusTransactionDataSet.Tables.Count == 0 || statusTransactionDataSet.Tables[0].Rows.Count == 0)
		{
			return StatusApprovalMessageHandlerResult.Success;
		}
		StatusApprovalMessage message = StatusApprovalMessageFromTransactions(projectID, statusTransactionDataSet);
		return Process(message);
	}

	public bool ProcessRebuildStatusingInformation(Guid projectID, bool fullPublish, Guid[] updateID, StatusTransactionState transactionState)
	{
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		ULS.ShipAssertTag(926365541u, ULSCat.msoulscat_PS_ProjectStatus, updateID != null);
		ULS.ShipAssertTag(926365542u, ULSCat.msoulscat_PS_ProjectStatus, transactionState == StatusTransactionState.Saved || transactionState == StatusTransactionState.Submitted);
		StatusApprovalMessage statusApprovalMessage = new StatusApprovalMessage(projectID, updateID.Length, 0);
		for (int i = 0; i < updateID.Length; i++)
		{
			statusApprovalMessage.Accepted[i] = updateID[i];
		}
		bool result = false;
		StatusApprovalApplyResult statusApprovalApplyResult = new StatusApprovalApplyResult(statusApprovalMessage);
		try
		{
			ULS.ShipAssertTag(926365543u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalMessage != null);
			StatusTransactionDataSet statusTransactionDataSet;
			if (transactionState == StatusTransactionState.Saved)
			{
				statusTransactionDataSet = ReadTransactions(_context, updateID, new List<int> { 1, 2 });
				SimplifyTransactionsInDataSet(statusTransactionDataSet);
				StatusTransactionDataSet statusTransactionDataSet2 = ReadTransactions(_context, updateID, transactionState);
				SimplifyTransactionsInDataSet(statusTransactionDataSet2);
				if (statusTransactionDataSet2 != null && statusTransactionDataSet2.StatusTransactions != null && 0 < statusTransactionDataSet2.StatusTransactions.Count)
				{
					statusTransactionDataSet.Merge(statusTransactionDataSet2);
					statusTransactionDataSet.AcceptChanges();
				}
			}
			else
			{
				statusTransactionDataSet = ReadTransactions(_context, updateID, new List<int> { 1, 2 });
				SimplifyTransactionsInDataSet(statusTransactionDataSet);
			}
			RemoveExtraTransactions(projectID, statusTransactionDataSet);
			CreateApplyInfo(statusApprovalMessage, statusTransactionDataSet, enforceApprovalType: false, statusApprovalApplyResult);
			ULS.ShipAssertTag(926365544u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalApplyResult.Accepted != null && statusApprovalApplyResult.Rejected != null);
			if (statusApprovalApplyResult.Accepted.Length > 0)
			{
				ReadNodeConsistencyData(statusApprovalMessage, updateID);
				_dataAccess.UseSavedStore = true;
				if (transactionState == StatusTransactionState.Submitted)
				{
					_dataAccess.UseSubmittedStore = true;
				}
				ProcessAcceptedUpdatesWithNodeConsistency(statusApprovalMessage.ProjectID, statusApprovalApplyResult, strict: false, rebuildingStatusing: true, out var _, out var changedEntities);
				ModificationData modifications = new ModificationData();
				AddModificationsForEntities(modifications, changedEntities);
				if (statusApprovalApplyResult != null && statusApprovalApplyResult.Accepted != null && 0 < statusApprovalApplyResult.Accepted.Length && _data != null && ((SchedulingEngineData)_data).Tasks != null)
				{
					for (int j = 0; j < statusApprovalApplyResult.Accepted.Length; j++)
					{
						if (statusApprovalApplyResult.Accepted[j] != null && !Guid.Empty.Equals(statusApprovalApplyResult.Accepted[j].SavedTaskID))
						{
							if (((IQueryGuid)((SchedulingEngineData)_data).Tasks).Contains(statusApprovalApplyResult.Accepted[j].TaskID) && ((SchedulingEngineData)_data).Tasks[statusApprovalApplyResult.Accepted[j].TaskID] is TaskRow taskRow)
							{
								taskRow.SavedTaskGuid = statusApprovalApplyResult.Accepted[j].SavedTaskID;
							}
							if (((IQueryGuid)((SchedulingEngineData)_data).Assignments).Contains(statusApprovalApplyResult.Accepted[j].AssignmentID) && ((SchedulingEngineData)_data).Assignments[statusApprovalApplyResult.Accepted[j].AssignmentID] is AssignmentRow assignmentRow)
							{
								assignmentRow.SavedTaskGuid = statusApprovalApplyResult.Accepted[j].SavedTaskID;
							}
						}
					}
				}
				UpdateProjects(modifications, statusApprovalApplyResult.Accepted);
			}
			result = true;
		}
		catch (ApplicationException ex)
		{
			_context.Error.AddGeneralErrorTag(946106488u, ULSCat.msoulscat_PS_ProjectStatus, "Status approval internal error", PSErrorID.StatusingInternalError, ex);
		}
		return result;
	}

	private void SimplifyTransactionsInDataSet(StatusTransactionDataSet updates)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		if (updates == null || updates.StatusTransactions == null)
		{
			return;
		}
		foreach (StatusTransactionDataSet.StatusTransactionsRow statusTransaction in updates.StatusTransactions)
		{
			if (!statusTransaction.IsASSN_CHANGE_DATANull() && statusTransaction.ASSN_CHANGE_DATA.Length > 100000)
			{
				ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray(statusTransaction.ASSN_CHANGE_DATA));
				_context.Error.SendTraceTag(378528u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Very large changelog for assignment: %s, task: %s, transaction: %s, numUpdates: %s", statusTransaction.ASSN_UID, statusTransaction.TASK_UID, statusTransaction.ASSN_TRANS_UID, changeLog.Count);
				changeLog = changeLog.Simplify();
				statusTransaction.ASSN_CHANGE_DATA = changeLog.ToBytes().Data;
				_context.Dal.Operational.Statusing.UpdateTransactionAssnChangeData(statusTransaction.ASSN_TRANS_UID, statusTransaction.ASSN_CHANGE_DATA);
				_context.Error.SendTraceTag(378529u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Simplified changelog for assignment: %s, task: %s, transaction: %s, numUpdates: %s", statusTransaction.ASSN_UID, statusTransaction.TASK_UID, statusTransaction.ASSN_TRANS_UID, changeLog.Count);
			}
		}
		updates.AcceptChanges();
	}

	private void EnsureSchedulingDataAccess()
	{
		if (_data == null)
		{
			_data = new SchedulingDataAccess(_context);
		}
		else
		{
			((SchedulingEngineData)_data).Clear();
		}
	}

	private void ProcessAcceptedUpdatesWithNodeConsistency(Guid projectID, StatusApprovalApplyResult result, bool strict, bool rebuildingStatusing, out List<Guid> timephasedChangedAssn, out Dictionary<int, IEnumerable<Guid>> changedEntities)
	{
		StatusApprovalApplyInfo[] accepted = result.Accepted;
		ULS.ShipAssertTag(926365547u, ULSCat.msoulscat_PS_ProjectStatus, accepted != null);
		changedEntities = new Dictionary<int, IEnumerable<Guid>>();
		timephasedChangedAssn = new List<Guid>();
		_dataAccess.InitCustomFields(projectID);
		Microsoft.Office.Project.SvrDataEdit.SvrDataEdit svrDataEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(_data);
		ISvrDocEdit svrDocEdit = svrDataEdit.InitSvrEditForDoc(projectID);
		if (svrDocEdit == null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153526u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Cannot apply status updates for deleted project: {0}", projectID);
			}
			_context.Error.AddGeneralErrorTag(946106674u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidUpdateData);
			for (int i = 0; i < accepted.Length; i++)
			{
				accepted[i].Status = StatusApprovalErrorStatus.ProjectDeleted;
			}
			return;
		}
		SvrDoc svrDoc = svrDocEdit as SvrDoc;
		if (svrDoc != null)
		{
			svrDoc.fNewTasksAreManual = false;
		}
		ProjectRow projectRow = ((SchedulingEngineData)_data).Projects[projectID] as ProjectRow;
		ULS.ShipAssertTag(926365548u, ULSCat.msoulscat_PS_ProjectStatus, projectRow != null, "ProjectRow not found.");
		((ProjectExternalData)projectRow).ExternallyEdited = true;
		StatusColumnValidationState delegateAction = StatusColumnValidationState.Error;
		int num = 0;
		List<StatusApprovalTaskNote> rebuildNotes = new List<StatusApprovalTaskNote>(0);
		List<Guid> list = new List<Guid>();
		List<Guid> list2 = new List<Guid>();
		for (int j = 0; j < accepted.Length; j++)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(947153527u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Processing status update for project: {0}, assignment: {1}, transaction: {2}", projectID, accepted[j].AssignmentID, accepted[j].TransactionID);
			}
			bool fAssignmentsChanging = false;
			switch (accepted[j].Type)
			{
			case StatusUpdateType.DeleteAssignment:
				accepted[j].Status = DeleteAssignment(svrDocEdit, accepted[j]);
				list.Add(accepted[j].AssignmentID);
				list2.Add(accepted[j].TaskID);
				fAssignmentsChanging = true;
				break;
			case StatusUpdateType.DeleteTask:
				_dataAccess.DeleteTask(accepted[j].TaskID);
				break;
			case StatusUpdateType.Delegate:
			case StatusUpdateType.TeamDelegate:
			{
				Guid[] newResourceID = new Guid[1] { accepted[j].DelegateeID };
				if (accepted[j].Type == StatusUpdateType.TeamDelegate)
				{
					ULS.ShipAssertTag(926365549u, ULSCat.msoulscat_PS_ProjectStatus, false, "Team delegation not suported.");
					break;
				}
				Guid[] array = new Guid[1] { PSUtility.NewSequentialUid() };
				if (accepted[j].AssignmentChangeLog != null && accepted[j].AssignmentChangeLog.DelegationID != null && 0 < accepted[j].AssignmentChangeLog.DelegationID.Length && !Guid.Empty.Equals(accepted[j].AssignmentChangeLog.DelegationID[0]))
				{
					ref Guid reference = ref array[0];
					reference = accepted[j].AssignmentChangeLog.DelegationID[0];
				}
				if (!_dataAccess.Delegate(svrDocEdit, projectID, accepted[j].TaskID, accepted[j].AssignmentID, accepted[j].DelegateStart, newResourceID, array, accepted[j].SubmitterID))
				{
					accepted[j].Status = StatusApprovalErrorStatus.Conflict;
				}
				else
				{
					_dataAccess.CopyCustomFieldsOnReassignment(projectID, accepted[j].AssignmentID, array);
				}
				delegateAction = StatusColumnValidationState.Ignore;
				break;
			}
			case StatusUpdateType.CreateTask:
			{
				accepted[j].TaskID = accepted[j].TaskChangeLog.Guid;
				Guid parentID = GetParentID(accepted[j].TaskChangeLog);
				_dataAccess.MarkTaskCreated(svrDocEdit, projectID, accepted[j].TaskID, parentID);
				EnsureValidAcceptInfoForNewAssignment(projectID, accepted[j]);
				_dataAccess.MarkAssignmentCreated(svrDocEdit, projectID, accepted[j].TaskID, accepted[j].AssignmentID, accepted[j].SubmitterID, accepted[j].ManagerID);
				break;
			}
			case StatusUpdateType.CreateAssignment:
				accepted[j].TaskID = accepted[j].TaskChangeLog.Guid;
				CreateAssignment(svrDocEdit, accepted[j], projectID);
				fAssignmentsChanging = true;
				break;
			}
			if (UsesChangeLog(accepted[j].Type))
			{
				if (!ValidateNodeForChanges(accepted[j]))
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
					{
						_context.Error.SendTraceTag(947153528u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Invalid update for project: {0}, assignment: {1}, transaction: {2}", projectID, accepted[j].AssignmentID, accepted[j].TransactionID);
					}
					accepted[j].Status = StatusApprovalErrorStatus.Conflict;
				}
				else
				{
					ChangeLog[] array2 = new ChangeLog[2]
					{
						accepted[j].TaskChangeLog,
						accepted[j].AssignmentChangeLog
					};
					foreach (ChangeLog changeLog in array2)
					{
						if (changeLog == null)
						{
							continue;
						}
						if (!ValidateEntity(changeLog.EntityID))
						{
							if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
							{
								_context.Error.SendTraceTag(947153529u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Invalid update entity for project: {0}, assignment: {1}, transaction: {2}, entity: {3}", projectID, accepted[j].AssignmentID, accepted[j].TransactionID, changeLog.EntityID.ToString(CultureInfo.InvariantCulture));
							}
							_context.Error.AddGeneralErrorTag(946106678u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidUpdateData);
						}
						bool flag = false;
						bool flag2 = false;
						for (int l = 0; l < changeLog.Count; l++)
						{
							num = ApplyChange(svrDocEdit, projectID, changeLog.EntityID, changeLog.Guid, changeLog[l], accepted[j], strict, rebuildingStatusing, delegateAction, rebuildNotes, out var fRecomputeTaskWork, out var fRecomputeTaskDur);
							if (!flag)
							{
								flag = fRecomputeTaskWork;
							}
							if (!flag2)
							{
								flag2 = fRecomputeTaskDur;
							}
							if (num != 0)
							{
								if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
								{
									_context.Error.SendTraceTag(947153530u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Applying change failed for project: {0}, assignment: {1}, transaction: {2}, change: {3}", projectID, accepted[j].AssignmentID, accepted[j].TransactionID, PIIUtility.FormatForPIIScrub(changeLog[l].ToString()));
								}
								accepted[j].Status = StatusApprovalErrorStatus.Conflict;
								break;
							}
						}
						if (changeLog.EntityID == 3 && (flag || flag2))
						{
							IAssnData dataForAssignment = svrDocEdit.GetDataForAssignment(changeLog.Guid);
							svrDocEdit.RecomputeTask(dataForAssignment.taskGuid, flag, flag2, bSetDirty: false, fAssignmentsChanging);
						}
						if (changeLog.EntityID == 3 && HasAssignmentTimephasedValueChanged(svrDocEdit, changeLog.Guid))
						{
							timephasedChangedAssn.Add(changeLog.Guid);
						}
						if (changeLog.Count > 0 && num == 0)
						{
							WriteDataEditChanges(projectID, svrDocEdit, changeLog);
						}
					}
				}
			}
			if (StatusApprovalErrorStatus.Undefined == accepted[j].Status)
			{
				accepted[j].Status = StatusApprovalErrorStatus.Applied;
			}
			if (accepted[j].Status != StatusApprovalErrorStatus.Applied)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947153712u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Applying status update failed for project: {0}, assignment: {1}, transaction: {2}, status: {3}", projectID, accepted[j].AssignmentID, accepted[j].TransactionID, accepted[j].Status.ToString());
				}
			}
			else if (StatusUpdateType.CreateAssignment != accepted[j].Type && StatusUpdateType.CreateTask != accepted[j].Type && !Guid.Empty.Equals(accepted[j].AssignmentID))
			{
				_dataAccess.MarkAsNotNew(accepted[j].AssignmentID);
			}
		}
		changedEntities[3] = svrDoc.GetGuidsOfAllEntitiesChanged(3).Concat(list).ToArray();
		changedEntities[1] = svrDoc.GetGuidsOfAllEntitiesChanged(1).Concat(list2).ToArray();
	}

	private Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData> GetWorkerTaskData(Guid projectID, CalcServiceProxy calcServiceProxy, string sessionToken)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		string text = string.Format(CultureInfo.InvariantCulture, "StatusApprovalMessageHandlers.ProcessAcceptedUpdatesWithPCS reading task data from PCS session: projectID = {0}, sessionToken = {1}", new object[2] { projectID, sessionToken });
		SPMonitoredScope val = new SPMonitoredScope(text);
		try
		{
			GetProjectDataInfo getProjectDataInfo = new GetProjectDataInfo();
			GetProjectTableDataInfo item = new GetProjectTableDataInfo(new uint[1] { 188743929u }, EntityType.Task, null, setView: false);
			getProjectDataInfo.data.Add(item);
			ProjectData projectData = calcServiceProxy.ReadProjectData(sessionToken, getProjectDataInfo);
			return projectData.data.SingleOrDefault((ProjectTableData x) => x.tableType == PCSTableType.TaskTable)?.data.ToDictionary((Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData e) => e.row);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private void ProcessAcceptedUpdatesWithPCS(CalcServiceProxy calcServiceProxy, Guid projectID, string sessionToken, StatusApprovalApplyResult result)
	{
		StatusApprovalApplyInfo[] accepted = result.Accepted;
		ULS.ShipAssertTag(1456222u, ULSCat.msoulscat_PS_ProjectStatus, accepted != null);
		int changeNumber = 0;
		calcServiceProxy.StartBatchOperation(sessionToken, 0);
		AddNewResources(calcServiceProxy, projectID, sessionToken, result);
		Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>> workerTaskData = new Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>>(() => GetWorkerTaskData(projectID, calcServiceProxy, sessionToken));
		List<StatusApprovalTaskNote> rebuildNotes = new List<StatusApprovalTaskNote>();
		Dictionary<Guid, int> cacheParentLevels = new Dictionary<Guid, int>();
		foreach (StatusApprovalApplyInfo statusApprovalApplyInfo in accepted)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(1456223u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Processing status update for project: {0}, assignment: {1}, transaction: {2}", projectID, statusApprovalApplyInfo.AssignmentID, statusApprovalApplyInfo.TransactionID);
			}
			if (statusApprovalApplyInfo.Type == StatusUpdateType.TeamDelegate)
			{
				_context.Error.SendTraceTag(1456224u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Ignoring transaction of type TeamDelegate");
				continue;
			}
			if (statusApprovalApplyInfo.TaskChangeLog != null)
			{
				statusApprovalApplyInfo.TaskID = statusApprovalApplyInfo.TaskChangeLog.Guid;
			}
			ProcessUpdatePreChangeLog(_context, calcServiceProxy, sessionToken, changeNumber, statusApprovalApplyInfo, workerTaskData, cacheParentLevels);
			if (UsesChangeLog(statusApprovalApplyInfo.Type))
			{
				ChangeLog[] array = new ChangeLog[2] { statusApprovalApplyInfo.TaskChangeLog, statusApprovalApplyInfo.AssignmentChangeLog };
				for (int num2 = 0; num2 < array.Length; num2++)
				{
					ProcessUpdateChangeLog(calcServiceProxy, projectID, sessionToken, ref changeNumber, statusApprovalApplyInfo, array[num2], rebuildNotes);
				}
			}
			if (StatusApprovalErrorStatus.Undefined == statusApprovalApplyInfo.Status)
			{
				statusApprovalApplyInfo.Status = StatusApprovalErrorStatus.Applied;
			}
			if (statusApprovalApplyInfo.Status != StatusApprovalErrorStatus.Applied && ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(1456225u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Applying status update failed for project: {0}, assignment: {1}, transaction: {2}, status: {3}", projectID, statusApprovalApplyInfo.AssignmentID, statusApprovalApplyInfo.TransactionID, statusApprovalApplyInfo.Status.ToString());
			}
		}
		if (_enableUpdate)
		{
			RebuildTaskNotes(calcServiceProxy, projectID, sessionToken, rebuildNotes);
		}
		UpdateResult updateResult = calcServiceProxy.EndBatchOperation(sessionToken);
		Action<List<SingleDataChange>> resultsSetter = delegate(List<SingleDataChange> listOfResults)
		{
			calcServiceProxy.SetFormulaCustomFieldResults(sessionToken, listOfResults, changeNumber);
		};
		_project.HandleFormulaCalcRequest(updateResult.formulaRequest, null, null, new Dictionary<string, object>(), resultsSetter);
		result.Modifications = updateResult;
	}

	private void ProcessUpdateChangeLog(CalcServiceProxy calcServiceProxy, Guid projectID, string sessionToken, ref int changeNumber, StatusApprovalApplyInfo applyInfo, ChangeLog changes, List<StatusApprovalTaskNote> rebuildNotes)
	{
		if (changes == null)
		{
			return;
		}
		if (!ValidateEntity(changes.EntityID))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(1456226u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Invalid update entity for project: {0}, assignment: {1}, transaction: {2}, entity: {3}", projectID, applyInfo.AssignmentID, applyInfo.TransactionID, changes.EntityID.ToString(CultureInfo.InvariantCulture));
			}
			_context.Error.AddGeneralErrorTag(1456227u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidUpdateData);
		}
		List<BaseValue> list = new List<BaseValue>();
		List<uint> list2 = new List<uint>();
		for (int i = 0; i < changes.Count; i++)
		{
			try
			{
				if (CreateSingleChangeForApprovals(projectID, changes.EntityID, changes.Guid, changes[i], applyInfo, out var baseValue, out var pid, rebuildNotes))
				{
					list.Add(baseValue);
					list2.Add(pid);
				}
			}
			catch
			{
				_context.Error.SendTraceTag(2171681u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Failed to create change for project {0}, node {1}, change {2}", projectID, changes.EntityID, changes[i]);
				throw;
			}
		}
		if (list2.Count <= 0)
		{
			return;
		}
		EntityType entityType = ConvertEntityId(changes.EntityID);
		for (int j = 0; j < list2.Count; j += 100)
		{
			int count = Math.Min(100, list2.Count - j);
			List<uint> range = list2.GetRange(j, count);
			List<BaseValue> range2 = list.GetRange(j, count);
			try
			{
				UpdateResult updateResult = calcServiceProxy.ApplyChange(sessionToken, entityType, changes.Guid, new BatchDataChange(range, range2), ++changeNumber);
				if (updateResult.schedError != null)
				{
					if (updateResult.schedError.errorId == SchedulingErrorId.InvalidEntityUid)
					{
						_context.Error.SendTraceTag(1456256u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Entity {0} was deleted, and transaction could not be applied", changes.EntityID);
						applyInfo.Status = StatusApprovalErrorStatus.Conflict;
					}
					else if (updateResult.schedError.errorId != SchedulingErrorId.NoError)
					{
						_context.Error.SendTraceTag(1456257u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Error applying transaction {0} for entity {1} in project {2}. Error: {3}", applyInfo.TransactionID, changes.EntityID, projectID, updateResult.schedError.errorId);
						applyInfo.Status = StatusApprovalErrorStatus.InvalidUpdate;
					}
				}
			}
			catch
			{
				_context.Error.SendTraceTag(2171682u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Failed to process change for project {0}, node {1}, transaction uid: {2}", projectID, changes.EntityID, applyInfo.TransactionID);
				throw;
			}
		}
	}

	private static void ProcessUpdatePreChangeLog(IPlatformContext context, CalcServiceProxy calcServiceProxy, string sessionToken, int changeNumber, StatusApprovalApplyInfo applyInfo, Lazy<Dictionary<Guid, Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData>> workerTaskData, Dictionary<Guid, int> cacheParentLevels)
	{
		switch (applyInfo.Type)
		{
		case StatusUpdateType.DeleteAssignment:
		{
			DeleteEntityValue baseValue5 = new DeleteEntityValue(EntityType.Assignment, applyInfo.AssignmentID);
			calcServiceProxy.ApplyChange(sessionToken, EntityType.Assignment, applyInfo.AssignmentID, new OperationChange(baseValue5), changeNumber);
			break;
		}
		case StatusUpdateType.DeleteTask:
		{
			DeleteEntityValue baseValue4 = new DeleteEntityValue(EntityType.Task, applyInfo.TaskID);
			calcServiceProxy.ApplyChange(sessionToken, EntityType.Task, applyInfo.TaskID, new OperationChange(baseValue4), changeNumber);
			break;
		}
		case StatusUpdateType.Delegate:
		{
			Guid newAssignmenUid = PSUtility.NewSequentialUid();
			if (applyInfo.AssignmentChangeLog != null && applyInfo.AssignmentChangeLog.DelegationID != null && 0 < applyInfo.AssignmentChangeLog.DelegationID.Length && !Guid.Empty.Equals(applyInfo.AssignmentChangeLog.DelegationID[0]))
			{
				newAssignmenUid = applyInfo.AssignmentChangeLog.DelegationID[0];
			}
			uint dateTime = Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime(applyInfo.DelegateStart);
			UpdateResult updateResult = calcServiceProxy.DelegateAssignment(sessionToken, applyInfo.AssignmentID, dateTime, applyInfo.DelegateeID, newAssignmenUid, applyInfo.SubmitterID, 0);
			if (updateResult.schedError != null && updateResult.schedError.errorId != SchedulingErrorId.NoError)
			{
				applyInfo.Status = StatusApprovalErrorStatus.Conflict;
			}
			break;
		}
		case StatusUpdateType.CreateTask:
		{
			Guid parentID = GetParentID(applyInfo.TaskChangeLog);
			int value = 1;
			Microsoft.Office.Project.Server.BusinessLayer.PcsEngine.EntityData value2;
			if (parentID != Guid.Empty && cacheParentLevels.TryGetValue(parentID, out value))
			{
				value++;
			}
			else if (workerTaskData.Value != null && workerTaskData.Value.TryGetValue(parentID, out value2))
			{
				LongValue longValue = value2.values.OfType<LongValue>().SingleOrDefault();
				if (longValue != null)
				{
					value = (int)longValue.data;
					cacheParentLevels.Add(parentID, value);
					value++;
				}
			}
			CreateTaskValue baseValue2 = new CreateTaskValue(applyInfo.TaskID, parentID, value, applyInfo.ManagerID);
			calcServiceProxy.ApplyChange(sessionToken, EntityType.Task, applyInfo.TaskID, new OperationChange(baseValue2), changeNumber);
			calcServiceProxy.ApplyChange(sessionToken, EntityType.Task, applyInfo.TaskID, new BatchDataChange(188744960u, new BooleanValue(data: false)), 0);
			CreateAssignmentValue baseValue3 = new CreateAssignmentValue(applyInfo.AssignmentID, applyInfo.TaskID, applyInfo.SubmitterID);
			calcServiceProxy.ApplyChange(sessionToken, EntityType.Assignment, applyInfo.AssignmentID, new OperationChange(baseValue3), changeNumber);
			break;
		}
		case StatusUpdateType.CreateAssignment:
		{
			CreateAssignmentValue baseValue = new CreateAssignmentValue(applyInfo.AssignmentID, applyInfo.TaskChangeLog.Guid, applyInfo.SubmitterID);
			calcServiceProxy.ApplyChange(sessionToken, EntityType.Assignment, applyInfo.AssignmentID, new OperationChange(baseValue), changeNumber);
			break;
		}
		case StatusUpdateType.TeamDelegate:
			break;
		}
	}

	private void AddNewResources(CalcServiceProxy calcServiceProxy, Guid projectID, string sessionToken, StatusApprovalApplyResult result)
	{
		HashSet<Guid> hashSet = new HashSet<Guid>();
		for (int i = 0; i < result.Accepted.Length; i++)
		{
			if (result.Accepted[i].Type == StatusUpdateType.Delegate)
			{
				hashSet.Add(result.Accepted[i].DelegateeID);
			}
			if (result.Accepted[i].Type == StatusUpdateType.CreateAssignment)
			{
				hashSet.Add(result.Accepted[i].SubmitterID);
			}
		}
		if (hashSet.Count > 0)
		{
			calcServiceProxy.LoadEnterpriseResources(sessionToken, hashSet.ToArray(), 0);
		}
	}

	private bool HasAssignmentTimephasedValueChanged(ISvrDocEdit svrDocEdit, Guid guid)
	{
		uint[] assignmentTimephasedPIDs = SchedulingDalDataAccess.GetAssignmentTimephasedPIDs();
		uint[] array = assignmentTimephasedPIDs;
		foreach (uint propertyID in array)
		{
			if (svrDocEdit.IsPropertyChanged(3, guid, propertyID))
			{
				return true;
			}
		}
		return false;
	}

	private int ApplyChange(ISvrDocEdit svrDocEdit, Guid projectID, int entityID, Guid nodeID, Change change, StatusApprovalApplyInfo acceptInfo, bool strict, bool rebuildingStatusing, StatusColumnValidationState delegateAction, List<StatusApprovalTaskNote> rebuildNotes, out bool fRecomputeTaskWork, out bool fRecomputeTaskDur)
	{
		int result = 0;
		fRecomputeTaskWork = false;
		fRecomputeTaskDur = false;
		if (change.Value is CustomFieldChangeData)
		{
			if (3 != entityID)
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947153713u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Invalid update entity for project: {0}, assignment: {1}, transaction: {2}, entity: {3}", projectID, acceptInfo.AssignmentID, acceptInfo.TransactionID, entityID.ToString(CultureInfo.InvariantCulture));
				}
				_context.Error.AddGeneralErrorTag(946106721u, ULSCat.msoulscat_PS_ProjectStatus, "Can only apply changes to asignment custom fields", PSErrorID.StatusingInvalidUpdateData);
			}
			else
			{
				CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)change.Value;
				_data.SetCustomFieldValue(nodeID, customFieldChangeData.Pid, customFieldChangeData.Value, customFieldChangeData.Value is List<LookupTableValueData>);
				if (!_dataAccess.AddCustomFieldChange(projectID, entityID, nodeID, customFieldChangeData.Pid, customFieldChangeData.Value, customFieldChangeData.CFName, customFieldChangeData.CFType))
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
					{
						_context.Error.SendTraceTag(947153714u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Failed to apply custom field value update for project: {0}, assignment: {1}, transaction: {2}, cf name: {3}, cf guid: {4}, cf value: {5}", projectID, acceptInfo.AssignmentID, acceptInfo.TransactionID, customFieldChangeData.CFName, customFieldChangeData.Pid, (customFieldChangeData.Value != null) ? customFieldChangeData.Value.ToString() : "null");
					}
					acceptInfo.Status = StatusApprovalErrorStatus.Conflict;
				}
				result = 0;
			}
		}
		else if (change.Value is Microsoft.Office.Project.SvrDataEdit.PeriodData)
		{
			switch (Statusing.ValidatePid(change.Pid, strict: true))
			{
			case StatusColumnValidationState.Set:
			{
				Microsoft.Office.Project.SvrDataEdit.PeriodData periodData = (Microsoft.Office.Project.SvrDataEdit.PeriodData)change.Value;
				result = svrDocEdit.SetPeriodData(entityID, nodeID, change.Pid, periodData.Start, periodData.End, periodData.Value, fRollup: false, fDisableSlowTaskRecompution: true);
				svrDocEdit.DoesChangeAffectTask(change.Pid, out fRecomputeTaskWork, out fRecomputeTaskDur);
				break;
			}
			case StatusColumnValidationState.Error:
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947153715u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Validation check failed for PeriodData update for project: {0}, assignment: {1}, transaction: {2}, change: {3}", projectID, acceptInfo.AssignmentID, acceptInfo.TransactionID, change.ToString());
				}
				acceptInfo.Status = StatusApprovalErrorStatus.InvalidUpdate;
				_context.Error.AddGeneralErrorTag(946106724u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidUpdateData);
				break;
			}
		}
		else
		{
			StatusColumnValidationState statusColumnValidationState = Statusing.ValidatePid(change.Pid, strict, rebuildingStatusing);
			switch (statusColumnValidationState)
			{
			case StatusColumnValidationState.Set:
			case StatusColumnValidationState.SpecialCase:
				if (statusColumnValidationState == StatusColumnValidationState.SpecialCase && change.Pid == 251658273)
				{
					if (svrDocEdit is SvrDoc svrDoc)
					{
						AssnCntr assnCntr = svrDoc.GetAssnCntr();
						assnCntr.SetAssnName(nodeID, change.Value as string, rollupToTask: false);
					}
				}
				else
				{
					result = svrDocEdit.SetData(entityID, nodeID, change.Pid, change.Value);
				}
				break;
			case StatusColumnValidationState.Error:
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947153717u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Validation check failed for update for project: {0}, assignment: {1}, transaction: {2}, change: {3}", projectID, acceptInfo.AssignmentID, acceptInfo.TransactionID, change.ToString());
				}
				acceptInfo.Status = StatusApprovalErrorStatus.InvalidUpdate;
				_context.Error.AddGeneralErrorTag(946106728u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidUpdateData);
				break;
			}
		}
		return result;
	}

	private bool CreateSingleChangeForApprovals(Guid projectUid, int entityID, Guid nodeID, Change change, StatusApprovalApplyInfo acceptInfo, out BaseValue baseValue, out uint pid, List<StatusApprovalTaskNote> rebuildNotes)
	{
		baseValue = null;
		pid = uint.MaxValue;
		if (change.Value is CustomFieldChangeData)
		{
			CustomFieldChangeData customFieldChangeData = (CustomFieldChangeData)change.Value;
			if (3 != entityID)
			{
				_context.Error.SendTraceTag(1456258u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Invalid update entity for project: {0}, assignment: {1}, transaction: {2}, entity: {3}", projectUid, acceptInfo.AssignmentID, acceptInfo.TransactionID, entityID.ToString(CultureInfo.InvariantCulture));
				_context.Error.AddGeneralErrorTag(1456259u, ULSCat.msoulscat_PS_ProjectStatus, "Can only apply changes to asignment custom fields", PSErrorID.StatusingInvalidUpdateData);
				return false;
			}
			if (customFieldChangeData.CFType == CustomField.LocalType.Cost && !(customFieldChangeData.Value is LookupTableValueData))
			{
				double num = (double)customFieldChangeData.Value / 100.0;
				customFieldChangeData.Value = num;
			}
			string propertyId = $"{customFieldChangeData.Pid}";
			int winProjPid = 0;
			BaseValue workerData = null;
			if (DataConverter.TryConvertToWorkerData(_context, EntityType.Assignment, nodeID, propertyId, customFieldChangeData.Value, null, ref winProjPid, ref workerData))
			{
				baseValue = workerData;
				pid = (uint)winProjPid;
				return true;
			}
			_context.Error.SendTraceTag(1456260u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Failed to convert worker data ({0}) for project {1}, assignment: {2}, transaction: {3}, entity: {4}", change.Value, projectUid, acceptInfo.AssignmentID, acceptInfo.TransactionID, entityID.ToString(CultureInfo.InvariantCulture));
			return false;
		}
		StatusColumnValidationState statusColumnValidationState;
		if (change.Value is Microsoft.Office.Project.SvrDataEdit.PeriodData)
		{
			statusColumnValidationState = Statusing.ValidatePid(change.Pid, strict: true);
			if (statusColumnValidationState != StatusColumnValidationState.Set)
			{
				if (statusColumnValidationState == StatusColumnValidationState.Error)
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
					{
						_context.Error.SendTraceTag(1456261u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Validation check failed for PeriodData update for project: {0}, assignment: {1}, transaction: {2}, change: {3}", projectUid, acceptInfo.AssignmentID, acceptInfo.TransactionID, change.ToString());
					}
					acceptInfo.Status = StatusApprovalErrorStatus.InvalidUpdate;
					_context.Error.AddGeneralErrorTag(1456262u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidUpdateData);
				}
				return false;
			}
			Microsoft.Office.Project.SvrDataEdit.PeriodData periodData = (Microsoft.Office.Project.SvrDataEdit.PeriodData)change.Value;
			string text = DalDataAccess.TryGetColumnForPID(change.Pid);
			Property property = null;
			if (text != null)
			{
				Entity entity = ((entityID == 3) ? EntityCollection.Entities.AssignmentEntity : EntityCollection.Entities.TaskEntity);
				string text2 = ((entityID == 3) ? "MSP_ASSIGNMENTS" : "MSP_TASKS");
				property = entity.GetProperty(text2 + "." + text);
			}
			if (property != null)
			{
				baseValue = new PeriodValue(Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime(periodData.Start), Microsoft.Office.Project.Server.BusinessLayer.WinProjUtility.WinProjUtility.GetDateTime(periodData.End), (double)periodData.Value);
				pid = (uint)property.WinprojPid;
				return true;
			}
			_context.Error.SendTraceTag(1456263u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Could not get property! project: {0}, assignment: {1}, transaction: {2}, change: {3}", projectUid, acceptInfo.AssignmentID, acceptInfo.TransactionID, change.ToString());
			return false;
		}
		statusColumnValidationState = Statusing.ValidatePid(change.Pid, strict: false);
		switch (statusColumnValidationState)
		{
		case StatusColumnValidationState.Set:
		{
			string text3 = DalDataAccess.TryGetColumnForPID(change.Pid);
			if (text3 != null)
			{
				int winProjPid2 = 0;
				BaseValue workerData2 = null;
				EntityType entityType = ConvertEntityId(entityID);
				if (DataConverter.TryConvertToWorkerData(_context, entityType, nodeID, text3, change.Value, null, ref winProjPid2, ref workerData2))
				{
					baseValue = workerData2;
					pid = (uint)winProjPid2;
					return true;
				}
				_context.Error.SendTraceTag(1456264u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Failed to convert worker data ({0}) for project {1}, assignment: {2}, transaction: {3}, entity: {4}", change.Value, projectUid, acceptInfo.AssignmentID, acceptInfo.TransactionID, entityID.ToString(CultureInfo.InvariantCulture));
				return false;
			}
			_context.Error.SendTraceTag(1456265u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Could not get column name for property! project: {0}, assignment: {1}, transaction: {2}, change: {3}", projectUid, acceptInfo.AssignmentID, acceptInfo.TransactionID, PIIUtility.FormatForPIIScrub(change.ToString()));
			break;
		}
		case StatusColumnValidationState.Error:
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(1456266u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Validation check failed for update for project: {0}, assignment: {1}, transaction: {2}, change: {3}", projectUid, acceptInfo.AssignmentID, acceptInfo.TransactionID, PIIUtility.FormatForPIIScrub(change.ToString()));
			}
			acceptInfo.Status = StatusApprovalErrorStatus.InvalidUpdate;
			_context.Error.AddGeneralErrorTag(1456267u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidUpdateData);
			break;
		}
		if (statusColumnValidationState == StatusColumnValidationState.SpecialCase)
		{
			if (change.Pid == 251658287)
			{
				HandleNotesChange(acceptInfo.AssignmentID, acceptInfo.SubmitterID, acceptInfo.TaskID, rebuildNotes, change.Value as string);
			}
			else if (change.Pid != 251658273)
			{
				ULS.ShipAssertTag(1456268u, ULSCat.msoulscat_PS_ProjectStatus, false, "Invalid special case PID.");
			}
		}
		return false;
	}

	private EntityType ConvertEntityId(int entityID)
	{
		switch (entityID)
		{
		case 3:
			return EntityType.Assignment;
		case 1:
			return EntityType.Task;
		case 2:
			return EntityType.Resource;
		case 0:
		case 7:
			return EntityType.Project;
		default:
			ULS.ShipAssertTag(1456269u, ULSCat.msoulscat_PS_ProjectStatus, false, "Invalid entity type");
			return EntityType.Invalid;
		}
	}

	private void WriteDataEditChanges(Guid projectID, ISvrDocEdit svrDocEdit, ChangeLog changes)
	{
		if (changes.EntityID == 3)
		{
			AssignmentRow assignmentRow = ((SchedulingEngineData)_data).Assignments[changes.Guid] as AssignmentRow;
			ApplyAssignmentChanges(svrDocEdit, assignmentRow);
			if (!(((SchedulingEngineData)_data).Tasks[assignmentRow.TaskGuid] is TaskRow taskRow))
			{
				return;
			}
			ApplyTaskChanges(svrDocEdit, taskRow);
			Guid[] allAssnForTask = _data.GetAllAssnForTask(projectID, ((TaskExternalData)taskRow).Guid);
			if (allAssnForTask == null)
			{
				return;
			}
			for (int i = 0; i < allAssnForTask.Length; i++)
			{
				if (allAssnForTask[i] != changes.Guid)
				{
					ApplyAssignmentChanges(svrDocEdit, allAssnForTask[i]);
				}
			}
		}
		else
		{
			if (changes.EntityID != 1)
			{
				return;
			}
			ApplyTaskChanges(svrDocEdit, changes.Guid);
			Guid[] allAssnForTask2 = _data.GetAllAssnForTask(projectID, changes.Guid);
			if (allAssnForTask2 != null)
			{
				for (int j = 0; j < allAssnForTask2.Length; j++)
				{
					ApplyAssignmentChanges(svrDocEdit, allAssnForTask2[j]);
				}
			}
		}
	}

	private void CreateAssignment(ISvrDocEdit svrDocEdit, StatusApprovalApplyInfo acceptInfo, Guid projectID)
	{
		DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
		ITaskData dataForTask = dalDataAccess.GetDataForTask(projectID, acceptInfo.TaskID);
		if (dataForTask == null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(947153720u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "CreateAssignment failed because task does not exist for project: {0}, assignment: {1}, transaction: {2}, task: {3}", projectID, acceptInfo.AssignmentID, acceptInfo.TransactionID, acceptInfo.TaskID);
			}
			acceptInfo.Status = StatusApprovalErrorStatus.ProjectDeleted;
			return;
		}
		AssignmentRow assignmentRow = ((SchedulingEngineData)_data).Assignments[acceptInfo.AssignmentID] as AssignmentRow;
		if (assignmentRow == null && ((IQueryGuid)((SchedulingEngineData)_data).Tasks).Contains(acceptInfo.TaskID))
		{
			Guid[] allAssnForTask = _data.GetAllAssnForTask(projectID, acceptInfo.TaskID);
			if (allAssnForTask != null && allAssnForTask.Length == 1 && _data.ResourceAssignedToTask(projectID, acceptInfo.TaskID, ProjectMain.UnassignedGuid))
			{
				assignmentRow = ((SchedulingEngineData)_data).Assignments[allAssnForTask[0]] as AssignmentRow;
			}
		}
		if (assignmentRow != null)
		{
			Guid[] allAssnForTask2 = _data.GetAllAssnForTask(projectID, assignmentRow.TaskGuid);
			Guid managerID = acceptInfo.ManagerID;
			if (allAssnForTask2 != null && allAssnForTask2.Length > 0)
			{
				IAssnData dataForAssignment = _data.GetDataForAssignment(projectID, allAssnForTask2[0]);
				if (dataForAssignment != null)
				{
					managerID = dataForAssignment.mgrGuid;
				}
			}
			acceptInfo.TaskID = assignmentRow.TaskGuid;
			EnsureValidAcceptInfoForNewAssignment(projectID, acceptInfo);
			_dataAccess.MarkAssignmentCreated(svrDocEdit, projectID, acceptInfo.TaskID, acceptInfo.AssignmentID, acceptInfo.SubmitterID, managerID);
			if (assignmentRow.AssignedResourceGuid == ProjectMain.UnassignedGuid)
			{
				_dataAccess.DeleteAssignment(assignmentRow.Guid, deleteTaskIfLastAssignment: false);
			}
			return;
		}
		if (_data.ResourceAssignedToTask(projectID, acceptInfo.TaskID, acceptInfo.SubmitterID))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(947153719u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "CreateAssignment failed because cannot assign to same task twice for project: {0}, assignment: {1}, transaction: {2}", projectID, acceptInfo.AssignmentID, acceptInfo.TransactionID);
			}
			acceptInfo.Status = StatusApprovalErrorStatus.Conflict;
			return;
		}
		Guid[] allAssnForTask3 = _data.GetAllAssnForTask(projectID, dataForTask.publishedGuid);
		Guid managerID2 = acceptInfo.ManagerID;
		if (allAssnForTask3 != null && allAssnForTask3.Length > 0)
		{
			IAssnData dataForAssignment2 = _data.GetDataForAssignment(projectID, allAssnForTask3[0]);
			if (dataForAssignment2 != null)
			{
				managerID2 = dataForAssignment2.mgrGuid;
			}
		}
		_dataAccess.MarkAssignmentCreated(svrDocEdit, projectID, acceptInfo.TaskID, acceptInfo.AssignmentID, acceptInfo.SubmitterID, managerID2);
	}

	private void MoveAssignment(StatusApprovalApplyInfo acceptInfo, AssignmentRow assignment, Guid projectID, Guid newResourceID, Guid managerID)
	{
		bool flag = !assignment.Guid.Equals(acceptInfo.AssignmentID);
		if (flag)
		{
			_dataAccess.DeleteAssignment(assignment.Guid, deleteTaskIfLastAssignment: false);
		}
		assignment.AssignedResourceGuid = newResourceID;
		assignment.Guid = acceptInfo.AssignmentID;
		if (flag)
		{
			_dataAccess.InsertAssignment(projectID, assignment);
		}
		if (ProjectMain.UnassignedGuid.Equals(newResourceID))
		{
			assignment.ownerGuid = managerID;
			if (((SchedulingEngineData)_data).Tasks[assignment.TaskGuid] is TaskRow taskRow)
			{
				taskRow.fAssnRollup = false;
				taskRow.wrkActual = 0.0;
				taskRow.wrkActualOvt = 0.0;
				taskRow.wrkRemaining = 0.0;
				taskRow.wrkRemainingOvt = 0.0;
				taskRow.wrkTotal = 0.0;
			}
		}
		else if (((SchedulingEngineData)_data).Tasks[assignment.TaskGuid] is TaskRow taskRow2)
		{
			taskRow2.fAssnRollup = true;
		}
	}

	private StatusApprovalErrorStatus DeleteAssignment(ISvrDocEdit svrDocEdit, StatusApprovalApplyInfo acceptInfo)
	{
		Guid assignmentID = acceptInfo.AssignmentID;
		if (!(((SchedulingEngineData)_data).Assignments[assignmentID] is AssignmentRow assignmentRow))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(947153721u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Cannot delete missing assignment: {0}", assignmentID);
			}
			return StatusApprovalErrorStatus.Conflict;
		}
		if (_dataAccess.UseSavedStore || _dataAccess.UseSubmittedStore)
		{
			assignmentRow.fRemovedByRes = true;
			return StatusApprovalErrorStatus.Applied;
		}
		acceptInfo.TaskID = assignmentRow.TaskGuid;
		Guid projectGuid = assignmentRow.ProjectGuid;
		Guid[] allAssnForTask = _data.GetAllAssnForTask(projectGuid, assignmentRow.TaskGuid);
		ULS.ShipAssertTag(926365553u, ULSCat.msoulscat_PS_ProjectStatus, allAssnForTask != null && allAssnForTask.Length >= 1, "Assignment to delete must have a valid task.");
		bool flag = true;
		if (allAssnForTask.Length == 1 && ((SchedulingEngineData)_data).Resources[assignmentRow.AssignedResourceGuid] is ResourceRow)
		{
			MoveAssignment(acceptInfo, assignmentRow, projectGuid, ProjectMain.UnassignedGuid, acceptInfo.ManagerID);
			flag = false;
		}
		if (flag)
		{
			_dataAccess.DeleteAssignment(assignmentID, deleteTaskIfLastAssignment: true);
		}
		return StatusApprovalErrorStatus.Applied;
	}

	private void EnsureValidAcceptInfoForNewAssignment(Guid projectID, StatusApprovalApplyInfo applyInfo)
	{
		if (applyInfo.ManagerID == Guid.Empty && ((SchedulingEngineData)_data).Resources[applyInfo.SubmitterID] is ResourceRow resourceRow)
		{
			applyInfo.ManagerID = resourceRow.defaultOwnerGuid;
		}
	}

	private void ApplyAssignmentChanges(ISvrDocEdit svrDocEdit, Guid assignmentID)
	{
		AssignmentRow assignment = ((SchedulingEngineData)_data).Assignments[assignmentID] as AssignmentRow;
		ApplyAssignmentChanges(svrDocEdit, assignment);
	}

	private static void ApplyAssignmentChanges(ISvrDocEdit svrDocEdit, AssignmentRow assignment)
	{
		ULS.ShipAssertTag(926365554u, ULSCat.msoulscat_PS_ProjectStatus, assignment != null, "Tried to get data for assignment that has not been loaded.");
		svrDocEdit.GetDataForAssignment(assignment.Guid, assignment);
	}

	private void ApplyTaskChanges(ISvrDocEdit svrDocEdit, Guid taskID)
	{
		TaskRow task = ((SchedulingEngineData)_data).Tasks[taskID] as TaskRow;
		ApplyTaskChanges(svrDocEdit, task);
	}

	private static void ApplyTaskChanges(ISvrDocEdit svrDocEdit, TaskRow task)
	{
		ULS.ShipAssertTag(926365555u, ULSCat.msoulscat_PS_ProjectStatus, task != null, "Tried to get data for task that has not been loaded.");
		svrDocEdit.GetDataForTask(((TaskExternalData)task).Guid, task);
	}

	private void CheckSqlResult(bool condition)
	{
		if (!condition)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153762u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "CheckSqlResult failed");
			}
			_context.Error.AddGeneralErrorTag(946106735u, ULSCat.msoulscat_PS_ProjectStatus, "Status approval internal error", PSErrorID.StatusingInternalError, null);
		}
	}

	private void CreateApplyInfo(StatusApprovalMessage message, StatusTransactionDataSet updates, bool enforceApprovalType, StatusApprovalApplyResult result)
	{
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		ULS.ShipAssertTag(926365556u, ULSCat.msoulscat_PS_ProjectStatus, updates.Tables.Count > 0);
		List<StatusApprovalApplyInfo> list = new List<StatusApprovalApplyInfo>(updates.StatusTransactions.Count);
		List<StatusApprovalApplyInfo> list2 = new List<StatusApprovalApplyInfo>(updates.StatusTransactions.Count);
		for (int i = 0; i < updates.StatusTransactions.Count; i++)
		{
			StatusTransactionDataSet.StatusTransactionsRow statusTransactionsRow = updates.StatusTransactions[i];
			TaskManagement.StatusApprovalType statusApprovalType = (TaskManagement.StatusApprovalType)(byte)statusTransactionsRow.ASSN_TRANS_ACTION_ENUM;
			ULS.ShipAssertTag(926365557u, ULSCat.msoulscat_PS_ProjectStatus, !enforceApprovalType || statusApprovalType != TaskManagement.StatusApprovalType.None);
			StatusApprovalApplyInfo statusApprovalApplyInfo = null;
			Guid aSSN_UID = statusTransactionsRow.ASSN_UID;
			Guid tASK_UID = statusTransactionsRow.TASK_UID;
			Guid sUBMITTER_RES_UID = statusTransactionsRow.SUBMITTER_RES_UID;
			Guid managerID = (statusTransactionsRow.IsMANAGER_RES_UIDNull() ? Guid.Empty : statusTransactionsRow.MANAGER_RES_UID);
			byte[] array = (statusTransactionsRow.IsASSN_CHANGE_DATANull() ? null : statusTransactionsRow.ASSN_CHANGE_DATA);
			byte[] array2 = (statusTransactionsRow.IsTASK_CHANGE_DATANull() ? null : statusTransactionsRow.TASK_CHANGE_DATA);
			StatusUpdateType statusUpdateType = (StatusUpdateType)System.Convert.ToInt32(statusTransactionsRow.ASSN_TRANS_TYPE_ENUM);
			if (statusUpdateType == StatusUpdateType.DeleteTask || statusUpdateType == StatusUpdateType.DeleteAssignment)
			{
				statusApprovalApplyInfo = new StatusApprovalApplyInfo(statusTransactionsRow.ASSN_TRANS_UID, statusUpdateType, aSSN_UID, tASK_UID, sUBMITTER_RES_UID, managerID, null, null);
			}
			else
			{
				ChangeLog assignmentChangeLog = null;
				if (array != null)
				{
					assignmentChangeLog = ChangeLog.FromBytes(new ByteArray(array));
				}
				ChangeLog taskChangeLog = null;
				if (array2 != null)
				{
					taskChangeLog = ChangeLog.FromBytes(new ByteArray(array2));
				}
				if (statusUpdateType == StatusUpdateType.Delegate || statusUpdateType == StatusUpdateType.TeamDelegate)
				{
					Guid delegateeID = ((!statusTransactionsRow.IsDELEGATEE_RES_UIDNull()) ? statusTransactionsRow.DELEGATEE_RES_UID : sUBMITTER_RES_UID);
					DateTime delegateStart = ((!statusTransactionsRow.IsASSN_TRANS_DELEGATE_DATENull()) ? statusTransactionsRow.ASSN_TRANS_DELEGATE_DATE : WinConst.s_min_date);
					statusApprovalApplyInfo = new StatusApprovalApplyInfo(statusTransactionsRow.ASSN_TRANS_UID, statusUpdateType, aSSN_UID, tASK_UID, sUBMITTER_RES_UID, managerID, delegateeID, delegateStart, assignmentChangeLog, taskChangeLog);
					if (statusTransactionsRow.IsDELEGATEE_RES_UIDNull() || statusTransactionsRow.IsASSN_TRANS_DELEGATE_DATENull())
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
						{
							_context.Error.SendTraceTag(947153763u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Delegation data missing for assignment: {0}, task: {1}, transaction: {2}", aSSN_UID, tASK_UID, statusTransactionsRow.ASSN_TRANS_UID);
						}
						_context.Error.AddGeneralErrorTag(946106737u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidUpdateData);
					}
				}
				else
				{
					statusApprovalApplyInfo = new StatusApprovalApplyInfo(statusTransactionsRow.ASSN_TRANS_UID, statusUpdateType, aSSN_UID, tASK_UID, sUBMITTER_RES_UID, managerID, assignmentChangeLog, taskChangeLog);
				}
			}
			ULS.ShipAssertTag(926365558u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalApplyInfo != null);
			if (enforceApprovalType)
			{
				switch (statusApprovalType)
				{
				case TaskManagement.StatusApprovalType.Accepted:
					break;
				case TaskManagement.StatusApprovalType.Rejected:
					list2.Add(statusApprovalApplyInfo);
					continue;
				default:
					continue;
				}
			}
			list.Add(statusApprovalApplyInfo);
		}
		result.Accepted = list.ToArray();
		result.Rejected = list2.ToArray();
	}

	private void ReadNodeConsistencyData(StatusApprovalMessage message, Guid[] updateIds)
	{
		ULS.ShipAssertTag(926365559u, ULSCat.msoulscat_PS_ProjectStatus, _data != null);
		ULS.ShipAssertTag(926365560u, ULSCat.msoulscat_PS_ProjectStatus, _dataAccess != null);
		bool success;
		ProjDataAll allProjectData = _dataAccess.GetAllProjectData(message.ProjectID, _taskCustomFieldID.ToArray(), _context.LCID, _enableUpdate, out success);
		if (!success)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153764u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "GetAllProjectData failed in ReadNodeConsistencyData for project: {0}", message.ProjectID);
			}
			_context.Error.AddGeneralErrorTag(946106739u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.GeneralInvalidColumnValue);
		}
		_data.Fill(allProjectData, includeDummyNodes: false);
		if (_readBaselines)
		{
			_dataAccess.GetBaselinesForAllTasks(message.ProjectID);
		}
		StatusingSettingsDataSet statusingSettingsDataSet = new Admin(_context).ReadStatusingSettings();
		if (statusingSettingsDataSet.StatusingSettings.Count > 0)
		{
			StatusingSettingsDataSet.StatusingSettingsRow statusingSettingsRow = statusingSettingsDataSet.StatusingSettings[0];
			_data.ProtectedActuals = statusingSettingsRow.WADMIN_PROTECT_ACTUALS > 0;
			_data.DefaultTrackingMode = (statusingSettingsRow.IsWADMIN_DEFAULT_TRACKING_METHODNull() ? 2 : System.Convert.ToInt32(statusingSettingsRow.WADMIN_DEFAULT_TRACKING_METHOD));
		}
	}

	private int HandleNotesChange(Guid assnUid, Guid resUid, Guid taskUid, List<StatusApprovalTaskNote> rebuildNotes, string note)
	{
		if (note == null)
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium))
			{
				_context.Error.SendTraceTag(1635279414u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "HandleNotesChange failed due to null note for assignment: {0}", assnUid);
			}
			return 134217733;
		}
		rebuildNotes.Add(new StatusApprovalTaskNote(resUid, taskUid, note));
		return 0;
	}

	private StatusApprovalMessageHandlerResult ProcessCore(StatusApprovalApplyResult result, string sessionIdToken, StatusTransactionState expectedState)
	{
		StatusApprovalMessageHandlerResult result2 = StatusApprovalMessageHandlerResult.Success;
		StatusApprovalMessage message = result.Message;
		ServerEventManager serverEventManager = (_enableEvents ? ServerEventManager.GetServerEventManager(_context) : null);
		_context.Error.SendTraceTag(947153767u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.Medium, "Starting core processing for status updates for project: {0}", result.Message.ProjectID);
		ULS.ShipAssertTag(926365793u, ULSCat.msoulscat_PS_ProjectStatus, message != null);
		Guid[] array = new Guid[message.Accepted.Length + message.Rejected.Length];
		message.Accepted.CopyTo(array, 0);
		message.Rejected.CopyTo(array, message.Accepted.Length);
		Guid[] array2 = new Guid[message.Accepted.Length];
		message.Accepted.CopyTo(array2, 0);
		StatusTransactionDataSet statusTransactionDataSet = ReadTransactionsForApply(_context, array, expectedState);
		CreateApplyInfo(message, statusTransactionDataSet, expectedState == StatusTransactionState.InProcess, result);
		ULS.ShipAssertTag(926365794u, ULSCat.msoulscat_PS_ProjectStatus, result.Accepted != null && result.Rejected != null);
		if (_enableEvents && (result.Accepted.Length > 0 || result.Rejected.Length > 0))
		{
			StatusingPreApplyEventArgs e = new StatusingPreApplyEventArgs(message.ProjectID, message.Accepted.Items, message.Rejected.Items);
			e = serverEventManager.Statusing.FireApplying(_context, e);
			if (e != null && e.Cancel)
			{
				_context.Error.SendTraceTag(947153768u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "status updates for project: {0} cancelled by event handler", result.Message.ProjectID);
				return StatusApprovalMessageHandlerResult.CanceledByEventHandler;
			}
		}
		if (result.Accepted.Length > 0)
		{
			if (!_context.Security.RunWithElevatedProjectServerPermissions(delegate
			{
				bool flag = string.IsNullOrEmpty(sessionIdToken);
				int num2 = 0;
				while (true)
				{
					try
					{
						if (flag)
						{
							sessionIdToken = string.Empty;
						}
						return ApplyStatusUpdatesWithPCS(result, ref sessionIdToken, message);
					}
					catch (Exception exception)
					{
						if (!flag)
						{
							throw;
						}
						switch (++num2)
						{
						case 1:
							_context.Error.SendExceptionTag(17039508u, ULSCat.msoulscat_PS_ProjectStatus, exception, "1st status update failure");
							Thread.Sleep(200);
							break;
						case 2:
							_context.Error.SendExceptionTag(17039509u, ULSCat.msoulscat_PS_ProjectStatus, exception, "2nd status update failure");
							Thread.Sleep(800);
							break;
						case 3:
							_context.Error.SendExceptionTag(17039510u, ULSCat.msoulscat_PS_ProjectStatus, exception, "3rd status update failure");
							Thread.Sleep(3000);
							break;
						default:
							_context.Error.SendExceptionTag(17039511u, ULSCat.msoulscat_PS_ProjectStatus, exception, "4th status update failure");
							throw;
						}
					}
				}
			}))
			{
				PSErrorInfo[] allErrors;
				if (!KillSwitch.HandleSaveFailuresFromApplyStatusUpdatesWithPCSKillSwitch_IsActivated && _context.Error.HasErrors && (allErrors = _context.Error.GetAllErrors()).Length > 0)
				{
					ULS.SendTraceTag(36442129u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "ApplyStatusUpdatesWithPCS encountered {0} errors: {1}", allErrors.Length, string.Join(", ", allErrors.Select((PSErrorInfo info) => info.ErrId)));
					PSErrorID errId = allErrors[0].ErrId;
					if (errId == PSErrorID.GeneralSecurityAccessDenied)
					{
						return StatusApprovalMessageHandlerResult.InternalError;
					}
				}
				return StatusApprovalMessageHandlerResult.PcsLoadFailure;
			}
			for (int num = 0; num < result.Accepted.Length; num++)
			{
				if (result.Accepted[num].Status == StatusApprovalErrorStatus.Undefined)
				{
					result.Accepted[num].Status = StatusApprovalErrorStatus.Applied;
				}
			}
		}
		if (result.Rejected.Length > 0)
		{
			try
			{
				_context.Dal.BeginTransaction();
				ProcessRejectedUpdates(message.ProjectID, result.Rejected, statusTransactionDataSet);
				_context.Dal.CommitTransaction();
			}
			catch (Exception ex)
			{
				try
				{
					_context.Error.SendTraceTag(959543396u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Exception when processing rejected status updates for project: {0}, {1}", result.Message.ProjectID, ex);
					_context.Dal.RollbackTransaction();
				}
				catch (Exception ex2)
				{
					_context.Error.SendTraceTag(959543397u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Exception when rolling back transaction while processing rejected status updates for project: {0}, {1}", result.Message.ProjectID, ex2);
				}
				throw;
			}
		}
		if (_enableNotifications)
		{
			SendNotifications(result, statusTransactionDataSet);
		}
		if (_enableEvents && (result.Accepted.Length > 0 || result.Rejected.Length > 0))
		{
			ULS.ShipAssertTag(926365795u, ULSCat.msoulscat_PS_ProjectStatus, message.ProjectID != Guid.Empty, "Invalid project ID for post apply message.");
			StatusingPostApplyEventArgs e2 = new StatusingPostApplyEventArgs(message.ProjectID, message.Accepted.Items, message.Rejected.Items);
			serverEventManager.Statusing.FireApplied(_context, e2);
		}
		return result2;
	}

	private bool ApplyStatusUpdatesWithPCS(StatusApprovalApplyResult result, ref string sessionIdToken, StatusApprovalMessage message)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		using CalcServiceProxy calcServiceProxy = CalcServiceProxy.GetInstance(_context, sessionIdToken);
		bool flag = true;
		EngineSessionState sessionState = (_enableUpdate ? EngineSessionState.WriteLocked : EngineSessionState.Initialized);
		if (string.IsNullOrEmpty(sessionIdToken))
		{
			sessionIdToken = OpenNewPCSSessionWithElevatedProjectServerPermissions(message.ProjectID, calcServiceProxy, ref sessionState);
			flag = false;
			if (string.IsNullOrEmpty(sessionIdToken))
			{
				return false;
			}
		}
		else
		{
			sessionState |= EngineSessionState.OpenedProject;
		}
		SPMonitoredScope val = new SPMonitoredScope("Status Approvals - Processing Updates");
		try
		{
			try
			{
				ProcessAcceptedUpdatesWithPCS(calcServiceProxy, message.ProjectID, sessionIdToken, result);
				if (_enableUpdate)
				{
					calcServiceProxy.SaveProject(sessionIdToken, PSUtility.NewSequentialUid(), PSUtility.NewSequentialUid(), saveSync: true, ref sessionState);
					if (!KillSwitch.HandleSaveFailuresFromApplyStatusUpdatesWithPCSKillSwitch_IsActivated && _context.Error.HasErrors)
					{
						for (int i = 0; i < result.Accepted.Length; i++)
						{
							result.Accepted[i].Status = StatusApprovalErrorStatus.InternalError;
						}
						return false;
					}
				}
			}
			catch
			{
				for (int j = 0; j < result.Accepted.Length; j++)
				{
					result.Accepted[j].Status = StatusApprovalErrorStatus.InternalError;
				}
				throw;
			}
			finally
			{
				if (!flag)
				{
					calcServiceProxy.CloseProject(sessionIdToken, message.ProjectID, ref sessionState);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return true;
	}

	private string OpenNewPCSSessionWithElevatedProjectServerPermissions(Guid projectId, CalcServiceProxy calcServiceProxy, ref EngineSessionState sessionState)
	{
		string sessionIdToken = null;
		EngineSessionState state = sessionState;
		_context.Security.RunWithElevatedProjectServerPermissions(delegate
		{
			if (calcServiceProxy.GetProjectActiveSession(projectId) != null)
			{
				calcServiceProxy.ForceCloseProjectActiveSession(projectId);
			}
			sessionIdToken = calcServiceProxy.OpenProjectForUpdate(projectId, ref state, EngineSessionType.StatusApprovalsOrPreview);
		});
		sessionState = state;
		return sessionIdToken;
	}

	private void AddModificationsForEntities(ModificationData modifications, Dictionary<int, IEnumerable<Guid>> entitiesChangedInNC)
	{
		if (modifications == null)
		{
			return;
		}
		if (entitiesChangedInNC.ContainsKey(3))
		{
			entitiesChangedInNC[3].Apply(delegate(Guid assn)
			{
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Expected O, but got Unknown
				if (((SchedulingEngineData)_data).Assignments[assn] != null)
				{
					modifications.Assignments.Add(new Modification(assn, (ChangeState)1, 4611686018427387903L));
				}
			});
		}
		if (!entitiesChangedInNC.ContainsKey(1))
		{
			return;
		}
		entitiesChangedInNC[1].Apply(delegate(Guid task)
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Expected O, but got Unknown
			if (((SchedulingEngineData)_data).Tasks[task] != null)
			{
				modifications.Tasks.Add(new Modification(task, (ChangeState)1, 4611686018427387903L, 4611686018427387903L));
			}
		});
	}

	private void ProcessingComplete(StatusApprovalApplyResult result, StatusApprovalMessageHandlerResult status)
	{
		StatusApprovalMessage message = result.Message;
		ULS.ShipAssertTag(926365796u, ULSCat.msoulscat_PS_ProjectStatus, message != null, "ProcessingComplete was called without setting StatusApprovalMessage.");
		DAL dal = _context.Dal;
		if (!_enableUpdate || message.Accepted.Length + message.Rejected.Length <= 0 || result == null || status == StatusApprovalMessageHandlerResult.PcsLoadFailure)
		{
			return;
		}
		if (result.Accepted != null && result.Rejected != null)
		{
			StatusApprovalApplyInfo[] array = new StatusApprovalApplyInfo[result.Accepted.Length + result.Rejected.Length];
			result.Accepted.CopyTo(array, 0);
			result.Rejected.CopyTo(array, result.Accepted.Length);
			for (int i = 0; i < array.Length; i++)
			{
				switch (status)
				{
				case StatusApprovalMessageHandlerResult.InternalError:
					array[i].Status = StatusApprovalErrorStatus.InternalError;
					break;
				case StatusApprovalMessageHandlerResult.SchedulingError:
					array[i].Status = StatusApprovalErrorStatus.SchedulingError;
					break;
				}
			}
		}
		List<Guid>[] array2 = result.GroupByStatus();
		ULS.ShipAssertTag(926365797u, ULSCat.msoulscat_PS_ProjectStatus, array2 != null);
		if (array2 == null)
		{
			return;
		}
		for (short num = 0; num < System.Convert.ToInt16(array2.Length); num++)
		{
			if (array2[num] != null && array2[num].Count > 0)
			{
				short assnTransStateEnum = 3;
				if (num > 0 && num < 10)
				{
					assnTransStateEnum = 4;
				}
				int num2 = 0;
				num2 = dal.Operational.Statusing.StatusApprovalSetApplied(array2[num].ToSet(), num, assnTransStateEnum, ULS.CorrelationGetVisibleID());
				CheckSqlResult(num2 >= array2[num].Count);
			}
		}
	}

	private void ProcessRejectedUpdates(Guid projectID, StatusApprovalApplyInfo[] rejectInfo, StatusTransactionDataSet transactions)
	{
		//IL_045f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Expected O, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected O, but got Unknown
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Expected O, but got Unknown
		if (!_enableUpdate)
		{
			for (int i = 0; i < rejectInfo.Length; i++)
			{
				rejectInfo[i].Status = StatusApprovalErrorStatus.Applied;
			}
			return;
		}
		bool flag = true;
		bool flag2 = false;
		Guid[] array = new Guid[rejectInfo.Length];
		Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>(rejectInfo.Length);
		int j;
		for (j = 0; j < rejectInfo.Length; j++)
		{
			ref Guid reference = ref array[j];
			reference = rejectInfo[j].AssignmentID;
			dictionary[array[j]] = j;
			rejectInfo[j].Status = ((rejectInfo[j].Type == StatusUpdateType.Update) ? StatusApprovalErrorStatus.InternalError : StatusApprovalErrorStatus.Applied);
			if (transactions.StatusTransactions.OfType<StatusTransactionDataSet.StatusTransactionsRow>().Any((StatusTransactionDataSet.StatusTransactionsRow row) => row.ASSN_UID == rejectInfo[j].AssignmentID && row.ASSN_TRANS_ACTION_ENUM == 1))
			{
				rejectInfo[j].Status = StatusApprovalErrorStatus.Applied;
			}
			if (rejectInfo[j].Type == StatusUpdateType.Delegate)
			{
				flag2 = true;
			}
		}
		if (flag2)
		{
			DalDataAccess readAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
			DalDataAccess dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
			dalDataAccess.UseSavedStore = true;
			ISvrEdit svrEdit = new Microsoft.Office.Project.SvrDataEdit.SvrDataEdit(dalDataAccess);
			ISvrDocEdit doc = svrEdit.InitSvrEditForDoc(projectID);
			ProcessRejectedDelegations(projectID, rejectInfo, readAccess, dalDataAccess, doc);
		}
		StatusTransactionState[] array2 = new StatusTransactionState[2]
		{
			StatusTransactionState.Saved,
			StatusTransactionState.Submitted
		};
		for (int num = 0; num < array2.Length; num++)
		{
			StatusTransactionDataSet statusTransactionDataSet = ReadTransactions(_context, array, array2[num]);
			if (statusTransactionDataSet == null || statusTransactionDataSet.Tables.Count <= 0)
			{
				continue;
			}
			for (int num2 = 0; num2 < statusTransactionDataSet.StatusTransactions.Count; num2++)
			{
				StatusTransactionDataSet.StatusTransactionsRow statusTransactionsRow = statusTransactionDataSet.StatusTransactions[num2];
				Guid aSSN_UID = statusTransactionsRow.ASSN_UID;
				StatusUpdateType aSSN_TRANS_TYPE_ENUM = (StatusUpdateType)statusTransactionsRow.ASSN_TRANS_TYPE_ENUM;
				if (UsesChangeLog(aSSN_TRANS_TYPE_ENUM))
				{
					if (!dictionary.ContainsKey(aSSN_UID))
					{
						if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
						{
							_context.Error.SendTraceTag(947153769u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Rejections does not contain update {0} for project {1}", aSSN_UID, projectID);
						}
						_context.Error.AddGeneralErrorTag(946106745u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingInvalidTransaction);
						continue;
					}
					StatusApprovalApplyInfo statusApprovalApplyInfo = rejectInfo[dictionary[aSSN_UID]];
					byte[] array3 = (statusTransactionsRow.IsASSN_CHANGE_DATANull() ? null : statusTransactionsRow.ASSN_CHANGE_DATA);
					if (array3 != null)
					{
						ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray(array3));
						ULS.ShipAssertTag(926365799u, ULSCat.msoulscat_PS_ProjectStatus, changeLog != null);
						ChangeLog changeLog2 = statusApprovalApplyInfo.AssignmentChangeLog;
						if (changeLog2 == null)
						{
							changeLog2 = changeLog;
						}
						else
						{
							changeLog2.Add(changeLog);
						}
						array3 = (statusTransactionsRow.ASSN_CHANGE_DATA = changeLog2.ToBytes().Data);
					}
					byte[] array4 = (statusTransactionsRow.IsTASK_CHANGE_DATANull() ? null : statusTransactionsRow.TASK_CHANGE_DATA);
					if (array4 != null)
					{
						ChangeLog changeLog3 = ChangeLog.FromBytes(new ByteArray(array4));
						ULS.ShipAssertTag(926365800u, ULSCat.msoulscat_PS_ProjectStatus, changeLog3 != null);
						ChangeLog changeLog4 = statusApprovalApplyInfo.TaskChangeLog;
						if (changeLog4 == null)
						{
							changeLog4 = changeLog3;
						}
						else
						{
							changeLog4.Add(changeLog3);
						}
						array4 = (statusTransactionsRow.TASK_CHANGE_DATA = changeLog4.ToBytes().Data);
					}
					int num3 = _context.Dal.Operational.Statusing.UpdateTransaction(aSSN_UID, (short)array2[num], array3, array4);
					flag = flag && num3 == 1;
					if (array2[num] == StatusTransactionState.Saved)
					{
						statusApprovalApplyInfo.Status = StatusApprovalErrorStatus.Applied;
					}
				}
				else
				{
					if (!dictionary.ContainsKey(aSSN_UID) || (StatusUpdateType.CreateAssignment != rejectInfo[dictionary[aSSN_UID]].Type && StatusUpdateType.CreateTask != rejectInfo[dictionary[aSSN_UID]].Type) || statusTransactionsRow.IsASSN_CHANGE_DATANull() || (StatusUpdateType.Delegate != aSSN_TRANS_TYPE_ENUM && StatusUpdateType.TeamDelegate != aSSN_TRANS_TYPE_ENUM))
					{
						continue;
					}
					ChangeLog changeLog5 = ChangeLog.FromBytes(new ByteArray(statusTransactionsRow.ASSN_CHANGE_DATA));
					if (changeLog5 != null && changeLog5.DelegationID != null)
					{
						for (int num4 = 0; num4 < changeLog5.DelegationID.Length; num4++)
						{
							_context.Dal.Operational.Statusing.DeleteSavedAssignment(projectID, changeLog5.DelegationID[num4]);
						}
					}
				}
			}
		}
		if (!(flag & RecreateSavedTransactionsForRejected(_context, projectID, rejectInfo)))
		{
			if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
			{
				_context.Error.SendTraceTag(947153770u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Rejections processing failed for project {0}", projectID);
			}
			_context.Error.AddGeneralErrorTag(946106928u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingApprovalUpdateFailed);
		}
	}

	private void ProcessRejectedDelegations(Guid projectID, StatusApprovalApplyInfo[] rejectInfo, DalDataAccess readAccess, DalDataAccess writeAccess, ISvrDocEdit doc)
	{
		ULS.ShipAssertTag(926365801u, ULSCat.msoulscat_PS_ProjectStatus, _enableUpdate, "DB update must be enabled when rejecting delegations.");
		for (int i = 0; i < rejectInfo.Length; i++)
		{
			if (rejectInfo[i].Type != StatusUpdateType.Delegate)
			{
				continue;
			}
			string text = string.Empty;
			if (rejectInfo[i].AssignmentChangeLog != null)
			{
				Guid[] delegationID = rejectInfo[i].AssignmentChangeLog.DelegationID;
				if (delegationID != null && delegationID.Length > 0)
				{
					text = PSDBUtility.GuidArrayToCommaDelimitedString(delegationID);
					StatusApprovalApplyInfo[] array = RejectDependentDelegations(text);
					if (array != null)
					{
						ProcessRejectedDelegations(projectID, array, readAccess, writeAccess, doc);
					}
				}
			}
			_context.Dal.Operational.Statusing.RejectDelegation(rejectInfo[i].TransactionID, text);
			IAssnData dataForAssignment = readAccess.GetDataForAssignment(projectID, rejectInfo[i].AssignmentID);
			if (dataForAssignment != null)
			{
				doc.SetDataForAssignment(dataForAssignment.assnGuid, dataForAssignment);
				ITaskData dataForTask = readAccess.GetDataForTask(projectID, dataForAssignment.taskGuid);
				if (dataForTask != null)
				{
					doc.SetDataForTask(dataForTask.taskGuid, dataForTask);
				}
				StatusTransactionDataSet toApply = _context.Dal.Operational.Statusing.ReadUnpublishedTransactionsForAssignment(rejectInfo[i].AssignmentID);
				writeAccess.AddOrRemoveAssignmentToTask(projectID, dataForAssignment.assnGuid, dataForTask.taskGuid, addAssn: true);
				ReapplyTransactions(projectID, dataForAssignment, writeAccess, doc, toApply, rejectInfo[i].TaskID, rejectInfo[i]);
			}
		}
	}

	private bool ReapplyTransactions(Guid projectGuid, IAssnData assignment, DalDataAccess writeAccess, ISvrDocEdit doc, StatusTransactionDataSet toApply, Guid taskID, StatusApprovalApplyInfo rejectInfo)
	{
		ULS.ShipAssertTag(926365802u, ULSCat.msoulscat_PS_ProjectStatus, toApply != null);
		bool flag = false;
		bool flag2 = true;
		bool flag3 = true;
		ITaskData dataForTask = doc.GetDataForTask(assignment.taskGuid);
		Guid savedTaskGuid = taskID;
		for (int i = 0; i < toApply.StatusTransactions.Count; i++)
		{
			StatusTransactionDataSet.StatusTransactionsRow statusTransactionsRow = toApply.StatusTransactions[i];
			StatusTransactionState aSSN_TRANS_STATE_ENUM = (StatusTransactionState)statusTransactionsRow.ASSN_TRANS_STATE_ENUM;
			if (StatusTransactionState.Submitted == aSSN_TRANS_STATE_ENUM)
			{
				flag = true;
			}
			else if (aSSN_TRANS_STATE_ENUM == StatusTransactionState.Saved)
			{
				flag2 = true;
			}
			if (flag && aSSN_TRANS_STATE_ENUM == StatusTransactionState.Saved)
			{
				flag = false;
				doc.GetDataForAssignment(assignment.assnGuid, assignment);
				assignment.fIsNew = false;
				assignment.taskGuid = savedTaskGuid;
				writeAccess.UpdateAssignment(assignment);
				if (dataForTask != null)
				{
					doc.GetDataForTask(dataForTask.taskGuid, dataForTask);
					dataForTask.fNewTask = false;
					dataForTask.taskGuid = savedTaskGuid;
					_context.Dal.Operational.Statusing.StatusApprovalCreateSavedTask(dataForTask.taskGuid, projectGuid);
					writeAccess.UpdateSavedTask(dataForTask, projectGuid, _context.ResId, null);
				}
				_context.Dal.Operational.Statusing.RestoreSubmittedAssignment(assignment.assnGuid);
				flag2 = false;
			}
			if (UsesChangeLog((StatusUpdateType)statusTransactionsRow.ASSN_TRANS_TYPE_ENUM))
			{
				flag3 &= ReapplyTransactions(doc, statusTransactionsRow, assignment.assnGuid, taskID, ref savedTaskGuid);
			}
			else if (statusTransactionsRow.ASSN_TRANS_TYPE_ENUM != 7)
			{
				_ = statusTransactionsRow.ASSN_TRANS_TYPE_ENUM;
				_ = 6;
			}
		}
		if (flag2)
		{
			doc.GetDataForAssignment(assignment.assnGuid, assignment);
			assignment.fIsNew = false;
			assignment.taskGuid = savedTaskGuid;
			writeAccess.UpdateAssignment(assignment);
			if (dataForTask != null)
			{
				doc.GetDataForTask(dataForTask.taskGuid, dataForTask);
				dataForTask.fNewTask = false;
				dataForTask.taskGuid = savedTaskGuid;
				_context.Dal.Operational.Statusing.StatusApprovalCreateSavedTask(dataForTask.taskGuid, projectGuid);
				writeAccess.UpdateSavedTask(dataForTask, projectGuid, _context.ResId, null);
			}
		}
		return flag3;
	}

	private static bool ReapplyTransactions(ISvrDocEdit doc, StatusTransactionDataSet.StatusTransactionsRow toApplyRow, Guid assignmentID, Guid taskID, ref Guid savedTaskGuid)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		byte[] array = (toApplyRow.IsASSN_CHANGE_DATANull() ? null : toApplyRow.ASSN_CHANGE_DATA);
		byte[] array2 = (toApplyRow.IsTASK_CHANGE_DATANull() ? null : toApplyRow.TASK_CHANGE_DATA);
		ChangeLog changeLog = null;
		if (array != null)
		{
			changeLog = ChangeLog.FromBytes(new ByteArray(array));
		}
		ChangeLog changeLog2 = null;
		if (array2 != null)
		{
			changeLog2 = ChangeLog.FromBytes(new ByteArray(array2));
		}
		ChangeLogApplyResult changeLogApplyResult = new ChangeLogApplyResult(0, 0);
		if (changeLog2 != null && (changeLog2.Flags & 1) != 0)
		{
			if (changeLog2 != null)
			{
				changeLogApplyResult = doc.Apply(1, taskID, changeLog2);
			}
			if (changeLog != null)
			{
				changeLogApplyResult = doc.Apply(3, assignmentID, changeLog);
			}
		}
		else
		{
			if (changeLog != null)
			{
				changeLogApplyResult = doc.Apply(3, assignmentID, changeLog);
			}
			if (changeLog2 != null)
			{
				changeLogApplyResult = doc.Apply(1, taskID, changeLog2);
			}
		}
		if (!Guid.Empty.Equals(toApplyRow.TASK_UID))
		{
			savedTaskGuid = toApplyRow.TASK_UID;
		}
		return changeLogApplyResult.Result == 0;
	}

	private StatusApprovalApplyInfo[] RejectDependentDelegations(string newAssignmentList)
	{
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		bool flag = false;
		StatusApprovalApplyInfo[] array = null;
		if (newAssignmentList != null)
		{
			StatusTransactionDataSet statusTransactionDataSet = _context.Dal.Operational.Statusing.ReadTransactionsForDelegationReject(newAssignmentList);
			if (statusTransactionDataSet != null && statusTransactionDataSet.StatusTransactions.Count > 0)
			{
				array = new StatusApprovalApplyInfo[statusTransactionDataSet.StatusTransactions.Count];
				for (int i = 0; i < statusTransactionDataSet.StatusTransactions.Count; i++)
				{
					StatusTransactionDataSet.StatusTransactionsRow statusTransactionsRow = statusTransactionDataSet.StatusTransactions[i];
					Guid aSSN_UID = statusTransactionsRow.ASSN_UID;
					Guid tASK_UID = statusTransactionsRow.TASK_UID;
					Guid sUBMITTER_RES_UID = statusTransactionsRow.SUBMITTER_RES_UID;
					Guid managerID = (statusTransactionsRow.IsMANAGER_RES_UIDNull() ? Guid.Empty : statusTransactionsRow.MANAGER_RES_UID);
					byte[] array2 = (statusTransactionsRow.IsASSN_CHANGE_DATANull() ? null : statusTransactionsRow.ASSN_CHANGE_DATA);
					byte[] array3 = (statusTransactionsRow.IsTASK_CHANGE_DATANull() ? null : statusTransactionsRow.TASK_CHANGE_DATA);
					ChangeLog assignmentChangeLog = null;
					if (array2 != null)
					{
						assignmentChangeLog = ChangeLog.FromBytes(new ByteArray(array2));
					}
					ChangeLog taskChangeLog = null;
					if (array3 != null)
					{
						taskChangeLog = ChangeLog.FromBytes(new ByteArray(array3));
					}
					StatusUpdateType statusUpdateType = (StatusUpdateType)System.Convert.ToInt32(statusTransactionsRow.ASSN_TRANS_TYPE_ENUM);
					if (statusUpdateType == StatusUpdateType.Delegate || statusUpdateType == StatusUpdateType.TeamDelegate)
					{
						flag = true;
						Guid dELEGATEE_RES_UID = statusTransactionsRow.DELEGATEE_RES_UID;
						array[i] = new StatusApprovalApplyInfo(statusTransactionsRow.ASSN_TRANS_UID, statusUpdateType, aSSN_UID, tASK_UID, sUBMITTER_RES_UID, managerID, dELEGATEE_RES_UID, statusTransactionsRow.ASSN_TRANS_DELEGATE_DATE, assignmentChangeLog, taskChangeLog);
					}
					else
					{
						array[i] = new StatusApprovalApplyInfo(statusTransactionsRow.ASSN_TRANS_UID, statusUpdateType, aSSN_UID, tASK_UID, sUBMITTER_RES_UID, managerID, assignmentChangeLog, taskChangeLog);
					}
				}
			}
		}
		if (!flag)
		{
			return null;
		}
		return array;
	}

	private void RebuildTaskNotes(CalcServiceProxy calcServiceProxy, Guid projectID, string sessionToken, List<StatusApprovalTaskNote> rebuildNotes)
	{
		if (rebuildNotes.Count == 0)
		{
			return;
		}
		Dictionary<Guid, string> resourceNames = BuildResourceNames(rebuildNotes.Select((StatusApprovalTaskNote it) => it.ResUID).ToSet());
		foreach (StatusApprovalTaskNote rebuildNote in rebuildNotes)
		{
			AddSubmitNotesToTaskNotes(calcServiceProxy, projectID, sessionToken, rebuildNote, resourceNames);
		}
	}

	private Dictionary<Guid, string> BuildResourceNames(ISet<Guid> resUids)
	{
		ResourceDataSet resourceDataSet = _context.Dal.Resource.ReadMinimalDataByUIDList(string.Join(",", resUids));
		return resourceDataSet.Resources.Rows.OfType<ResourceDataSet.ResourcesRow>().ToDictionary((ResourceDataSet.ResourcesRow row) => row.RES_UID, (ResourceDataSet.ResourcesRow row) => row.RES_NAME);
	}

	private static void EnsureRejectWriteDalDataAccess(IPlatformContext context, ref DalDataAccess dataAccess)
	{
		if (dataAccess == null)
		{
			dataAccess = new DalDataAccess(context.Dal, DataStoreEnum.PublishedStore);
			dataAccess.UseSavedStore = true;
		}
	}

	private static void EnsureRejectReadDalDataAccess(IPlatformContext context, ref DalDataAccess dataAccess)
	{
		if (dataAccess == null)
		{
			dataAccess = new DalDataAccess(context.Dal, DataStoreEnum.PublishedStore);
			dataAccess.UseSavedStore = true;
		}
	}

	private static bool RecreateSavedTransactionsForRejected(IPlatformContext context, Guid projectID, StatusApprovalApplyInfo[] rejectInfo)
	{
		DalDataAccess dataAccess = null;
		DalDataAccess dataAccess2 = null;
		bool result = true;
		for (int i = 0; i < rejectInfo.Length; i++)
		{
			StatusApprovalApplyInfo statusApprovalApplyInfo = rejectInfo[i];
			if (statusApprovalApplyInfo.Status == StatusApprovalErrorStatus.InternalError)
			{
				EnsureRejectWriteDalDataAccess(context, ref dataAccess);
				EnsureRejectReadDalDataAccess(context, ref dataAccess2);
				IAssnData dataForAssignment = dataAccess2.GetDataForAssignment(projectID, statusApprovalApplyInfo.AssignmentID);
				if (dataForAssignment != null)
				{
					int num = dataAccess.UpdateSavedAssignment(dataForAssignment, projectID, statusApprovalApplyInfo.AssignmentChangeLog);
					ITaskData dataForTask = dataAccess2.GetDataForTask(projectID, dataForAssignment.taskGuid);
					if (num >= 0 && dataForTask != null)
					{
						num = dataAccess.UpdateSavedTask(dataForTask, projectID, statusApprovalApplyInfo.SubmitterID, statusApprovalApplyInfo.TaskChangeLog);
						if (num >= 0)
						{
							statusApprovalApplyInfo.Status = StatusApprovalErrorStatus.Applied;
						}
					}
				}
			}
			if ((rejectInfo[i].Type == StatusUpdateType.Delegate || rejectInfo[i].Type == StatusUpdateType.TeamDelegate) && rejectInfo[i].AssignmentChangeLog != null)
			{
				Guid[] delegationID = rejectInfo[i].AssignmentChangeLog.DelegationID;
			}
			if (statusApprovalApplyInfo.Status == StatusApprovalErrorStatus.InternalError)
			{
				result = false;
			}
		}
		return result;
	}

	private void RemoveExtraTransactions(Guid projectID, StatusTransactionDataSet updates)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		bool flag = false;
		DalDataAccess dalDataAccess = null;
		ULS.ShipAssertTag(926365803u, ULSCat.msoulscat_PS_ProjectStatus, updates != null);
		for (int i = 0; i < updates.StatusTransactions.Count; i++)
		{
			StatusTransactionDataSet.StatusTransactionsRow statusTransactionsRow = updates.StatusTransactions[i];
			if (statusTransactionsRow.ASSN_TRANS_TYPE_ENUM != 2 && statusTransactionsRow.ASSN_TRANS_TYPE_ENUM != 4)
			{
				continue;
			}
			bool flag2 = false;
			if (dalDataAccess == null)
			{
				dalDataAccess = new DalDataAccess(_context.Dal, DataStoreEnum.PublishedStore);
			}
			byte[] array = (statusTransactionsRow.IsTASK_CHANGE_DATANull() ? null : statusTransactionsRow.TASK_CHANGE_DATA);
			if (array != null)
			{
				ChangeLog changeLog = ChangeLog.FromBytes(new ByteArray(array));
				if (statusTransactionsRow.ASSN_TRANS_TYPE_ENUM == 4)
				{
					if (changeLog.Guid != Guid.Empty)
					{
						ITaskData dataForTask = dalDataAccess.GetDataForTask(projectID, changeLog.Guid);
						if (dataForTask != null)
						{
							flag2 = true;
						}
					}
				}
				else if (array != null)
				{
					Guid parentID = GetParentID(changeLog);
					if (parentID != Guid.Empty)
					{
						ITaskData dataForTask2 = dalDataAccess.GetDataForTask(projectID, parentID);
						if (dataForTask2 != null)
						{
							flag2 = true;
						}
					}
				}
			}
			if (!flag2)
			{
				statusTransactionsRow.Delete();
				flag = true;
			}
		}
		if (flag)
		{
			updates.AcceptChanges();
		}
	}

	private void SendNotifications(StatusApprovalApplyResult result, StatusTransactionDataSet updates)
	{
		StatusApprovalMessage message = result.Message;
		StatusApprovalDataSet statusApprovalDataSet = null;
		DAL dal = _context.Dal;
		string text = message.Accepted.ToCommaDelimitedString();
		if (message.Rejected.Length > 0)
		{
			if (message.Accepted.Length > 0)
			{
				text += ",";
			}
			text += message.Rejected.ToCommaDelimitedString();
		}
		statusApprovalDataSet = dal.Operational.Statusing.ReadStatusApprovalsNoTasksTyped(text);
		Dictionary<Guid, StatusApprovalDataSet.StatusApprovalsRow> dictionary = new Dictionary<Guid, StatusApprovalDataSet.StatusApprovalsRow>(statusApprovalDataSet.StatusApprovals.Count);
		for (int i = 0; i < statusApprovalDataSet.StatusApprovals.Count; i++)
		{
			dictionary[statusApprovalDataSet.StatusApprovals[i].ASSN_UID] = statusApprovalDataSet.StatusApprovals[i];
		}
		Dictionary<EmailTypeResourcePair, NotificationData> dictionary2 = new Dictionary<EmailTypeResourcePair, NotificationData>();
		for (int j = 0; j < updates.StatusTransactions.Count; j++)
		{
			StatusTransactionDataSet.StatusTransactionsRow statusTransactionsRow = updates.StatusTransactions[j];
			if (dictionary.ContainsKey(statusTransactionsRow.ASSN_UID))
			{
				StatusApprovalDataSet.StatusApprovalsRow statusApprovalRow = dictionary[statusTransactionsRow.ASSN_UID];
				string comment = ((statusTransactionsRow == null || statusTransactionsRow.IsASSN_TRANS_COMMENTNull()) ? string.Empty : statusTransactionsRow.ASSN_TRANS_COMMENT);
				Guid managerID = ((statusTransactionsRow == null || statusTransactionsRow.IsMANAGER_RES_UIDNull()) ? Guid.Empty : statusTransactionsRow.MANAGER_RES_UID);
				if (statusTransactionsRow.ASSN_TRANS_ACTION_ENUM == 2)
				{
					StatusUpdateType updateType = (StatusUpdateType)Enum.ToObject(typeof(StatusUpdateType), statusTransactionsRow.ASSN_TRANS_TYPE_ENUM);
					GetRejectNotification(managerID, comment, statusApprovalRow, updateType, dictionary2);
				}
			}
		}
		Notifications notifications = new Notifications(_context);
		foreach (NotificationData value in dictionary2.Values)
		{
			notifications.SendNotification(value, applySubscriptionMatching: true);
		}
	}

	private void GetRejectNotification(Guid managerID, string comment, StatusApprovalDataSet.StatusApprovalsRow statusApprovalRow, StatusUpdateType updateType, Dictionary<EmailTypeResourcePair, NotificationData> resUidEmailTypeToNotifictionList)
	{
		NotificationData value = null;
		EmailTypeResourcePair emailTypeResourcePair = null;
		string assignedResourceName = (statusApprovalRow.IsRES_NAMENull() ? string.Empty : statusApprovalRow.RES_NAME);
		string projectManagerName = (statusApprovalRow.IsRES_NAME_MANAGERNull() ? string.Empty : statusApprovalRow.RES_NAME_MANAGER);
		switch (updateType)
		{
		case StatusUpdateType.CreateTask:
			emailTypeResourcePair = new EmailTypeResourcePair(Notification.AlertEmailUidManagerRejectsNewTask, statusApprovalRow.RES_UID);
			if (!resUidEmailTypeToNotifictionList.TryGetValue(emailTypeResourcePair, out value))
			{
				value = new ManagerRejectsNewTaskNotificationData(_context, null, statusApprovalRow.PROJ_UID, statusApprovalRow.PROJ_NAME, statusApprovalRow.RES_UID, assignedResourceName, managerID, projectManagerName, comment);
				resUidEmailTypeToNotifictionList.Add(emailTypeResourcePair, value);
			}
			((ManagerRejectsNewTaskNotificationData)value).AddTask(statusApprovalRow.ASSN_UID, statusApprovalRow.TASK_UID, statusApprovalRow.TASK_NAME, statusApprovalRow.ASSN_START_DATE, statusApprovalRow.ASSN_FINISH_DATE, statusApprovalRow.ASSN_WORK / 60000.0, statusApprovalRow.ASSN_REM_WORK / 60000.0);
			break;
		case StatusUpdateType.CreateAssignment:
			emailTypeResourcePair = new EmailTypeResourcePair(Notification.AlertEmailUidManagerRejectsNewAssignment, statusApprovalRow.RES_UID);
			if (!resUidEmailTypeToNotifictionList.TryGetValue(emailTypeResourcePair, out value))
			{
				value = new ManagerRejectsNewAssignmentNotificationData(_context, null, statusApprovalRow.PROJ_UID, statusApprovalRow.PROJ_NAME, statusApprovalRow.RES_UID, assignedResourceName, managerID, projectManagerName, comment);
				resUidEmailTypeToNotifictionList.Add(emailTypeResourcePair, value);
			}
			((ManagerRejectsNewAssignmentNotificationData)value).AddAssignment(statusApprovalRow.ASSN_UID, statusApprovalRow.TASK_UID, statusApprovalRow.TASK_NAME, statusApprovalRow.ASSN_START_DATE, statusApprovalRow.ASSN_FINISH_DATE, statusApprovalRow.ASSN_WORK / 60000.0, statusApprovalRow.ASSN_REM_WORK / 60000.0);
			break;
		case StatusUpdateType.Update:
			emailTypeResourcePair = new EmailTypeResourcePair(Notification.AlertEmailUidManagerRejectsUpdateToAssignment, statusApprovalRow.RES_UID);
			if (!resUidEmailTypeToNotifictionList.TryGetValue(emailTypeResourcePair, out value))
			{
				value = new ManagerRejectsUpdateToAssignmentNotificationData(_context, null, statusApprovalRow.PROJ_UID, statusApprovalRow.PROJ_NAME, statusApprovalRow.RES_UID, assignedResourceName, managerID, projectManagerName, comment);
				resUidEmailTypeToNotifictionList.Add(emailTypeResourcePair, value);
			}
			((ManagerRejectsUpdateToAssignmentNotificationData)value).AddAssignment(statusApprovalRow.ASSN_UID, statusApprovalRow.TASK_UID, statusApprovalRow.TASK_NAME, statusApprovalRow.ASSN_START_DATE, statusApprovalRow.ASSN_FINISH_DATE, statusApprovalRow.ASSN_WORK / 60000.0, statusApprovalRow.ASSN_REM_WORK / 60000.0);
			break;
		case StatusUpdateType.Decline:
		case StatusUpdateType.Delegate:
			break;
		}
	}

	private static StatusApprovalMessage StatusApprovalMessageFromTransactions(Guid projectID, StatusTransactionDataSet updates)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < updates.StatusTransactions.Count; i++)
		{
			TaskManagement.StatusApprovalType statusApprovalType = (TaskManagement.StatusApprovalType)(byte)updates.StatusTransactions[i].ASSN_TRANS_ACTION_ENUM;
			ULS.ShipAssertTag(926365806u, ULSCat.msoulscat_PS_ProjectStatus, statusApprovalType != TaskManagement.StatusApprovalType.None);
			if (statusApprovalType == TaskManagement.StatusApprovalType.Accepted)
			{
				num++;
			}
			if (statusApprovalType == TaskManagement.StatusApprovalType.Rejected)
			{
				num2++;
			}
		}
		StatusApprovalMessage statusApprovalMessage = new StatusApprovalMessage(projectID, num, num2);
		num = 0;
		num2 = 0;
		for (int j = 0; j < updates.StatusTransactions.Count; j++)
		{
			TaskManagement.StatusApprovalType statusApprovalType2 = (TaskManagement.StatusApprovalType)(byte)updates.StatusTransactions[j].ASSN_TRANS_ACTION_ENUM;
			Guid aSSN_UID = updates.StatusTransactions[j].ASSN_UID;
			if (statusApprovalType2 == TaskManagement.StatusApprovalType.Accepted)
			{
				statusApprovalMessage.Accepted[num++] = aSSN_UID;
			}
			if (statusApprovalType2 == TaskManagement.StatusApprovalType.Rejected)
			{
				statusApprovalMessage.Rejected[num2++] = aSSN_UID;
			}
		}
		ULS.ShipAssertTag(926365807u, ULSCat.msoulscat_PS_ProjectStatus, num == statusApprovalMessage.Accepted.Length);
		ULS.ShipAssertTag(926365808u, ULSCat.msoulscat_PS_ProjectStatus, num2 == statusApprovalMessage.Rejected.Length);
		return statusApprovalMessage;
	}

	private void UpdateProjects(ModificationData modifications, StatusApprovalApplyInfo[] acceptInfo)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		if (_enableUpdate)
		{
			ULS.ShipAssertTag(926365809u, ULSCat.msoulscat_PS_ProjectStatus, acceptInfo != null);
			foreach (ProjectRow item in (IEnumerable)((SchedulingEngineData)_data).Projects)
			{
				modifications.Projects.Add(new Modification(((ProjectExternalData)item).Guid, (ChangeState)1, 4611686018427387903L));
			}
			if (!_dataAccess.Save(modifications))
			{
				if (ULS.ShouldTrace(ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High))
				{
					_context.Error.SendTraceTag(947153773u, ULSCat.msoulscat_PS_ProjectStatus, ULSTraceLevel.High, "Saving updated data failed");
				}
				_context.Error.AddGeneralErrorTag(946106932u, ULSCat.msoulscat_PS_ProjectStatus, "Statusing", PSErrorID.StatusingProjectUpdateFailed);
			}
		}
		for (int i = 0; i < acceptInfo.Length; i++)
		{
			if (acceptInfo[i].Status == StatusApprovalErrorStatus.Undefined)
			{
				acceptInfo[i].Status = StatusApprovalErrorStatus.Applied;
			}
		}
	}

	private static Guid GetParentID(ChangeLog changes)
	{
		if (changes != null)
		{
			for (int i = 0; i < changes.Count; i++)
			{
				if (changes[i].Pid == 184549420 && changes[i].Value is Guid)
				{
					return (Guid)changes[i].Value;
				}
			}
		}
		return Guid.Empty;
	}

	private bool ValidateNodeForChanges(StatusApprovalApplyInfo acceptInfo)
	{
		ULS.ShipAssertTag(926365812u, ULSCat.msoulscat_PS_ProjectStatus, acceptInfo != null);
		AssignmentRow assignmentRow = ((SchedulingEngineData)_data).Assignments[acceptInfo.AssignmentID] as AssignmentRow;
		if ((acceptInfo.AssignmentChangeLog != null && acceptInfo.AssignmentChangeLog.Count > 0) || (acceptInfo.TaskChangeLog != null && acceptInfo.TaskChangeLog.Count > 0))
		{
			if (assignmentRow != null)
			{
				return assignmentRow.rscGuid != ProjectMain.UnassignedGuid;
			}
			return false;
		}
		return true;
	}

	private static bool ValidateEntity(int entityID)
	{
		if (entityID != 3)
		{
			return entityID == 1;
		}
		return true;
	}

	private void Dispose(bool disposing)
	{
		if (!_disposed)
		{
			if (disposing && _dataAccess != null)
			{
				_dataAccess.Dispose();
				_dataAccess = null;
			}
			_disposed = true;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
