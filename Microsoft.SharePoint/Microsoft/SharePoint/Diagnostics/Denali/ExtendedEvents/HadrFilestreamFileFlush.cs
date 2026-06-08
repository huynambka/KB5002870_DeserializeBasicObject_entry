using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002956 RID: 10582
	internal sealed class HadrFilestreamFileFlush : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C9B RID: 31899
		// (get) Token: 0x0601945F RID: 103519 RVA: 0x00933D69 File Offset: 0x00931F69
		// (set) Token: 0x06019460 RID: 103520 RVA: 0x00933D71 File Offset: 0x00931F71
		public uint ErrorNumber { get; set; }

		// Token: 0x17007C9C RID: 31900
		// (get) Token: 0x06019461 RID: 103521 RVA: 0x00933D7A File Offset: 0x00931F7A
		// (set) Token: 0x06019462 RID: 103522 RVA: 0x00933D82 File Offset: 0x00931F82
		public SqlserverHadrFilestreamOpenMode OpenMode { get; set; }

		// Token: 0x17007C9D RID: 31901
		// (get) Token: 0x06019463 RID: 103523 RVA: 0x00933D8B File Offset: 0x00931F8B
		// (set) Token: 0x06019464 RID: 103524 RVA: 0x00933D93 File Offset: 0x00931F93
		public string FilePath { get; set; }

		// Token: 0x17007C9E RID: 31902
		// (get) Token: 0x06019465 RID: 103525 RVA: 0x00933D9C File Offset: 0x00931F9C
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_file_flush";
			}
		}

		// Token: 0x06019466 RID: 103526 RVA: 0x00933DA4 File Offset: 0x00931FA4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.OpenMode = (SqlserverHadrFilestreamOpenMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.FilePath = value;
				return;
			default:
				return;
			}
		}
	}
}
