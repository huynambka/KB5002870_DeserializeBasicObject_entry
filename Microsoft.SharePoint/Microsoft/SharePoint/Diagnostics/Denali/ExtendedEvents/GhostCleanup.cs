using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002923 RID: 10531
	internal sealed class GhostCleanup : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B4A RID: 31562
		// (get) Token: 0x0601918A RID: 102794 RVA: 0x00930DD9 File Offset: 0x0092EFD9
		// (set) Token: 0x0601918B RID: 102795 RVA: 0x00930DE1 File Offset: 0x0092EFE1
		public ushort FileId { get; set; }

		// Token: 0x17007B4B RID: 31563
		// (get) Token: 0x0601918C RID: 102796 RVA: 0x00930DEA File Offset: 0x0092EFEA
		// (set) Token: 0x0601918D RID: 102797 RVA: 0x00930DF2 File Offset: 0x0092EFF2
		public uint PageId { get; set; }

		// Token: 0x17007B4C RID: 31564
		// (get) Token: 0x0601918E RID: 102798 RVA: 0x00930DFB File Offset: 0x0092EFFB
		public override string EventName
		{
			get
			{
				return "sqlserver.ghost_cleanup";
			}
		}

		// Token: 0x0601918F RID: 102799 RVA: 0x00930E04 File Offset: 0x0092F004
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
