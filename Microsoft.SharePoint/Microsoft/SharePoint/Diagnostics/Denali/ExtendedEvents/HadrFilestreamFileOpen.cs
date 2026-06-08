using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002957 RID: 10583
	internal sealed class HadrFilestreamFileOpen : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C9F RID: 31903
		// (get) Token: 0x06019468 RID: 103528 RVA: 0x00933DF9 File Offset: 0x00931FF9
		// (set) Token: 0x06019469 RID: 103529 RVA: 0x00933E01 File Offset: 0x00932001
		public uint ErrorNumber { get; set; }

		// Token: 0x17007CA0 RID: 31904
		// (get) Token: 0x0601946A RID: 103530 RVA: 0x00933E0A File Offset: 0x0093200A
		// (set) Token: 0x0601946B RID: 103531 RVA: 0x00933E12 File Offset: 0x00932012
		public SqlserverHadrFilestreamOpenMode OpenMode { get; set; }

		// Token: 0x17007CA1 RID: 31905
		// (get) Token: 0x0601946C RID: 103532 RVA: 0x00933E1B File Offset: 0x0093201B
		// (set) Token: 0x0601946D RID: 103533 RVA: 0x00933E23 File Offset: 0x00932023
		public string FilePath { get; set; }

		// Token: 0x17007CA2 RID: 31906
		// (get) Token: 0x0601946E RID: 103534 RVA: 0x00933E2C File Offset: 0x0093202C
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_file_open";
			}
		}

		// Token: 0x0601946F RID: 103535 RVA: 0x00933E34 File Offset: 0x00932034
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
