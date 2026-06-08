using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B8F RID: 11151
	internal sealed class FileWritten : SqlExtendedEvent
	{
		// Token: 0x17008878 RID: 34936
		// (get) Token: 0x0601AE13 RID: 110099 RVA: 0x0094F5F3 File Offset: 0x0094D7F3
		// (set) Token: 0x0601AE14 RID: 110100 RVA: 0x0094F5FB File Offset: 0x0094D7FB
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x17008879 RID: 34937
		// (get) Token: 0x0601AE15 RID: 110101 RVA: 0x0094F604 File Offset: 0x0094D804
		// (set) Token: 0x0601AE16 RID: 110102 RVA: 0x0094F60C File Offset: 0x0094D80C
		public long FileHandle { get; set; }

		// Token: 0x1700887A RID: 34938
		// (get) Token: 0x0601AE17 RID: 110103 RVA: 0x0094F615 File Offset: 0x0094D815
		// (set) Token: 0x0601AE18 RID: 110104 RVA: 0x0094F61D File Offset: 0x0094D81D
		public ulong Offset { get; set; }

		// Token: 0x1700887B RID: 34939
		// (get) Token: 0x0601AE19 RID: 110105 RVA: 0x0094F626 File Offset: 0x0094D826
		// (set) Token: 0x0601AE1A RID: 110106 RVA: 0x0094F62E File Offset: 0x0094D82E
		public ushort DatabaseId { get; set; }

		// Token: 0x1700887C RID: 34940
		// (get) Token: 0x0601AE1B RID: 110107 RVA: 0x0094F637 File Offset: 0x0094D837
		// (set) Token: 0x0601AE1C RID: 110108 RVA: 0x0094F63F File Offset: 0x0094D83F
		public ushort FileId { get; set; }

		// Token: 0x1700887D RID: 34941
		// (get) Token: 0x0601AE1D RID: 110109 RVA: 0x0094F648 File Offset: 0x0094D848
		// (set) Token: 0x0601AE1E RID: 110110 RVA: 0x0094F650 File Offset: 0x0094D850
		public ushort FileGroupId { get; set; }

		// Token: 0x1700887E RID: 34942
		// (get) Token: 0x0601AE1F RID: 110111 RVA: 0x0094F659 File Offset: 0x0094D859
		// (set) Token: 0x0601AE20 RID: 110112 RVA: 0x0094F661 File Offset: 0x0094D861
		public string Path { get; set; }

		// Token: 0x1700887F RID: 34943
		// (get) Token: 0x0601AE21 RID: 110113 RVA: 0x0094F66A File Offset: 0x0094D86A
		// (set) Token: 0x0601AE22 RID: 110114 RVA: 0x0094F672 File Offset: 0x0094D872
		public byte[] IoData { get; set; }

		// Token: 0x17008880 RID: 34944
		// (get) Token: 0x0601AE23 RID: 110115 RVA: 0x0094F67B File Offset: 0x0094D87B
		public override string EventName
		{
			get
			{
				return "sqlserver.file_written";
			}
		}

		// Token: 0x0601AE24 RID: 110116 RVA: 0x0094F684 File Offset: 0x0094D884
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Mode = (SqlserverFileIoMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileHandle = Convert.ToInt64(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Offset = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 3:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 4:
				this.FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 5:
				this.FileGroupId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			case 6:
				this.Path = value;
				return;
			case 7:
				this.IoData = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
