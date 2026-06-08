using System;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200180A RID: 6154
	public enum SPDeploymentObjectType
	{
		// Token: 0x04009CBE RID: 40126
		Site,
		// Token: 0x04009CBF RID: 40127
		Web,
		// Token: 0x04009CC0 RID: 40128
		Folder,
		// Token: 0x04009CC1 RID: 40129
		List,
		// Token: 0x04009CC2 RID: 40130
		ListItem,
		// Token: 0x04009CC3 RID: 40131
		File,
		// Token: 0x04009CC4 RID: 40132
		Alert = 20,
		// Token: 0x04009CC5 RID: 40133
		SharedWithObject,
		// Token: 0x04009CC6 RID: 40134
		Invalid = 99
	}
}
