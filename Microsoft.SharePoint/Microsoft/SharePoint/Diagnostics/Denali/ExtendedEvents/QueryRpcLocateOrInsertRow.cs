using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029FE RID: 10750
	internal sealed class QueryRpcLocateOrInsertRow : SqlDenaliExtendedEvent
	{
		// Token: 0x17008155 RID: 33109
		// (get) Token: 0x06019E7B RID: 106107 RVA: 0x0093ED9B File Offset: 0x0093CF9B
		// (set) Token: 0x06019E7C RID: 106108 RVA: 0x0093EDA3 File Offset: 0x0093CFA3
		public ulong Accessor { get; set; }

		// Token: 0x17008156 RID: 33110
		// (get) Token: 0x06019E7D RID: 106109 RVA: 0x0093EDAC File Offset: 0x0093CFAC
		// (set) Token: 0x06019E7E RID: 106110 RVA: 0x0093EDB4 File Offset: 0x0093CFB4
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008157 RID: 33111
		// (get) Token: 0x06019E7F RID: 106111 RVA: 0x0093EDBD File Offset: 0x0093CFBD
		// (set) Token: 0x06019E80 RID: 106112 RVA: 0x0093EDC5 File Offset: 0x0093CFC5
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008158 RID: 33112
		// (get) Token: 0x06019E81 RID: 106113 RVA: 0x0093EDCE File Offset: 0x0093CFCE
		// (set) Token: 0x06019E82 RID: 106114 RVA: 0x0093EDD6 File Offset: 0x0093CFD6
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008159 RID: 33113
		// (get) Token: 0x06019E83 RID: 106115 RVA: 0x0093EDDF File Offset: 0x0093CFDF
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_locate_or_insert_row";
			}
		}

		// Token: 0x06019E84 RID: 106116 RVA: 0x0093EDE8 File Offset: 0x0093CFE8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Accessor = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AccessorBindings = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.AccessorBufferSize = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UseLocalRowset = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
