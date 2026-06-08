using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B4 RID: 13236
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncPreconditionFailedException : SyncException
	{
		// Token: 0x0601EFC3 RID: 126915 RVA: 0x00AACBFE File Offset: 0x00AAADFE
		protected SyncPreconditionFailedException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFC4 RID: 126916 RVA: 0x00AACC08 File Offset: 0x00AAAE08
		internal SyncPreconditionFailedException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFC5 RID: 126917 RVA: 0x00AACC13 File Offset: 0x00AAAE13
		internal SyncPreconditionFailedException(int errorCode, string message)
			: base(errorCode, message, null)
		{
		}

		// Token: 0x0601EFC6 RID: 126918 RVA: 0x00AACC1E File Offset: 0x00AAAE1E
		internal SyncPreconditionFailedException(int errorCode)
			: base(errorCode)
		{
		}
	}
}
