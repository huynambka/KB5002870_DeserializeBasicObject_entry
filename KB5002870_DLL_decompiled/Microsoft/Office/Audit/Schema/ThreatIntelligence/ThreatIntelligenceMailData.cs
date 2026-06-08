using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.ThreatIntelligence;

[DataContract]
public class ThreatIntelligenceMailData : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public Guid? NetworkMessageId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string InternetMessageId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<AttachmentData> AttachmentData { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> Recipients { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Subject { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? MessageTime { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Verdict { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string P1Sender { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SenderIp { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DetectionType { get; set; }

	public ThreatIntelligenceMailData()
	{
		base.RecordType = AuditLogRecordType.ThreatIntelligence;
		base.Workload = WorkloadType.ThreatIntelligence.ToString();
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
