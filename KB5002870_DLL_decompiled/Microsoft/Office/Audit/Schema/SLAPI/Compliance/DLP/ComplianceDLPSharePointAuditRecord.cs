using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Compliance.DLP;

[DataContract]
public class ComplianceDLPSharePointAuditRecord : ComplianceDLPBaseAuditRecord
{
	private const string DlpUserId = "DLPAgent";

	private const string DlpUserKey = "DLPAgent";

	[DataMember(EmitDefaultValue = false)]
	public SharePointMetaDataInfo SharePointMetaData { get; set; }

	public void UpdateProperties()
	{
		base.UserId = "DLPAgent";
		base.UserKey = "DLPAgent";
		base.UserType = UserType.System;
	}

	public ComplianceDLPSharePointAuditRecord()
	{
		base.RecordType = AuditLogRecordType.ComplianceDLPSharePoint;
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
