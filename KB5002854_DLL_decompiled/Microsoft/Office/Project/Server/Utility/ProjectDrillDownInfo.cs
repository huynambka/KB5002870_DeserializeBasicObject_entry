using System;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Utility;

[Serializable]
public class ProjectDrillDownInfo
{
	public bool HasPermission { get; set; }

	public Workflow.WorkflowState WorkflowState { get; set; }

	public bool HasCurrentStage { get; set; }

	public string LandingUrl { get; set; }
}
