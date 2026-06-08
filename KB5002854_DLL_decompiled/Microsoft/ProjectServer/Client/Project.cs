using System;
using System.ComponentModel;
using Microsoft.SharePoint.Client;

namespace Microsoft.ProjectServer.Client;

[ScriptType("PS.Project", ServerTypeId = "{533000bc-b31e-43a1-abd9-d5e7710cc641}")]
public class Project : ClientObject
{
	[Remote]
	public DateTime ApprovedEnd
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ApprovedEnd");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ApprovedEnd"];
		}
	}

	[Remote]
	public DateTime ApprovedStart
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ApprovedStart");
			return (DateTime)((ClientObject)this).ObjectData.Properties["ApprovedStart"];
		}
	}

	[Remote]
	public bool CalculateActualCosts
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CalculateActualCosts");
			return (bool)((ClientObject)this).ObjectData.Properties["CalculateActualCosts"];
		}
	}

	[Remote]
	public bool CalculatesActualCosts
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CalculatesActualCosts");
			return (bool)((ClientObject)this).ObjectData.Properties["CalculatesActualCosts"];
		}
	}

	[Remote]
	public User CheckedOutBy
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Expected O, but got Unknown
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Expected O, but got Unknown
			User val;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CheckedOutBy", out var value))
			{
				val = (User)value;
			}
			else
			{
				val = new User(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CheckedOutBy"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CheckedOutBy"] = val;
			}
			return val;
		}
	}

	[Remote]
	public DateTime CheckedOutDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CheckedOutDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["CheckedOutDate"];
		}
	}

	[Remote]
	public string CheckOutDescription
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CheckOutDescription");
			return (string)((ClientObject)this).ObjectData.Properties["CheckOutDescription"];
		}
	}

	[Remote]
	public Guid CheckOutId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CheckOutId");
			return (Guid)((ClientObject)this).ObjectData.Properties["CheckOutId"];
		}
	}

	[Remote]
	public DateTime CreatedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CreatedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["CreatedDate"];
		}
	}

	[Remote]
	public int CriticalSlackLimit
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("CriticalSlackLimit");
			return (int)((ClientObject)this).ObjectData.Properties["CriticalSlackLimit"];
		}
	}

	[Remote]
	public CustomFieldCollection CustomFields
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			CustomFieldCollection customFieldCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("CustomFields", out var value))
			{
				customFieldCollection = (CustomFieldCollection)value;
			}
			else
			{
				customFieldCollection = new CustomFieldCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "CustomFields"));
				((ClientObject)this).ObjectData.ClientObjectProperties["CustomFields"] = customFieldCollection;
			}
			return customFieldCollection;
		}
	}

	[Remote]
	public DateTime DefaultFinishTime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultFinishTime");
			return (DateTime)((ClientObject)this).ObjectData.Properties["DefaultFinishTime"];
		}
	}

	[Remote]
	public OvertimeRateFormat DefaultOvertimeRateUnits
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultOvertimeRateUnits");
			return (OvertimeRateFormat)((ClientObject)this).ObjectData.Properties["DefaultOvertimeRateUnits"];
		}
	}

	[Remote]
	public StandardRateFormat DefaultStandardRateUnits
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultStandardRateUnits");
			return (StandardRateFormat)((ClientObject)this).ObjectData.Properties["DefaultStandardRateUnits"];
		}
	}

	[Remote]
	public DateTime DefaultStartTime
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("DefaultStartTime");
			return (DateTime)((ClientObject)this).ObjectData.Properties["DefaultStartTime"];
		}
	}

	[Remote]
	public ProjectEngagementCollection Engagements
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ProjectEngagementCollection projectEngagementCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Engagements", out var value))
			{
				projectEngagementCollection = (ProjectEngagementCollection)value;
			}
			else
			{
				projectEngagementCollection = new ProjectEngagementCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Engagements"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Engagements"] = projectEngagementCollection;
			}
			return projectEngagementCollection;
		}
	}

	[Remote]
	public EnterpriseProjectType EnterpriseProjectType
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			EnterpriseProjectType enterpriseProjectType;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("EnterpriseProjectType", out var value))
			{
				enterpriseProjectType = (EnterpriseProjectType)value;
			}
			else
			{
				enterpriseProjectType = new EnterpriseProjectType(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "EnterpriseProjectType"));
				((ClientObject)this).ObjectData.ClientObjectProperties["EnterpriseProjectType"] = enterpriseProjectType;
			}
			return enterpriseProjectType;
		}
	}

	[Remote]
	public bool HasMppPendingImport
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HasMppPendingImport");
			return (bool)((ClientObject)this).ObjectData.Properties["HasMppPendingImport"];
		}
	}

	[Remote]
	public bool HonorConstraints
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("HonorConstraints");
			return (bool)((ClientObject)this).ObjectData.Properties["HonorConstraints"];
		}
	}

	[Remote]
	public Guid Id
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("Id");
			return (Guid)((ClientObject)this).ObjectData.Properties["Id"];
		}
	}

	[Remote]
	public bool IsCheckedOut
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("IsCheckedOut");
			return (bool)((ClientObject)this).ObjectData.Properties["IsCheckedOut"];
		}
	}

	[Remote]
	public DateTime LastPublishedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastPublishedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastPublishedDate"];
		}
	}

	[Remote]
	public DateTime LastSavedDate
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("LastSavedDate");
			return (DateTime)((ClientObject)this).ObjectData.Properties["LastSavedDate"];
		}
	}

	[Remote]
	public bool MoveActualIfLater
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MoveActualIfLater");
			return (bool)((ClientObject)this).ObjectData.Properties["MoveActualIfLater"];
		}
	}

	[Remote]
	public bool MoveActualToStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MoveActualToStatus");
			return (bool)((ClientObject)this).ObjectData.Properties["MoveActualToStatus"];
		}
	}

	[Remote]
	public bool MoveRemainingIfEarlier
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MoveRemainingIfEarlier");
			return (bool)((ClientObject)this).ObjectData.Properties["MoveRemainingIfEarlier"];
		}
	}

	[Remote]
	public bool MoveRemainingToStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MoveRemainingToStatus");
			return (bool)((ClientObject)this).ObjectData.Properties["MoveRemainingToStatus"];
		}
	}

	[Remote]
	public bool MultipleCriticalPaths
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("MultipleCriticalPaths");
			return (bool)((ClientObject)this).ObjectData.Properties["MultipleCriticalPaths"];
		}
	}

	[Remote]
	public CommittedDecisionResult OptimizerDecision
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("OptimizerDecision");
			return (CommittedDecisionResult)((ClientObject)this).ObjectData.Properties["OptimizerDecision"];
		}
	}

	[Remote]
	public int PercentComplete
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PercentComplete");
			return (int)((ClientObject)this).ObjectData.Properties["PercentComplete"];
		}
	}

	[Remote]
	public Phase Phase
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Phase phase;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Phase", out var value))
			{
				phase = (Phase)value;
			}
			else
			{
				phase = new Phase(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Phase"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Phase"] = phase;
			}
			return phase;
		}
	}

	[Remote]
	public CommittedDecisionResult PlannerDecision
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("PlannerDecision");
			return (CommittedDecisionResult)((ClientObject)this).ObjectData.Properties["PlannerDecision"];
		}
	}

	[Remote]
	public string ProjectSiteUrl
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjectSiteUrl");
			return (string)((ClientObject)this).ObjectData.Properties["ProjectSiteUrl"];
		}
	}

	[Remote]
	public ProjectSummaryTask ProjectSummaryTask
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			ProjectSummaryTask projectSummaryTask;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("ProjectSummaryTask", out var value))
			{
				projectSummaryTask = (ProjectSummaryTask)value;
			}
			else
			{
				projectSummaryTask = new ProjectSummaryTask(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "ProjectSummaryTask"));
				((ClientObject)this).ObjectData.ClientObjectProperties["ProjectSummaryTask"] = projectSummaryTask;
			}
			return projectSummaryTask;
		}
	}

	[Remote]
	public ProjectType ProjectType
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("ProjectType");
			return (ProjectType)((ClientObject)this).ObjectData.Properties["ProjectType"];
		}
	}

	[Remote]
	public QueueJobCollection QueueJobs
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			QueueJobCollection queueJobCollection;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("QueueJobs", out var value))
			{
				queueJobCollection = (QueueJobCollection)value;
			}
			else
			{
				queueJobCollection = new QueueJobCollection(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "QueueJobs"));
				((ClientObject)this).ObjectData.ClientObjectProperties["QueueJobs"] = queueJobCollection;
			}
			return queueJobCollection;
		}
	}

	[Remote]
	public bool SplitInProgress
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SplitInProgress");
			return (bool)((ClientObject)this).ObjectData.Properties["SplitInProgress"];
		}
	}

	[Remote]
	public bool SpreadActualCostsToStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SpreadActualCostsToStatus");
			return (bool)((ClientObject)this).ObjectData.Properties["SpreadActualCostsToStatus"];
		}
	}

	[Remote]
	public bool SpreadPercentCompleteToStatus
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SpreadPercentCompleteToStatus");
			return (bool)((ClientObject)this).ObjectData.Properties["SpreadPercentCompleteToStatus"];
		}
	}

	[Remote]
	public Stage Stage
	{
		get
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Expected O, but got Unknown
			Stage stage;
			if (((ClientObject)this).ObjectData.ClientObjectProperties.TryGetValue("Stage", out var value))
			{
				stage = (Stage)value;
			}
			else
			{
				stage = new Stage(((ClientObject)this).Context, (ObjectPath)new ObjectPathProperty(((ClientObject)this).Context, ((ClientObject)this).Path, "Stage"));
				((ClientObject)this).ObjectData.ClientObjectProperties["Stage"] = stage;
			}
			return stage;
		}
	}

	[Remote]
	public Guid SummaryTaskId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("SummaryTaskId");
			return (Guid)((ClientObject)this).ObjectData.Properties["SummaryTaskId"];
		}
	}

	[Remote]
	public Guid TaskListId
	{
		get
		{
			((ClientObject)this).CheckUninitializedProperty("TaskListId");
			return (Guid)((ClientObject)this).ObjectData.Properties["TaskListId"];
		}
	}

	[EditorBrowsable(EditorBrowsableState.Never)]
	public Project(ClientRuntimeContext context, ObjectPath objectPath)
		: base(context, objectPath)
	{
	}

	protected override bool InitOnePropertyFromJson(string peekedName, JsonReader reader)
	{
		bool flag = ((ClientObject)this).InitOnePropertyFromJson(peekedName, reader);
		if (flag)
		{
			return flag;
		}
		switch (peekedName)
		{
		case "ApprovedEnd":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ApprovedEnd"] = reader.ReadDateTime();
			break;
		case "ApprovedStart":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ApprovedStart"] = reader.ReadDateTime();
			break;
		case "CalculateActualCosts":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CalculateActualCosts"] = reader.ReadBoolean();
			break;
		case "CalculatesActualCosts":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CalculatesActualCosts"] = reader.ReadBoolean();
			break;
		case "CheckedOutBy":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CheckedOutBy", (object)CheckedOutBy, reader);
			((ClientObject)CheckedOutBy).FromJson(reader);
			break;
		case "CheckedOutDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CheckedOutDate"] = reader.ReadDateTime();
			break;
		case "CheckOutDescription":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CheckOutDescription"] = reader.ReadString();
			break;
		case "CheckOutId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CheckOutId"] = reader.ReadGuid();
			break;
		case "CreatedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CreatedDate"] = reader.ReadDateTime();
			break;
		case "CriticalSlackLimit":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["CriticalSlackLimit"] = reader.ReadInt32();
			break;
		case "CustomFields":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("CustomFields", (object)CustomFields, reader);
			((ClientObject)CustomFields).FromJson(reader);
			break;
		case "DefaultFinishTime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultFinishTime"] = reader.ReadDateTime();
			break;
		case "DefaultOvertimeRateUnits":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultOvertimeRateUnits"] = reader.ReadEnum<OvertimeRateFormat>();
			break;
		case "DefaultStandardRateUnits":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultStandardRateUnits"] = reader.ReadEnum<StandardRateFormat>();
			break;
		case "DefaultStartTime":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["DefaultStartTime"] = reader.ReadDateTime();
			break;
		case "Engagements":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Engagements", (object)Engagements, reader);
			((ClientObject)Engagements).FromJson(reader);
			break;
		case "EnterpriseProjectType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("EnterpriseProjectType", (object)EnterpriseProjectType, reader);
			((ClientObject)EnterpriseProjectType).FromJson(reader);
			break;
		case "HasMppPendingImport":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HasMppPendingImport"] = reader.ReadBoolean();
			break;
		case "HonorConstraints":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["HonorConstraints"] = reader.ReadBoolean();
			break;
		case "Id":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["Id"] = reader.ReadGuid();
			break;
		case "IsCheckedOut":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["IsCheckedOut"] = reader.ReadBoolean();
			break;
		case "LastPublishedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastPublishedDate"] = reader.ReadDateTime();
			break;
		case "LastSavedDate":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["LastSavedDate"] = reader.ReadDateTime();
			break;
		case "MoveActualIfLater":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MoveActualIfLater"] = reader.ReadBoolean();
			break;
		case "MoveActualToStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MoveActualToStatus"] = reader.ReadBoolean();
			break;
		case "MoveRemainingIfEarlier":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MoveRemainingIfEarlier"] = reader.ReadBoolean();
			break;
		case "MoveRemainingToStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MoveRemainingToStatus"] = reader.ReadBoolean();
			break;
		case "MultipleCriticalPaths":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["MultipleCriticalPaths"] = reader.ReadBoolean();
			break;
		case "OptimizerDecision":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["OptimizerDecision"] = reader.ReadEnum<CommittedDecisionResult>();
			break;
		case "PercentComplete":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PercentComplete"] = reader.ReadInt32();
			break;
		case "Phase":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Phase", (object)Phase, reader);
			((ClientObject)Phase).FromJson(reader);
			break;
		case "PlannerDecision":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["PlannerDecision"] = reader.ReadEnum<CommittedDecisionResult>();
			break;
		case "ProjectSiteUrl":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjectSiteUrl"] = reader.ReadString();
			break;
		case "ProjectSummaryTask":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("ProjectSummaryTask", (object)ProjectSummaryTask, reader);
			((ClientObject)ProjectSummaryTask).FromJson(reader);
			break;
		case "ProjectType":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["ProjectType"] = reader.ReadEnum<ProjectType>();
			break;
		case "QueueJobs":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("QueueJobs", (object)QueueJobs, reader);
			((ClientObject)QueueJobs).FromJson(reader);
			break;
		case "SplitInProgress":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SplitInProgress"] = reader.ReadBoolean();
			break;
		case "SpreadActualCostsToStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SpreadActualCostsToStatus"] = reader.ReadBoolean();
			break;
		case "SpreadPercentCompleteToStatus":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SpreadPercentCompleteToStatus"] = reader.ReadBoolean();
			break;
		case "Stage":
			flag = true;
			reader.ReadName();
			((ClientObject)this).UpdateClientObjectPropertyType("Stage", (object)Stage, reader);
			((ClientObject)Stage).FromJson(reader);
			break;
		case "SummaryTaskId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["SummaryTaskId"] = reader.ReadGuid();
			break;
		case "TaskListId":
			flag = true;
			reader.ReadName();
			((ClientObject)this).ObjectData.Properties["TaskListId"] = reader.ReadGuid();
			break;
		}
		return flag;
	}

	[Remote]
	public void SetCustomFieldValue(string fieldName, object value)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "SetCustomFieldValue", new object[2] { fieldName, value });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateIdeaListItemStatus(string status)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateIdeaListItemStatus", new object[1] { status });
		context.AddQuery(val);
	}

	[Remote]
	public void UpdateProjectStageStatus(Stage stage, string statusInformation, UpdateProjectStageStatusFieldValue stageStatusValue, bool append)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "UpdateProjectStageStatus", new object[4] { stage, statusInformation, stageStatusValue, append });
		context.AddQuery(val);
	}

	[Remote]
	public void EnterProjectStage(Stage stage)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "EnterProjectStage", new object[1] { stage });
		context.AddQuery(val);
	}

	[Remote]
	public void LeaveProjectStage()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "LeaveProjectStage", (object[])null);
		context.AddQuery(val);
	}

	[Remote]
	public ClientResult<ReadyToLeaveProjectStageValue> ReadyToLeaveProjectStage()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		ClientAction val = (ClientAction)new ClientActionInvokeMethod((ClientObject)(object)this, "ReadyToLeaveProjectStage", (object[])null);
		context.AddQuery(val);
		ClientResult<ReadyToLeaveProjectStageValue> val2 = new ClientResult<ReadyToLeaveProjectStageValue>();
		context.AddQueryIdAndResultObject(val.Id, (object)val2);
		return val2;
	}

	[Remote]
	public ResourcePlan GetResourcePlan(DateTime start, DateTime end, TimeScale timeScale)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		ClientRuntimeContext context = ((ClientObject)this).Context;
		return new ResourcePlan(context, (ObjectPath)new ObjectPathMethod(context, ((ClientObject)this).Path, "GetResourcePlan", new object[3] { start, end, timeScale }));
	}
}
