using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002953 RID: 10579
	internal sealed class HadrFilestreamCorruptMessage : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C91 RID: 31889
		// (get) Token: 0x06019448 RID: 103496 RVA: 0x00933C04 File Offset: 0x00931E04
		// (set) Token: 0x06019449 RID: 103497 RVA: 0x00933C0C File Offset: 0x00931E0C
		public uint ErrorNumber { get; set; }

		// Token: 0x17007C92 RID: 31890
		// (get) Token: 0x0601944A RID: 103498 RVA: 0x00933C15 File Offset: 0x00931E15
		// (set) Token: 0x0601944B RID: 103499 RVA: 0x00933C1D File Offset: 0x00931E1D
		public string ErrorMessage { get; set; }

		// Token: 0x17007C93 RID: 31891
		// (get) Token: 0x0601944C RID: 103500 RVA: 0x00933C26 File Offset: 0x00931E26
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_filestream_corrupt_message";
			}
		}

		// Token: 0x0601944D RID: 103501 RVA: 0x00933C30 File Offset: 0x00931E30
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.ErrorNumber = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ErrorMessage = value;
				return;
			default:
				return;
			}
		}
	}
}
