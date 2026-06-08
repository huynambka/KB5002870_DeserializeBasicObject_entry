using System;
using System.Runtime.Serialization;
using System.Security.Permissions;
using Microsoft.ApplicationServer.Caching;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching
{
	// Token: 0x02001A1B RID: 6683
	[DataContract]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPDataCacheItemVersion
	{
		// Token: 0x1700531F RID: 21279
		// (get) Token: 0x06010CD9 RID: 68825 RVA: 0x006809FE File Offset: 0x0067EBFE
		internal DataCacheItemVersion SPCacheItemVersion
		{
			get
			{
				return this._dataCacheItemVersion;
			}
		}

		// Token: 0x06010CDA RID: 68826 RVA: 0x00680A06 File Offset: 0x0067EC06
		internal SPDataCacheItemVersion(DataCacheItemVersion dataCacheItemVersion)
		{
			this._dataCacheItemVersion = dataCacheItemVersion;
		}

		// Token: 0x0400AC50 RID: 44112
		private DataCacheItemVersion _dataCacheItemVersion;
	}
}
