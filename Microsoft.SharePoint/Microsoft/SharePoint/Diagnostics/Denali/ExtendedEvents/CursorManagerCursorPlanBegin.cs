using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D2 RID: 10450
	internal sealed class CursorManagerCursorPlanBegin : SqlDenaliExtendedEvent
	{
		// Token: 0x170079B7 RID: 31159
		// (get) Token: 0x06018E13 RID: 101907 RVA: 0x0092D453 File Offset: 0x0092B653
		// (set) Token: 0x06018E14 RID: 101908 RVA: 0x0092D45B File Offset: 0x0092B65B
		public ulong Count { get; set; }

		// Token: 0x170079B8 RID: 31160
		// (get) Token: 0x06018E15 RID: 101909 RVA: 0x0092D464 File Offset: 0x0092B664
		// (set) Token: 0x06018E16 RID: 101910 RVA: 0x0092D46C File Offset: 0x0092B66C
		public uint CursorType { get; set; }

		// Token: 0x170079B9 RID: 31161
		// (get) Token: 0x06018E17 RID: 101911 RVA: 0x0092D475 File Offset: 0x0092B675
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_plan_begin";
			}
		}

		// Token: 0x06018E18 RID: 101912 RVA: 0x0092D47C File Offset: 0x0092B67C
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
