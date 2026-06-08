using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.Yammer
{
	// Token: 0x02000376 RID: 886
	[DataContract]
	public class YammerAuditRecord : AuditRecord
	{
		// Token: 0x06002A03 RID: 10755 RVA: 0x001EC392 File Offset: 0x001EA592
		public YammerAuditRecord()
		{
			base.RecordType = AuditLogRecordType.Yammer;
			base.Workload = WorkloadType.Yammer.ToString();
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002A04 RID: 10756 RVA: 0x001EC3B4 File Offset: 0x001EA5B4
		// (set) Token: 0x06002A05 RID: 10757 RVA: 0x001EC3BC File Offset: 0x001EA5BC
		[DataMember(EmitDefaultValue = false)]
		public int? TargetYammerUserId { get; set; }

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002A06 RID: 10758 RVA: 0x001EC3C5 File Offset: 0x001EA5C5
		// (set) Token: 0x06002A07 RID: 10759 RVA: 0x001EC3CD File Offset: 0x001EA5CD
		[DataMember(EmitDefaultValue = false)]
		public string TargetUserId { get; set; }

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002A08 RID: 10760 RVA: 0x001EC3D6 File Offset: 0x001EA5D6
		// (set) Token: 0x06002A09 RID: 10761 RVA: 0x001EC3DE File Offset: 0x001EA5DE
		[DataMember(EmitDefaultValue = false)]
		public int? ActorYammerUserId { get; set; }

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002A0A RID: 10762 RVA: 0x001EC3E7 File Offset: 0x001EA5E7
		// (set) Token: 0x06002A0B RID: 10763 RVA: 0x001EC3EF File Offset: 0x001EA5EF
		[DataMember(EmitDefaultValue = false)]
		public string ActorUserId { get; set; }

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x06002A0C RID: 10764 RVA: 0x001EC3F8 File Offset: 0x001EA5F8
		// (set) Token: 0x06002A0D RID: 10765 RVA: 0x001EC400 File Offset: 0x001EA600
		[DataMember(EmitDefaultValue = false)]
		public int? YammerNetworkId { get; set; }

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x06002A0E RID: 10766 RVA: 0x001EC409 File Offset: 0x001EA609
		// (set) Token: 0x06002A0F RID: 10767 RVA: 0x001EC411 File Offset: 0x001EA611
		[DataMember(EmitDefaultValue = false)]
		public string FileName { get; set; }

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x06002A10 RID: 10768 RVA: 0x001EC41A File Offset: 0x001EA61A
		// (set) Token: 0x06002A11 RID: 10769 RVA: 0x001EC422 File Offset: 0x001EA622
		[DataMember(EmitDefaultValue = false)]
		public string GroupName { get; set; }

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06002A12 RID: 10770 RVA: 0x001EC42B File Offset: 0x001EA62B
		// (set) Token: 0x06002A13 RID: 10771 RVA: 0x001EC433 File Offset: 0x001EA633
		[DataMember(EmitDefaultValue = false)]
		public bool? IsPrivate { get; set; }

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06002A14 RID: 10772 RVA: 0x001EC43C File Offset: 0x001EA63C
		// (set) Token: 0x06002A15 RID: 10773 RVA: 0x001EC444 File Offset: 0x001EA644
		[DataMember(EmitDefaultValue = false)]
		public int? FileId { get; set; }

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x001EC44D File Offset: 0x001EA64D
		// (set) Token: 0x06002A17 RID: 10775 RVA: 0x001EC455 File Offset: 0x001EA655
		[DataMember(EmitDefaultValue = false)]
		public int? VersionId { get; set; }

		// Token: 0x17000B3B RID: 2875
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x001EC45E File Offset: 0x001EA65E
		// (set) Token: 0x06002A19 RID: 10777 RVA: 0x001EC466 File Offset: 0x001EA666
		[DataMember(EmitDefaultValue = false)]
		public int? MessageId { get; set; }

		// Token: 0x17000B3C RID: 2876
		// (get) Token: 0x06002A1A RID: 10778 RVA: 0x001EC46F File Offset: 0x001EA66F
		// (set) Token: 0x06002A1B RID: 10779 RVA: 0x001EC477 File Offset: 0x001EA677
		[DataMember(EmitDefaultValue = false)]
		public bool? IsNetworkAdmin { get; set; }

		// Token: 0x17000B3D RID: 2877
		// (get) Token: 0x06002A1C RID: 10780 RVA: 0x001EC480 File Offset: 0x001EA680
		// (set) Token: 0x06002A1D RID: 10781 RVA: 0x001EC488 File Offset: 0x001EA688
		[DataMember(EmitDefaultValue = false)]
		public bool? IsVerifiedAdmin { get; set; }

		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x06002A1E RID: 10782 RVA: 0x001EC491 File Offset: 0x001EA691
		// (set) Token: 0x06002A1F RID: 10783 RVA: 0x001EC499 File Offset: 0x001EA699
		[DataMember(EmitDefaultValue = false)]
		public string DataExportType { get; set; }

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x06002A20 RID: 10784 RVA: 0x001EC4A2 File Offset: 0x001EA6A2
		// (set) Token: 0x06002A21 RID: 10785 RVA: 0x001EC4AA File Offset: 0x001EA6AA
		[DataMember(EmitDefaultValue = false)]
		public bool? IsSoftDelete { get; set; }

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x06002A22 RID: 10786 RVA: 0x001EC4B3 File Offset: 0x001EA6B3
		// (set) Token: 0x06002A23 RID: 10787 RVA: 0x001EC4BB File Offset: 0x001EA6BB
		[DataMember(EmitDefaultValue = false)]
		public string NetworkType { get; set; }

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002A24 RID: 10788 RVA: 0x001EC4C4 File Offset: 0x001EA6C4
		// (set) Token: 0x06002A25 RID: 10789 RVA: 0x001EC4CC File Offset: 0x001EA6CC
		[DataMember(EmitDefaultValue = false)]
		public bool? IsInvited { get; set; }

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002A26 RID: 10790 RVA: 0x001EC4D5 File Offset: 0x001EA6D5
		// (set) Token: 0x06002A27 RID: 10791 RVA: 0x001EC4DD File Offset: 0x001EA6DD
		[DataMember(EmitDefaultValue = false)]
		public bool? HadRequestedToJoin { get; set; }

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x001EC4E6 File Offset: 0x001EA6E6
		// (set) Token: 0x06002A29 RID: 10793 RVA: 0x001EC4EE File Offset: 0x001EA6EE
		[DataMember(EmitDefaultValue = false)]
		public bool? IsGuest { get; set; }

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002A2A RID: 10794 RVA: 0x001EC4F7 File Offset: 0x001EA6F7
		// (set) Token: 0x06002A2B RID: 10795 RVA: 0x001EC4FF File Offset: 0x001EA6FF
		[DataMember(EmitDefaultValue = false)]
		public bool? IsNewUser { get; set; }

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06002A2C RID: 10796 RVA: 0x001EC508 File Offset: 0x001EA708
		// (set) Token: 0x06002A2D RID: 10797 RVA: 0x001EC510 File Offset: 0x001EA710
		[DataMember(EmitDefaultValue = false)]
		public int? UsagePolicyId { get; set; }

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06002A2E RID: 10798 RVA: 0x001EC519 File Offset: 0x001EA719
		// (set) Token: 0x06002A2F RID: 10799 RVA: 0x001EC521 File Offset: 0x001EA721
		[DataMember(EmitDefaultValue = false)]
		public int? UsagePolicyVersion { get; set; }

		// Token: 0x06002A30 RID: 10800 RVA: 0x001EC52A File Offset: 0x001EA72A
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x001EC532 File Offset: 0x001EA732
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002A32 RID: 10802 RVA: 0x001EC53A File Offset: 0x001EA73A
		public override void Visit(IAuditRecordVisitor visitor)
		{
			visitor.Visit(this);
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x001EC543 File Offset: 0x001EA743
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
