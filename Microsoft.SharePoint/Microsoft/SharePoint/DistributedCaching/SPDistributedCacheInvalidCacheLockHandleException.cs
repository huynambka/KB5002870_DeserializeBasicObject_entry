using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A32 RID: 6706
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheInvalidCacheLockHandleException : SPDistributedCacheException
	{
		// Token: 0x06010D1A RID: 68890 RVA: 0x006819A2 File Offset: 0x0067FBA2
		public SPDistributedCacheInvalidCacheLockHandleException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D1B RID: 68891 RVA: 0x006819AF File Offset: 0x0067FBAF
		public SPDistributedCacheInvalidCacheLockHandleException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D1C RID: 68892 RVA: 0x006819B8 File Offset: 0x0067FBB8
		public SPDistributedCacheInvalidCacheLockHandleException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D1D RID: 68893 RVA: 0x006819C2 File Offset: 0x0067FBC2
		protected SPDistributedCacheInvalidCacheLockHandleException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
