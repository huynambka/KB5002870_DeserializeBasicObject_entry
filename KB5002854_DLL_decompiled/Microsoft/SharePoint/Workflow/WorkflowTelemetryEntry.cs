using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[Serializable]
internal class WorkflowTelemetryEntry : SPUsageEntry, ISerializableUsageEntry
{
	private Guid workflowID;

	private Guid templateID;

	private Guid contentDBID;

	private int objectType;

	private DateTime nextScheduledRun;

	private DateTime workflowStartTime;

	private DateTime workflowEndTime;

	private int workflowCompletionCode;

	private int workflowUser;

	private long executionTime;

	private int requestCount;

	private int queryCount;

	private long queryDuration;

	private int serviceCallCount;

	private long serviceCallDuration;

	public Guid WorkflowID
	{
		get
		{
			return workflowID;
		}
		set
		{
			workflowID = value;
		}
	}

	public Guid TemplateID
	{
		get
		{
			return templateID;
		}
		set
		{
			templateID = value;
		}
	}

	public Guid ContentDBID
	{
		get
		{
			return contentDBID;
		}
		set
		{
			contentDBID = value;
		}
	}

	public int ObjectType
	{
		get
		{
			return objectType;
		}
		set
		{
			objectType = value;
		}
	}

	public DateTime NextScheduledRun
	{
		get
		{
			return nextScheduledRun;
		}
		set
		{
			nextScheduledRun = value;
		}
	}

	public DateTime WorkflowStartTime
	{
		get
		{
			return workflowStartTime;
		}
		set
		{
			workflowStartTime = value;
		}
	}

	public DateTime WorkflowEndTime
	{
		get
		{
			return workflowEndTime;
		}
		set
		{
			workflowEndTime = value;
		}
	}

	public int WorkflowCompletionCode
	{
		get
		{
			return workflowCompletionCode;
		}
		set
		{
			workflowCompletionCode = value;
		}
	}

	public int WorkflowUser
	{
		get
		{
			return workflowUser;
		}
		set
		{
			workflowUser = value;
		}
	}

	public long ExecutionTime
	{
		get
		{
			return executionTime;
		}
		set
		{
			executionTime = value;
		}
	}

	public int RequestCount
	{
		get
		{
			return requestCount;
		}
		set
		{
			requestCount = value;
		}
	}

	public int QueryCount
	{
		get
		{
			return queryCount;
		}
		set
		{
			queryCount = value;
		}
	}

	public long QueryDuration
	{
		get
		{
			return queryDuration;
		}
		set
		{
			queryDuration = value;
		}
	}

	public int ServiceCallCount
	{
		get
		{
			return serviceCallCount;
		}
		set
		{
			serviceCallCount = value;
		}
	}

	public long ServiceCallDuration
	{
		get
		{
			return serviceCallDuration;
		}
		set
		{
			serviceCallDuration = value;
		}
	}

	public override Type ParentType => typeof(WorkflowUsageTelemetryDefinition);

	public WorkflowTelemetryEntry()
	{
	}

	internal WorkflowTelemetryEntry(SPKeyValuePairSerializationInfo info)
	{
		info.TryGetValue<Guid>("WorkflowID", out workflowID);
		info.TryGetValue<Guid>("TemplateID", out templateID);
		info.TryGetValue<Guid>("ContentDBID", out contentDBID);
		info.TryGetValue<int>("ObjectType", out objectType);
		info.TryGetValue<DateTime>("NextScheduledRun", out nextScheduledRun);
		info.TryGetValue<DateTime>("WorkflowStartTime", out workflowStartTime);
		info.TryGetValue<DateTime>("WorkflowEndTime", out workflowEndTime);
		info.TryGetValue<int>("@WorkflowCompletionCode", out workflowCompletionCode);
		info.TryGetValue<int>("WorkflowUser", out workflowUser);
		info.TryGetValue<long>("ExecutionTime", out executionTime);
		info.TryGetValue<int>("RequestCount", out requestCount);
		info.TryGetValue<int>("QueryCount", out queryCount);
		info.TryGetValue<long>("QueryDuration", out queryDuration);
		info.TryGetValue<int>("ServiceCallCount", out serviceCallCount);
		info.TryGetValue<long>("ServiceCallDuration", out serviceCallDuration);
	}

	void ISerializableUsageEntry.GetObjectData(SPKeyValuePairSerializationInfo info)
	{
		info.AddValue("WorkflowID", workflowID);
		info.AddValue("TemplateID", templateID);
		info.AddValue("ContentDBID", contentDBID);
		info.AddValue("ObjectType", objectType);
		info.AddValue("NextScheduledRun", nextScheduledRun);
		info.AddValue("WorkflowStartTime", workflowStartTime);
		info.AddValue("WorkflowEndTime", workflowEndTime);
		info.AddValue("WorkflowCompletionCode", workflowCompletionCode);
		info.AddValue("WorkflowUser", workflowUser);
		info.AddValue("ExecutionTime", executionTime);
		info.AddValue("RequestCount", requestCount);
		info.AddValue("QueryCount", queryCount);
		info.AddValue("QueryDuration", queryDuration);
		info.AddValue("ServiceCallCount", serviceCallCount);
		info.AddValue("ServiceCallDuration", serviceCallDuration);
	}

	internal static WorkflowTelemetryEntry CreateTelemetryEntryFromWorkflow(SPWorkflow workflow)
	{
		WorkflowTelemetryEntry workflowTelemetryEntry = new WorkflowTelemetryEntry();
		workflowTelemetryEntry.WorkflowID = workflow.InstanceId;
		workflowTelemetryEntry.TemplateID = workflow.ParentAssociation.BaseId;
		workflowTelemetryEntry.ContentDBID = workflow.ParentWeb.Site.ContentDatabaseId;
		workflowTelemetryEntry.ObjectType = GetWorkflowObjectType(workflow);
		workflowTelemetryEntry.NextScheduledRun = DateTime.UtcNow;
		workflowTelemetryEntry.WorkflowEndTime = DateTime.UtcNow;
		workflowTelemetryEntry.WorkflowCompletionCode = (int)workflow.InternalState;
		workflowTelemetryEntry.WorkflowUser = workflow.Author;
		return workflowTelemetryEntry;
	}

	internal static int GetWorkflowObjectType(SPWorkflow workflow)
	{
		if (workflow.ParentAssociation.ContentTypeId.IsFile)
		{
			return 1;
		}
		if (workflow.ParentAssociation.ContentTypeId.IsFolder)
		{
			return 2;
		}
		if (workflow.ParentAssociation.ContentTypeId.IsItem)
		{
			return 3;
		}
		return 0;
	}
}
