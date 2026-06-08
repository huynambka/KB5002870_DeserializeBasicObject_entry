using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200297D RID: 10621
	internal sealed class HobtSchemaMgrHobtPage : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D68 RID: 32104
		// (get) Token: 0x06019620 RID: 103968 RVA: 0x00935B07 File Offset: 0x00933D07
		// (set) Token: 0x06019621 RID: 103969 RVA: 0x00935B0F File Offset: 0x00933D0F
		public ushort SchemaMgrDatabaseId { get; set; }

		// Token: 0x17007D69 RID: 32105
		// (get) Token: 0x06019622 RID: 103970 RVA: 0x00935B18 File Offset: 0x00933D18
		// (set) Token: 0x06019623 RID: 103971 RVA: 0x00935B20 File Offset: 0x00933D20
		public uint Version { get; set; }

		// Token: 0x17007D6A RID: 32106
		// (get) Token: 0x06019624 RID: 103972 RVA: 0x00935B29 File Offset: 0x00933D29
		// (set) Token: 0x06019625 RID: 103973 RVA: 0x00935B31 File Offset: 0x00933D31
		public SqlserverHobtSchemaMgrOperation Operation { get; set; }

		// Token: 0x17007D6B RID: 32107
		// (get) Token: 0x06019626 RID: 103974 RVA: 0x00935B3A File Offset: 0x00933D3A
		// (set) Token: 0x06019627 RID: 103975 RVA: 0x00935B42 File Offset: 0x00933D42
		public ulong HobtId { get; set; }

		// Token: 0x17007D6C RID: 32108
		// (get) Token: 0x06019628 RID: 103976 RVA: 0x00935B4B File Offset: 0x00933D4B
		// (set) Token: 0x06019629 RID: 103977 RVA: 0x00935B53 File Offset: 0x00933D53
		public SqlserverHobtSchemaMgrAllocationUnit AllocationUnit { get; set; }

		// Token: 0x17007D6D RID: 32109
		// (get) Token: 0x0601962A RID: 103978 RVA: 0x00935B5C File Offset: 0x00933D5C
		// (set) Token: 0x0601962B RID: 103979 RVA: 0x00935B64 File Offset: 0x00933D64
		public SqlserverHobtSchemaMgrHobtAllocationPage HobtAllocationPage { get; set; }

		// Token: 0x17007D6E RID: 32110
		// (get) Token: 0x0601962C RID: 103980 RVA: 0x00935B6D File Offset: 0x00933D6D
		// (set) Token: 0x0601962D RID: 103981 RVA: 0x00935B75 File Offset: 0x00933D75
		public uint PageId { get; set; }

		// Token: 0x17007D6F RID: 32111
		// (get) Token: 0x0601962E RID: 103982 RVA: 0x00935B7E File Offset: 0x00933D7E
		// (set) Token: 0x0601962F RID: 103983 RVA: 0x00935B86 File Offset: 0x00933D86
		public ushort FileId { get; set; }

		// Token: 0x17007D70 RID: 32112
		// (get) Token: 0x06019630 RID: 103984 RVA: 0x00935B8F File Offset: 0x00933D8F
		public override string EventName
		{
			get
			{
				return "sqlserver.hobt_schema_mgr_hobt_page";
			}
		}

		// Token: 0x06019631 RID: 103985 RVA: 0x00935B98 File Offset: 0x00933D98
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
				this.HobtAllocationPage = (SqlserverHobtSchemaMgrHobtAllocationPage)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
