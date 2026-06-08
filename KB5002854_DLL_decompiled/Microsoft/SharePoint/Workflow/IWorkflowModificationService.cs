using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow;

[CorrelationParameter("modificationId")]
[ExternalDataExchange]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public interface IWorkflowModificationService
{
	[CorrelationAlias("modificationId", "e.modificationId")]
	event EventHandler<SPModificationEventArgs> OnWorkflowModified;

	[CorrelationInitializer]
	void EnableWorkflowModification(Guid modificationId, string contextData);

	[CorrelationInitializer]
	void EnableWorkflowModificationOfType(Guid modificationId, Guid modificationTypeId, string contextData, string nameFormatData);
}
