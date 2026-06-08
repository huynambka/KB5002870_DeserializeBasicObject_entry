using System;
using System.Globalization;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities;

internal class SPUnifiedAppsOfficeBundleQosEventBase : QosEventBase, IMetricEvent
{
	[LoggingField(LogProperty = true)]
	internal string UlsPrefetchCorrelationId { get; set; }

	[LoggingField(LogProperty = true)]
	internal string DocId { get; set; }

	[LoggingField(LogProperty = true)]
	internal string DocExt { get; set; }

	[LoggingField(LogProperty = true)]
	internal string DocLevel { get; set; }

	[LoggingField(LogProperty = true)]
	internal string DocCreatedTimeUTC { get; set; }

	[LoggingField(LogProperty = true)]
	internal string DocLastModifiedTimeUTC { get; set; }

	[LoggingField(LogProperty = true)]
	internal string RecordedTimeUTC { get; set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	internal string Status { get; set; }

	[LoggingField(LogProperty = true)]
	internal string GenerationReason { get; set; }

	internal SPUnifiedAppsOfficeBundleQosEventBase(SPFeatureId featureId)
		: base(NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.UnifiedApp), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), false, (string)null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		((QosEventBase)this).Feature = NullableEnum.op_Implicit((Enum)featureId);
		RecordedTimeUTC = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
		GenerationReason = "Unknown";
	}
}
