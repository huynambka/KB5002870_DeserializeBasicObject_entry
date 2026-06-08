using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200297B RID: 10619
	internal sealed class HobtSchemaMgrHobt : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D54 RID: 32084
		// (get) Token: 0x060195F6 RID: 103926 RVA: 0x009357FF File Offset: 0x009339FF
		// (set) Token: 0x060195F7 RID: 103927 RVA: 0x00935807 File Offset: 0x00933A07
		public ushort SchemaMgrDatabaseId { get; set; }

		// Token: 0x17007D55 RID: 32085
		// (get) Token: 0x060195F8 RID: 103928 RVA: 0x00935810 File Offset: 0x00933A10
		// (set) Token: 0x060195F9 RID: 103929 RVA: 0x00935818 File Offset: 0x00933A18
		public uint Version { get; set; }

		// Token: 0x17007D56 RID: 32086
		// (get) Token: 0x060195FA RID: 103930 RVA: 0x00935821 File Offset: 0x00933A21
		// (set) Token: 0x060195FB RID: 103931 RVA: 0x00935829 File Offset: 0x00933A29
		public SqlserverHobtSchemaMgrOperation Operation { get; set; }

		// Token: 0x17007D57 RID: 32087
		// (get) Token: 0x060195FC RID: 103932 RVA: 0x00935832 File Offset: 0x00933A32
		// (set) Token: 0x060195FD RID: 103933 RVA: 0x0093583A File Offset: 0x00933A3A
		public ulong HobtId { get; set; }

		// Token: 0x17007D58 RID: 32088
		// (get) Token: 0x060195FE RID: 103934 RVA: 0x00935843 File Offset: 0x00933A43
		// (set) Token: 0x060195FF RID: 103935 RVA: 0x0093584B File Offset: 0x00933A4B
		public SqlserverHobtSchemaMgrDdlOperation DdlOperation { get; set; }

		// Token: 0x17007D59 RID: 32089
		// (get) Token: 0x06019600 RID: 103936 RVA: 0x00935854 File Offset: 0x00933A54
		public override string EventName
		{
			get
			{
				return "sqlserver.hobt_schema_mgr_hobt";
			}
		}

		// Token: 0x06019601 RID: 103937 RVA: 0x0093585C File Offset: 0x00933A5C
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
			default:
				return;
			}
		}
	}
}
