using System;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002B90 RID: 11152
	internal sealed class FilestreamFileIoDump : SqlExtendedEvent
	{
		// Token: 0x17008881 RID: 34945
		// (get) Token: 0x0601AE26 RID: 110118 RVA: 0x0094F742 File Offset: 0x0094D942
		// (set) Token: 0x0601AE27 RID: 110119 RVA: 0x0094F74A File Offset: 0x0094D94A
		public string Description { get; set; }

		// Token: 0x17008882 RID: 34946
		// (get) Token: 0x0601AE28 RID: 110120 RVA: 0x0094F753 File Offset: 0x0094D953
		// (set) Token: 0x0601AE29 RID: 110121 RVA: 0x0094F75B File Offset: 0x0094D95B
		public byte[] Data { get; set; }

		// Token: 0x17008883 RID: 34947
		// (get) Token: 0x0601AE2A RID: 110122 RVA: 0x0094F764 File Offset: 0x0094D964
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_dump";
			}
		}

		// Token: 0x0601AE2B RID: 110123 RVA: 0x0094F76C File Offset: 0x0094D96C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Description = value;
				return;
			case 1:
				this.Data = SqlExtendedEvent.ConvertStringToByteArray(value);
				return;
			default:
				return;
			}
		}
	}
}
