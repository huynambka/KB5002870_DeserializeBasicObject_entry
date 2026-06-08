using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime
{
	// Token: 0x02001AB3 RID: 6835
	[Guid("1cd53db1-8361-48a2-8bcf-1e90754afd29")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal sealed class SPProdCustomerSetGlobalVersion : SPPersistedObject
	{
		// Token: 0x170053CA RID: 21450
		// (get) Token: 0x0601111E RID: 69918 RVA: 0x0069C0F6 File Offset: 0x0069A2F6
		// (set) Token: 0x0601111F RID: 69919 RVA: 0x0069C0FE File Offset: 0x0069A2FE
		public long HighestGlobalVersion
		{
			get
			{
				return this.highestGlobalVersion;
			}
			private set
			{
				this.highestGlobalVersion = value;
			}
		}

		// Token: 0x06011120 RID: 69920 RVA: 0x0069C107 File Offset: 0x0069A307
		public SPProdCustomerSetGlobalVersion()
		{
		}

		// Token: 0x06011121 RID: 69921 RVA: 0x0069C10F File Offset: 0x0069A30F
		internal SPProdCustomerSetGlobalVersion(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x06011122 RID: 69922 RVA: 0x0069C11C File Offset: 0x0069A31C
		internal static SPProdCustomerSetGlobalVersion SetHighestGlobalVersion(long highestGlobalVersion)
		{
			SPProdCustomerSetGlobalVersion instanceForce = SPProdCustomerSetGlobalVersion.GetInstanceForce();
			if (instanceForce.HighestGlobalVersion != highestGlobalVersion)
			{
				instanceForce.HighestGlobalVersion = highestGlobalVersion;
				instanceForce.Update();
			}
			ULS.SendTraceTag(21760205U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "ProdCustomerSet with global version up to {0} (inclusive) have been deployed into configDB", new object[] { highestGlobalVersion });
			return instanceForce;
		}

		// Token: 0x06011123 RID: 69923 RVA: 0x0069C170 File Offset: 0x0069A370
		internal static SPProdCustomerSetGlobalVersion IncrementHighestGlobalVersion()
		{
			SPProdCustomerSetGlobalVersion instanceForce = SPProdCustomerSetGlobalVersion.GetInstanceForce();
			instanceForce.HighestGlobalVersion += 1L;
			instanceForce.Update();
			ULS.SendTraceTag(21760206U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "ProdCustomerSet with global version up to {0} (inclusive) have been deployed into configDB", new object[] { instanceForce.HighestGlobalVersion });
			return instanceForce;
		}

		// Token: 0x06011124 RID: 69924 RVA: 0x0069C1C8 File Offset: 0x0069A3C8
		internal static long GetHighestGlobalVersion()
		{
			SPProdCustomerSetGlobalVersion instance = SPProdCustomerSetGlobalVersion.GetInstance();
			if (instance != null)
			{
				return instance.HighestGlobalVersion;
			}
			return -1L;
		}

		// Token: 0x06011125 RID: 69925 RVA: 0x0069C1F0 File Offset: 0x0069A3F0
		internal static SPProdCustomerSetGlobalVersion GetInstance()
		{
			SPFarm local = SPFarm.Local;
			if (local == null)
			{
				throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
			}
			return local.GetChild<SPProdCustomerSetGlobalVersion>("SPProdCustomerSetGlobalVersion");
		}

		// Token: 0x06011126 RID: 69926 RVA: 0x0069C224 File Offset: 0x0069A424
		internal static SPProdCustomerSetGlobalVersion GetInstanceForce()
		{
			SPProdCustomerSetGlobalVersion spprodCustomerSetGlobalVersion = SPProdCustomerSetGlobalVersion.GetInstance();
			if (spprodCustomerSetGlobalVersion == null)
			{
				SPFarm local = SPFarm.Local;
				if (local == null)
				{
					throw new InvalidOperationException("Operation failed.  The local farm cannot be found.");
				}
				spprodCustomerSetGlobalVersion = new SPProdCustomerSetGlobalVersion("SPProdCustomerSetGlobalVersion", local, Guid.NewGuid());
				spprodCustomerSetGlobalVersion.HighestGlobalVersion = -1L;
				spprodCustomerSetGlobalVersion.Update();
			}
			return spprodCustomerSetGlobalVersion;
		}

		// Token: 0x0400AEFC RID: 44796
		private const string ObjectName = "SPProdCustomerSetGlobalVersion";

		// Token: 0x0400AEFD RID: 44797
		[Persisted]
		private long highestGlobalVersion;
	}
}
