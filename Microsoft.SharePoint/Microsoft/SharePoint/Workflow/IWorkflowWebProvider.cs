using System;
using System.Security.Permissions;
using System.Workflow.Activities;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x020024D2 RID: 9426
	[ExternalDataExchange]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public interface IWorkflowWebProvider
	{
		// Token: 0x17006E69 RID: 28265
		// (get) Token: 0x060170C3 RID: 94403
		// (set) Token: 0x060170C4 RID: 94404
		SPWorkflowUserContext RunAsUser { get; set; }

		// Token: 0x17006E6A RID: 28266
		// (get) Token: 0x060170C5 RID: 94405
		SPWeb Web { get; }
	}
}
