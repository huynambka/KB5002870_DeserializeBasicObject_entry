using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.MailSubmission;

[DataContract]
public class MailSubmissionData : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string SenderIP { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Subject { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? MessageDate { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Language { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public long? BCLValue { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string P1Sender { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string P1SenderDomain { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string P2Sender { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string P2SenderDomain { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<string> Recipients { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? FilterType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public DateTime? FilteringDate { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public int? SubmissionType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> ExtendedProperties { get; set; }

	public MailSubmissionData()
	{
		base.RecordType = AuditLogRecordType.MailSubmission;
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
