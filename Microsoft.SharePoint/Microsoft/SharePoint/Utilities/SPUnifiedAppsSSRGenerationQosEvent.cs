using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002113 RID: 8467
	internal class SPUnifiedAppsSSRGenerationQosEvent : global::Cil.Events.SharepointOnline.QosEventBase, IMetricEvent
	{
		// Token: 0x06014C6F RID: 85103 RVA: 0x00802D9F File Offset: 0x00800F9F
		internal SPUnifiedAppsSSRGenerationQosEvent(SPFeatureId featureId)
			: base(SPScenarioId.SharePoint, SPComponentId.UnifiedApp, SPPropertyId.SharePoint, false, null)
		{
			base.Feature = featureId;
		}

		// Token: 0x170063B5 RID: 25525
		// (get) Token: 0x06014C70 RID: 85104 RVA: 0x00802DDC File Offset: 0x00800FDC
		// (set) Token: 0x06014C71 RID: 85105 RVA: 0x00802DE4 File Offset: 0x00800FE4
		[LoggingField(LogProperty = true)]
		internal string UlsPrefetchCorrelationId { get; set; }

		// Token: 0x170063B6 RID: 25526
		// (get) Token: 0x06014C72 RID: 85106 RVA: 0x00802DED File Offset: 0x00800FED
		// (set) Token: 0x06014C73 RID: 85107 RVA: 0x00802DF5 File Offset: 0x00800FF5
		[LoggingField(LogProperty = true)]
		internal string HttpStatus { get; set; }

		// Token: 0x170063B7 RID: 25527
		// (get) Token: 0x06014C74 RID: 85108 RVA: 0x00802DFE File Offset: 0x00800FFE
		// (set) Token: 0x06014C75 RID: 85109 RVA: 0x00802E06 File Offset: 0x00801006
		[LoggingField(LogProperty = true, FieldType = FieldType.Dimension)]
		internal string Status { get; set; }
	}
}
