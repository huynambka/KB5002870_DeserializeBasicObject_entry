using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028CD RID: 10445
	internal sealed class CursorManagerCursorBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x170079A7 RID: 31143
		// (get) Token: 0x06018DEE RID: 101870 RVA: 0x0092D1E9 File Offset: 0x0092B3E9
		// (set) Token: 0x06018DEF RID: 101871 RVA: 0x0092D1F1 File Offset: 0x0092B3F1
		public ulong Count { get; set; }

		// Token: 0x170079A8 RID: 31144
		// (get) Token: 0x06018DF0 RID: 101872 RVA: 0x0092D1FA File Offset: 0x0092B3FA
		// (set) Token: 0x06018DF1 RID: 101873 RVA: 0x0092D202 File Offset: 0x0092B402
		public uint CursorType { get; set; }

		// Token: 0x170079A9 RID: 31145
		// (get) Token: 0x06018DF2 RID: 101874 RVA: 0x0092D20B File Offset: 0x0092B40B
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_begin";
			}
		}

		// Token: 0x06018DF3 RID: 101875 RVA: 0x0092D214 File Offset: 0x0092B414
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
