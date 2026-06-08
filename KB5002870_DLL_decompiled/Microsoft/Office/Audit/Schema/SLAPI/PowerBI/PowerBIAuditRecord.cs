using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.PowerBI;

[DataContract]
public class PowerBIAuditRecord : PowerBIBaseAuditRecord
{
	[DataContract]
	public class SharingInformationType : IExtensibleDataObject, IVerifiable
	{
		[DataMember(EmitDefaultValue = false, Name = "<RecipientEmail>")]
		public string RecipientEmail { get; set; }

		[DataMember(EmitDefaultValue = false, Name = "<ResharePermission>")]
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
		[DataMember(EmitDefaultValue = false, Name = "<MemberEmail>")]
		public string MemberEmail { get; set; }

		[DataMember(EmitDefaultValue = false, Name = "<Status>")]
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

	[DataMember(EmitDefaultValue = false, Name = "<ItemName>")]
	public string ItemName { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<WorkSpaceName>")]
	public string WorkSpaceName { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<DatasetName>")]
	public string DatasetName { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<ReportName>")]
	public string ReportName { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<DashboardName>")]
	public string DashboardName { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SharingInformation>")]
	public List<SharingInformationType> SharingInformation { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<MembershipInformation>")]
	public List<MembershipInformationType> MembershipInformation { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<OrgAppPermission>")]
	public string OrgAppPermission { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<SwitchState>")]
	public string SwitchState { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<DataClassification>")]
	public string DataClassification { get; set; }

	[DataMember(EmitDefaultValue = false, Name = "<AppName>")]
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

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		Initialize();
	}
}
