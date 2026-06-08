using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029FD RID: 10749
	internal sealed class QueryRpcLocateAndUpdateRow : SqlDenaliExtendedEvent
	{
		// Token: 0x1700814D RID: 33101
		// (get) Token: 0x06019E6A RID: 106090 RVA: 0x0093EC65 File Offset: 0x0093CE65
		// (set) Token: 0x06019E6B RID: 106091 RVA: 0x0093EC6D File Offset: 0x0093CE6D
		public ulong KeyAccessor { get; set; }

		// Token: 0x1700814E RID: 33102
		// (get) Token: 0x06019E6C RID: 106092 RVA: 0x0093EC76 File Offset: 0x0093CE76
		// (set) Token: 0x06019E6D RID: 106093 RVA: 0x0093EC7E File Offset: 0x0093CE7E
		public ulong KeyAccessorBindings { get; set; }

		// Token: 0x1700814F RID: 33103
		// (get) Token: 0x06019E6E RID: 106094 RVA: 0x0093EC87 File Offset: 0x0093CE87
		// (set) Token: 0x06019E6F RID: 106095 RVA: 0x0093EC8F File Offset: 0x0093CE8F
		public uint KeyAccessorBufferSize { get; set; }

		// Token: 0x17008150 RID: 33104
		// (get) Token: 0x06019E70 RID: 106096 RVA: 0x0093EC98 File Offset: 0x0093CE98
		// (set) Token: 0x06019E71 RID: 106097 RVA: 0x0093ECA0 File Offset: 0x0093CEA0
		public ulong DataAccessor { get; set; }

		// Token: 0x17008151 RID: 33105
		// (get) Token: 0x06019E72 RID: 106098 RVA: 0x0093ECA9 File Offset: 0x0093CEA9
		// (set) Token: 0x06019E73 RID: 106099 RVA: 0x0093ECB1 File Offset: 0x0093CEB1
		public ulong DataAccessorBindings { get; set; }

		// Token: 0x17008152 RID: 33106
		// (get) Token: 0x06019E74 RID: 106100 RVA: 0x0093ECBA File Offset: 0x0093CEBA
		// (set) Token: 0x06019E75 RID: 106101 RVA: 0x0093ECC2 File Offset: 0x0093CEC2
		public uint DataAccessorBufferSize { get; set; }

		// Token: 0x17008153 RID: 33107
		// (get) Token: 0x06019E76 RID: 106102 RVA: 0x0093ECCB File Offset: 0x0093CECB
		// (set) Token: 0x06019E77 RID: 106103 RVA: 0x0093ECD3 File Offset: 0x0093CED3
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008154 RID: 33108
		// (get) Token: 0x06019E78 RID: 106104 RVA: 0x0093ECDC File Offset: 0x0093CEDC
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_locate_and_update_row";
			}
		}

		// Token: 0x06019E79 RID: 106105 RVA: 0x0093ECE4 File Offset: 0x0093CEE4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.KeyAccessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.KeyAccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.KeyAccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DataAccessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DataAccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.DataAccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
