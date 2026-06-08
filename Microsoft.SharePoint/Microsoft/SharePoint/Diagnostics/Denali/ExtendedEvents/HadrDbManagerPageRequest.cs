using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002941 RID: 10561
	internal sealed class HadrDbManagerPageRequest : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C02 RID: 31746
		// (get) Token: 0x06019318 RID: 103192 RVA: 0x0093279E File Offset: 0x0093099E
		// (set) Token: 0x06019319 RID: 103193 RVA: 0x009327A6 File Offset: 0x009309A6
		public SqlserverHadrMessageType MessageType { get; set; }

		// Token: 0x17007C03 RID: 31747
		// (get) Token: 0x0601931A RID: 103194 RVA: 0x009327AF File Offset: 0x009309AF
		// (set) Token: 0x0601931B RID: 103195 RVA: 0x009327B7 File Offset: 0x009309B7
		public ushort FileId { get; set; }

		// Token: 0x17007C04 RID: 31748
		// (get) Token: 0x0601931C RID: 103196 RVA: 0x009327C0 File Offset: 0x009309C0
		// (set) Token: 0x0601931D RID: 103197 RVA: 0x009327C8 File Offset: 0x009309C8
		public uint PageId { get; set; }

		// Token: 0x17007C05 RID: 31749
		// (get) Token: 0x0601931E RID: 103198 RVA: 0x009327D1 File Offset: 0x009309D1
		// (set) Token: 0x0601931F RID: 103199 RVA: 0x009327D9 File Offset: 0x009309D9
		public uint Status { get; set; }

		// Token: 0x17007C06 RID: 31750
		// (get) Token: 0x06019320 RID: 103200 RVA: 0x009327E2 File Offset: 0x009309E2
		// (set) Token: 0x06019321 RID: 103201 RVA: 0x009327EA File Offset: 0x009309EA
		public uint ReadAheadCount { get; set; }

		// Token: 0x17007C07 RID: 31751
		// (get) Token: 0x06019322 RID: 103202 RVA: 0x009327F3 File Offset: 0x009309F3
		// (set) Token: 0x06019323 RID: 103203 RVA: 0x009327FB File Offset: 0x009309FB
		public Guid MessageLogId { get; set; }

		// Token: 0x17007C08 RID: 31752
		// (get) Token: 0x06019324 RID: 103204 RVA: 0x00932804 File Offset: 0x00930A04
		// (set) Token: 0x06019325 RID: 103205 RVA: 0x0093280C File Offset: 0x00930A0C
		public string MinimumLsn { get; set; }

		// Token: 0x17007C09 RID: 31753
		// (get) Token: 0x06019326 RID: 103206 RVA: 0x00932815 File Offset: 0x00930A15
		// (set) Token: 0x06019327 RID: 103207 RVA: 0x0093281D File Offset: 0x00930A1D
		public string PageLsn { get; set; }

		// Token: 0x17007C0A RID: 31754
		// (get) Token: 0x06019328 RID: 103208 RVA: 0x00932826 File Offset: 0x00930A26
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_db_manager_page_request";
			}
		}

		// Token: 0x06019329 RID: 103209 RVA: 0x00932830 File Offset: 0x00930A30
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.MessageType = (SqlserverHadrMessageType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.ReadAheadCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.MessageLogId = Guid.Parse(value);
				return;
			case 6:
				this.MinimumLsn = value;
				return;
			case 7:
				this.PageLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
