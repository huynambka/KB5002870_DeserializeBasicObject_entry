using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002911 RID: 10513
	internal sealed class FilestreamFileIoDump : SqlDenaliExtendedEvent
	{
		// Token: 0x17007AE9 RID: 31465
		// (get) Token: 0x060190B6 RID: 102582 RVA: 0x00930072 File Offset: 0x0092E272
		// (set) Token: 0x060190B7 RID: 102583 RVA: 0x0093007A File Offset: 0x0092E27A
		public string Description { get; set; }

		// Token: 0x17007AEA RID: 31466
		// (get) Token: 0x060190B8 RID: 102584 RVA: 0x00930083 File Offset: 0x0092E283
		// (set) Token: 0x060190B9 RID: 102585 RVA: 0x0093008B File Offset: 0x0092E28B
		public byte[] Data { get; set; }

		// Token: 0x17007AEB RID: 31467
		// (get) Token: 0x060190BA RID: 102586 RVA: 0x00930094 File Offset: 0x0092E294
		public override string EventName
		{
			get
			{
				return "sqlserver.filestream_file_io_dump";
			}
		}

		// Token: 0x060190BB RID: 102587 RVA: 0x0093009C File Offset: 0x0092E29C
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
