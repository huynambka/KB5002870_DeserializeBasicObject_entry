using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BAC RID: 7084
	[DataContract(Name = "Auditing", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class NonAuditingEvent : AuditingEvent
	{
		// Token: 0x060119AC RID: 72108 RVA: 0x006D30CE File Offset: 0x006D12CE
		public NonAuditingEvent()
		{
			this.Name = "SPUnifiedAuditEntryNonAudit";
		}
	}
}
