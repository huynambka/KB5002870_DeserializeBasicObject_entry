using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001808 RID: 6152
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDeploymentGetDataFileEventArgs : EventArgs
	{
		// Token: 0x0600FE35 RID: 65077 RVA: 0x00640207 File Offset: 0x0063E407
		public SPDeploymentGetDataFileEventArgs(string fileName, string fileContentMD5)
		{
			this.fileName = fileName;
			this.fileContentMD5 = fileContentMD5;
		}

		// Token: 0x04009CB9 RID: 40121
		public readonly string fileName;

		// Token: 0x04009CBA RID: 40122
		public readonly string fileContentMD5;
	}
}
