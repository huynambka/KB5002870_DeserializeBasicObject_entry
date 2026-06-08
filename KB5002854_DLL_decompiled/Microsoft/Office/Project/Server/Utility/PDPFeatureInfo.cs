using System;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Utility;

[Serializable]
public class PDPFeatureInfo
{
	public PDPFeatureInformationDataSet PDPFeatureDS { get; set; }

	public ProjectDataSet ProjectDS { get; set; }

	public WorkflowDataSet WorkflowDS { get; set; }

	public bool HasOpenProjectPermission { get; set; }

	public ProjectRoutingDataSet ProjectRoutingDS { get; set; }

	public PDPFeatureInfo()
	{
		PDPFeatureDS = new PDPFeatureInformationDataSet();
		ProjectDS = new ProjectDataSet();
		WorkflowDS = new WorkflowDataSet();
		ProjectRoutingDS = new ProjectRoutingDataSet();
	}
}
