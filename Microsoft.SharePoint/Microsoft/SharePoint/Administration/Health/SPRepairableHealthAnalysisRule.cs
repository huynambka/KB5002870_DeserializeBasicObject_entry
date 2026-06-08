using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Health
{
	// Token: 0x02000AD9 RID: 2777
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPRepairableHealthAnalysisRule : SPHealthAnalysisRule
	{
		// Token: 0x06007527 RID: 29991
		public abstract SPHealthRepairStatus Repair();
	}
}
