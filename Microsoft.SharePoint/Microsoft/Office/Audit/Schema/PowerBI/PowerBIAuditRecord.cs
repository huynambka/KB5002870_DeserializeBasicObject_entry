using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.PowerBI
{
	// Token: 0x0200035F RID: 863
	[DataContract]
	public class PowerBIAuditRecord : PowerBIBaseAuditRecord
	{
		// Token: 0x060028D7 RID: 10455 RVA: 0x001EB938 File Offset: 0x001E9B38
		public PowerBIAuditRecord()
		{
			base.RecordType = AuditLogRecordType.PowerBIAudit;
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x060028D8 RID: 10456 RVA: 0x001EB948 File Offset: 0x001E9B48
		// (set) Token: 0x060028D9 RID: 10457 RVA: 0x001EB950 File Offset: 0x001E9B50
		[DataMember(EmitDefaultValue = false)]
		public string ItemName { get; set; }

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x060028DA RID: 10458 RVA: 0x001EB959 File Offset: 0x001E9B59
		// (set) Token: 0x060028DB RID: 10459 RVA: 0x001EB961 File Offset: 0x001E9B61
		[DataMember(EmitDefaultValue = false)]
		public string WorkSpaceName { get; set; }

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x060028DC RID: 10460 RVA: 0x001EB96A File Offset: 0x001E9B6A
		// (set) Token: 0x060028DD RID: 10461 RVA: 0x001EB972 File Offset: 0x001E9B72
		[DataMember(EmitDefaultValue = false)]
		public string DatasetName { get; set; }

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x060028DE RID: 10462 RVA: 0x001EB97B File Offset: 0x001E9B7B
		// (set) Token: 0x060028DF RID: 10463 RVA: 0x001EB983 File Offset: 0x001E9B83
		[DataMember(EmitDefaultValue = false)]
		public string ReportName { get; set; }

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x060028E0 RID: 10464 RVA: 0x001EB98C File Offset: 0x001E9B8C
		// (set) Token: 0x060028E1 RID: 10465 RVA: 0x001EB994 File Offset: 0x001E9B94
		[DataMember(EmitDefaultValue = false)]
		public string DashboardName { get; set; }

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x060028E2 RID: 10466 RVA: 0x001EB99D File Offset: 0x001E9B9D
		// (set) Token: 0x060028E3 RID: 10467 RVA: 0x001EB9A5 File Offset: 0x001E9BA5
		[DataMember(EmitDefaultValue = false)]
		public List<PowerBIAuditRecord.SharingInformationType> SharingInformation { get; set; }

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x060028E4 RID: 10468 RVA: 0x001EB9AE File Offset: 0x001E9BAE
		// (set) Token: 0x060028E5 RID: 10469 RVA: 0x001EB9B6 File Offset: 0x001E9BB6
		[DataMember(EmitDefaultValue = false)]
		public List<PowerBIAuditRecord.MembershipInformationType> MembershipInformation { get; set; }

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x060028E6 RID: 10470 RVA: 0x001EB9BF File Offset: 0x001E9BBF
		// (set) Token: 0x060028E7 RID: 10471 RVA: 0x001EB9C7 File Offset: 0x001E9BC7
		[DataMember(EmitDefaultValue = false)]
		public string OrgAppPermission { get; set; }

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x060028E8 RID: 10472 RVA: 0x001EB9D0 File Offset: 0x001E9BD0
		// (set) Token: 0x060028E9 RID: 10473 RVA: 0x001EB9D8 File Offset: 0x001E9BD8
		[DataMember(EmitDefaultValue = false)]
		public string SwitchState { get; set; }

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x060028EA RID: 10474 RVA: 0x001EB9E1 File Offset: 0x001E9BE1
		// (set) Token: 0x060028EB RID: 10475 RVA: 0x001EB9E9 File Offset: 0x001E9BE9
		[DataMember(EmitDefaultValue = false)]
		public string DataClassification { get; set; }

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x060028EC RID: 10476 RVA: 0x001EB9F2 File Offset: 0x001E9BF2
		// (set) Token: 0x060028ED RID: 10477 RVA: 0x001EB9FA File Offset: 0x001E9BFA
		[DataMember(EmitDefaultValue = false)]
		public string AppName { get; set; }

		// Token: 0x060028EE RID: 10478 RVA: 0x001EBA03 File Offset: 0x001E9C03
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x060028EF RID: 10479 RVA: 0x001EBA0B File Offset: 0x001E9C0B
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x001EBA13 File Offset: 0x001E9C13
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x001EBA1C File Offset: 0x001E9C1C
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}

		// Token: 0x02000360 RID: 864
		[DataContract]
		public class SharingInformationType : IExtensibleDataObject, IVerifiable
		{
			// Token: 0x17000ACD RID: 2765
			// (get) Token: 0x060028F3 RID: 10483 RVA: 0x001EBA2C File Offset: 0x001E9C2C
			// (set) Token: 0x060028F4 RID: 10484 RVA: 0x001EBA34 File Offset: 0x001E9C34
			[DataMember(EmitDefaultValue = false)]
			public string RecipientEmail { get; set; }

			// Token: 0x17000ACE RID: 2766
			// (get) Token: 0x060028F5 RID: 10485 RVA: 0x001EBA3D File Offset: 0x001E9C3D
			// (set) Token: 0x060028F6 RID: 10486 RVA: 0x001EBA45 File Offset: 0x001E9C45
			[DataMember(EmitDefaultValue = false)]
			public string ResharePermission { get; set; }

			// Token: 0x17000ACF RID: 2767
			// (get) Token: 0x060028F7 RID: 10487 RVA: 0x001EBA4E File Offset: 0x001E9C4E
			// (set) Token: 0x060028F8 RID: 10488 RVA: 0x001EBA56 File Offset: 0x001E9C56
			ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

			// Token: 0x060028F9 RID: 10489 RVA: 0x001EBA5F File Offset: 0x001E9C5F
			public virtual void Initialize()
			{
			}

			// Token: 0x060028FA RID: 10490 RVA: 0x001EBA61 File Offset: 0x001E9C61
			public virtual void Validate()
			{
			}

			// Token: 0x060028FB RID: 10491 RVA: 0x001EBA63 File Offset: 0x001E9C63
			[OnDeserializing]
			private void OnDeserializing(StreamingContext context)
			{
				this.Initialize();
			}
		}

		// Token: 0x02000361 RID: 865
		[DataContract]
		public class MembershipInformationType : IExtensibleDataObject, IVerifiable
		{
			// Token: 0x17000AD0 RID: 2768
			// (get) Token: 0x060028FD RID: 10493 RVA: 0x001EBA73 File Offset: 0x001E9C73
			// (set) Token: 0x060028FE RID: 10494 RVA: 0x001EBA7B File Offset: 0x001E9C7B
			[DataMember(EmitDefaultValue = false)]
			public string MemberEmail { get; set; }

			// Token: 0x17000AD1 RID: 2769
			// (get) Token: 0x060028FF RID: 10495 RVA: 0x001EBA84 File Offset: 0x001E9C84
			// (set) Token: 0x06002900 RID: 10496 RVA: 0x001EBA8C File Offset: 0x001E9C8C
			[DataMember(EmitDefaultValue = false)]
			public string Status { get; set; }

			// Token: 0x17000AD2 RID: 2770
			// (get) Token: 0x06002901 RID: 10497 RVA: 0x001EBA95 File Offset: 0x001E9C95
			// (set) Token: 0x06002902 RID: 10498 RVA: 0x001EBA9D File Offset: 0x001E9C9D
			ExtensionDataObject IExtensibleDataObject.ExtensionData { get; set; }

			// Token: 0x06002903 RID: 10499 RVA: 0x001EBAA6 File Offset: 0x001E9CA6
			public virtual void Initialize()
			{
			}

			// Token: 0x06002904 RID: 10500 RVA: 0x001EBAA8 File Offset: 0x001E9CA8
			public virtual void Validate()
			{
			}

			// Token: 0x06002905 RID: 10501 RVA: 0x001EBAAA File Offset: 0x001E9CAA
			[OnDeserializing]
			private void OnDeserializing(StreamingContext context)
			{
				this.Initialize();
			}
		}
	}
}
