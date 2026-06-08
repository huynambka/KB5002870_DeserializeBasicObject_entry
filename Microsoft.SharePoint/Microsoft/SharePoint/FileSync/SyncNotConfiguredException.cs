using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B3 RID: 13235
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncNotConfiguredException : SyncException
	{
		// Token: 0x0601EFC0 RID: 126912 RVA: 0x00AACBDE File Offset: 0x00AAADDE
		protected SyncNotConfiguredException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFC1 RID: 126913 RVA: 0x00AACBE8 File Offset: 0x00AAADE8
		internal SyncNotConfiguredException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFC2 RID: 126914 RVA: 0x00AACBF3 File Offset: 0x00AAADF3
		internal SyncNotConfiguredException(int errorCode, string message)
			: base(errorCode, message, null)
		{
		}
	}
}
