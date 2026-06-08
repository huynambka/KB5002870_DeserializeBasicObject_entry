using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.SharePoint.Instrumentation.DataContract;

[DataContract(Name = "Auditing", Namespace = "Microsoft.SharePoint.Instrumentation.DataContract")]
internal class AuditingEvent : ServerEvent
{
	public string OrgId { get; set; }

	public string UserKey { get; set; }

	public string Workload { get; set; }

	public string Operation { get; set; }

	public string SerializedAuditingRecord { get; set; }

	internal override Dictionary<string, object> Schema
	{
		get
		{
			Dictionary<string, object> schema = base.Schema;
			schema.Add("OrgId", OrgId);
			schema.Add("UserKey", UserKey);
			schema.Add("Workload", Workload);
			schema.Add("Operation", Operation);
			schema.Add("SerializedData", SerializedAuditingRecord);
			return schema;
		}
	}

	public AuditingEvent()
	{
		Name = "SPUnifiedAuditEntry";
	}
}
