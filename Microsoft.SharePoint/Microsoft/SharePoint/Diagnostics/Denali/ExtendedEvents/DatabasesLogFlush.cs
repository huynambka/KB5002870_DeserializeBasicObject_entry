using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F0 RID: 10480
	internal sealed class DatabasesLogFlush : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A20 RID: 31264
		// (get) Token: 0x06018F03 RID: 102147 RVA: 0x0092E379 File Offset: 0x0092C579
		// (set) Token: 0x06018F04 RID: 102148 RVA: 0x0092E381 File Offset: 0x0092C581
		public ulong Count { get; set; }

		// Token: 0x17007A21 RID: 31265
		// (get) Token: 0x06018F05 RID: 102149 RVA: 0x0092E38A File Offset: 0x0092C58A
		// (set) Token: 0x06018F06 RID: 102150 RVA: 0x0092E392 File Offset: 0x0092C592
		public uint DatabaseId { get; set; }

		// Token: 0x17007A22 RID: 31266
		// (get) Token: 0x06018F07 RID: 102151 RVA: 0x0092E39B File Offset: 0x0092C59B
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_flush";
			}
		}

		// Token: 0x06018F08 RID: 102152 RVA: 0x0092E3A4 File Offset: 0x0092C5A4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
