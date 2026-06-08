using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A35 RID: 6709
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCachedObjectNotLockedException : SPDistributedCacheException
	{
		// Token: 0x06010D26 RID: 68902 RVA: 0x00681A20 File Offset: 0x0067FC20
		public SPDistributedCachedObjectNotLockedException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D27 RID: 68903 RVA: 0x00681A2D File Offset: 0x0067FC2D
		public SPDistributedCachedObjectNotLockedException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D28 RID: 68904 RVA: 0x00681A36 File Offset: 0x0067FC36
		public SPDistributedCachedObjectNotLockedException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D29 RID: 68905 RVA: 0x00681A40 File Offset: 0x0067FC40
		protected SPDistributedCachedObjectNotLockedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
