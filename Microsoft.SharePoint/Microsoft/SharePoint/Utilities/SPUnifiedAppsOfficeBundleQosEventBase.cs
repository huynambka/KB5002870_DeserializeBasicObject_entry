using System;
using System.Globalization;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002110 RID: 8464
	internal class SPUnifiedAppsOfficeBundleQosEventBase : global::Cil.Events.SharepointOnline.QosEventBase, IMetricEvent
	{
		// Token: 0x06014C52 RID: 85074 RVA: 0x00802BEC File Offset: 0x00800DEC
		internal SPUnifiedAppsOfficeBundleQosEventBase(SPFeatureId featureId)
			: base(SPScenarioId.SharePoint, SPComponentId.UnifiedApp, SPPropertyId.SharePoint, false, null)
		{
			base.Feature = featureId;
			this.RecordedTimeUTC = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
			this.GenerationReason = "Unknown";
		}

		// Token: 0x170063A8 RID: 25512
		// (get) Token: 0x06014C53 RID: 85075 RVA: 0x00802C5C File Offset: 0x00800E5C
		// (set) Token: 0x06014C54 RID: 85076 RVA: 0x00802C64 File Offset: 0x00800E64
		[LoggingField(LogProperty = true)]
		internal string UlsPrefetchCorrelationId { get; set; }

		// Token: 0x170063A9 RID: 25513
		// (get) Token: 0x06014C55 RID: 85077 RVA: 0x00802C6D File Offset: 0x00800E6D
		// (set) Token: 0x06014C56 RID: 85078 RVA: 0x00802C75 File Offset: 0x00800E75
		[LoggingField(LogProperty = true)]
		internal string DocId { get; set; }

		// Token: 0x170063AA RID: 25514
		// (get) Token: 0x06014C57 RID: 85079 RVA: 0x00802C7E File Offset: 0x00800E7E
		// (set) Token: 0x06014C58 RID: 85080 RVA: 0x00802C86 File Offset: 0x00800E86
		[LoggingField(LogProperty = true)]
		internal string DocExt { get; set; }

		// Token: 0x170063AB RID: 25515
		// (get) Token: 0x06014C59 RID: 85081 RVA: 0x00802C8F File Offset: 0x00800E8F
		// (set) Token: 0x06014C5A RID: 85082 RVA: 0x00802C97 File Offset: 0x00800E97
		[LoggingField(LogProperty = true)]
		internal string DocLevel { get; set; }

		// Token: 0x170063AC RID: 25516
		// (get) Token: 0x06014C5B RID: 85083 RVA: 0x00802CA0 File Offset: 0x00800EA0
		// (set) Token: 0x06014C5C RID: 85084 RVA: 0x00802CA8 File Offset: 0x00800EA8
		[LoggingField(LogProperty = true)]
		internal string DocCreatedTimeUTC { get; set; }

		// Token: 0x170063AD RID: 25517
		// (get) Token: 0x06014C5D RID: 85085 RVA: 0x00802CB1 File Offset: 0x00800EB1
		// (set) Token: 0x06014C5E RID: 85086 RVA: 0x00802CB9 File Offset: 0x00800EB9
		[LoggingField(LogProperty = true)]
		internal string DocLastModifiedTimeUTC { get; set; }

		// Token: 0x170063AE RID: 25518
		// (get) Token: 0x06014C5F RID: 85087 RVA: 0x00802CC2 File Offset: 0x00800EC2
		// (set) Token: 0x06014C60 RID: 85088 RVA: 0x00802CCA File Offset: 0x00800ECA
		[LoggingField(LogProperty = true)]
		internal string RecordedTimeUTC { get; set; }

		// Token: 0x170063AF RID: 25519
		// (get) Token: 0x06014C61 RID: 85089 RVA: 0x00802CD3 File Offset: 0x00800ED3
		// (set) Token: 0x06014C62 RID: 85090 RVA: 0x00802CDB File Offset: 0x00800EDB
		[LoggingField(LogProperty = true, FieldType = FieldType.Dimension)]
		internal string Status { get; set; }

		// Token: 0x170063B0 RID: 25520
		// (get) Token: 0x06014C63 RID: 85091 RVA: 0x00802CE4 File Offset: 0x00800EE4
		// (set) Token: 0x06014C64 RID: 85092 RVA: 0x00802CEC File Offset: 0x00800EEC
		[LoggingField(LogProperty = true)]
		internal string GenerationReason { get; set; }
	}
}
