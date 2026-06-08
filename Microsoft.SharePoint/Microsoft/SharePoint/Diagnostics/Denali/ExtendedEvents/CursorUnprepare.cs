using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D9 RID: 10457
	internal sealed class CursorUnprepare : SqlDenaliExtendedEvent
	{
		// Token: 0x170079C9 RID: 31177
		// (get) Token: 0x06018E3E RID: 101950 RVA: 0x0092D6EE File Offset: 0x0092B8EE
		// (set) Token: 0x06018E3F RID: 101951 RVA: 0x0092D6F6 File Offset: 0x0092B8F6
		public int ProtocolExecutionId { get; set; }

		// Token: 0x170079CA RID: 31178
		// (get) Token: 0x06018E40 RID: 101952 RVA: 0x0092D6FF File Offset: 0x0092B8FF
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_unprepare";
			}
		}

		// Token: 0x06018E41 RID: 101953 RVA: 0x0092D708 File Offset: 0x0092B908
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
