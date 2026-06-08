using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer;

[ClientCallableType(ServerTypeId = "D45D3AC9-CEB1-4A08-BE32-EF74573A02E9", ObjectIdentityPropertyName = "ObjectId", FactoryType = typeof(StageObjectFactory), ObjectUrlPathPropertyName = "UrlPath", PutUpdateMethodClientName = "Update", PatchUpdateMethodClientName = "Update", DeleteMethodClientName = "DeleteObject", SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')")]
public class Stage : PJClientCallable
{
	internal const string SampleUrl = "{apiroot}/ProjectServer/Stages('{stageid}')";

	private Lazy<Uri> _urlPath;

	private Lazy<StageCustomFieldCollection> _customFields;

	private Lazy<StageDetailPageCollection> _projectDetailPages;

	private static Lazy<Dictionary<string, string>> _dataSetColumnMap = new Lazy<Dictionary<string, string>>(() => new Dictionary<string, string>(4)
	{
		{ "STAGE_NAME", "Name" },
		{ "STAGE_DESCRIPTION", "Description" },
		{ "STAGE_SUBMIT_DESCRIPTION", "SubmitDescription" },
		{ "CHECKIN_REQUIRED", "CheckInRequired" }
	});

	internal WorkflowDataSet StageData { get; set; }

	internal WorkflowDataSet.WorkflowStageRow StageRow { get; set; }

	internal Uri UrlPath => _urlPath.Value;

	internal string ObjectId => PJClientCallable<UpdateTracker>.MergeIds(base.ClientId);

	[ClientCallableProperty]
	public Guid Id => base.ClientId;

	[ClientCallableProperty]
	public Phase Phase
	{
		get
		{
			return PhaseCollection.Instance.GetByGuid(StageRow.PHASE_UID);
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			StageRow.PHASE_UID = value.Id;
		}
	}

	[ClientCallableProperty]
	public StageCustomFieldCollection CustomFields => _customFields.Value;

	[ClientCallableProperty]
	public StageDetailPageCollection ProjectDetailPages => _projectDetailPages.Value;

	[ClientCallableProperty]
	public ProjectDetailPage WorkflowStatusPage
	{
		get
		{
			if (!StageRow.IsSTATUS_PDP_UIDNull())
			{
				return ProjectDetailPageCollection.Instance.GetByGuid(StageRow.STATUS_PDP_UID);
			}
			return null;
		}
		set
		{
			if (value == null)
			{
				StageRow.SetSTATUS_PDP_UIDNull();
			}
			else
			{
				StageRow.STATUS_PDP_UID = value.Id;
			}
		}
	}

	[ClientCallableProperty]
	public StrategicImpactBehavior Behavior
	{
		get
		{
			WorkflowDataSet.WorkflowStageStrategicImpactRow workflowStageStrategicImpactRow = StageRow.GetWorkflowStageStrategicImpactRows().FirstOrDefault();
			if (workflowStageStrategicImpactRow != null && !workflowStageStrategicImpactRow.IsBEHAVIORNull())
			{
				return EnumConverter.ToEnumValue<StrategicImpactBehavior>(workflowStageStrategicImpactRow.BEHAVIOR);
			}
			return StrategicImpactBehavior.NotSpecified;
		}
		set
		{
			WorkflowDataSet.WorkflowStageStrategicImpactRow[] workflowStageStrategicImpactRows = StageRow.GetWorkflowStageStrategicImpactRows();
			if (value == StrategicImpactBehavior.NotSpecified)
			{
				WorkflowDataSet.WorkflowStageStrategicImpactRow[] array = workflowStageStrategicImpactRows;
				foreach (WorkflowDataSet.WorkflowStageStrategicImpactRow workflowStageStrategicImpactRow in array)
				{
					workflowStageStrategicImpactRow.Delete();
				}
			}
			else
			{
				WorkflowDataSet.WorkflowStageStrategicImpactRow workflowStageStrategicImpactRow2 = workflowStageStrategicImpactRows.FirstOrDefault();
				if (workflowStageStrategicImpactRow2 == null)
				{
					StageData.WorkflowStageStrategicImpact.AddWorkflowStageStrategicImpactRow(StageRow, (byte)EnumConverter.ToInt(value));
				}
				else
				{
					workflowStageStrategicImpactRow2.BEHAVIOR = (byte)EnumConverter.ToInt(value);
				}
			}
		}
	}

	[ClientCallableProperty]
	public string Name
	{
		get
		{
			return StageRow.STAGE_NAME;
		}
		set
		{
			StageRow.STAGE_NAME = value;
		}
	}

	[ClientCallableProperty]
	public string Description
	{
		get
		{
			if (!StageRow.IsSTAGE_DESCRIPTIONNull())
			{
				return StageRow.STAGE_DESCRIPTION;
			}
			return null;
		}
		set
		{
			StageRow.STAGE_DESCRIPTION = value;
		}
	}

	[ClientCallableProperty]
	public string SubmitDescription
	{
		get
		{
			if (!StageRow.IsSTAGE_SUBMIT_DESCRIPTIONNull())
			{
				return StageRow.STAGE_SUBMIT_DESCRIPTION;
			}
			return null;
		}
		set
		{
			StageRow.STAGE_SUBMIT_DESCRIPTION = value;
		}
	}

	[ClientCallableProperty]
	public bool CheckInRequired
	{
		get
		{
			return StageRow.CHECKIN_REQUIRED;
		}
		set
		{
			StageRow.CHECKIN_REQUIRED = value;
		}
	}

	public static Dictionary<string, string> DataSetColumnMap => _dataSetColumnMap.Value;

	internal Stage()
	{
		Func<Uri> valueFactory = () => new Uri(string.Format(CultureInfo.InvariantCulture, "{0}('{1}')", new object[2] { "ProjectServer/Stages", base.ClientId }), UriKind.Relative);
		_urlPath = new Lazy<Uri>(valueFactory);
		_customFields = new Lazy<StageCustomFieldCollection>(() => new StageCustomFieldCollection(this));
		_projectDetailPages = new Lazy<StageDetailPageCollection>(() => new StageDetailPageCollection(this));
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(ClientLibraryTargets = ClientLibraryTargets.IntrinsicRESTful)]
	internal void Update()
	{
		StageCollection.Instance.Update();
	}

	[ClientCallableExceptionConstraint(FixedId = "a", Condition = "The user or the App acting on their behalf does not have permission to modify stages.", ErrorType = typeof(PJClientCallableException), ErrorCode = 20010)]
	[ClientCallableMethod(RemoveThisObjectFromParentCollection = true)]
	public void DeleteObject()
	{
		if (StageCollection.Instance.Remove(this))
		{
			Update();
		}
	}
}
