using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029FB RID: 10747
	internal sealed class QueryRpcInsertRow : SqlDenaliExtendedEvent
	{
		// Token: 0x17008143 RID: 33091
		// (get) Token: 0x06019E54 RID: 106068 RVA: 0x0093EAE5 File Offset: 0x0093CCE5
		// (set) Token: 0x06019E55 RID: 106069 RVA: 0x0093EAED File Offset: 0x0093CCED
		public ulong Accessor { get; set; }

		// Token: 0x17008144 RID: 33092
		// (get) Token: 0x06019E56 RID: 106070 RVA: 0x0093EAF6 File Offset: 0x0093CCF6
		// (set) Token: 0x06019E57 RID: 106071 RVA: 0x0093EAFE File Offset: 0x0093CCFE
		public ulong AccessorBindings { get; set; }

		// Token: 0x17008145 RID: 33093
		// (get) Token: 0x06019E58 RID: 106072 RVA: 0x0093EB07 File Offset: 0x0093CD07
		// (set) Token: 0x06019E59 RID: 106073 RVA: 0x0093EB0F File Offset: 0x0093CD0F
		public uint AccessorBufferSize { get; set; }

		// Token: 0x17008146 RID: 33094
		// (get) Token: 0x06019E5A RID: 106074 RVA: 0x0093EB18 File Offset: 0x0093CD18
		// (set) Token: 0x06019E5B RID: 106075 RVA: 0x0093EB20 File Offset: 0x0093CD20
		public bool UseLocalRowset { get; set; }

		// Token: 0x17008147 RID: 33095
		// (get) Token: 0x06019E5C RID: 106076 RVA: 0x0093EB29 File Offset: 0x0093CD29
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_insert_row";
			}
		}

		// Token: 0x06019E5D RID: 106077 RVA: 0x0093EB30 File Offset: 0x0093CD30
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
