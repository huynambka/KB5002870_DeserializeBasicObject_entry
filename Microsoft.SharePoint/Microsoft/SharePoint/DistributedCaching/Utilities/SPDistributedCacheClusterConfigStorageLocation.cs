using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A4B RID: 6731
	[Guid("B793A4F5-7982-41D5-8940-1CCFAA4C6D2B")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPDistributedCacheClusterConfigStorageLocation : SPAutoSerializingObject
	{
		// Token: 0x06010DC4 RID: 69060 RVA: 0x00684643 File Offset: 0x00682843
		[EditorBrowsable(EditorBrowsableState.Never)]
		public SPDistributedCacheClusterConfigStorageLocation()
		{
		}

		// Token: 0x06010DC5 RID: 69061 RVA: 0x0068464B File Offset: 0x0068284B
		public SPDistributedCacheClusterConfigStorageLocation(string provider, string connectionString)
		{
			this._provider = provider;
			this._connectionString = connectionString;
		}

		// Token: 0x17005355 RID: 21333
		// (get) Token: 0x06010DC6 RID: 69062 RVA: 0x00684661 File Offset: 0x00682861
		public string Provider
		{
			get
			{
				return this._provider;
			}
		}

		// Token: 0x17005356 RID: 21334
		// (get) Token: 0x06010DC7 RID: 69063 RVA: 0x00684669 File Offset: 0x00682869
		// (set) Token: 0x06010DC8 RID: 69064 RVA: 0x00684671 File Offset: 0x00682871
		public string ConnectionString
		{
			get
			{
				return this._connectionString;
			}
			set
			{
				this._connectionString = value;
			}
		}

		// Token: 0x0400AD53 RID: 44371
		[Persisted]
		private string _provider;

		// Token: 0x0400AD54 RID: 44372
		[Persisted]
		private string _connectionString;
	}
}
