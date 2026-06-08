using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B48 RID: 11080
	internal sealed class BufferManagerTargetPages : SqlExtendedEvent
	{
		// Token: 0x17008739 RID: 34617
		// (get) Token: 0x0601AB4E RID: 109390 RVA: 0x0094C6FD File Offset: 0x0094A8FD
		// (set) Token: 0x0601AB4F RID: 109391 RVA: 0x0094C705 File Offset: 0x0094A905
		public ulong Count { get; set; }

		// Token: 0x1700873A RID: 34618
		// (get) Token: 0x0601AB50 RID: 109392 RVA: 0x0094C70E File Offset: 0x0094A90E
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_target_pages";
			}
		}

		// Token: 0x0601AB51 RID: 109393 RVA: 0x0094C718 File Offset: 0x0094A918
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
		}
	}
}
