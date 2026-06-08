using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002954 RID: 10580
	internal sealed class HadrFilestreamDirectoryCreate : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C94 RID: 31892
		// (get) Token: 0x0601944F RID: 103503 RVA: 0x00933C6F File Offset: 0x00931E6F
		// (set) Token: 0x06019450 RID: 103504 RVA: 0x00933C77 File Offset: 0x00931E77
		public uint ErrorNumber { get; set; }

		// Token: 0x17007C95 RID: 31893
		// (get) Token: 0x06019451 RID: 103505 RVA: 0x00933C80 File Offset: 0x00931E80
		// (set) Token: 0x06019452 RID: 103506 RVA: 0x00933C88 File Offset: 0x00931E88
		public string DirectoryPath { get; set; }

		// Token: 0x17007C96 RID: 31894
		// (get) Token: 0x06019453 RID: 103507 RVA: 0x00933C91 File Offset: 0x00931E91
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_directory_create";
			}
		}

		// Token: 0x06019454 RID: 103508 RVA: 0x00933C98 File Offset: 0x00931E98
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DirectoryPath = value;
				return;
			default:
				return;
			}
		}
	}
}
