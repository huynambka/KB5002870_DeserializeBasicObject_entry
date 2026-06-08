using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema;

[DataContract]
public class AuditRecord : BaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string ObjectId { get; set; }

	[DataMember(EmitDefaultValue = false, IsRequired = true)]
	public string UserId { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ClientIP { get; set; }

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
