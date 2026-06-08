using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D6 RID: 10454
	internal sealed class CursorOpen : SqlDenaliExtendedEvent
	{
		// Token: 0x170079C3 RID: 31171
		// (get) Token: 0x06018E2F RID: 101935 RVA: 0x0092D621 File Offset: 0x0092B821
		// (set) Token: 0x06018E30 RID: 101936 RVA: 0x0092D629 File Offset: 0x0092B829
		public SqlserverCursorType CursorType { get; set; }

		// Token: 0x170079C4 RID: 31172
		// (get) Token: 0x06018E31 RID: 101937 RVA: 0x0092D632 File Offset: 0x0092B832
		// (set) Token: 0x06018E32 RID: 101938 RVA: 0x0092D63A File Offset: 0x0092B83A
		public int ProtocolExecutionId { get; set; }

		// Token: 0x170079C5 RID: 31173
		// (get) Token: 0x06018E33 RID: 101939 RVA: 0x0092D643 File Offset: 0x0092B843
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_open";
			}
		}

		// Token: 0x06018E34 RID: 101940 RVA: 0x0092D64C File Offset: 0x0092B84C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CursorType = (SqlserverCursorType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.ProtocolExecutionId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
