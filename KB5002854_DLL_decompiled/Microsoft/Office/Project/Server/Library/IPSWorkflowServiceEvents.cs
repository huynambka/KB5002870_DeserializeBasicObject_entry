using System;
using System.Workflow.Activities;

namespace Microsoft.Office.Project.Server.Library;

[CorrelationParameter("CorrelationId")]
[ExternalDataExchange]
public interface IPSWorkflowServiceEvents
{
	[CorrelationAlias("CorrelationId", "e.InstanceId")]
	event EventHandler<ExternalDataEventArgs> OnProjectSubmit;

	[CorrelationAlias("CorrelationId", "e.ProjectUid")]
	event EventHandler<PSWProjectEventArgs> OnProjectCheckIn;

	[CorrelationAlias("CorrelationId", "e.ProjectUid")]
	event EventHandler<PSWProjectEventArgs> OnProjectCommit;
}
