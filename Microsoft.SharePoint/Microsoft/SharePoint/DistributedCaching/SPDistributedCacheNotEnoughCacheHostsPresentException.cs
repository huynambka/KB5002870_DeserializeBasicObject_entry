using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A37 RID: 6711
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheNotEnoughCacheHostsPresentException : SPDistributedCacheException
	{
		// Token: 0x06010D2E RID: 68910 RVA: 0x00681A74 File Offset: 0x0067FC74
		public SPDistributedCacheNotEnoughCacheHostsPresentException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D2F RID: 68911 RVA: 0x00681A81 File Offset: 0x0067FC81
		public SPDistributedCacheNotEnoughCacheHostsPresentException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D30 RID: 68912 RVA: 0x00681A8A File Offset: 0x0067FC8A
		public SPDistributedCacheNotEnoughCacheHostsPresentException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D31 RID: 68913 RVA: 0x00681A94 File Offset: 0x0067FC94
		protected SPDistributedCacheNotEnoughCacheHostsPresentException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
