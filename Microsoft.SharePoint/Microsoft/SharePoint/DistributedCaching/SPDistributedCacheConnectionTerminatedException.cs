using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A39 RID: 6713
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheConnectionTerminatedException : SPDistributedCacheException
	{
		// Token: 0x06010D36 RID: 68918 RVA: 0x00681AC8 File Offset: 0x0067FCC8
		public SPDistributedCacheConnectionTerminatedException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D37 RID: 68919 RVA: 0x00681AD5 File Offset: 0x0067FCD5
		public SPDistributedCacheConnectionTerminatedException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D38 RID: 68920 RVA: 0x00681ADE File Offset: 0x0067FCDE
		public SPDistributedCacheConnectionTerminatedException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D39 RID: 68921 RVA: 0x00681AE8 File Offset: 0x0067FCE8
		protected SPDistributedCacheConnectionTerminatedException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
