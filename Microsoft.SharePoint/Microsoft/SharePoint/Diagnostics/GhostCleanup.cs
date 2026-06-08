using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B96 RID: 11158
	internal sealed class GhostCleanup : SqlExtendedEvent
	{
		// Token: 0x170088AD RID: 34989
		// (get) Token: 0x0601AE84 RID: 110212 RVA: 0x0094FCD9 File Offset: 0x0094DED9
		// (set) Token: 0x0601AE85 RID: 110213 RVA: 0x0094FCE1 File Offset: 0x0094DEE1
		public ushort FileId { get; set; }

		// Token: 0x170088AE RID: 34990
		// (get) Token: 0x0601AE86 RID: 110214 RVA: 0x0094FCEA File Offset: 0x0094DEEA
		// (set) Token: 0x0601AE87 RID: 110215 RVA: 0x0094FCF2 File Offset: 0x0094DEF2
		public uint PageId { get; set; }

		// Token: 0x170088AF RID: 34991
		// (get) Token: 0x0601AE88 RID: 110216 RVA: 0x0094FCFB File Offset: 0x0094DEFB
		public override string EventName
		{
			get
			{
				return "sqlserver.ghost_cleanup";
			}
		}

		// Token: 0x0601AE89 RID: 110217 RVA: 0x0094FD04 File Offset: 0x0094DF04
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
