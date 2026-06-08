using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Workflow
{
	// Token: 0x0200250A RID: 9482
	[Obsolete("SPWorkflowLibraryEventReceiver is a deprecated class.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPWorkflowLibraryEventReceiver : SPItemEventReceiver
	{
		// Token: 0x060173AF RID: 95151 RVA: 0x008E1ACA File Offset: 0x008DFCCA
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public SPWorkflowLibraryEventReceiver()
		{
		}

		// Token: 0x060173B0 RID: 95152 RVA: 0x008E1AD2 File Offset: 0x008DFCD2
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void ItemAdded(SPItemEventProperties properties)
		{
		}

		// Token: 0x060173B1 RID: 95153 RVA: 0x008E1AD4 File Offset: 0x008DFCD4
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void ItemUpdated(SPItemEventProperties properties)
		{
		}

		// Token: 0x060173B2 RID: 95154 RVA: 0x008E1AD6 File Offset: 0x008DFCD6
		[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
		public override void ItemFileMoved(SPItemEventProperties properties)
		{
		}
	}
}
