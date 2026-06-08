using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B8 RID: 13240
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncParentResourceNotFoundException : SyncException
	{
		// Token: 0x0601EFE3 RID: 126947 RVA: 0x00AACDEA File Offset: 0x00AAAFEA
		protected SyncParentResourceNotFoundException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFE4 RID: 126948 RVA: 0x00AACDF4 File Offset: 0x00AAAFF4
		public SyncParentResourceNotFoundException(string message, Exception innerException)
			: base(3007, message, innerException)
		{
		}

		// Token: 0x0601EFE5 RID: 126949 RVA: 0x00AACE03 File Offset: 0x00AAB003
		internal SyncParentResourceNotFoundException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFE6 RID: 126950 RVA: 0x00AACE0E File Offset: 0x00AAB00E
		public SyncParentResourceNotFoundException()
			: base(3007)
		{
		}

		// Token: 0x0601EFE7 RID: 126951 RVA: 0x00AACE1B File Offset: 0x00AAB01B
		public SyncParentResourceNotFoundException(string strMessage)
			: base(3007, strMessage)
		{
		}

		// Token: 0x0601EFE8 RID: 126952 RVA: 0x00AACE29 File Offset: 0x00AAB029
		internal SyncParentResourceNotFoundException(int errorCode)
			: base(errorCode)
		{
		}

		// Token: 0x0601EFE9 RID: 126953 RVA: 0x00AACE32 File Offset: 0x00AAB032
		internal SyncParentResourceNotFoundException(int errorCode, string strMessage)
			: base(errorCode, strMessage)
		{
		}
	}
}
