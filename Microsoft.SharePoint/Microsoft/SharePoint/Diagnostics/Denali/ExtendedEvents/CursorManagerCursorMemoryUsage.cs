using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D1 RID: 10449
	internal sealed class CursorManagerCursorMemoryUsage : SqlDenaliExtendedEvent
	{
		// Token: 0x170079B3 RID: 31155
		// (get) Token: 0x06018E0A RID: 101898 RVA: 0x0092D3B9 File Offset: 0x0092B5B9
		// (set) Token: 0x06018E0B RID: 101899 RVA: 0x0092D3C1 File Offset: 0x0092B5C1
		public ulong Count { get; set; }

		// Token: 0x170079B4 RID: 31156
		// (get) Token: 0x06018E0C RID: 101900 RVA: 0x0092D3CA File Offset: 0x0092B5CA
		// (set) Token: 0x06018E0D RID: 101901 RVA: 0x0092D3D2 File Offset: 0x0092B5D2
		public long Increment { get; set; }

		// Token: 0x170079B5 RID: 31157
		// (get) Token: 0x06018E0E RID: 101902 RVA: 0x0092D3DB File Offset: 0x0092B5DB
		// (set) Token: 0x06018E0F RID: 101903 RVA: 0x0092D3E3 File Offset: 0x0092B5E3
		public uint CursorType { get; set; }

		// Token: 0x170079B6 RID: 31158
		// (get) Token: 0x06018E10 RID: 101904 RVA: 0x0092D3EC File Offset: 0x0092B5EC
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_memory_usage";
			}
		}

		// Token: 0x06018E11 RID: 101905 RVA: 0x0092D3F4 File Offset: 0x0092B5F4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Increment = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.CursorType = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
