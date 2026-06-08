using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A30 RID: 6704
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheGenericException : SPDistributedCacheException
	{
		// Token: 0x06010D12 RID: 68882 RVA: 0x0068194E File Offset: 0x0067FB4E
		public SPDistributedCacheGenericException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D13 RID: 68883 RVA: 0x0068195B File Offset: 0x0067FB5B
		public SPDistributedCacheGenericException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D14 RID: 68884 RVA: 0x00681964 File Offset: 0x0067FB64
		public SPDistributedCacheGenericException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D15 RID: 68885 RVA: 0x0068196E File Offset: 0x0067FB6E
		protected SPDistributedCacheGenericException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
