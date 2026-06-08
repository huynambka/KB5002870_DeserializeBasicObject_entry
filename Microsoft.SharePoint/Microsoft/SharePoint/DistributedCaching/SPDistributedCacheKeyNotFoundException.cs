using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A2D RID: 6701
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheKeyNotFoundException : SPDistributedCacheException
	{
		// Token: 0x06010D06 RID: 68870 RVA: 0x006818D0 File Offset: 0x0067FAD0
		public SPDistributedCacheKeyNotFoundException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D07 RID: 68871 RVA: 0x006818DD File Offset: 0x0067FADD
		public SPDistributedCacheKeyNotFoundException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D08 RID: 68872 RVA: 0x006818E6 File Offset: 0x0067FAE6
		public SPDistributedCacheKeyNotFoundException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D09 RID: 68873 RVA: 0x006818F0 File Offset: 0x0067FAF0
		protected SPDistributedCacheKeyNotFoundException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
