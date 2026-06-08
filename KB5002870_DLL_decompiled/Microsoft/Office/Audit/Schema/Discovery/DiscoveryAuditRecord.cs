using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Discovery;

[DataContract]
public class DiscoveryAuditRecord : AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string ObjectType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Case { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Query { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ExchangeLocations { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SharepointLocations { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OneDriveLocations { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string PublicFolderLocations { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> Exclusions { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> ExtendedProperties { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<NameValuePair> Parameters { get; set; }

	public DiscoveryAuditRecord()
	{
		base.RecordType = AuditLogRecordType.Discovery;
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
