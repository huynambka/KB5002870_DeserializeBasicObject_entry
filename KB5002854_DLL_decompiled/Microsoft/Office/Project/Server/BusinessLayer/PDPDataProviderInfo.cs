using System;
using System.Data;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class PDPDataProviderInfo
{
	public ProjectDataSet ProjectDS { get; set; }

	public WorkflowDataSet WorkflowDS { get; set; }

	public ProjectDataSet ProjectInfo { get; set; }

	public QueueStatusDataSet QueueStatus { get; set; }

	public ProjectCheckedOutDataSet CheckedOutDS { get; set; }

	public string ProjectCurrency { get; set; }

	public ResourceDataSet ActiveUserListDS { get; set; }

	public CustomFieldDataSet CustomFieldsDS { get; set; }

	public DataSet PDPsForProjectDS_Obsolete { get; set; }

	public Guid CurrentWorkflowStageUid { get; set; }

	public string CurrentWorkflowStageName { get; set; }

	public Guid CurrentWorkflowStatusPdp { get; set; }

	public ProjectRoutingDataSet ProjectRoutingDS { get; set; }
}
