using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029FC RID: 10748
	internal sealed class QueryRpcLocateAndDeleteRow : SqlDenaliExtendedEvent
	{
		// Token: 0x17008148 RID: 33096
		// (get) Token: 0x06019E5F RID: 106079 RVA: 0x0093EBA5 File Offset: 0x0093CDA5
		// (set) Token: 0x06019E60 RID: 106080 RVA: 0x0093EBAD File Offset: 0x0093CDAD
		public ulong Accessor { get; set; }

		// Token: 0x17008149 RID: 33097
		// (get) Token: 0x06019E61 RID: 106081 RVA: 0x0093EBB6 File Offset: 0x0093CDB6
		// (set) Token: 0x06019E62 RID: 106082 RVA: 0x0093EBBE File Offset: 0x0093CDBE
		public ulong AccessorBindings { get; set; }

		// Token: 0x1700814A RID: 33098
		// (get) Token: 0x06019E63 RID: 106083 RVA: 0x0093EBC7 File Offset: 0x0093CDC7
		// (set) Token: 0x06019E64 RID: 106084 RVA: 0x0093EBCF File Offset: 0x0093CDCF
		public uint AccessorBufferSize { get; set; }

		// Token: 0x1700814B RID: 33099
		// (get) Token: 0x06019E65 RID: 106085 RVA: 0x0093EBD8 File Offset: 0x0093CDD8
		// (set) Token: 0x06019E66 RID: 106086 RVA: 0x0093EBE0 File Offset: 0x0093CDE0
		public bool UseLocalRowset { get; set; }

		// Token: 0x1700814C RID: 33100
		// (get) Token: 0x06019E67 RID: 106087 RVA: 0x0093EBE9 File Offset: 0x0093CDE9
		public override string EventName
		{
			get
			{
				return "sqlserver.query_rpc_locate_and_delete_row";
			}
		}

		// Token: 0x06019E68 RID: 106088 RVA: 0x0093EBF0 File Offset: 0x0093CDF0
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
