using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000098 RID: 152
	internal class SCInsightsSharePointLog : SPSimpleUsageEvent
	{
		// Token: 0x060004AD RID: 1197 RVA: 0x0007F325 File Offset: 0x0007D525
		public SCInsightsSharePointLog(Guid pTenantId, string pDataType, long pData, long pTotalSize)
		{
			this.TenantId = pTenantId;
			this.DataType = pDataType;
			this.Data = pData;
			this.TotalSize = pTotalSize;
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0007F34A File Offset: 0x0007D54A
		internal SCInsightsSharePointLog()
		{
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0007F354 File Offset: 0x0007D554
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "TenantId", this.TenantId },
					{ "DataType", this.DataType },
					{ "Data", this.Data },
					{ "TotalSize", this.TotalSize }
				};
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0007F3BB File Offset: 0x0007D5BB
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("SCInsightsSharePointLog", this.PropertyDictionary);
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0007F3D0 File Offset: 0x0007D5D0
		public static void WriteLog(Guid pTenantId, string pDataType, long pData, long pTotalSize)
		{
			SPSimpleUsageEventLog.WriteLog("SCInsightsSharePointLog", new Dictionary<string, object>
			{
				{ "TenantId", pTenantId },
				{ "DataType", pDataType },
				{ "Data", pData },
				{ "TotalSize", pTotalSize }
			});
		}

		// Token: 0x040003FA RID: 1018
		internal Guid TenantId;

		// Token: 0x040003FB RID: 1019
		internal string DataType;

		// Token: 0x040003FC RID: 1020
		internal long Data;

		// Token: 0x040003FD RID: 1021
		internal long TotalSize;
	}
}
