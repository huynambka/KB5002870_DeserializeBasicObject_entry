using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C8 RID: 10440
	internal sealed class CursorClose : SqlDenaliExtendedEvent
	{
		// Token: 0x17007998 RID: 31128
		// (get) Token: 0x06018DCB RID: 101835 RVA: 0x0092CFAF File Offset: 0x0092B1AF
		// (set) Token: 0x06018DCC RID: 101836 RVA: 0x0092CFB7 File Offset: 0x0092B1B7
		public int ProtocolExecutionId { get; set; }

		// Token: 0x17007999 RID: 31129
		// (get) Token: 0x06018DCD RID: 101837 RVA: 0x0092CFC0 File Offset: 0x0092B1C0
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_close";
			}
		}

		// Token: 0x06018DCE RID: 101838 RVA: 0x0092CFC8 File Offset: 0x0092B1C8
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.ProtocolExecutionId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
