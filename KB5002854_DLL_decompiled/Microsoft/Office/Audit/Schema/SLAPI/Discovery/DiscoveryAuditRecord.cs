using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Discovery;

[DataContract]
public class DiscoveryAuditRecord : Microsoft.Office.Audit.Schema.AuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string ObjectType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string Case { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<Query>")]
	public string Query { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<ExchangeLocations>")]
	public string ExchangeLocations { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SharepointLocations>")]
	public string SharepointLocations { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<OneDriveLocations>")]
	public string OneDriveLocations { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<PublicFolderLocations>")]
	public string PublicFolderLocations { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<Exclusions>")]
	public List<NameValuePair> Exclusions { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<ExtendedProperties>")]
	public List<NameValuePair> ExtendedProperties { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<Parameters>")]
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

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
