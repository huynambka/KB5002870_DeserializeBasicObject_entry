using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "Auditing", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal class NonAuditingEvent : AuditingEvent
{
	public NonAuditingEvent()
	{
		Name = "SPUnifiedAuditEntryNonAudit";
	}
}
