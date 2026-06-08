using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D7 RID: 10455
	internal sealed class CursorPrepare : SqlDenaliExtendedEvent
	{
		// Token: 0x170079C6 RID: 31174
		// (get) Token: 0x06018E36 RID: 101942 RVA: 0x0092D695 File Offset: 0x0092B895
		// (set) Token: 0x06018E37 RID: 101943 RVA: 0x0092D69D File Offset: 0x0092B89D
		public int ProtocolExecutionId { get; set; }

		// Token: 0x170079C7 RID: 31175
		// (get) Token: 0x06018E38 RID: 101944 RVA: 0x0092D6A6 File Offset: 0x0092B8A6
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_prepare";
			}
		}

		// Token: 0x06018E39 RID: 101945 RVA: 0x0092D6B0 File Offset: 0x0092B8B0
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
