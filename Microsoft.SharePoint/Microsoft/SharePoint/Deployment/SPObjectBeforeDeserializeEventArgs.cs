using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001807 RID: 6151
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	internal sealed class SPObjectBeforeDeserializeEventArgs : EventArgs
	{
		// Token: 0x0600FE34 RID: 65076 RVA: 0x006401F8 File Offset: 0x0063E3F8
		public SPObjectBeforeDeserializeEventArgs(Guid currentSPObjectId)
		{
			this.currentObjectId = currentSPObjectId;
		}

		// Token: 0x04009CB8 RID: 40120
		public readonly Guid currentObjectId;
	}
}
