using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A3B RID: 6715
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheClientRequestTimeOutException : SPDistributedCacheException
	{
		// Token: 0x06010D3E RID: 68926 RVA: 0x00681B1C File Offset: 0x0067FD1C
		public SPDistributedCacheClientRequestTimeOutException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D3F RID: 68927 RVA: 0x00681B29 File Offset: 0x0067FD29
		public SPDistributedCacheClientRequestTimeOutException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D40 RID: 68928 RVA: 0x00681B32 File Offset: 0x0067FD32
		public SPDistributedCacheClientRequestTimeOutException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D41 RID: 68929 RVA: 0x00681B3C File Offset: 0x0067FD3C
		protected SPDistributedCacheClientRequestTimeOutException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
