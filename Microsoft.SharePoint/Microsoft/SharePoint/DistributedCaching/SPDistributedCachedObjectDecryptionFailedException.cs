using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A34 RID: 6708
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCachedObjectDecryptionFailedException : SPDistributedCacheException
	{
		// Token: 0x06010D22 RID: 68898 RVA: 0x006819F6 File Offset: 0x0067FBF6
		public SPDistributedCachedObjectDecryptionFailedException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D23 RID: 68899 RVA: 0x00681A03 File Offset: 0x0067FC03
		public SPDistributedCachedObjectDecryptionFailedException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D24 RID: 68900 RVA: 0x00681A0C File Offset: 0x0067FC0C
		public SPDistributedCachedObjectDecryptionFailedException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D25 RID: 68901 RVA: 0x00681A16 File Offset: 0x0067FC16
		protected SPDistributedCachedObjectDecryptionFailedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
