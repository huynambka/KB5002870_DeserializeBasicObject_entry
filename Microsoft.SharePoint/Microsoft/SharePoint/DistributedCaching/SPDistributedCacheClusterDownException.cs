using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A3A RID: 6714
	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	[Serializable]
	public class SPDistributedCacheClusterDownException : SPDistributedCacheException
	{
		// Token: 0x06010D3A RID: 68922 RVA: 0x00681AF2 File Offset: 0x0067FCF2
		public SPDistributedCacheClusterDownException()
			: this("Exception is thrown from SPDistributedCache internal execution!")
		{
		}

		// Token: 0x06010D3B RID: 68923 RVA: 0x00681AFF File Offset: 0x0067FCFF
		public SPDistributedCacheClusterDownException(string msg)
			: base(msg)
		{
		}

		// Token: 0x06010D3C RID: 68924 RVA: 0x00681B08 File Offset: 0x0067FD08
		public SPDistributedCacheClusterDownException(string msg, Exception e)
			: base(msg, e)
		{
		}

		// Token: 0x06010D3D RID: 68925 RVA: 0x00681B12 File Offset: 0x0067FD12
		protected SPDistributedCacheClusterDownException(SerializationInfo serializationInfo, StreamingContext streamingContext)
			: base(serializationInfo, streamingContext)
		{
		}
	}
}
