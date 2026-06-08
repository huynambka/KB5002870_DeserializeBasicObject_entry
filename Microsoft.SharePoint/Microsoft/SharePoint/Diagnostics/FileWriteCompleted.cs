using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B8E RID: 11150
	internal sealed class FileWriteCompleted : SqlExtendedEvent
	{
		// Token: 0x1700886F RID: 34927
		// (get) Token: 0x0601AE00 RID: 110080 RVA: 0x0094F4A0 File Offset: 0x0094D6A0
		// (set) Token: 0x0601AE01 RID: 110081 RVA: 0x0094F4A8 File Offset: 0x0094D6A8
		public SqlserverFileIoMode Mode { get; set; }

		// Token: 0x17008870 RID: 34928
		// (get) Token: 0x0601AE02 RID: 110082 RVA: 0x0094F4B1 File Offset: 0x0094D6B1
		// (set) Token: 0x0601AE03 RID: 110083 RVA: 0x0094F4B9 File Offset: 0x0094D6B9
		public ulong Duration { get; set; }

		// Token: 0x17008871 RID: 34929
		// (get) Token: 0x0601AE04 RID: 110084 RVA: 0x0094F4C2 File Offset: 0x0094D6C2
		// (set) Token: 0x0601AE05 RID: 110085 RVA: 0x0094F4CA File Offset: 0x0094D6CA
		public long FileHandle { get; set; }

		// Token: 0x17008872 RID: 34930
		// (get) Token: 0x0601AE06 RID: 110086 RVA: 0x0094F4D3 File Offset: 0x0094D6D3
		// (set) Token: 0x0601AE07 RID: 110087 RVA: 0x0094F4DB File Offset: 0x0094D6DB
		public ulong Offset { get; set; }

		// Token: 0x17008873 RID: 34931
		// (get) Token: 0x0601AE08 RID: 110088 RVA: 0x0094F4E4 File Offset: 0x0094D6E4
		// (set) Token: 0x0601AE09 RID: 110089 RVA: 0x0094F4EC File Offset: 0x0094D6EC
		public ushort DatabaseId { get; set; }

		// Token: 0x17008874 RID: 34932
		// (get) Token: 0x0601AE0A RID: 110090 RVA: 0x0094F4F5 File Offset: 0x0094D6F5
		// (set) Token: 0x0601AE0B RID: 110091 RVA: 0x0094F4FD File Offset: 0x0094D6FD
		public ushort FileId { get; set; }

		// Token: 0x17008875 RID: 34933
		// (get) Token: 0x0601AE0C RID: 110092 RVA: 0x0094F506 File Offset: 0x0094D706
		// (set) Token: 0x0601AE0D RID: 110093 RVA: 0x0094F50E File Offset: 0x0094D70E
		public ushort FileGroupId { get; set; }

		// Token: 0x17008876 RID: 34934
		// (get) Token: 0x0601AE0E RID: 110094 RVA: 0x0094F517 File Offset: 0x0094D717
		// (set) Token: 0x0601AE0F RID: 110095 RVA: 0x0094F51F File Offset: 0x0094D71F
		public string Path { get; set; }

		// Token: 0x17008877 RID: 34935
		// (get) Token: 0x0601AE10 RID: 110096 RVA: 0x0094F528 File Offset: 0x0094D728
		public override string EventName
		{
			get
			{
				return "sqlserver.file_write_completed";
			}
		}

		// Token: 0x0601AE11 RID: 110097 RVA: 0x0094F530 File Offset: 0x0094D730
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
			default:
				return;
			}
		}
	}
}
