using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.Yammer
{
	// Token: 0x02000377 RID: 887
	[DataContract]
	public class YammerAuditRecord : AuditRecord
	{
		// Token: 0x06002A34 RID: 10804 RVA: 0x001EC54B File Offset: 0x001EA74B
		public YammerAuditRecord()
		{
			base.RecordType = AuditLogRecordType.Yammer;
			base.Workload = WorkloadType.Yammer.ToString();
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06002A35 RID: 10805 RVA: 0x001EC56D File Offset: 0x001EA76D
		// (set) Token: 0x06002A36 RID: 10806 RVA: 0x001EC575 File Offset: 0x001EA775
		[DataMember(EmitDefaultValue = false)]
		public int? TargetYammerUserId { get; set; }

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06002A37 RID: 10807 RVA: 0x001EC57E File Offset: 0x001EA77E
		// (set) Token: 0x06002A38 RID: 10808 RVA: 0x001EC586 File Offset: 0x001EA786
		[DataMember(EmitDefaultValue = false, Name = "<TargetUserId>")]
		public string TargetUserId { get; set; }

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002A39 RID: 10809 RVA: 0x001EC58F File Offset: 0x001EA78F
		// (set) Token: 0x06002A3A RID: 10810 RVA: 0x001EC597 File Offset: 0x001EA797
		[DataMember(EmitDefaultValue = false)]
		public int? ActorYammerUserId { get; set; }

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002A3B RID: 10811 RVA: 0x001EC5A0 File Offset: 0x001EA7A0
		// (set) Token: 0x06002A3C RID: 10812 RVA: 0x001EC5A8 File Offset: 0x001EA7A8
		[DataMember(EmitDefaultValue = false, Name = "<ActorUserId>")]
		public string ActorUserId { get; set; }

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06002A3D RID: 10813 RVA: 0x001EC5B1 File Offset: 0x001EA7B1
		// (set) Token: 0x06002A3E RID: 10814 RVA: 0x001EC5B9 File Offset: 0x001EA7B9
		[DataMember(EmitDefaultValue = false)]
		public int? YammerNetworkId { get; set; }

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06002A3F RID: 10815 RVA: 0x001EC5C2 File Offset: 0x001EA7C2
		// (set) Token: 0x06002A40 RID: 10816 RVA: 0x001EC5CA File Offset: 0x001EA7CA
		[DataMember(EmitDefaultValue = false, Name = "<FileName>")]
		public string FileName { get; set; }

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06002A41 RID: 10817 RVA: 0x001EC5D3 File Offset: 0x001EA7D3
		// (set) Token: 0x06002A42 RID: 10818 RVA: 0x001EC5DB File Offset: 0x001EA7DB
		[DataMember(EmitDefaultValue = false, Name = "<GroupName>")]
		public string GroupName { get; set; }

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06002A43 RID: 10819 RVA: 0x001EC5E4 File Offset: 0x001EA7E4
		// (set) Token: 0x06002A44 RID: 10820 RVA: 0x001EC5EC File Offset: 0x001EA7EC
		[DataMember(EmitDefaultValue = false)]
		public bool? IsPrivate { get; set; }

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002A45 RID: 10821 RVA: 0x001EC5F5 File Offset: 0x001EA7F5
		// (set) Token: 0x06002A46 RID: 10822 RVA: 0x001EC5FD File Offset: 0x001EA7FD
		[DataMember(EmitDefaultValue = false)]
		public int? FileId { get; set; }

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002A47 RID: 10823 RVA: 0x001EC606 File Offset: 0x001EA806
		// (set) Token: 0x06002A48 RID: 10824 RVA: 0x001EC60E File Offset: 0x001EA80E
		[DataMember(EmitDefaultValue = false)]
		public int? VersionId { get; set; }

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x001EC617 File Offset: 0x001EA817
		// (set) Token: 0x06002A4A RID: 10826 RVA: 0x001EC61F File Offset: 0x001EA81F
		[DataMember(EmitDefaultValue = false)]
		public int? MessageId { get; set; }

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06002A4B RID: 10827 RVA: 0x001EC628 File Offset: 0x001EA828
		// (set) Token: 0x06002A4C RID: 10828 RVA: 0x001EC630 File Offset: 0x001EA830
		[DataMember(EmitDefaultValue = false)]
		public bool? IsNetworkAdmin { get; set; }

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06002A4D RID: 10829 RVA: 0x001EC639 File Offset: 0x001EA839
		// (set) Token: 0x06002A4E RID: 10830 RVA: 0x001EC641 File Offset: 0x001EA841
		[DataMember(EmitDefaultValue = false)]
		public bool? IsVerifiedAdmin { get; set; }

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06002A4F RID: 10831 RVA: 0x001EC64A File Offset: 0x001EA84A
		// (set) Token: 0x06002A50 RID: 10832 RVA: 0x001EC652 File Offset: 0x001EA852
		[DataMember(EmitDefaultValue = false)]
		public string DataExportType { get; set; }

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06002A51 RID: 10833 RVA: 0x001EC65B File Offset: 0x001EA85B
		// (set) Token: 0x06002A52 RID: 10834 RVA: 0x001EC663 File Offset: 0x001EA863
		[DataMember(EmitDefaultValue = false)]
		public bool? IsSoftDelete { get; set; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002A53 RID: 10835 RVA: 0x001EC66C File Offset: 0x001EA86C
		// (set) Token: 0x06002A54 RID: 10836 RVA: 0x001EC674 File Offset: 0x001EA874
		[DataMember(EmitDefaultValue = false)]
		public string NetworkType { get; set; }

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002A55 RID: 10837 RVA: 0x001EC67D File Offset: 0x001EA87D
		// (set) Token: 0x06002A56 RID: 10838 RVA: 0x001EC685 File Offset: 0x001EA885
		[DataMember(EmitDefaultValue = false)]
		public bool? IsInvited { get; set; }

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002A57 RID: 10839 RVA: 0x001EC68E File Offset: 0x001EA88E
		// (set) Token: 0x06002A58 RID: 10840 RVA: 0x001EC696 File Offset: 0x001EA896
		[DataMember(EmitDefaultValue = false)]
		public bool? HadRequestedToJoin { get; set; }

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002A59 RID: 10841 RVA: 0x001EC69F File Offset: 0x001EA89F
		// (set) Token: 0x06002A5A RID: 10842 RVA: 0x001EC6A7 File Offset: 0x001EA8A7
		[DataMember(EmitDefaultValue = false)]
		public bool? IsGuest { get; set; }

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06002A5B RID: 10843 RVA: 0x001EC6B0 File Offset: 0x001EA8B0
		// (set) Token: 0x06002A5C RID: 10844 RVA: 0x001EC6B8 File Offset: 0x001EA8B8
		[DataMember(EmitDefaultValue = false)]
		public bool? IsNewUser { get; set; }

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06002A5D RID: 10845 RVA: 0x001EC6C1 File Offset: 0x001EA8C1
		// (set) Token: 0x06002A5E RID: 10846 RVA: 0x001EC6C9 File Offset: 0x001EA8C9
		[DataMember(EmitDefaultValue = false)]
		public int? UsagePolicyId { get; set; }

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06002A5F RID: 10847 RVA: 0x001EC6D2 File Offset: 0x001EA8D2
		// (set) Token: 0x06002A60 RID: 10848 RVA: 0x001EC6DA File Offset: 0x001EA8DA
		[DataMember(EmitDefaultValue = false)]
		public int? UsagePolicyVersion { get; set; }

		// Token: 0x06002A61 RID: 10849 RVA: 0x001EC6E3 File Offset: 0x001EA8E3
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002A62 RID: 10850 RVA: 0x001EC6EB File Offset: 0x001EA8EB
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002A63 RID: 10851 RVA: 0x001EC6F3 File Offset: 0x001EA8F3
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
