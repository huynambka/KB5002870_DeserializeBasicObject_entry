using System;
using System.Globalization;

namespace Microsoft.Office.Workflow;

internal class BulkWorkflowTaskIdentifier
{
	private int m_nTaskType;

	private Guid m_gBaseId;

	private Guid m_gUniqueTaskId;

	internal int TaskType => m_nTaskType;

	internal Guid WorkflowTemplateId => m_gBaseId;

	internal Guid UniqueTaskId => m_gUniqueTaskId;

	internal BulkWorkflowTaskIdentifier(int nTaskType, Guid gBaseId, Guid gUniqueTaskId)
	{
		m_nTaskType = nTaskType;
		m_gBaseId = gBaseId;
		m_gUniqueTaskId = gUniqueTaskId;
	}

	public override int GetHashCode()
	{
		return (m_gBaseId.ToString() + m_nTaskType.ToString(CultureInfo.InvariantCulture)).GetHashCode();
	}

	public override bool Equals(object obj2)
	{
		BulkWorkflowTaskIdentifier bulkWorkflowTaskIdentifier = obj2 as BulkWorkflowTaskIdentifier;
		if (TaskType == bulkWorkflowTaskIdentifier.TaskType)
		{
			return WorkflowTemplateId == bulkWorkflowTaskIdentifier.WorkflowTemplateId;
		}
		return false;
	}

	internal string ToStringAsQueryParam()
	{
		return "TaskType=" + TaskType.ToString(CultureInfo.InvariantCulture) + "&WorkflowTemplateId=" + WorkflowTemplateId.ToString() + "&UniqueTaskId=" + UniqueTaskId.ToString();
	}
}
