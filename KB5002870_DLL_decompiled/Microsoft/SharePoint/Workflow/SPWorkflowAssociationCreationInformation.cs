using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Workflow;

[ClientCallableType(Name = "WorkflowAssociationCreationInformation", ServerTypeId = "{3c812f4f-8465-41cb-b298-bd33b2604a51}", ValueObject = true)]
internal class SPWorkflowAssociationCreationInformation
{
	private SPWorkflowTemplate m_template;

	private string m_name;

	private SPList m_taskList;

	private string m_taskListName;

	private SPList m_historyList;

	private string m_historyListName;

	[ClientCallable]
	public SPWorkflowTemplate Template
	{
		get
		{
			return m_template;
		}
		set
		{
			m_template = value;
		}
	}

	[ClientCallable]
	public string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	[ClientCallable]
	public SPList TaskList
	{
		get
		{
			return m_taskList;
		}
		set
		{
			m_taskList = value;
		}
	}

	[ClientCallable]
	public string ContentTypeAssociationTaskListName
	{
		get
		{
			return m_taskListName;
		}
		set
		{
			m_taskListName = value;
		}
	}

	[ClientCallable]
	public SPList HistoryList
	{
		get
		{
			return m_historyList;
		}
		set
		{
			m_historyList = value;
		}
	}

	[ClientCallable]
	public string ContentTypeAssociationHistoryListName
	{
		get
		{
			return m_historyListName;
		}
		set
		{
			m_historyListName = value;
		}
	}
}
