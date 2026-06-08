using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033B9 RID: 13241
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[Serializable]
	internal class SyncNotificationErrorException : SyncException
	{
		// Token: 0x0601EFEA RID: 126954 RVA: 0x00AACE3C File Offset: 0x00AAB03C
		protected SyncNotificationErrorException(SerializationInfo si, StreamingContext context)
			: base(si, context)
		{
		}

		// Token: 0x0601EFEB RID: 126955 RVA: 0x00AACE46 File Offset: 0x00AAB046
		public SyncNotificationErrorException(string message, Exception innerException)
			: base(500, message, innerException)
		{
		}

		// Token: 0x0601EFEC RID: 126956 RVA: 0x00AACE55 File Offset: 0x00AAB055
		internal SyncNotificationErrorException(int errorCode, string message, Exception innerException)
			: base(errorCode, message, innerException)
		{
		}

		// Token: 0x0601EFED RID: 126957 RVA: 0x00AACE60 File Offset: 0x00AAB060
		public SyncNotificationErrorException()
			: base(500)
		{
		}

		// Token: 0x0601EFEE RID: 126958 RVA: 0x00AACE6D File Offset: 0x00AAB06D
		public SyncNotificationErrorException(string message)
			: base(500, message)
		{
		}

		// Token: 0x0601EFEF RID: 126959 RVA: 0x00AACE7B File Offset: 0x00AAB07B
		internal SyncNotificationErrorException(int errorCode, string message)
			: base(errorCode, message)
		{
		}
	}
}
