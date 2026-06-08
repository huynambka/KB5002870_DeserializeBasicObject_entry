using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A2C RID: 6700
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheDuplicateKeyException : SPDistributedCacheException
	{
		// Token: 0x06010D02 RID: 68866 RVA: 0x006818A6 File Offset: 0x0067FAA6
		public SPDistributedCacheDuplicateKeyException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D03 RID: 68867 RVA: 0x006818B3 File Offset: 0x0067FAB3
		public SPDistributedCacheDuplicateKeyException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D04 RID: 68868 RVA: 0x006818BC File Offset: 0x0067FABC
		public SPDistributedCacheDuplicateKeyException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D05 RID: 68869 RVA: 0x006818C6 File Offset: 0x0067FAC6
		protected SPDistributedCacheDuplicateKeyException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
