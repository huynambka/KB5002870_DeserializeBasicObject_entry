using System;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract
{
	// Token: 0x02001BAD RID: 7085
	[DataContract(Name = "Auditing", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
	internal class SecuredAuditingEvent : AuditingEvent
	{
		// Token: 0x060119AD RID: 72109 RVA: 0x006D30E1 File Offset: 0x006D12E1
		public SecuredAuditingEvent()
		{
			this.Name = "SPSecuredUnifiedAuditEntry";
		}
	}
}
