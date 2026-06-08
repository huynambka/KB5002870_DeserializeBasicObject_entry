using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FE7 RID: 8167
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPDiagnosticDataProvider
	{
		// Token: 0x170060D6 RID: 24790
		// (get) Token: 0x0601425E RID: 82526
		public abstract string Name { get; }

		// Token: 0x170060D7 RID: 24791
		// (get) Token: 0x0601425F RID: 82527
		public abstract string Description { get; }

		// Token: 0x170060D8 RID: 24792
		// (get) Token: 0x06014260 RID: 82528
		public abstract string DiagnosticData { get; }
	}
}
