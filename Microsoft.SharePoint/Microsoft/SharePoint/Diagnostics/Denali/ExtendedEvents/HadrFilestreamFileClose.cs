using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002955 RID: 10581
	internal sealed class HadrFilestreamFileClose : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C97 RID: 31895
		// (get) Token: 0x06019456 RID: 103510 RVA: 0x00933CD7 File Offset: 0x00931ED7
		// (set) Token: 0x06019457 RID: 103511 RVA: 0x00933CDF File Offset: 0x00931EDF
		public uint ErrorNumber { get; set; }

		// Token: 0x17007C98 RID: 31896
		// (get) Token: 0x06019458 RID: 103512 RVA: 0x00933CE8 File Offset: 0x00931EE8
		// (set) Token: 0x06019459 RID: 103513 RVA: 0x00933CF0 File Offset: 0x00931EF0
		public SqlserverHadrFilestreamOpenMode OpenMode { get; set; }

		// Token: 0x17007C99 RID: 31897
		// (get) Token: 0x0601945A RID: 103514 RVA: 0x00933CF9 File Offset: 0x00931EF9
		// (set) Token: 0x0601945B RID: 103515 RVA: 0x00933D01 File Offset: 0x00931F01
		public string FilePath { get; set; }

		// Token: 0x17007C9A RID: 31898
		// (get) Token: 0x0601945C RID: 103516 RVA: 0x00933D0A File Offset: 0x00931F0A
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_file_close";
			}
		}

		// Token: 0x0601945D RID: 103517 RVA: 0x00933D14 File Offset: 0x00931F14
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
