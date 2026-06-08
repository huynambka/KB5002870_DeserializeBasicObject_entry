using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200282F RID: 10287
	internal sealed class GcSuspension : SqlDenaliExtendedEvent
	{
		// Token: 0x17007591 RID: 30097
		// (get) Token: 0x06018524 RID: 99620 RVA: 0x00923B67 File Offset: 0x00921D67
		// (set) Token: 0x06018525 RID: 99621 RVA: 0x00923B6F File Offset: 0x00921D6F
		public SqlclrEventOpcode Opcode { get; set; }

		// Token: 0x17007592 RID: 30098
		// (get) Token: 0x06018526 RID: 99622 RVA: 0x00923B78 File Offset: 0x00921D78
		public override string EventName
		{
			get
			{
				return "sqlclr.gc_suspension";
			}
		}

		// Token: 0x06018527 RID: 99623 RVA: 0x00923B80 File Offset: 0x00921D80
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.Opcode = (SqlclrEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
