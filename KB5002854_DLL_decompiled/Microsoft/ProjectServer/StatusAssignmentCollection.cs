using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "56F309DE-FE00-4402-AA65-F4BDF264A1DF", CollectionChildItemType = typeof(StatusAssignment), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments")]
public class StatusAssignmentCollection : PJClientCallable, IEnumerable<StatusAssignment>, IEnumerable
{
	internal const string UrlSegment = "Assignments";

	internal const string SampleUrl = "{apiroot}/ProjectServer/EnterpriseResources('{resourceid}')/Assignments";

	internal const string TimePhaseUrlSegment = "GetTimePhaseByUrl";

	internal const string TimePhaseStartArgument = "start";

	internal const string TimePhaseEndArgument = "end";

	private Lazy<Uri> _urlPath;

	private Lazy<ChangeXmlBuilder> _changeXml;

	private Lazy<Dictionary<Guid, StatusAssignment>> _assignments;

	private List<StatusAssignmentCreationInformation> _create;

	private Dictionary<string, TimePhase> _timePhases;

	internal EnterpriseResource ResourceEntity { get; set; }

	internal TimePhase TimePhase { get; set; }

	internal StatusingDataSet StatusingData => _changeXml.Value.Data;

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId
	{
		get
		{
			if (TimePhase != null)
			{
				return TimePhase.ObjectId;
			}
			return ResourceEntity.ObjectId;
		}
	}

	internal StatusAssignmentCollection()
	{
		Func<Uri> valueFactory = delegate
		{
			Uri uri = ((TimePhase == null) ? ResourceEntity.UrlPath : TimePhase.UrlPath);
			return new Uri(string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2] { uri, "Assignments" }), UriKind.Relative);
		};
		_urlPath = new Lazy<Uri>(valueFactory);
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_changeXml = new Lazy<ChangeXmlBuilder>(delegate
		{
			CheckStatusingAppPermission(submit: false);
			bool isCurrentUser = EnterpriseResourceCollection.Instance.IsCurrent(ResourceEntity);
			StatusingDataSet data = CallPSITag(1667283u, caller, delegate(PSI psi)
			{
				StatusingDataSet statusingDataSet = null;
				DateTime mindate = ((TimePhase == null) ? DateTime.MinValue : TimePhase.Start);
				DateTime maxdate = ((TimePhase == null) ? DateTime.MaxValue : TimePhase.End);
				return isCurrentUser ? psi.CSOMWebService.ReadStatus(Guid.Empty, mindate, maxdate) : DataSetProvider.ReadStatusForResource(ResourceEntity.Id, psi);
			});
			DateTime? start = null;
			DateTime? end = null;
			if (TimePhase != null)
			{
				start = TimePhase.Start;
				end = TimePhase.End;
				ApplyTimePhaseToData(data);
			}
			return new ChangeXmlBuilder(data, isCurrentUser, start, end);
		});
		_assignments = new Lazy<Dictionary<Guid, StatusAssignment>>(() => (from r in StatusingData.Assignments.OfType<StatusingDataSet.AssignmentsRow>()
			where r.RowState != DataRowState.Deleted
			select r).ToDictionary((StatusingDataSet.AssignmentsRow r) => r.ASSN_UID, (StatusingDataSet.AssignmentsRow r) => CreateStatusAssignment(r)));
		_create = new List<StatusAssignmentCreationInformation>();
		_timePhases = new Dictionary<string, TimePhase>();
	}

	private void ApplyTimePhaseToData(StatusingDataSet data)
	{
		DateTime start = TimePhase.Start;
		DateTime end = TimePhase.End;
		long interval = (long)end.Subtract(start).TotalMinutes;
		foreach (StatusingDataSet.AssignmentsRow row in data.Assignments.OfType<StatusingDataSet.AssignmentsRow>())
		{
			Func<PSI, StatusingTimephasedActualsDataSet> body = (PSI psi) => psi.CSOMWebService.ReadStatusTimephasedData(row.PROJ_UID, row.ASSN_UID, start, end, interval);
			StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow assignmentTimephasedDataRow = CallPSITag(1667284u, body).AssignmentTimephasedData.OfType<StatusingTimephasedActualsDataSet.AssignmentTimephasedDataRow>().FirstOrDefault();
			if (assignmentTimephasedDataRow == null)
			{
				row.SetASSN_WORKNull();
				row.SetASSN_OVT_WORKNull();
				row.SetASSN_ACT_WORKNull();
				row.SetASSN_ACT_OVT_WORKNull();
			}
			else
			{
				row.ASSN_WORK = assignmentTimephasedDataRow.AssignmentWork;
				row.ASSN_OVT_WORK = assignmentTimephasedDataRow.AssignmentOvertimeWork;
				row.ASSN_ACT_WORK = assignmentTimephasedDataRow.AssignmentActualWork;
				row.ASSN_ACT_OVT_WORK = assignmentTimephasedDataRow.AssignmentActualOvertimeWork;
			}
		}
		data.AcceptChanges();
	}

	internal static StatusAssignmentCollection CreateFilteredCollection(TimePhase timephase)
	{
		StatusAssignmentCollection statusAssignmentCollection = new StatusAssignmentCollection();
		statusAssignmentCollection.ResourceEntity = timephase.OriginalCollection.ResourceEntity;
		statusAssignmentCollection.TimePhase = timephase;
		return statusAssignmentCollection;
	}

	internal static void CheckStatusingAppPermission(bool submit)
	{
		if (!AppPermission.Check(AppPermissions.Scope.Statusing, AppPermissions.Right.SubmitStatus) && (submit || !AppPermission.Check(AppPermissions.Scope.EnterpriseResources, AppPermissions.Right.Read | AppPermissions.Right.Write)))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The start and end parameters must match the format: yyyy-MM-dd", ErrorType = typeof(PJClientCallableException), ErrorCode = 69)]
	[ClientCallableMethod(Name = "GetTimePhaseByUrl", OperationType = Microsoft.SharePoint.Client.OperationType.Read, ClientLibraryTargets = (ClientLibraryTargets.RESTful | ClientLibraryTargets.IntrinsicRESTful))]
	public TimePhase GetTimePhase([ClientCallableParameter(Name = "start", RESTfulParameterSource = RESTfulParameterSource.Path)] string start, [ClientCallableParameter(Name = "end", RESTfulParameterSource = RESTfulParameterSource.Path)] string end)
	{
		if (!PJClientCallable<UpdateTracker>.TryParseDate(start, out var result) || !PJClientCallable<UpdateTracker>.TryParseDate(end, out var result2))
		{
			throw new PJClientCallableException(PSErrorID.GeneralDateNotValid);
		}
		return GetTimePhase(result, result2);
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, ClientLibraryTargets = ClientLibraryTargets.NonRESTful)]
	public TimePhase GetTimePhase([ClientCallableParameter(Name = "start")] DateTime start, [ClientCallableParameter(Name = "end")] DateTime end)
	{
		StatusAssignmentCollection statusAssignmentCollection = ((TimePhase == null) ? this : TimePhase.OriginalCollection);
		TimePhase timePhase = new TimePhase();
		timePhase.OriginalCollection = statusAssignmentCollection;
		timePhase.Start = start.Date;
		timePhase.End = end.Date.AddDays(1.0).AddMinutes(-1.0);
		TimePhase timePhase2 = timePhase;
		string objectId = timePhase2.ObjectId;
		if (statusAssignmentCollection._timePhases.ContainsKey(objectId))
		{
			timePhase2 = statusAssignmentCollection._timePhases[objectId];
		}
		else
		{
			statusAssignmentCollection._timePhases.Add(objectId, timePhase2);
		}
		return timePhase2;
	}

	private StatusAssignment CreateStatusAssignment(StatusingDataSet.AssignmentsRow row)
	{
		StatusingDataSet.TasksRow taskRow = StatusingData.Tasks.FindByPROJ_UIDTASK_UID(row.PROJ_UID, row.TASK_UID);
		StatusAssignment statusAssignment = new StatusAssignment();
		statusAssignment.ClientId = row.ASSN_UID;
		statusAssignment.EntityCollection = this;
		statusAssignment.AssignmentRow = row;
		statusAssignment.TaskRow = taskRow;
		return statusAssignment;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public StatusAssignment GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public StatusAssignment GetByGuid(Guid uid)
	{
		_assignments.Value.TryGetValue(uid, out var value);
		return value;
	}

	public IEnumerator<StatusAssignment> GetEnumerator()
	{
		return _assignments.Value.Values.OrderBy((StatusAssignment a) => a.AssignmentRow.GetValue<string>("PROJ_NAME"), StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).ThenBy((StatusAssignment a) => a.TaskRow.GetValue<int>("TASK_ID")).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to submit assignment status.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public StatusAssignment Add(StatusAssignmentCreationInformation parameters)
	{
		CheckStatusingAppPermission(submit: true);
		StatusAssignment statusAssignment = null;
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		StatusingDataSet.AssignmentsRow assignmentsRow = (flag ? null : StatusingData.Assignments.FindByASSN_UID(parameters.Id));
		if (assignmentsRow == null)
		{
			assignmentsRow = StatusingData.Assignments.NewAssignmentsRow();
			assignmentsRow.ASSN_UID = parameters.Id;
			assignmentsRow.PROJ_UID = parameters.ProjectId;
			assignmentsRow.RES_UID = ResourceEntity.Id;
			assignmentsRow.TASK_NAME = parameters.Task.Name;
			assignmentsRow.WRES_UID_MANAGER = Guid.Empty;
			assignmentsRow.WASSN_ACTUALS_PENDING = 0;
			assignmentsRow.PROJ_TYPE = 0;
			if (!string.IsNullOrWhiteSpace(parameters.Comment))
			{
				assignmentsRow.WASSN_COMMENTS = parameters.Comment;
			}
			Guid guid = parameters.Task.Id;
			if (guid == default(Guid))
			{
				guid = PSUtility.NewSequentialUid();
				StatusingDataSet.TasksRow tasksRow = StatusingData.Tasks.NewTasksRow();
				tasksRow.TASK_UID = guid;
				tasksRow.PROJ_UID = parameters.ProjectId;
				tasksRow.TASK_NAME = parameters.Task.Name;
				tasksRow.TASK_START_DATE = parameters.Task.Start;
				tasksRow.TASK_IS_SUMMARY = false;
				tasksRow.TASK_IS_SUBPROJ = false;
				tasksRow.TASK_IS_MILESTONE = false;
				tasksRow.TASK_IS_ROLLUP_ASSN = false;
				tasksRow.TASK_PUBLISHED_UID = Guid.Empty;
				tasksRow.TASK_IS_MARKED = false;
				if (parameters.TryParseWork(base.Converter.Work, out var work))
				{
					tasksRow.TASK_WORK = (decimal)work;
					tasksRow.TASK_IS_MANUAL = true;
				}
				else
				{
					tasksRow.TASK_FINISH_DATE = parameters.Task.Finish;
				}
				StatusingData.Tasks.AddTasksRow(tasksRow);
			}
			assignmentsRow.TASK_UID = guid;
			StatusingData.Assignments.AddAssignmentsRow(assignmentsRow);
			statusAssignment = CreateStatusAssignment(assignmentsRow);
			_create.Add(parameters);
			if (RESTfulCreateOperationContext.Current != null)
			{
				RESTfulCreateOperationContext.Current.Update(statusAssignment);
			}
			if (RESTfulOperationContext.Current != null)
			{
				Update();
			}
			if (_assignments.IsValueCreated)
			{
				_assignments.Value.Add(parameters.Id, statusAssignment);
			}
		}
		return statusAssignment;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to submit assignment status.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(StatusAssignment assignment)
	{
		CheckStatusingAppPermission(submit: true);
		bool flag = false;
		Guid clientId = assignment.ClientId;
		flag = _assignments.Value.Remove(clientId);
		if (flag)
		{
			StatusingDataSet.AssignmentsRow assignmentsRow = StatusingData.Assignments.FindByASSN_UID(clientId);
			if (assignmentsRow != null)
			{
				assignmentsRow.ASSN_REM_WORK = 0m;
			}
		}
		return flag;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to submit assignment status.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckStatusingAppPermission(submit: true);
		if (!_create.Any() && (!_changeXml.IsValueCreated || !_changeXml.Value.HasChanges))
		{
			return;
		}
		CallPSITag(1667285u, delegate(PSI psi)
		{
			if (_create.Any())
			{
				bool flag = EnterpriseResourceCollection.Instance.IsCurrent(ResourceEntity);
				for (int i = 0; i < _create.Count; i++)
				{
					double work;
					bool fMilestone = _create[i].TryParseWork(base.Converter.Work, out work) && work == 0.0 && _create[i].Task.Finish == _create[i].Task.Start;
					if (flag)
					{
						psi.CSOMWebService.CreateNewAssignmentWithWork(_create[i].Task.Name, _create[i].ProjectId, _create[i].Task.Id, _create[i].Id, _create[i].Task.ParentId, _create[i].Task.Start, _create[i].Task.Finish, work, fMilestone, fAddToTimesheet: true, fSubmit: false, _create[i].Comment);
					}
					else
					{
						psi.CSOMWebService.StatusingCreateNewAssignmentWithWorkForResource(ResourceEntity.Id, _create[i].Task.Name, _create[i].ProjectId, _create[i].Task.Id, _create[i].Id, _create[i].Task.ParentId, _create[i].Task.Start, _create[i].Task.Finish, work, fMilestone, fAddToTimesheet: true, fSubmit: false, _create[i].Comment);
					}
				}
			}
			if (_changeXml.Value.HasChanges)
			{
				psi.CSOMWebService.UpdateStatus(_changeXml.Value.Xml);
			}
		});
		_create.Clear();
		_changeXml.Value.Reset(accept: true);
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to submit assignment status.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void SubmitAllStatusUpdates(string comment)
	{
		CheckStatusingAppPermission(submit: true);
		Update();
		bool isCurrentUser = EnterpriseResourceCollection.Instance.IsCurrent(ResourceEntity);
		comment = comment ?? string.Empty;
		CallPSITag(1667286u, delegate(PSI psi)
		{
			if (isCurrentUser)
			{
				psi.CSOMWebService.SubmitStatus(null, comment);
			}
			else
			{
				psi.CSOMWebService.SubmitStatusForResource(ResourceEntity.Id, null, comment);
			}
		});
	}
}
