using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A33 RID: 6707
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCachedObjectEncryptionFailedException : SPDistributedCacheException
	{
		// Token: 0x06010D1E RID: 68894 RVA: 0x006819CC File Offset: 0x0067FBCC
		public SPDistributedCachedObjectEncryptionFailedException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D1F RID: 68895 RVA: 0x006819D9 File Offset: 0x0067FBD9
		public SPDistributedCachedObjectEncryptionFailedException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D20 RID: 68896 RVA: 0x006819E2 File Offset: 0x0067FBE2
		public SPDistributedCachedObjectEncryptionFailedException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D21 RID: 68897 RVA: 0x006819EC File Offset: 0x0067FBEC
		protected SPDistributedCachedObjectEncryptionFailedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
