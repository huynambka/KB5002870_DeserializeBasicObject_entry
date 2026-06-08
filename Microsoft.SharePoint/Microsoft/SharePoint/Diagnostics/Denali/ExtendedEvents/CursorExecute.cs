using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028C9 RID: 10441
	internal sealed class CursorExecute : SqlDenaliExtendedEvent
	{
		// Token: 0x1700799A RID: 31130
		// (get) Token: 0x06018DD0 RID: 101840 RVA: 0x0092CFF5 File Offset: 0x0092B1F5
		// (set) Token: 0x06018DD1 RID: 101841 RVA: 0x0092CFFD File Offset: 0x0092B1FD
		public SqlserverCursorType CursorType { get; set; }

		// Token: 0x1700799B RID: 31131
		// (get) Token: 0x06018DD2 RID: 101842 RVA: 0x0092D006 File Offset: 0x0092B206
		// (set) Token: 0x06018DD3 RID: 101843 RVA: 0x0092D00E File Offset: 0x0092B20E
		public int ProtocolExecutionId { get; set; }

		// Token: 0x1700799C RID: 31132
		// (get) Token: 0x06018DD4 RID: 101844 RVA: 0x0092D017 File Offset: 0x0092B217
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_execute";
			}
		}

		// Token: 0x06018DD5 RID: 101845 RVA: 0x0092D020 File Offset: 0x0092B220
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
