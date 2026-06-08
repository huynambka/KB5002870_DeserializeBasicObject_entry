using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029B3 RID: 10675
	internal sealed class LongIoDetected : SqlDenaliExtendedEvent
	{
		// Token: 0x17007F93 RID: 32659
		// (get) Token: 0x06019AAC RID: 105132 RVA: 0x0093AC85 File Offset: 0x00938E85
		// (set) Token: 0x06019AAD RID: 105133 RVA: 0x0093AC8D File Offset: 0x00938E8D
		public uint Occurrences { get; set; }

		// Token: 0x17007F94 RID: 32660
		// (get) Token: 0x06019AAE RID: 105134 RVA: 0x0093AC96 File Offset: 0x00938E96
		// (set) Token: 0x06019AAF RID: 105135 RVA: 0x0093AC9E File Offset: 0x00938E9E
		public ulong LongerThanSec { get; set; }

		// Token: 0x17007F95 RID: 32661
		// (get) Token: 0x06019AB0 RID: 105136 RVA: 0x0093ACA7 File Offset: 0x00938EA7
		// (set) Token: 0x06019AB1 RID: 105137 RVA: 0x0093ACAF File Offset: 0x00938EAF
		public uint DatabaseId { get; set; }

		// Token: 0x17007F96 RID: 32662
		// (get) Token: 0x06019AB2 RID: 105138 RVA: 0x0093ACB8 File Offset: 0x00938EB8
		// (set) Token: 0x06019AB3 RID: 105139 RVA: 0x0093ACC0 File Offset: 0x00938EC0
		public string FileHandle { get; set; }

		// Token: 0x17007F97 RID: 32663
		// (get) Token: 0x06019AB4 RID: 105140 RVA: 0x0093ACC9 File Offset: 0x00938EC9
		// (set) Token: 0x06019AB5 RID: 105141 RVA: 0x0093ACD1 File Offset: 0x00938ED1
		public ulong LastLongIoOffset { get; set; }

		// Token: 0x17007F98 RID: 32664
		// (get) Token: 0x06019AB6 RID: 105142 RVA: 0x0093ACDA File Offset: 0x00938EDA
		// (set) Token: 0x06019AB7 RID: 105143 RVA: 0x0093ACE2 File Offset: 0x00938EE2
		public string FilePath { get; set; }

		// Token: 0x17007F99 RID: 32665
		// (get) Token: 0x06019AB8 RID: 105144 RVA: 0x0093ACEB File Offset: 0x00938EEB
		public override string EventName
		{
			get
			{
				return "sqlserver.long_io_detected";
			}
		}

		// Token: 0x06019AB9 RID: 105145 RVA: 0x0093ACF4 File Offset: 0x00938EF4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Occurrences = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.LongerThanSec = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.FileHandle = value;
				return;
			case 4:
				this.LastLongIoOffset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
