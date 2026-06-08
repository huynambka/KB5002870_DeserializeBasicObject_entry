using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B0 RID: 13232
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncInvalidRootFolderOperationException : SyncException
	{
		// Token: 0x0601EFAE RID: 126894 RVA: 0x00AACB03 File Offset: 0x00AAAD03
		protected SyncInvalidRootFolderOperationException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFAF RID: 126895 RVA: 0x00AACB0D File Offset: 0x00AAAD0D
		internal SyncInvalidRootFolderOperationException(string message, Exception innerException)
			: base(3003, message, innerException)
		{
		}

		// Token: 0x0601EFB0 RID: 126896 RVA: 0x00AACB1C File Offset: 0x00AAAD1C
		internal SyncInvalidRootFolderOperationException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFB1 RID: 126897 RVA: 0x00AACB27 File Offset: 0x00AAAD27
		public SyncInvalidRootFolderOperationException()
			: base(3003)
		{
		}

		// Token: 0x0601EFB2 RID: 126898 RVA: 0x00AACB34 File Offset: 0x00AAAD34
		public SyncInvalidRootFolderOperationException(string strMessage)
			: base(3003, strMessage)
		{
		}

		// Token: 0x0601EFB3 RID: 126899 RVA: 0x00AACB42 File Offset: 0x00AAAD42
		internal SyncInvalidRootFolderOperationException(int errorCode, string strMessage)
			: base(errorCode, strMessage)
		{
		}
	}
}
