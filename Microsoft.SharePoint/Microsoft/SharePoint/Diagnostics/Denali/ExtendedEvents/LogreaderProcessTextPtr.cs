using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B2 RID: 10674
	internal sealed class LogreaderProcessTextPtr : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F8B RID: 32651
		// (get) Token: 0x06019A9B RID: 105115 RVA: 0x0093AB59 File Offset: 0x00938D59
		// (set) Token: 0x06019A9C RID: 105116 RVA: 0x0093AB61 File Offset: 0x00938D61
		public SqlserverLogOp LogOperation { get; set; }

		// Token: 0x17007F8C RID: 32652
		// (get) Token: 0x06019A9D RID: 105117 RVA: 0x0093AB6A File Offset: 0x00938D6A
		// (set) Token: 0x06019A9E RID: 105118 RVA: 0x0093AB72 File Offset: 0x00938D72
		public ulong RowsetId { get; set; }

		// Token: 0x17007F8D RID: 32653
		// (get) Token: 0x06019A9F RID: 105119 RVA: 0x0093AB7B File Offset: 0x00938D7B
		// (set) Token: 0x06019AA0 RID: 105120 RVA: 0x0093AB83 File Offset: 0x00938D83
		public ulong TextPointerTimestamp { get; set; }

		// Token: 0x17007F8E RID: 32654
		// (get) Token: 0x06019AA1 RID: 105121 RVA: 0x0093AB8C File Offset: 0x00938D8C
		// (set) Token: 0x06019AA2 RID: 105122 RVA: 0x0093AB94 File Offset: 0x00938D94
		public ushort TextPointerFileId { get; set; }

		// Token: 0x17007F8F RID: 32655
		// (get) Token: 0x06019AA3 RID: 105123 RVA: 0x0093AB9D File Offset: 0x00938D9D
		// (set) Token: 0x06019AA4 RID: 105124 RVA: 0x0093ABA5 File Offset: 0x00938DA5
		public uint TextPointerPageId { get; set; }

		// Token: 0x17007F90 RID: 32656
		// (get) Token: 0x06019AA5 RID: 105125 RVA: 0x0093ABAE File Offset: 0x00938DAE
		// (set) Token: 0x06019AA6 RID: 105126 RVA: 0x0093ABB6 File Offset: 0x00938DB6
		public ushort TextPointerSlotId { get; set; }

		// Token: 0x17007F91 RID: 32657
		// (get) Token: 0x06019AA7 RID: 105127 RVA: 0x0093ABBF File Offset: 0x00938DBF
		// (set) Token: 0x06019AA8 RID: 105128 RVA: 0x0093ABC7 File Offset: 0x00938DC7
		public string CurrentLsn { get; set; }

		// Token: 0x17007F92 RID: 32658
		// (get) Token: 0x06019AA9 RID: 105129 RVA: 0x0093ABD0 File Offset: 0x00938DD0
		public override string EventName
		{
			get
			{
				return "sqlserver.logreader_process_text_ptr";
			}
		}

		// Token: 0x06019AAA RID: 105130 RVA: 0x0093ABD8 File Offset: 0x00938DD8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.LogOperation = (SqlserverLogOp)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.RowsetId = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.TextPointerTimestamp = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.TextPointerFileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.TextPointerPageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.TextPointerSlotId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.CurrentLsn = value;
				return;
			default:
				return;
			}
		}
	}
}
