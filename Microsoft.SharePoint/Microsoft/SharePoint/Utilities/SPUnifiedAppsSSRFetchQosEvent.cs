using System;
using Cil;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002112 RID: 8466
	internal class SPUnifiedAppsSSRFetchQosEvent : SPUnifiedAppsOfficeBundleQosEventBase
	{
		// Token: 0x06014C6C RID: 85100 RVA: 0x00802D7D File Offset: 0x00800F7D
		internal SPUnifiedAppsSSRFetchQosEvent(SPFeatureId featureId)
			: base(featureId)
		{
			this.StreamSizeInBytes = -1L;
		}

		// Token: 0x170063B4 RID: 25524
		// (get) Token: 0x06014C6D RID: 85101 RVA: 0x00802D8E File Offset: 0x00800F8E
		// (set) Token: 0x06014C6E RID: 85102 RVA: 0x00802D96 File Offset: 0x00800F96
		[LoggingField(LogProperty = true)]
		internal long StreamSizeInBytes { get; set; }
	}
}
