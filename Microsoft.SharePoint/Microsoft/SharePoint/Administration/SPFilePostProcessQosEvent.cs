using System;
using Cil;
using Cil.Events.SharepointOnline;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.GlobalEnums;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x020008CC RID: 2252
	internal sealed class SPFilePostProcessQosEvent : IncomingRequestQosEvent
	{
		// Token: 0x06005D5B RID: 23899 RVA: 0x002CA5E8 File Offset: 0x002C87E8
		public SPFilePostProcessQosEvent(Guid workItemId, Guid siteId, Guid docId, bool IsFolder, SPFilePostProcessorWorkItemSourceAction sourceAction)
		{
			this.WorkItemId = workItemId;
			this.SiteId = siteId;
			this.DocId = docId;
			this.IsFolder = IsFolder;
			this.SourceAction = sourceAction.ToString();
			base.Scenario = SPScenarioId.SharePoint;
			base.Component = SPComponentId.SPTimerJob;
			base.OperationName = SPOperationId.SPTimerJob_FilePostProcessing;
			base.CorrelationId = ((ULS.CorrelationGetVisibleID() != Guid.Empty) ? ULS.CorrelationGetVisibleID() : Guid.Empty);
		}

		// Token: 0x17001A1D RID: 6685
		// (get) Token: 0x06005D5C RID: 23900 RVA: 0x002CA685 File Offset: 0x002C8885
		// (set) Token: 0x06005D5D RID: 23901 RVA: 0x002CA68D File Offset: 0x002C888D
		[LoggingField(LogProperty = true, FieldType = FieldType.Dimension)]
		public string SourceAction { get; set; }

		// Token: 0x17001A1E RID: 6686
		// (get) Token: 0x06005D5E RID: 23902 RVA: 0x002CA696 File Offset: 0x002C8896
		// (set) Token: 0x06005D5F RID: 23903 RVA: 0x002CA69E File Offset: 0x002C889E
		[LoggingField(LogProperty = true, FieldType = FieldType.Dimension)]
		public bool IsFolder { get; set; }

		// Token: 0x17001A1F RID: 6687
		// (get) Token: 0x06005D60 RID: 23904 RVA: 0x002CA6A7 File Offset: 0x002C88A7
		// (set) Token: 0x06005D61 RID: 23905 RVA: 0x002CA6AF File Offset: 0x002C88AF
		[LoggingField(LogProperty = true)]
		public Guid WorkItemId { get; set; }

		// Token: 0x17001A20 RID: 6688
		// (get) Token: 0x06005D62 RID: 23906 RVA: 0x002CA6B8 File Offset: 0x002C88B8
		// (set) Token: 0x06005D63 RID: 23907 RVA: 0x002CA6C0 File Offset: 0x002C88C0
		[LoggingField(LogProperty = true)]
		public Guid SiteId { get; set; }

		// Token: 0x17001A21 RID: 6689
		// (get) Token: 0x06005D64 RID: 23908 RVA: 0x002CA6C9 File Offset: 0x002C88C9
		// (set) Token: 0x06005D65 RID: 23909 RVA: 0x002CA6D1 File Offset: 0x002C88D1
		[LoggingField(LogProperty = true)]
		public Guid DocId { get; set; }

		// Token: 0x17001A22 RID: 6690
		// (get) Token: 0x06005D66 RID: 23910 RVA: 0x002CA6DA File Offset: 0x002C88DA
		// (set) Token: 0x06005D67 RID: 23911 RVA: 0x002CA6E2 File Offset: 0x002C88E2
		[LoggingField(LogProperty = true, FieldType = FieldType.Metric)]
		public int SuccessfulCount { get; set; }

		// Token: 0x17001A23 RID: 6691
		// (get) Token: 0x06005D68 RID: 23912 RVA: 0x002CA6EB File Offset: 0x002C88EB
		// (set) Token: 0x06005D69 RID: 23913 RVA: 0x002CA6F3 File Offset: 0x002C88F3
		[LoggingField(LogProperty = true, FieldType = FieldType.Metric)]
		public int FailedCount { get; set; }
	}
}
