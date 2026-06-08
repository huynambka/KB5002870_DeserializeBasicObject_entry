using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.MicrosoftStream;

[DataContract]
public class MicrosoftStreamAuditRecord : Microsoft.Office.Audit.Schema.AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string ResourceUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ResourceTitle { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string EntityPath { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OperationDetails { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientApplicationId { get; set; }

	public MicrosoftStreamAuditRecord()
	{
		base.RecordType = AuditLogRecordType.MicrosoftStream;
		base.Workload = WorkloadType.MicrosoftStream.ToString();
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
