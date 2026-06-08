namespace Microsoft.Office.Workflow;

internal struct BulkWorkflowTaskInfo
{
	private int m_count;

	private string m_bulkEditTaskName;

	internal int CountOfItems => m_count;

	internal string TaskName => m_bulkEditTaskName;

	internal BulkWorkflowTaskInfo(string taskName)
	{
		m_count = 1;
		m_bulkEditTaskName = taskName;
	}

	internal void OneMoreItem()
	{
		m_count++;
	}
}
