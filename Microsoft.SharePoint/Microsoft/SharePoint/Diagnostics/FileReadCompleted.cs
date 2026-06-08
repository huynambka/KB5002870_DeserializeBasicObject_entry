using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B8D RID: 11149
	internal sealed class FileReadCompleted : SqlExtendedEvent
	{
		// Token: 0x17008865 RID: 34917
		// (get) Token: 0x0601ADEB RID: 110059 RVA: 0x0094F329 File Offset: 0x0094D529
		// (set) Token: 0x0601ADEC RID: 110060 RVA: 0x0094F331 File Offset: 0x0094D531
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x17008866 RID: 34918
		// (get) Token: 0x0601ADED RID: 110061 RVA: 0x0094F33A File Offset: 0x0094D53A
		// (set) Token: 0x0601ADEE RID: 110062 RVA: 0x0094F342 File Offset: 0x0094D542
		public ulong Duration { get; set; }

		// Token: 0x17008867 RID: 34919
		// (get) Token: 0x0601ADEF RID: 110063 RVA: 0x0094F34B File Offset: 0x0094D54B
		// (set) Token: 0x0601ADF0 RID: 110064 RVA: 0x0094F353 File Offset: 0x0094D553
		public long FileHandle { get; set; }

		// Token: 0x17008868 RID: 34920
		// (get) Token: 0x0601ADF1 RID: 110065 RVA: 0x0094F35C File Offset: 0x0094D55C
		// (set) Token: 0x0601ADF2 RID: 110066 RVA: 0x0094F364 File Offset: 0x0094D564
		public ulong Offset { get; set; }

		// Token: 0x17008869 RID: 34921
		// (get) Token: 0x0601ADF3 RID: 110067 RVA: 0x0094F36D File Offset: 0x0094D56D
		// (set) Token: 0x0601ADF4 RID: 110068 RVA: 0x0094F375 File Offset: 0x0094D575
		public ushort DatabaseId { get; set; }

		// Token: 0x1700886A RID: 34922
		// (get) Token: 0x0601ADF5 RID: 110069 RVA: 0x0094F37E File Offset: 0x0094D57E
		// (set) Token: 0x0601ADF6 RID: 110070 RVA: 0x0094F386 File Offset: 0x0094D586
		public ushort FileId { get; set; }

		// Token: 0x1700886B RID: 34923
		// (get) Token: 0x0601ADF7 RID: 110071 RVA: 0x0094F38F File Offset: 0x0094D58F
		// (set) Token: 0x0601ADF8 RID: 110072 RVA: 0x0094F397 File Offset: 0x0094D597
		public ushort FileGroupId { get; set; }

		// Token: 0x1700886C RID: 34924
		// (get) Token: 0x0601ADF9 RID: 110073 RVA: 0x0094F3A0 File Offset: 0x0094D5A0
		// (set) Token: 0x0601ADFA RID: 110074 RVA: 0x0094F3A8 File Offset: 0x0094D5A8
		public string Path { get; set; }

		// Token: 0x1700886D RID: 34925
		// (get) Token: 0x0601ADFB RID: 110075 RVA: 0x0094F3B1 File Offset: 0x0094D5B1
		// (set) Token: 0x0601ADFC RID: 110076 RVA: 0x0094F3B9 File Offset: 0x0094D5B9
		public byte[] IoData { get; set; }

		// Token: 0x1700886E RID: 34926
		// (get) Token: 0x0601ADFD RID: 110077 RVA: 0x0094F3C2 File Offset: 0x0094D5C2
		public override string EventName
		{
			get
			{
				return "sqlserver.file_read_completed";
			}
		}

		// Token: 0x0601ADFE RID: 110078 RVA: 0x0094F3CC File Offset: 0x0094D5CC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Mode = (SqlserverFileIoMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.FileGroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 7:
				this.Path = value;
				return;
			case 8:
				this.IoData = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
