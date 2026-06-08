using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B44 RID: 11076
	internal sealed class BufferManagerDatabasePages : SqlExtendedEvent
	{
		// Token: 0x17008731 RID: 34609
		// (get) Token: 0x0601AB3A RID: 109370 RVA: 0x0094C5DE File Offset: 0x0094A7DE
		// (set) Token: 0x0601AB3B RID: 109371 RVA: 0x0094C5E6 File Offset: 0x0094A7E6
		public ulong Count { get; set; }

		// Token: 0x17008732 RID: 34610
		// (get) Token: 0x0601AB3C RID: 109372 RVA: 0x0094C5EF File Offset: 0x0094A7EF
		public override string EventName
		{
			get
			{
				return "sqlserver.buffer_manager_database_pages";
			}
		}

		// Token: 0x0601AB3D RID: 109373 RVA: 0x0094C5F8 File Offset: 0x0094A7F8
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
