using System;
using System.Collections.Generic;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.DistributedCaching.Utilities
{
	// Token: 0x02001A5A RID: 6746
	[Guid("18DAD834-F4AF-4F5F-A8D8-AEC4E90C665D")]
	public sealed class SPDistributedCacheCallUsageProvider : SPUsageProvider
	{
		// Token: 0x06010EAF RID: 69295 RVA: 0x0068D744 File Offset: 0x0068B944
		public SPDistributedCacheCallUsageProvider()
		{
		}

		// Token: 0x06010EB0 RID: 69296 RVA: 0x0068D74C File Offset: 0x0068B94C
		public SPDistributedCacheCallUsageProvider(SPFarm farm)
			: base(farm)
		{
		}

		// Token: 0x1700537E RID: 21374
		// (get) Token: 0x06010EB1 RID: 69297 RVA: 0x0068D758 File Offset: 0x0068B958
		public override IList<SPColumnDefinition> Columns
		{
			get
			{
				if (this.m_Columns == null)
				{
					this.m_Columns = new List<SPColumnDefinition>
					{
						new SPColumnDefinition("DistributedCacheName", SqlDbType.NVarChar, 255),
						new SPColumnDefinition("DistributedCacheApiName", SqlDbType.NVarChar, 255),
						new SPColumnDefinition("DistributedCacheApiDuration", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheObjectSize", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheMisses", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheHits", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheFailures", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheObjectsRequested", SqlDbType.BigInt),
						new SPColumnDefinition("DistributedCacheFailedRequestEndPoint", SqlDbType.NVarChar, 128)
					};
				}
				return this.m_Columns;
			}
		}

		// Token: 0x1700537F RID: 21375
		// (get) Token: 0x06010EB2 RID: 69298 RVA: 0x0068D82E File Offset: 0x0068BA2E
		public override string TableName
		{
			get
			{
				return "SPDistributedCacheCalls";
			}
		}

		// Token: 0x17005380 RID: 21376
		// (get) Token: 0x06010EB3 RID: 69299 RVA: 0x0068D835 File Offset: 0x0068BA35
		public override bool ProvisionSchema
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17005381 RID: 21377
		// (get) Token: 0x06010EB4 RID: 69300 RVA: 0x0068D838 File Offset: 0x0068BA38
		public override Type UsageEntryType
		{
			get
			{
				return typeof(SPDistributedCacheUsageEntry);
			}
		}

		// Token: 0x17005382 RID: 21378
		// (get) Token: 0x06010EB5 RID: 69301 RVA: 0x0068D844 File Offset: 0x0068BA44
		public override bool Hidden
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17005383 RID: 21379
		// (get) Token: 0x06010EB6 RID: 69302 RVA: 0x0068D847 File Offset: 0x0068BA47
		public override string Description
		{
			get
			{
				return "Definition of usage fields for SPDistributedCache calls";
			}
		}

		// Token: 0x06010EB7 RID: 69303 RVA: 0x0068D84E File Offset: 0x0068BA4E
		public override SPUsageEntry ParseLogFileEntry(object[] value)
		{
			return new SPDistributedCacheUsageEntry(value);
		}

		// Token: 0x06010EB8 RID: 69304 RVA: 0x0068D858 File Offset: 0x0068BA58
		public static void RegisterUsageProvider()
		{
			SPDistributedCacheCallUsageProvider local = SPUsageDefinition.GetLocal<SPDistributedCacheCallUsageProvider>();
			if (null != local)
			{
				local.Enabled = true;
				local.Update();
			}
		}

		// Token: 0x0400AD6F RID: 44399
		internal const string s_TableName = "SPDistributedCacheCalls";

		// Token: 0x0400AD70 RID: 44400
		private List<SPColumnDefinition> m_Columns;
	}
}
