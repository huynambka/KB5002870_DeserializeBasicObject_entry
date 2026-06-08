using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.ThreatFinder;

[DataContract]
public class ThreatFinderAuditRecord : Microsoft.Office.Audit.Schema.AuditRecord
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

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
