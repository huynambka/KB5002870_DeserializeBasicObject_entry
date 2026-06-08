using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D3 RID: 10451
	internal sealed class CursorManagerCursorPlanEnd : SqlDenaliExtendedEvent
	{
		// Token: 0x170079BA RID: 31162
		// (get) Token: 0x06018E1A RID: 101914 RVA: 0x0092D4C5 File Offset: 0x0092B6C5
		// (set) Token: 0x06018E1B RID: 101915 RVA: 0x0092D4CD File Offset: 0x0092B6CD
		public ulong Count { get; set; }

		// Token: 0x170079BB RID: 31163
		// (get) Token: 0x06018E1C RID: 101916 RVA: 0x0092D4D6 File Offset: 0x0092B6D6
		// (set) Token: 0x06018E1D RID: 101917 RVA: 0x0092D4DE File Offset: 0x0092B6DE
		public uint CursorType { get; set; }

		// Token: 0x170079BC RID: 31164
		// (get) Token: 0x06018E1E RID: 101918 RVA: 0x0092D4E7 File Offset: 0x0092B6E7
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_manager_cursor_plan_end";
			}
		}

		// Token: 0x06018E1F RID: 101919 RVA: 0x0092D4F0 File Offset: 0x0092B6F0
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
