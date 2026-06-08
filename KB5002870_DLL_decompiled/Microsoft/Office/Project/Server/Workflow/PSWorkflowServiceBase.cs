using System;
using Microsoft.Office.Project.PWA;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.Project.Server.Workflow;

[CLSCompliant(false)]
public abstract class PSWorkflowServiceBase : SPWorkflowExternalDataExchangeService
{
	protected void ExecuteWorkflowAction(ProjectWorkflowContext context, Action<PSI> action)
	{
		if (((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow == null)
		{
			throw new ArgumentException("CurrentWorkflow");
		}
		if (((SPWorkflowExternalDataExchangeService)this).ParentCollection == null)
		{
			throw new ArgumentException("ParentCollection");
		}
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		if (action == null)
		{
			throw new ArgumentNullException("action");
		}
		ContextInfoHeader contextInfoHeader = new ContextInfoHeader(((SPWorkflowExternalDataExchangeService)this).CurrentWorkflow.SiteId, (SPUrlZone)0, Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, Guid.Empty, context.LanguageCulture, context.LocaleCulture);
		ImpersonationHeader impersonationHeader = ((context.ProxyUserUid != Guid.Empty) ? new ImpersonationHeader(context.ProxyUserUid) : null);
		using PSI obj = new PSI(contextInfoHeader, impersonationHeader);
		action(obj);
	}
}
