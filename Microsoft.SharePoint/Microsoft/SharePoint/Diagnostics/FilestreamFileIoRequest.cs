using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B92 RID: 11154
	internal sealed class FilestreamFileIoRequest : SqlExtendedEvent
	{
		// Token: 0x1700888F RID: 34959
		// (get) Token: 0x0601AE44 RID: 110148 RVA: 0x0094F901 File Offset: 0x0094DB01
		// (set) Token: 0x0601AE45 RID: 110149 RVA: 0x0094F909 File Offset: 0x0094DB09
		public string WorkitemDescription { get; set; }

		// Token: 0x17008890 RID: 34960
		// (get) Token: 0x0601AE46 RID: 110150 RVA: 0x0094F912 File Offset: 0x0094DB12
		// (set) Token: 0x0601AE47 RID: 110151 RVA: 0x0094F91A File Offset: 0x0094DB1A
		public byte[] TransactionId { get; set; }

		// Token: 0x17008891 RID: 34961
		// (get) Token: 0x0601AE48 RID: 110152 RVA: 0x0094F923 File Offset: 0x0094DB23
		// (set) Token: 0x0601AE49 RID: 110153 RVA: 0x0094F92B File Offset: 0x0094DB2B
		public string CorrelationIds { get; set; }

		// Token: 0x17008892 RID: 34962
		// (get) Token: 0x0601AE4A RID: 110154 RVA: 0x0094F934 File Offset: 0x0094DB34
		// (set) Token: 0x0601AE4B RID: 110155 RVA: 0x0094F93C File Offset: 0x0094DB3C
		public string LogicalPath { get; set; }

		// Token: 0x17008893 RID: 34963
		// (get) Token: 0x0601AE4C RID: 110156 RVA: 0x0094F945 File Offset: 0x0094DB45
		// (set) Token: 0x0601AE4D RID: 110157 RVA: 0x0094F94D File Offset: 0x0094DB4D
		public string PhysicalPath { get; set; }

		// Token: 0x17008894 RID: 34964
		// (get) Token: 0x0601AE4E RID: 110158 RVA: 0x0094F956 File Offset: 0x0094DB56
		// (set) Token: 0x0601AE4F RID: 110159 RVA: 0x0094F95E File Offset: 0x0094DB5E
		public string OriginalPath { get; set; }

		// Token: 0x17008895 RID: 34965
		// (get) Token: 0x0601AE50 RID: 110160 RVA: 0x0094F967 File Offset: 0x0094DB67
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_request";
			}
		}

		// Token: 0x0601AE51 RID: 110161 RVA: 0x0094F970 File Offset: 0x0094DB70
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.WorkitemDescription = value;
				return;
			case 1:
				this.TransactionId = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			case 2:
				this.CorrelationIds = value;
				return;
			case 3:
				this.LogicalPath = value;
				return;
			case 4:
				this.PhysicalPath = value;
				return;
			case 5:
				this.OriginalPath = value;
				return;
			default:
				return;
			}
		}
	}
}
