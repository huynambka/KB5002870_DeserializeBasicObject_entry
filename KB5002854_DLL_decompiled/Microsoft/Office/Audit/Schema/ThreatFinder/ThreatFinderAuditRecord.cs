using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ThreatFinder;

[DataContract]
public class ThreatFinderAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string CampaignId { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string CampaignType { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string DisplayName { get; set; }

	[DataMember(IsRequired = true)]
	public DateTime CampaignInitiationTime { get; set; }

	[DataMember(IsRequired = true)]
	public List<string> Recipients { get; set; }

	public ThreatFinderAuditRecord()
	{
		base.RecordType = AuditLogRecordType.ThreatFinder;
		base.Workload = WorkloadType.SecurityComplianceCenter.ToString();
	}

	public override void Initialize()
	{
		base.Initialize();
	}

	public override void Validate()
	{
		base.Validate();
	}

	public override void Visit(IAuditRecordVisitor visitor)
	{
		visitor.Visit(this);
	}

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
