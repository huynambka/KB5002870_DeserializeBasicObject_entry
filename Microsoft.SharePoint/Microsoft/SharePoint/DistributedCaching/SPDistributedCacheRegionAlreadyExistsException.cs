using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A2E RID: 6702
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheRegionAlreadyExistsException : SPDistributedCacheException
	{
		// Token: 0x06010D0A RID: 68874 RVA: 0x006818FA File Offset: 0x0067FAFA
		public SPDistributedCacheRegionAlreadyExistsException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D0B RID: 68875 RVA: 0x00681907 File Offset: 0x0067FB07
		public SPDistributedCacheRegionAlreadyExistsException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D0C RID: 68876 RVA: 0x00681910 File Offset: 0x0067FB10
		public SPDistributedCacheRegionAlreadyExistsException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D0D RID: 68877 RVA: 0x0068191A File Offset: 0x0067FB1A
		protected SPDistributedCacheRegionAlreadyExistsException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
