using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "F5FBFC2B-9866-4903-8F39-B20EFC731085", CollectionChildItemType = typeof(Phase), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Phases")]
public class PhaseCollection : PJClientCallable, IEnumerable<Phase>, IEnumerable
{
	internal const string UrlSegment = "Phases";

	internal const string UrlPath = "ProjectServer/Phases";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Phases";

	private Lazy<WorkflowDataSet> _phaseData;

	private Lazy<Dictionary<Guid, Phase>> _phases;

	private bool _usingTestDataSet;

	internal static PhaseCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new PhaseCollection()).Value;

	internal WorkflowDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _phaseData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_phaseData = new Lazy<WorkflowDataSet>(() => value);
		}
	}

	private PhaseCollection()
	{
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_phaseData = new Lazy<WorkflowDataSet>(() => CallPSITag(1667234u, caller, (PSI psi) => psi.CSOMWebService.ReadWorkflowPhasesByProjectUidList(new Guid[0])));
		Func<Dictionary<Guid, Phase>> valueFactory = () => _phaseData.Value.WorkflowPhase.OfType<WorkflowDataSet.WorkflowPhaseRow>().ToDictionary((WorkflowDataSet.WorkflowPhaseRow r) => r.PHASE_UID, (WorkflowDataSet.WorkflowPhaseRow r) => CreatePhase(r));
		_phases = new Lazy<Dictionary<Guid, Phase>>(valueFactory);
	}

	private Phase CreatePhase(WorkflowDataSet.WorkflowPhaseRow row)
	{
		Phase phase = new Phase();
		phase.ClientId = row.PHASE_UID;
		phase.PhaseData = _phaseData.Value;
		phase.PhaseRow = row;
		return phase;
	}

	internal static void CheckPhaseAppPermission()
	{
		if (!AppPermission.Check(AppPermissions.Scope.Administrative, AppPermissions.Right.Manage))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public Phase GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public Phase GetByGuid(Guid uid)
	{
		Phase value = null;
		_phases.Value.TryGetValue(uid, out value);
		return value;
	}

	public IEnumerator<Phase> GetEnumerator()
	{
		return _phases.Value.Values.OrderBy((Phase p) => p.Name, StringComparer.Create(base.Context.LanguageCulture, ignoreCase: true)).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify phases.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckPhaseAppPermission();
		if (!_phaseData.IsValueCreated || !_phaseData.Value.HasChanges())
		{
			return;
		}
		if (_phaseData.Value.HasChanges(DataRowState.Added))
		{
			WorkflowDataSet wds = _phaseData.Value.GetChanges(DataRowState.Added) as WorkflowDataSet;
			if (!_usingTestDataSet)
			{
				CallPSITag(1667235u, delegate(PSI psi)
				{
					psi.CSOMWebService.CreateWorkflowPhase(wds);
				});
			}
		}
		if (_phaseData.Value.HasChanges(DataRowState.Modified))
		{
			WorkflowDataSet wds2 = _phaseData.Value.GetChanges(DataRowState.Modified) as WorkflowDataSet;
			if (!_usingTestDataSet)
			{
				CallPSITag(1667264u, (PSI psi) => psi.CSOMWebService.UpdateWorkflowPhase(wds2));
			}
		}
		if (_phaseData.Value.HasChanges(DataRowState.Deleted))
		{
			WorkflowDataSet wds3 = _phaseData.Value.GetChanges(DataRowState.Deleted) as WorkflowDataSet;
			if (!_usingTestDataSet)
			{
				CallPSITag(1667265u, delegate(PSI psi)
				{
					psi.CSOMWebService.DeleteWorkflowPhases((from r in wds3.WorkflowPhase.OfType<WorkflowDataSet.WorkflowPhaseRow>()
						select r.Field<Guid>("PHASE_UID", DataRowVersion.Original)).ToArray());
				});
			}
		}
		_phaseData.Value.AcceptChanges();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify phases.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public Phase Add(PhaseCreationInformation parameters)
	{
		CheckPhaseAppPermission();
		Phase phase = null;
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		WorkflowDataSet.WorkflowPhaseRow workflowPhaseRow = (flag ? null : _phaseData.Value.WorkflowPhase.FindByPHASE_UID(parameters.Id));
		if (workflowPhaseRow != null)
		{
			throw new PJClientCallableException(PSErrorID.WorkflowInvalidWorkflowPhaseUid);
		}
		workflowPhaseRow = _phaseData.Value.WorkflowPhase.NewWorkflowPhaseRow();
		workflowPhaseRow.PHASE_UID = parameters.Id;
		workflowPhaseRow.PHASE_NAME = parameters.Name;
		workflowPhaseRow.PHASE_DESCRIPTION = parameters.Description;
		_phaseData.Value.WorkflowPhase.AddWorkflowPhaseRow(workflowPhaseRow);
		phase = CreatePhase(_phaseData.Value.WorkflowPhase.FindByPHASE_UID(workflowPhaseRow.PHASE_UID));
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(phase);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Update();
		}
		if (_phases.IsValueCreated)
		{
			_phases.Value.Add(phase.Id, phase);
		}
		return phase;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify phases.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(Phase phase)
	{
		CheckPhaseAppPermission();
		WorkflowDataSet.WorkflowPhaseRow workflowPhaseRow = _phaseData.Value.WorkflowPhase.FindByPHASE_UID(phase.Id);
		if (workflowPhaseRow != null)
		{
			workflowPhaseRow.Delete();
			if (_phases.IsValueCreated)
			{
				_phases.Value.Remove(phase.Id);
			}
		}
		return null != workflowPhaseRow;
	}
}
