using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.PowerBI;

[DataContract]
public class PowerBIAuditRecord : PowerBIBaseAuditRecord
{
	[DataContract]
	public class SharingInformationType : IExtensibleDataObject, IVerifiable
	{
		[DataMember(EmitDefaultValue = false)]
		public string RecipientEmail { get; set; }

		[DataMember(EmitDefaultValue = false)]
		public string ResharePermission { get; set; }

		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		public virtual void Initialize()
		{
		}

		public virtual void Validate()
		{
		}

		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			Initialize();
		}
	}

	[DataContract]
	public class MembershipInformationType : IExtensibleDataObject, IVerifiable
	{
		[DataMember(EmitDefaultValue = false)]
		public string MemberEmail { get; set; }

		[DataMember(EmitDefaultValue = false)]
		public string Status { get; set; }

		ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

		public virtual void Initialize()
		{
		}

		public virtual void Validate()
		{
		}

		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			Initialize();
		}
	}

	[DataMember(EmitDefaultValue = false)]
	public string ItemName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string WorkSpaceName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DatasetName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string ReportName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DashboardName { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<SharingInformationType> SharingInformation { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public List<MembershipInformationType> MembershipInformation { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string OrgAppPermission { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string SwitchState { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string DataClassification { get; set; }

	[DataMember(EmitDefaultValue = false)]
	public string AppName { get; set; }

	public PowerBIAuditRecord()
	{
		base.RecordType = AuditLogRecordType.PowerBIAudit;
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
