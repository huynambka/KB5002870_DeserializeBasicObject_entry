using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002979 RID: 10617
	internal sealed class HobtSchemaMgrColumn : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D48 RID: 32072
		// (get) Token: 0x060195DC RID: 103900 RVA: 0x0093563B File Offset: 0x0093383B
		// (set) Token: 0x060195DD RID: 103901 RVA: 0x00935643 File Offset: 0x00933843
		public ushort SchemaMgrDatabaseId { get; set; }

		// Token: 0x17007D49 RID: 32073
		// (get) Token: 0x060195DE RID: 103902 RVA: 0x0093564C File Offset: 0x0093384C
		// (set) Token: 0x060195DF RID: 103903 RVA: 0x00935654 File Offset: 0x00933854
		public uint Version { get; set; }

		// Token: 0x17007D4A RID: 32074
		// (get) Token: 0x060195E0 RID: 103904 RVA: 0x0093565D File Offset: 0x0093385D
		// (set) Token: 0x060195E1 RID: 103905 RVA: 0x00935665 File Offset: 0x00933865
		public SqlserverHobtSchemaMgrOperation Operation { get; set; }

		// Token: 0x17007D4B RID: 32075
		// (get) Token: 0x060195E2 RID: 103906 RVA: 0x0093566E File Offset: 0x0093386E
		// (set) Token: 0x060195E3 RID: 103907 RVA: 0x00935676 File Offset: 0x00933876
		public ulong HobtId { get; set; }

		// Token: 0x17007D4C RID: 32076
		// (get) Token: 0x060195E4 RID: 103908 RVA: 0x0093567F File Offset: 0x0093387F
		// (set) Token: 0x060195E5 RID: 103909 RVA: 0x00935687 File Offset: 0x00933887
		public SqlserverHobtSchemaMgrDdlOperation DdlOperation { get; set; }

		// Token: 0x17007D4D RID: 32077
		// (get) Token: 0x060195E6 RID: 103910 RVA: 0x00935690 File Offset: 0x00933890
		// (set) Token: 0x060195E7 RID: 103911 RVA: 0x00935698 File Offset: 0x00933898
		public uint ColumnId { get; set; }

		// Token: 0x17007D4E RID: 32078
		// (get) Token: 0x060195E8 RID: 103912 RVA: 0x009356A1 File Offset: 0x009338A1
		public override string EventName
		{
			get
			{
				return "sqlserver.hobt_schema_mgr_column";
			}
		}

		// Token: 0x060195E9 RID: 103913 RVA: 0x009356A8 File Offset: 0x009338A8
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
				this.DdlOperation = (SqlserverHobtSchemaMgrDdlOperation)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.ColumnId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
