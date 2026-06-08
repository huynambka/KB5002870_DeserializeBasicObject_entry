using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A31 RID: 6705
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCachedObjectAlreadyLockedException : SPDistributedCacheException
	{
		// Token: 0x06010D16 RID: 68886 RVA: 0x00681978 File Offset: 0x0067FB78
		public SPDistributedCachedObjectAlreadyLockedException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D17 RID: 68887 RVA: 0x00681985 File Offset: 0x0067FB85
		public SPDistributedCachedObjectAlreadyLockedException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D18 RID: 68888 RVA: 0x0068198E File Offset: 0x0067FB8E
		public SPDistributedCachedObjectAlreadyLockedException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D19 RID: 68889 RVA: 0x00681998 File Offset: 0x0067FB98
		protected SPDistributedCachedObjectAlreadyLockedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
