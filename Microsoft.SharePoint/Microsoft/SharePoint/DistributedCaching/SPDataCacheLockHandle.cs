using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A1C RID: 6684
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDataCacheLockHandle
	{
		// Token: 0x17005320 RID: 21280
		// (get) Token: 0x06010CDB RID: 68827 RVA: 0x00680A15 File Offset: 0x0067EC15
		internal DataCacheLockHandle SPCacheLockHandle
		{
			get
			{
				return this._dataCacheLockHandle;
			}
		}

		// Token: 0x06010CDC RID: 68828 RVA: 0x00680A1D File Offset: 0x0067EC1D
		internal SPDataCacheLockHandle(DataCacheLockHandle dataCacheLockHandle)
		{
			this._dataCacheLockHandle = dataCacheLockHandle;
		}

		// Token: 0x0400AC51 RID: 44113
		private DataCacheLockHandle _dataCacheLockHandle;
	}
}
