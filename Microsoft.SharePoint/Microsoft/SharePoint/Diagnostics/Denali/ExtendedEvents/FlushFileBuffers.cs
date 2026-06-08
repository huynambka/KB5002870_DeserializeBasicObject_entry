using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002917 RID: 10519
	internal sealed class FlushFileBuffers : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B16 RID: 31510
		// (get) Token: 0x06019116 RID: 102678 RVA: 0x00930629 File Offset: 0x0092E829
		// (set) Token: 0x06019117 RID: 102679 RVA: 0x00930631 File Offset: 0x0092E831
		public string FileHandle { get; set; }

		// Token: 0x17007B17 RID: 31511
		// (get) Token: 0x06019118 RID: 102680 RVA: 0x0093063A File Offset: 0x0092E83A
		// (set) Token: 0x06019119 RID: 102681 RVA: 0x00930642 File Offset: 0x0092E842
		public bool Succeeded { get; set; }

		// Token: 0x17007B18 RID: 31512
		// (get) Token: 0x0601911A RID: 102682 RVA: 0x0093064B File Offset: 0x0092E84B
		public override string EventName
		{
			get
			{
				return "sqlserver.flush_file_buffers";
			}
		}

		// Token: 0x0601911B RID: 102683 RVA: 0x00930654 File Offset: 0x0092E854
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.FileHandle = value;
				return;
			case 1:
				this.Succeeded = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
