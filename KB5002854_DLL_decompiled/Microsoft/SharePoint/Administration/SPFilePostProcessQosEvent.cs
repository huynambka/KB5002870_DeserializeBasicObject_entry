using System;
using Cil;
using Cil.Events.Internal;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Administration;

internal sealed class SPFilePostProcessQosEvent : IncomingRequestQosEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SourceAction { get; set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsFolder { get; set; }

	[LoggingField(LogProperty = true)]
	public Guid WorkItemId { get; set; }

	[LoggingField(LogProperty = true)]
	public Guid SiteId { get; set; }

	[LoggingField(LogProperty = true)]
	public Guid DocId { get; set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int SuccessfulCount { get; set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int FailedCount { get; set; }

	public SPFilePostProcessQosEvent(Guid workItemId, Guid siteId, Guid docId, bool IsFolder, SPFilePostProcessorWorkItemSourceAction sourceAction)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		WorkItemId = workItemId;
		SiteId = siteId;
		DocId = docId;
		this.IsFolder = IsFolder;
		SourceAction = sourceAction.ToString();
		((QosEventBase)this).Scenario = NullableEnum.op_Implicit((Enum)SPScenarioId.SharePoint);
		((QosEventBase)this).Component = NullableEnum.op_Implicit((Enum)SPComponentId.SPTimerJob);
		((IncomingRequestQosEvent)this).OperationName = NullableEnum.op_Implicit((Enum)SPOperationId.SPTimerJob_FilePostProcessing);
		((QosEventBase)this).CorrelationId = ((ULS.CorrelationGetVisibleID() != Guid.Empty) ? ULS.CorrelationGetVisibleID() : Guid.Empty);
	}
}
