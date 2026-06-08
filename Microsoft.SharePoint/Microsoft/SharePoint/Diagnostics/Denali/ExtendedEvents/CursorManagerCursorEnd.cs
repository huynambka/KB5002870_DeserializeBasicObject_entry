using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D0 RID: 10448
	internal sealed class CursorManagerCursorEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x170079B0 RID: 31152
		// (get) Token: 0x06018E03 RID: 101891 RVA: 0x0092D345 File Offset: 0x0092B545
		// (set) Token: 0x06018E04 RID: 101892 RVA: 0x0092D34D File Offset: 0x0092B54D
		public ulong Count { get; set; }

		// Token: 0x170079B1 RID: 31153
		// (get) Token: 0x06018E05 RID: 101893 RVA: 0x0092D356 File Offset: 0x0092B556
		// (set) Token: 0x06018E06 RID: 101894 RVA: 0x0092D35E File Offset: 0x0092B55E
		public uint CursorType { get; set; }

		// Token: 0x170079B2 RID: 31154
		// (get) Token: 0x06018E07 RID: 101895 RVA: 0x0092D367 File Offset: 0x0092B567
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_end";
			}
		}

		// Token: 0x06018E08 RID: 101896 RVA: 0x0092D370 File Offset: 0x0092B570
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
