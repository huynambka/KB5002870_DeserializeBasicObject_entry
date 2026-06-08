using System;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Utility;

[Serializable]
public class ProjectFieldInfo
{
	public ViewFieldList ViewDS { get; set; }

	public CustomFieldDataSet CustomFieldDS { get; set; }

	public ProjectCenterDataSet SummaryDS { get; set; }

	public WorkflowDataSet WorkflowDS { get; set; }

	public LookupTableDataSet LookupTableDS { get; set; }

	public QueueStatusDataSet QueueStatusDS { get; set; }

	public string ProjectCurrency { get; set; }

	public ResourceDataSet ActiveUserListDS { get; set; }

	public ProjectFieldInfo()
	{
		ViewDS = new ViewFieldList();
		CustomFieldDS = new CustomFieldDataSet();
		SummaryDS = new ProjectCenterDataSet();
		WorkflowDS = new WorkflowDataSet();
		LookupTableDS = new LookupTableDataSet();
		QueueStatusDS = new QueueStatusDataSet();
		ActiveUserListDS = new ResourceDataSet();
		ProjectCurrency = null;
	}
}
