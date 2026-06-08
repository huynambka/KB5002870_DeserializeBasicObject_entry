using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002958 RID: 10584
	internal sealed class HadrFilestreamFileSetEof : SqlDenaliExtendedEvent
	{
		// Token: 0x17007CA3 RID: 31907
		// (get) Token: 0x06019471 RID: 103537 RVA: 0x00933E89 File Offset: 0x00932089
		// (set) Token: 0x06019472 RID: 103538 RVA: 0x00933E91 File Offset: 0x00932091
		public uint ErrorNumber { get; set; }

		// Token: 0x17007CA4 RID: 31908
		// (get) Token: 0x06019473 RID: 103539 RVA: 0x00933E9A File Offset: 0x0093209A
		// (set) Token: 0x06019474 RID: 103540 RVA: 0x00933EA2 File Offset: 0x009320A2
		public ulong FileSize { get; set; }

		// Token: 0x17007CA5 RID: 31909
		// (get) Token: 0x06019475 RID: 103541 RVA: 0x00933EAB File Offset: 0x009320AB
		// (set) Token: 0x06019476 RID: 103542 RVA: 0x00933EB3 File Offset: 0x009320B3
		public string FilePath { get; set; }

		// Token: 0x17007CA6 RID: 31910
		// (get) Token: 0x06019477 RID: 103543 RVA: 0x00933EBC File Offset: 0x009320BC
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_file_set_eof";
			}
		}

		// Token: 0x06019478 RID: 103544 RVA: 0x00933EC4 File Offset: 0x009320C4
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.FileSize = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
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
