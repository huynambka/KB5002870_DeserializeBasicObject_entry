using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B2 RID: 13234
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncNotSupportedException : SyncException
	{
		// Token: 0x0601EFBA RID: 126906 RVA: 0x00AACB95 File Offset: 0x00AAAD95
		protected SyncNotSupportedException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFBB RID: 126907 RVA: 0x00AACB9F File Offset: 0x00AAAD9F
		public SyncNotSupportedException(string message, Exception innerException)
			: base(3004, message, innerException)
		{
		}

		// Token: 0x0601EFBC RID: 126908 RVA: 0x00AACBAE File Offset: 0x00AAADAE
		internal SyncNotSupportedException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFBD RID: 126909 RVA: 0x00AACBB9 File Offset: 0x00AAADB9
		public SyncNotSupportedException()
			: base(3004)
		{
		}

		// Token: 0x0601EFBE RID: 126910 RVA: 0x00AACBC6 File Offset: 0x00AAADC6
		public SyncNotSupportedException(string strMessage)
			: base(3004, strMessage)
		{
		}

		// Token: 0x0601EFBF RID: 126911 RVA: 0x00AACBD4 File Offset: 0x00AAADD4
		internal SyncNotSupportedException(int errorCode, string strMessage)
			: base(errorCode, strMessage)
		{
		}
	}
}
