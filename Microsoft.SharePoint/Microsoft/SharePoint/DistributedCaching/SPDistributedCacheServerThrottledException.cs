using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A36 RID: 6710
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheServerThrottledException : SPDistributedCacheException
	{
		// Token: 0x06010D2A RID: 68906 RVA: 0x00681A4A File Offset: 0x0067FC4A
		public SPDistributedCacheServerThrottledException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D2B RID: 68907 RVA: 0x00681A57 File Offset: 0x0067FC57
		public SPDistributedCacheServerThrottledException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D2C RID: 68908 RVA: 0x00681A60 File Offset: 0x0067FC60
		public SPDistributedCacheServerThrottledException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D2D RID: 68909 RVA: 0x00681A6A File Offset: 0x0067FC6A
		protected SPDistributedCacheServerThrottledException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
