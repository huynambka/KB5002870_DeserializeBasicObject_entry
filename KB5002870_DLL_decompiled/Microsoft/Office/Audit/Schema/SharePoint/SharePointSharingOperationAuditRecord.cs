using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SharePoint;

[DataContract]
public class SharePointSharingOperationAuditRecord : SharePointAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public string TargetUserOrGroupName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string TargetUserOrGroupType { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SiteUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SourceRelativeUrl { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SourceFileName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SourceFileExtension { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string UniqueSharingId { get; set; }

	public SharePointSharingOperationAuditRecord()
	{
		base.RecordType = AuditLogRecordType.SharePointSharingOperation;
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
