using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A2F RID: 6703
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheRegionNotFoundException : SPDistributedCacheException
	{
		// Token: 0x06010D0E RID: 68878 RVA: 0x00681924 File Offset: 0x0067FB24
		public SPDistributedCacheRegionNotFoundException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D0F RID: 68879 RVA: 0x00681931 File Offset: 0x0067FB31
		public SPDistributedCacheRegionNotFoundException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D10 RID: 68880 RVA: 0x0068193A File Offset: 0x0067FB3A
		public SPDistributedCacheRegionNotFoundException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D11 RID: 68881 RVA: 0x00681944 File Offset: 0x0067FB44
		protected SPDistributedCacheRegionNotFoundException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
