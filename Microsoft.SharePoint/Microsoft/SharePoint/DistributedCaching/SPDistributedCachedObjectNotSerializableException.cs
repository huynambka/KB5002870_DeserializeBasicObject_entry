using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A2B RID: 6699
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCachedObjectNotSerializableException : SPDistributedCacheException
	{
		// Token: 0x06010CFE RID: 68862 RVA: 0x0068187C File Offset: 0x0067FA7C
		public SPDistributedCachedObjectNotSerializableException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010CFF RID: 68863 RVA: 0x00681889 File Offset: 0x0067FA89
		public SPDistributedCachedObjectNotSerializableException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D00 RID: 68864 RVA: 0x00681892 File Offset: 0x0067FA92
		public SPDistributedCachedObjectNotSerializableException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D01 RID: 68865 RVA: 0x0068189C File Offset: 0x0067FA9C
		protected SPDistributedCachedObjectNotSerializableException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
