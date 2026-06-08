using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "79C2BEB5-F9FE-46C5-96B2-13C440ECA23B", CollectionChildItemType = typeof(Stage), CollectionIndexerMethodClientName = "GetById", CollectionCreateEntityMethodClientName = "Add", SampleUrl = "{apiroot}/ProjectServer/Stages")]
public class StageCollection : PJClientCallable, IEnumerable<Stage>, IEnumerable
{
	internal const string UrlSegment = "Stages";

	internal const string UrlPath = "ProjectServer/Stages";

	internal const string SampleUrl = "{apiroot}/ProjectServer/Stages";

	private Guid _phaseFilter;

	private Lazy<WorkflowDataSet> _stageData;

	private Lazy<Dictionary<Guid, Stage>> _stages;

	private bool _usingTestDataSet;

	internal static StageCollection Instance => PJClientCallable<UpdateTracker>.RetrieveInstancePerRequest(() => new StageCollection()).Value;

	internal WorkflowDataSet TestDataSet
	{
		get
		{
			if (!_usingTestDataSet)
			{
				return null;
			}
			return _stageData.Value;
		}
		set
		{
			_usingTestDataSet = true;
			_stageData = new Lazy<WorkflowDataSet>(() => value);
		}
	}

	private StageCollection()
	{
		string caller = PJClientCallable<UpdateTracker>.CurrentMethod;
		_stageData = new Lazy<WorkflowDataSet>(() => CallPSITag(1667279u, caller, (PSI psi) => psi.CSOMWebService.ReadWorkflowStagesByProjectUidList(new Guid[0])));
		Func<Dictionary<Guid, Stage>> valueFactory = () => _stageData.Value.WorkflowStage.OfType<WorkflowDataSet.WorkflowStageRow>().ToDictionary((WorkflowDataSet.WorkflowStageRow r) => r.STAGE_UID, (WorkflowDataSet.WorkflowStageRow r) => CreateStage(r));
		_stages = new Lazy<Dictionary<Guid, Stage>>(valueFactory);
	}

	internal static StageCollection CreatePhaseFilteredCollection(Guid filter)
	{
		if (filter == default(Guid))
		{
			return Instance;
		}
		StageCollection stageCollection = new StageCollection();
		stageCollection._phaseFilter = filter;
		if (Instance._usingTestDataSet)
		{
			stageCollection.TestDataSet = Instance.TestDataSet;
		}
		return stageCollection;
	}

	private Stage CreateStage(WorkflowDataSet.WorkflowStageRow row)
	{
		return CreateStage(row, _stageData.Value);
	}

	private Stage CreateStage(WorkflowDataSet.WorkflowStageRow row, WorkflowDataSet dataSet)
	{
		Stage stage = new Stage();
		stage.ClientId = row.STAGE_UID;
		stage.StageData = dataSet;
		stage.StageRow = row;
		return stage;
	}

	internal static void CheckStageAppPermission()
	{
		if (!AppPermission.Check(AppPermissions.Scope.Administrative, AppPermissions.Right.Manage))
		{
			throw new PJClientCallableException(PSErrorID.GeneralSecurityAccessDenied);
		}
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public Stage GetById(string objectId)
	{
		if (Guid.TryParse(objectId, out var result))
		{
			return GetByGuid(result);
		}
		return null;
	}

	[ClientCallableMethod(OperationType = Microsoft.SharePoint.Client.OperationType.Read, CacheReturnValue = true)]
	public Stage GetByGuid(Guid uid)
	{
		Stage value = null;
		if (_phaseFilter == default(Guid))
		{
			_stages.Value.TryGetValue(uid, out value);
		}
		else
		{
			value = Instance.GetByGuid(uid);
			if (value != null && value.Phase.Id != _phaseFilter)
			{
				value = null;
			}
		}
		return value;
	}

	public IEnumerator<Stage> GetEnumerator()
	{
		IEnumerable<Stage> source = _stages.Value.Values.AsEnumerable();
		if (_phaseFilter != default(Guid))
		{
			source = source.Where((Stage stage) => stage.Id == _phaseFilter);
		}
		CultureInfo culture = (_usingTestDataSet ? CultureInfo.InvariantCulture : base.Context.LanguageCulture);
		StringComparer comparer = StringComparer.Create(culture, ignoreCase: true);
		return source.OrderBy((Stage stage) => stage.Name, comparer).GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod]
	public void Update()
	{
		CheckStageAppPermission();
		if (default(Guid) != _phaseFilter)
		{
			Instance.Update();
		}
		else
		{
			if (!_stageData.IsValueCreated || !_stageData.Value.HasChanges())
			{
				return;
			}
			foreach (WorkflowDataSet wds in SplitStageDataSet())
			{
				switch (wds.WorkflowStage[0].RowState)
				{
				case DataRowState.Added:
					if (!_usingTestDataSet)
					{
						CallPSITag(1667280u, delegate(PSI psi)
						{
							psi.CSOMWebService.CreateWorkflowStage(wds);
						});
					}
					break;
				case DataRowState.Unchanged:
				case DataRowState.Modified:
					if (!_usingTestDataSet)
					{
						CallPSITag(1667281u, (PSI psi) => psi.CSOMWebService.UpdateWorkflowStage(wds));
					}
					break;
				case DataRowState.Deleted:
					if (_usingTestDataSet)
					{
						break;
					}
					CallPSITag(1667282u, delegate(PSI psi)
					{
						psi.CSOMWebService.DeleteWorkflowStages((from r in wds.WorkflowStage.OfType<WorkflowDataSet.WorkflowStageRow>()
							select r.Field<Guid>("STAGE_UID", DataRowVersion.Original)).ToArray());
					});
					break;
				}
			}
			_stageData.Value.AcceptChanges();
		}
	}

	private List<WorkflowDataSet> SplitStageDataSet()
	{
		return _stageData.Value.SplitChanges(_stageData.Value.WorkflowStage).ToList();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "A stage with the specified Id already exists.", ErrorType = typeof(PJClientCallableException), ErrorCode = 35015)]
	[ClientCallableExceptionConstraint(FixedId = "b", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(AddReturnValueToCollection = true, ReturnObjectIdentity = true)]
	public Stage Add(StageCreationInformation parameters)
	{
		CheckStageAppPermission();
		Stage stage = null;
		if (parameters == null)
		{
			throw new ArgumentNullException("parameters");
		}
		bool flag = parameters.Id == default(Guid);
		if (flag)
		{
			parameters.Id = PSUtility.NewSequentialUid();
		}
		WorkflowDataSet.WorkflowStageRow workflowStageRow = (flag ? null : _stageData.Value.WorkflowStage.FindBySTAGE_UID(parameters.Id));
		if (workflowStageRow != null)
		{
			throw new PJClientCallableException(PSErrorID.WorkflowInvalidWorkflowStageUid);
		}
		if (string.IsNullOrEmpty(parameters.Name))
		{
			throw new ArgumentException("StageCreationInformation.Name required.");
		}
		if (default(Guid) == parameters.WorkflowStatusPageId)
		{
			throw new ArgumentException("StageCreationInformation.WorkflowStatusPageId required");
		}
		if (default(Guid) == parameters.PhaseId)
		{
			throw new ArgumentException("StageCreationInformation.PhaseId required.");
		}
		workflowStageRow = _stageData.Value.WorkflowStage.NewWorkflowStageRow();
		workflowStageRow.STAGE_UID = parameters.Id;
		workflowStageRow.STAGE_NAME = parameters.Name;
		workflowStageRow.STAGE_DESCRIPTION = parameters.Description ?? string.Empty;
		workflowStageRow.STAGE_SUBMIT_DESCRIPTION = parameters.SubmitDescription;
		workflowStageRow.STATUS_PDP_UID = parameters.WorkflowStatusPageId;
		workflowStageRow.PHASE_UID = parameters.PhaseId;
		workflowStageRow.CHECKIN_REQUIRED = parameters.CheckInRequired;
		_stageData.Value.WorkflowStage.AddWorkflowStageRow(workflowStageRow);
		stage = CreateStage(workflowStageRow, _stageData.Value);
		if (parameters.Behavior != StrategicImpactBehavior.NotSpecified)
		{
			WorkflowDataSet.WorkflowStageStrategicImpactRow workflowStageStrategicImpactRow = _stageData.Value.WorkflowStageStrategicImpact.NewWorkflowStageStrategicImpactRow();
			workflowStageStrategicImpactRow.BEHAVIOR = (byte)EnumConverter.ToInt(parameters.Behavior);
			workflowStageStrategicImpactRow.STAGE_UID = parameters.Id;
			_stageData.Value.WorkflowStageStrategicImpact.AddWorkflowStageStrategicImpactRow(workflowStageStrategicImpactRow);
		}
		if (parameters.CustomFields != null)
		{
			foreach (StageCustomFieldCreationInformation customField in parameters.CustomFields)
			{
				stage.CustomFields.Add(customField);
			}
		}
		if (parameters.ProjectDetailPages != null)
		{
			foreach (StageDetailPageCreationInformation projectDetailPage in parameters.ProjectDetailPages)
			{
				stage.ProjectDetailPages.Add(projectDetailPage);
			}
		}
		if (RESTfulCreateOperationContext.Current != null)
		{
			RESTfulCreateOperationContext.Current.Update(stage);
		}
		if (RESTfulOperationContext.Current != null)
		{
			Update();
		}
		if (_stages.IsValueCreated)
		{
			_stages.Value.Add(stage.Id, stage);
		}
		return stage;
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveParameterFromCollection = 0)]
	public bool Remove(Stage stage)
	{
		CheckStageAppPermission();
		WorkflowDataSet.WorkflowStageRow workflowStageRow = _stageData.Value.WorkflowStage.FindBySTAGE_UID(stage.Id);
		if (workflowStageRow != null)
		{
			StageCustomField[] array = stage.CustomFields.ToArray();
			foreach (StageCustomField field in array)
			{
				stage.CustomFields.Remove(field);
			}
			StageDetailPage[] array2 = stage.ProjectDetailPages.ToArray();
			foreach (StageDetailPage pdp in array2)
			{
				stage.ProjectDetailPages.Remove(pdp);
			}
			_stageData.Value.WorkflowStageStrategicImpact.FindBySTAGE_UID(stage.Id)?.Delete();
			workflowStageRow.Delete();
			if (_stages.IsValueCreated)
			{
				_stages.Value.Remove(stage.Id);
			}
		}
		return null != workflowStageRow;
	}
}
