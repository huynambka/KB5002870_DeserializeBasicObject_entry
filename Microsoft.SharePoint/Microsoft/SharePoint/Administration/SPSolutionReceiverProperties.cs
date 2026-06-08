using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000A08 RID: 2568
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPSolutionReceiverProperties
	{
		// Token: 0x17001E8A RID: 7818
		// (get) Token: 0x06006BC3 RID: 27587 RVA: 0x0032C85C File Offset: 0x0032AA5C
		// (set) Token: 0x06006BC4 RID: 27588 RVA: 0x0032C864 File Offset: 0x0032AA64
		public SPSolution Solution
		{
			get
			{
				return this.solution;
			}
			internal set
			{
				this.solution = value;
			}
		}

		// Token: 0x17001E8B RID: 7819
		// (get) Token: 0x06006BC5 RID: 27589 RVA: 0x0032C86D File Offset: 0x0032AA6D
		// (set) Token: 0x06006BC6 RID: 27590 RVA: 0x0032C875 File Offset: 0x0032AA75
		public SPWebApplication WebApplication
		{
			get
			{
				return this.webApplication;
			}
			internal set
			{
				this.webApplication = value;
			}
		}

		// Token: 0x04003F65 RID: 16229
		private SPSolution solution;

		// Token: 0x04003F66 RID: 16230
		private SPWebApplication webApplication;
	}
}
