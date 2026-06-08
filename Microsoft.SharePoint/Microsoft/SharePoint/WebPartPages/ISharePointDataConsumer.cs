using System;
using System.Security.Permissions;

namespace Microsoft.SharePoint.WebPartPages
{
	// Token: 0x02002ED5 RID: 11989
	internal interface ISharePointDataConsumer
	{
		// Token: 0x0601CFE1 RID: 118753
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		void SetData(int rowCount, object[,] data);
	}
}
