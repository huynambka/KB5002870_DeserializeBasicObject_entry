using System;
using System.Globalization;
using Cil;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002111 RID: 8465
	internal class SPUnifiedAppsOfficeBundleQosEvent : SPUnifiedAppsOfficeBundleQosEventBase
	{
		// Token: 0x06014C65 RID: 85093 RVA: 0x00802CF8 File Offset: 0x00800EF8
		internal SPUnifiedAppsOfficeBundleQosEvent()
			: base(SPFeatureId.UnifiedApp_SPUnifiedAppsOfficeBundleStatus)
		{
			this.BundleGenerationTimeUTC = DateTime.MaxValue.ToString("o", CultureInfo.InvariantCulture);
			this.BundleLastUpdatedTimeUTC = DateTime.MaxValue.ToString("o", CultureInfo.InvariantCulture);
		}

		// Token: 0x170063B1 RID: 25521
		// (get) Token: 0x06014C66 RID: 85094 RVA: 0x00802D4A File Offset: 0x00800F4A
		// (set) Token: 0x06014C67 RID: 85095 RVA: 0x00802D52 File Offset: 0x00800F52
		[LoggingField(LogProperty = true)]
		internal string BundleGenerationTimeUTC { get; set; }

		// Token: 0x170063B2 RID: 25522
		// (get) Token: 0x06014C68 RID: 85096 RVA: 0x00802D5B File Offset: 0x00800F5B
		// (set) Token: 0x06014C69 RID: 85097 RVA: 0x00802D63 File Offset: 0x00800F63
		[LoggingField(LogProperty = true)]
		internal string BundleLastUpdatedTimeUTC { get; set; }

		// Token: 0x170063B3 RID: 25523
		// (get) Token: 0x06014C6A RID: 85098 RVA: 0x00802D6C File Offset: 0x00800F6C
		// (set) Token: 0x06014C6B RID: 85099 RVA: 0x00802D74 File Offset: 0x00800F74
		[LoggingField(LogProperty = true)]
		internal string SPSiteId { get; set; }
	}
}
