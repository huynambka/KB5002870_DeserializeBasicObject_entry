using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028FE RID: 10494
	internal sealed class DiskLogRead : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A70 RID: 31344
		// (get) Token: 0x06018FB1 RID: 102321 RVA: 0x0092EF63 File Offset: 0x0092D163
		// (set) Token: 0x06018FB2 RID: 102322 RVA: 0x0092EF6B File Offset: 0x0092D16B
		public uint DatabaseId { get; set; }

		// Token: 0x17007A71 RID: 31345
		// (get) Token: 0x06018FB3 RID: 102323 RVA: 0x0092EF74 File Offset: 0x0092D174
		// (set) Token: 0x06018FB4 RID: 102324 RVA: 0x0092EF7C File Offset: 0x0092D17C
		public ulong StartLogBlockId { get; set; }

		// Token: 0x17007A72 RID: 31346
		// (get) Token: 0x06018FB5 RID: 102325 RVA: 0x0092EF85 File Offset: 0x0092D185
		// (set) Token: 0x06018FB6 RID: 102326 RVA: 0x0092EF8D File Offset: 0x0092D18D
		public bool IsReadAhead { get; set; }

		// Token: 0x17007A73 RID: 31347
		// (get) Token: 0x06018FB7 RID: 102327 RVA: 0x0092EF96 File Offset: 0x0092D196
		// (set) Token: 0x06018FB8 RID: 102328 RVA: 0x0092EF9E File Offset: 0x0092D19E
		public ulong PrivateConsumerId { get; set; }

		// Token: 0x17007A74 RID: 31348
		// (get) Token: 0x06018FB9 RID: 102329 RVA: 0x0092EFA7 File Offset: 0x0092D1A7
		public override string EventName
		{
			get
			{
				return "sqlserver.disk_log_read";
			}
		}

		// Token: 0x06018FBA RID: 102330 RVA: 0x0092EFB0 File Offset: 0x0092D1B0
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.StartLogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.IsReadAhead = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.PrivateConsumerId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
