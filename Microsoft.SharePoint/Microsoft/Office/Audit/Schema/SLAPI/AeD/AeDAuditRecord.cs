using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Office.Audit.Schema.SLAPI.AeD
{
	// Token: 0x02000332 RID: 818
	[DataContract]
	public class AeDAuditRecord : AuditRecord
	{
		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x0600270B RID: 9995 RVA: 0x001EA6DE File Offset: 0x001E88DE
		// (set) Token: 0x0600270C RID: 9996 RVA: 0x001EA6E6 File Offset: 0x001E88E6
		[DataMember(EmitDefaultValue = false)]
		public DateTime? StartTime { get; set; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x0600270D RID: 9997 RVA: 0x001EA6EF File Offset: 0x001E88EF
		// (set) Token: 0x0600270E RID: 9998 RVA: 0x001EA6F7 File Offset: 0x001E88F7
		[DataMember(EmitDefaultValue = false)]
		public DateTime? EndTime { get; set; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x0600270F RID: 9999 RVA: 0x001EA700 File Offset: 0x001E8900
		// (set) Token: 0x06002710 RID: 10000 RVA: 0x001EA708 File Offset: 0x001E8908
		[DataMember(EmitDefaultValue = false)]
		public Guid? CaseID { get; set; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06002711 RID: 10001 RVA: 0x001EA711 File Offset: 0x001E8911
		// (set) Token: 0x06002712 RID: 10002 RVA: 0x001EA719 File Offset: 0x001E8919
		[DataMember(EmitDefaultValue = false)]
		public string CaseName { get; set; }

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06002713 RID: 10003 RVA: 0x001EA722 File Offset: 0x001E8922
		// (set) Token: 0x06002714 RID: 10004 RVA: 0x001EA72A File Offset: 0x001E892A
		[DataMember(EmitDefaultValue = false)]
		public AeDObjectType AeDObjectType { get; set; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06002715 RID: 10005 RVA: 0x001EA733 File Offset: 0x001E8933
		// (set) Token: 0x06002716 RID: 10006 RVA: 0x001EA73B File Offset: 0x001E893B
		[DataMember(EmitDefaultValue = false)]
		public string ProcessBatchNumber { get; set; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06002717 RID: 10007 RVA: 0x001EA744 File Offset: 0x001E8944
		// (set) Token: 0x06002718 RID: 10008 RVA: 0x001EA74C File Offset: 0x001E894C
		[DataMember(EmitDefaultValue = false)]
		public bool? IsCalcNDOrET { get; set; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06002719 RID: 10009 RVA: 0x001EA755 File Offset: 0x001E8955
		// (set) Token: 0x0600271A RID: 10010 RVA: 0x001EA75D File Offset: 0x001E895D
		[DataMember(EmitDefaultValue = false)]
		public bool? IsCalcThemes { get; set; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x0600271B RID: 10011 RVA: 0x001EA766 File Offset: 0x001E8966
		// (set) Token: 0x0600271C RID: 10012 RVA: 0x001EA76E File Offset: 0x001E896E
		[DataMember(EmitDefaultValue = false)]
		public string RevelanceIssue { get; set; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x0600271D RID: 10013 RVA: 0x001EA777 File Offset: 0x001E8977
		// (set) Token: 0x0600271E RID: 10014 RVA: 0x001EA77F File Offset: 0x001E897F
		[DataMember(EmitDefaultValue = false)]
		public string AeDExportBatch { get; set; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x0600271F RID: 10015 RVA: 0x001EA788 File Offset: 0x001E8988
		// (set) Token: 0x06002720 RID: 10016 RVA: 0x001EA790 File Offset: 0x001E8990
		[DataMember(EmitDefaultValue = false)]
		public List<NameValuePair> ExtendedProperties { get; set; }

		// Token: 0x06002721 RID: 10017 RVA: 0x001EA799 File Offset: 0x001E8999
		public override void Initialize()
		{
			base.Initialize();
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x001EA7A1 File Offset: 0x001E89A1
		public override void Validate()
		{
			base.Validate();
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x001EA7A9 File Offset: 0x001E89A9
		[OnDeserializing]
		private void OnDeserializing(StreamingContext context)
		{
			this.Initialize();
		}
	}
}
