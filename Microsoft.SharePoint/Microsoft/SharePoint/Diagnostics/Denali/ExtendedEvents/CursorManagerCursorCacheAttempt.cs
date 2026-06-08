using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028CE RID: 10446
	internal sealed class CursorManagerCursorCacheAttempt : SqlDenaliExtendedEvent
	{
		// Token: 0x170079AA RID: 31146
		// (get) Token: 0x06018DF5 RID: 101877 RVA: 0x0092D25D File Offset: 0x0092B45D
		// (set) Token: 0x06018DF6 RID: 101878 RVA: 0x0092D265 File Offset: 0x0092B465
		public ulong Count { get; set; }

		// Token: 0x170079AB RID: 31147
		// (get) Token: 0x06018DF7 RID: 101879 RVA: 0x0092D26E File Offset: 0x0092B46E
		// (set) Token: 0x06018DF8 RID: 101880 RVA: 0x0092D276 File Offset: 0x0092B476
		public uint CursorType { get; set; }

		// Token: 0x170079AC RID: 31148
		// (get) Token: 0x06018DF9 RID: 101881 RVA: 0x0092D27F File Offset: 0x0092B47F
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_cache_attempt";
			}
		}

		// Token: 0x06018DFA RID: 101882 RVA: 0x0092D288 File Offset: 0x0092B488
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.CursorType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
