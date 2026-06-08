using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.PowerBI
{
	// Token: 0x02000363 RID: 867
	[DataContract]
	public class PowerBIAuditRecord : PowerBIBaseAuditRecord
	{
		// Token: 0x0600290F RID: 10511 RVA: 0x001EBB0F File Offset: 0x001E9D0F
		public PowerBIAuditRecord()
		{
			base.RecordType = AuditLogRecordType.PowerBIAudit;
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002910 RID: 10512 RVA: 0x001EBB1F File Offset: 0x001E9D1F
		// (set) Token: 0x06002911 RID: 10513 RVA: 0x001EBB27 File Offset: 0x001E9D27
		[DataMember(EmitDefaultValue = false, Name = "<ItemName>")]
		public string ItemName { get; set; }

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06002912 RID: 10514 RVA: 0x001EBB30 File Offset: 0x001E9D30
		// (set) Token: 0x06002913 RID: 10515 RVA: 0x001EBB38 File Offset: 0x001E9D38
		[DataMember(EmitDefaultValue = false, Name = "<WorkSpaceName>")]
		public string WorkSpaceName { get; set; }

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002914 RID: 10516 RVA: 0x001EBB41 File Offset: 0x001E9D41
		// (set) Token: 0x06002915 RID: 10517 RVA: 0x001EBB49 File Offset: 0x001E9D49
		[DataMember(EmitDefaultValue = false, Name = "<DatasetName>")]
		public string DatasetName { get; set; }

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002916 RID: 10518 RVA: 0x001EBB52 File Offset: 0x001E9D52
		// (set) Token: 0x06002917 RID: 10519 RVA: 0x001EBB5A File Offset: 0x001E9D5A
		[DataMember(EmitDefaultValue = false, Name = "<ReportName>")]
		public string ReportName { get; set; }

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002918 RID: 10520 RVA: 0x001EBB63 File Offset: 0x001E9D63
		// (set) Token: 0x06002919 RID: 10521 RVA: 0x001EBB6B File Offset: 0x001E9D6B
		[DataMember(EmitDefaultValue = false, Name = "<DashboardName>")]
		public string DashboardName { get; set; }

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x0600291A RID: 10522 RVA: 0x001EBB74 File Offset: 0x001E9D74
		// (set) Token: 0x0600291B RID: 10523 RVA: 0x001EBB7C File Offset: 0x001E9D7C
		[DataMember(EmitDefaultValue = false, Name = "<SharingInformation>")]
		public List<PowerBIAuditRecord.SharingInformationType> SharingInformation { get; set; }

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x0600291C RID: 10524 RVA: 0x001EBB85 File Offset: 0x001E9D85
		// (set) Token: 0x0600291D RID: 10525 RVA: 0x001EBB8D File Offset: 0x001E9D8D
		[DataMember(EmitDefaultValue = false, Name = "<MembershipInformation>")]
		public List<PowerBIAuditRecord.MembershipInformationType> MembershipInformation { get; set; }

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x0600291E RID: 10526 RVA: 0x001EBB96 File Offset: 0x001E9D96
		// (set) Token: 0x0600291F RID: 10527 RVA: 0x001EBB9E File Offset: 0x001E9D9E
		[DataMember(EmitDefaultValue = false, Name = "<OrgAppPermission>")]
		public string OrgAppPermission { get; set; }

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002920 RID: 10528 RVA: 0x001EBBA7 File Offset: 0x001E9DA7
		// (set) Token: 0x06002921 RID: 10529 RVA: 0x001EBBAF File Offset: 0x001E9DAF
		[DataMember(EmitDefaultValue = false, Name = "<SwitchState>")]
		public string SwitchState { get; set; }

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002922 RID: 10530 RVA: 0x001EBBB8 File Offset: 0x001E9DB8
		// (set) Token: 0x06002923 RID: 10531 RVA: 0x001EBBC0 File Offset: 0x001E9DC0
		[DataMember(EmitDefaultValue = false, Name = "<DataClassification>")]
		public string DataClassification { get; set; }

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002924 RID: 10532 RVA: 0x001EBBC9 File Offset: 0x001E9DC9
		// (set) Token: 0x06002925 RID: 10533 RVA: 0x001EBBD1 File Offset: 0x001E9DD1
		[DataMember(EmitDefaultValue = false, Name = "<AppName>")]
		public string AppName { get; set; }

		// Token: 0x06002926 RID: 10534 RVA: 0x001EBBDA File Offset: 0x001E9DDA
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x001EBBE2 File Offset: 0x001E9DE2
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x001EBBEA File Offset: 0x001E9DEA
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}

		// Token: 0x02000364 RID: 868
		[DataContract]
		public class SharingInformationType : IExtensibleDataObject, IVerifiable
		{
			// Token: 0x17000AE1 RID: 2785
			// (get) Token: 0x0600292A RID: 10538 RVA: 0x001EBBFA File Offset: 0x001E9DFA
			// (set) Token: 0x0600292B RID: 10539 RVA: 0x001EBC02 File Offset: 0x001E9E02
			[DataMember(EmitDefaultValue = false, Name = "<RecipientEmail>")]
			public string RecipientEmail { get; set; }

			// Token: 0x17000AE2 RID: 2786
			// (get) Token: 0x0600292C RID: 10540 RVA: 0x001EBC0B File Offset: 0x001E9E0B
			// (set) Token: 0x0600292D RID: 10541 RVA: 0x001EBC13 File Offset: 0x001E9E13
			[DataMember(EmitDefaultValue = false, Name = "<ResharePermission>")]
			public string ResharePermission { get; set; }

			// Token: 0x17000AE3 RID: 2787
			// (get) Token: 0x0600292E RID: 10542 RVA: 0x001EBC1C File Offset: 0x001E9E1C
			// (set) Token: 0x0600292F RID: 10543 RVA: 0x001EBC24 File Offset: 0x001E9E24
			ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

			// Token: 0x06002930 RID: 10544 RVA: 0x001EBC2D File Offset: 0x001E9E2D
			public virtual void Initialize()
			{
			}

			// Token: 0x06002931 RID: 10545 RVA: 0x001EBC2F File Offset: 0x001E9E2F
			public virtual void Validate()
			{
			}

			// Token: 0x06002932 RID: 10546 RVA: 0x001EBC31 File Offset: 0x001E9E31
			[OnDeserializing]
			private void OnDeserializing(StreamingContext context)
			{
				this.Initialize();
			}
		}

		// Token: 0x02000365 RID: 869
		[DataContract]
		public class MembershipInformationType : IExtensibleDataObject, IVerifiable
		{
			// Token: 0x17000AE4 RID: 2788
			// (get) Token: 0x06002934 RID: 10548 RVA: 0x001EBC41 File Offset: 0x001E9E41
			// (set) Token: 0x06002935 RID: 10549 RVA: 0x001EBC49 File Offset: 0x001E9E49
			[DataMember(EmitDefaultValue = false, Name = "<MemberEmail>")]
			public string MemberEmail { get; set; }

			// Token: 0x17000AE5 RID: 2789
			// (get) Token: 0x06002936 RID: 10550 RVA: 0x001EBC52 File Offset: 0x001E9E52
			// (set) Token: 0x06002937 RID: 10551 RVA: 0x001EBC5A File Offset: 0x001E9E5A
			[DataMember(EmitDefaultValue = false, Name = "<Status>")]
			public string Status { get; set; }

			// Token: 0x17000AE6 RID: 2790
			// (get) Token: 0x06002938 RID: 10552 RVA: 0x001EBC63 File Offset: 0x001E9E63
			// (set) Token: 0x06002939 RID: 10553 RVA: 0x001EBC6B File Offset: 0x001E9E6B
			ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

			// Token: 0x0600293A RID: 10554 RVA: 0x001EBC74 File Offset: 0x001E9E74
			public virtual void Initialize()
			{
			}

			// Token: 0x0600293B RID: 10555 RVA: 0x001EBC76 File Offset: 0x001E9E76
			public virtual void Validate()
			{
			}

			// Token: 0x0600293C RID: 10556 RVA: 0x001EBC78 File Offset: 0x001E9E78
			[OnDeserializing]
			private void OnDeserializing(StreamingContext context)
			{
				this.Initialize();
			}
		}
	}
}
