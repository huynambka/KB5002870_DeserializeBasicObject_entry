using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B1 RID: 13233
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncInvalidOperationException : SyncException
	{
		// Token: 0x0601EFB4 RID: 126900 RVA: 0x00AACB4C File Offset: 0x00AAAD4C
		protected SyncInvalidOperationException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFB5 RID: 126901 RVA: 0x00AACB56 File Offset: 0x00AAAD56
		internal SyncInvalidOperationException(string message, Exception innerException)
			: base(3003, message, innerException)
		{
		}

		// Token: 0x0601EFB6 RID: 126902 RVA: 0x00AACB65 File Offset: 0x00AAAD65
		internal SyncInvalidOperationException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFB7 RID: 126903 RVA: 0x00AACB70 File Offset: 0x00AAAD70
		public SyncInvalidOperationException()
			: base(3003)
		{
		}

		// Token: 0x0601EFB8 RID: 126904 RVA: 0x00AACB7D File Offset: 0x00AAAD7D
		public SyncInvalidOperationException(string strMessage)
			: base(3003, strMessage)
		{
		}

		// Token: 0x0601EFB9 RID: 126905 RVA: 0x00AACB8B File Offset: 0x00AAAD8B
		internal SyncInvalidOperationException(int errorCode, string strMessage)
			: base(errorCode, strMessage)
		{
		}
	}
}
