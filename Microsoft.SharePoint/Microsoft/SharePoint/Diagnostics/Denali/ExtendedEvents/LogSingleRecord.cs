using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029A9 RID: 10665
	internal sealed class LogSingleRecord : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F2D RID: 32557
		// (get) Token: 0x060199D6 RID: 104918 RVA: 0x00939DC9 File Offset: 0x00937FC9
		// (set) Token: 0x060199D7 RID: 104919 RVA: 0x00939DD1 File Offset: 0x00937FD1
		public uint DatabaseId { get; set; }

		// Token: 0x17007F2E RID: 32558
		// (get) Token: 0x060199D8 RID: 104920 RVA: 0x00939DDA File Offset: 0x00937FDA
		// (set) Token: 0x060199D9 RID: 104921 RVA: 0x00939DE2 File Offset: 0x00937FE2
		public ulong LogBlockId { get; set; }

		// Token: 0x17007F2F RID: 32559
		// (get) Token: 0x060199DA RID: 104922 RVA: 0x00939DEB File Offset: 0x00937FEB
		// (set) Token: 0x060199DB RID: 104923 RVA: 0x00939DF3 File Offset: 0x00937FF3
		public uint SlotId { get; set; }

		// Token: 0x17007F30 RID: 32560
		// (get) Token: 0x060199DC RID: 104924 RVA: 0x00939DFC File Offset: 0x00937FFC
		// (set) Token: 0x060199DD RID: 104925 RVA: 0x00939E04 File Offset: 0x00938004
		public int UsedSize { get; set; }

		// Token: 0x17007F31 RID: 32561
		// (get) Token: 0x060199DE RID: 104926 RVA: 0x00939E0D File Offset: 0x0093800D
		// (set) Token: 0x060199DF RID: 104927 RVA: 0x00939E15 File Offset: 0x00938015
		public long ReservationSize { get; set; }

		// Token: 0x17007F32 RID: 32562
		// (get) Token: 0x060199E0 RID: 104928 RVA: 0x00939E1E File Offset: 0x0093801E
		// (set) Token: 0x060199E1 RID: 104929 RVA: 0x00939E26 File Offset: 0x00938026
		public uint LogOpId { get; set; }

		// Token: 0x17007F33 RID: 32563
		// (get) Token: 0x060199E2 RID: 104930 RVA: 0x00939E2F File Offset: 0x0093802F
		// (set) Token: 0x060199E3 RID: 104931 RVA: 0x00939E37 File Offset: 0x00938037
		public string LogOpName { get; set; }

		// Token: 0x17007F34 RID: 32564
		// (get) Token: 0x060199E4 RID: 104932 RVA: 0x00939E40 File Offset: 0x00938040
		public override string EventName
		{
			get
			{
				return "sqlserver.log_single_record";
			}
		}

		// Token: 0x060199E5 RID: 104933 RVA: 0x00939E48 File Offset: 0x00938048
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LogBlockId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.SlotId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.UsedSize = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ReservationSize = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.LogOpId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.LogOpName = value;
				return;
			default:
				return;
			}
		}
	}
}
