using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public class ComplianceDLPSharePointClassificationAuditRecord : ComplianceDLPClassificationBaseAuditRecord
{
	[DataMember(EmitDefaultValue = false)]
	public SharePointDocumentMetaDataInfo SharePointMetaData { get; set; }

	public ComplianceDLPSharePointClassificationAuditRecord()
	{
		base.RecordType = AuditLogRecordType.ComplianceDLPSharePointClassification;
		base.Workload = WorkloadType.SharePoint.ToString();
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
