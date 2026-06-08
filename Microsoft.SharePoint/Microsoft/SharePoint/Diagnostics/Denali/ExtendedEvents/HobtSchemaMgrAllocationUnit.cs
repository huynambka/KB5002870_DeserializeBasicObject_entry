using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002978 RID: 10616
	internal sealed class HobtSchemaMgrAllocationUnit : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D38 RID: 32056
		// (get) Token: 0x060195BB RID: 103867 RVA: 0x009353CD File Offset: 0x009335CD
		// (set) Token: 0x060195BC RID: 103868 RVA: 0x009353D5 File Offset: 0x009335D5
		public ushort SchemaMgrDatabaseId { get; set; }

		// Token: 0x17007D39 RID: 32057
		// (get) Token: 0x060195BD RID: 103869 RVA: 0x009353DE File Offset: 0x009335DE
		// (set) Token: 0x060195BE RID: 103870 RVA: 0x009353E6 File Offset: 0x009335E6
		public uint Version { get; set; }

		// Token: 0x17007D3A RID: 32058
		// (get) Token: 0x060195BF RID: 103871 RVA: 0x009353EF File Offset: 0x009335EF
		// (set) Token: 0x060195C0 RID: 103872 RVA: 0x009353F7 File Offset: 0x009335F7
		public SqlserverHobtSchemaMgrOperation Operation { get; set; }

		// Token: 0x17007D3B RID: 32059
		// (get) Token: 0x060195C1 RID: 103873 RVA: 0x00935400 File Offset: 0x00933600
		// (set) Token: 0x060195C2 RID: 103874 RVA: 0x00935408 File Offset: 0x00933608
		public ulong HobtId { get; set; }

		// Token: 0x17007D3C RID: 32060
		// (get) Token: 0x060195C3 RID: 103875 RVA: 0x00935411 File Offset: 0x00933611
		// (set) Token: 0x060195C4 RID: 103876 RVA: 0x00935419 File Offset: 0x00933619
		public SqlserverHobtSchemaMgrAllocationUnit AllocationUnit { get; set; }

		// Token: 0x17007D3D RID: 32061
		// (get) Token: 0x060195C5 RID: 103877 RVA: 0x00935422 File Offset: 0x00933622
		// (set) Token: 0x060195C6 RID: 103878 RVA: 0x0093542A File Offset: 0x0093362A
		public ushort AuFgId { get; set; }

		// Token: 0x17007D3E RID: 32062
		// (get) Token: 0x060195C7 RID: 103879 RVA: 0x00935433 File Offset: 0x00933633
		// (set) Token: 0x060195C8 RID: 103880 RVA: 0x0093543B File Offset: 0x0093363B
		public ushort AuFirstFileId { get; set; }

		// Token: 0x17007D3F RID: 32063
		// (get) Token: 0x060195C9 RID: 103881 RVA: 0x00935444 File Offset: 0x00933644
		// (set) Token: 0x060195CA RID: 103882 RVA: 0x0093544C File Offset: 0x0093364C
		public uint AuFirstPageId { get; set; }

		// Token: 0x17007D40 RID: 32064
		// (get) Token: 0x060195CB RID: 103883 RVA: 0x00935455 File Offset: 0x00933655
		// (set) Token: 0x060195CC RID: 103884 RVA: 0x0093545D File Offset: 0x0093365D
		public ushort AuRootFileId { get; set; }

		// Token: 0x17007D41 RID: 32065
		// (get) Token: 0x060195CD RID: 103885 RVA: 0x00935466 File Offset: 0x00933666
		// (set) Token: 0x060195CE RID: 103886 RVA: 0x0093546E File Offset: 0x0093366E
		public uint AuRootPageId { get; set; }

		// Token: 0x17007D42 RID: 32066
		// (get) Token: 0x060195CF RID: 103887 RVA: 0x00935477 File Offset: 0x00933677
		// (set) Token: 0x060195D0 RID: 103888 RVA: 0x0093547F File Offset: 0x0093367F
		public ushort AuIamFileId { get; set; }

		// Token: 0x17007D43 RID: 32067
		// (get) Token: 0x060195D1 RID: 103889 RVA: 0x00935488 File Offset: 0x00933688
		// (set) Token: 0x060195D2 RID: 103890 RVA: 0x00935490 File Offset: 0x00933690
		public uint AuIamPageId { get; set; }

		// Token: 0x17007D44 RID: 32068
		// (get) Token: 0x060195D3 RID: 103891 RVA: 0x00935499 File Offset: 0x00933699
		// (set) Token: 0x060195D4 RID: 103892 RVA: 0x009354A1 File Offset: 0x009336A1
		public ulong PageCountLeaf { get; set; }

		// Token: 0x17007D45 RID: 32069
		// (get) Token: 0x060195D5 RID: 103893 RVA: 0x009354AA File Offset: 0x009336AA
		// (set) Token: 0x060195D6 RID: 103894 RVA: 0x009354B2 File Offset: 0x009336B2
		public ulong PageCountUsed { get; set; }

		// Token: 0x17007D46 RID: 32070
		// (get) Token: 0x060195D7 RID: 103895 RVA: 0x009354BB File Offset: 0x009336BB
		// (set) Token: 0x060195D8 RID: 103896 RVA: 0x009354C3 File Offset: 0x009336C3
		public ulong PageCountReserved { get; set; }

		// Token: 0x17007D47 RID: 32071
		// (get) Token: 0x060195D9 RID: 103897 RVA: 0x009354CC File Offset: 0x009336CC
		public override string EventName
		{
			get
			{
				return "sqlserver.hobt_schema_mgr_allocation_unit";
			}
		}

		// Token: 0x060195DA RID: 103898 RVA: 0x009354D4 File Offset: 0x009336D4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.SchemaMgrDatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Version = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Operation = (SqlserverHobtSchemaMgrOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.HobtId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.AllocationUnit = (SqlserverHobtSchemaMgrAllocationUnit)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.AuFgId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.AuFirstFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.AuFirstPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 8:
				this.AuRootFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 9:
				this.AuRootPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 10:
				this.AuIamFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 11:
				this.AuIamPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 12:
				this.PageCountLeaf = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 13:
				this.PageCountUsed = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 14:
				this.PageCountReserved = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
