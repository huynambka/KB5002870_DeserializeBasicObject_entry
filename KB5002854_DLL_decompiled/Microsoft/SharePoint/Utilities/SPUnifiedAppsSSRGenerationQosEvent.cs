using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Utilities;

internal class SPUnifiedAppsSSRGenerationQosEvent : QosEventBase, IMetricEvent
{
	[LoggingField(LogProperty = true)]
	internal string UlsPrefetchCorrelationId { get; set; }

	[LoggingField(LogProperty = true)]
	internal string HttpStatus { get; set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	internal string Status { get; set; }

	internal SPUnifiedAppsSSRGenerationQosEvent(SPFeatureId featureId)
		: base(NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint), NullableEnum.op_Implicit((Enum)SPComponentId.UnifiedApp), NullableEnum.op_Implicit((Enum)SPPropertyId.SharePoint), false, (string)null)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		((QosEventBase)this).Feature = NullableEnum.op_Implicit((Enum)featureId);
	}
}
