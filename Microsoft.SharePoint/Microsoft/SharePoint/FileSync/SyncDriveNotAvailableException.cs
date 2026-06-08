using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033BE RID: 13246
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncDriveNotAvailableException : SyncException
	{
		// Token: 0x0601F011 RID: 126993 RVA: 0x00AAD045 File Offset: 0x00AAB245
		public SyncDriveNotAvailableException()
		{
		}

		// Token: 0x0601F012 RID: 126994 RVA: 0x00AAD04D File Offset: 0x00AAB24D
		public SyncDriveNotAvailableException(string strMessage)
			: base(strMessage)
		{
		}

		// Token: 0x0601F013 RID: 126995 RVA: 0x00AAD056 File Offset: 0x00AAB256
		public SyncDriveNotAvailableException(string strMessage, Exception innerException)
			: base(strMessage, innerException)
		{
		}

		// Token: 0x0601F014 RID: 126996 RVA: 0x00AAD060 File Offset: 0x00AAB260
		protected SyncDriveNotAvailableException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
