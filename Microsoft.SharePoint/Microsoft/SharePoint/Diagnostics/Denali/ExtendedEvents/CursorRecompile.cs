using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028D8 RID: 10456
	internal sealed class CursorRecompile : SqlDenaliExtendedEvent
	{
		// Token: 0x170079C8 RID: 31176
		// (get) Token: 0x06018E3B RID: 101947 RVA: 0x0092D6DD File Offset: 0x0092B8DD
		public override string EventName
		{
			get
			{
				return "sqlserver.cursor_recompile";
			}
		}

		// Token: 0x06018E3C RID: 101948 RVA: 0x0092D6E4 File Offset: 0x0092B8E4
		public override void SetData(int id, string value)
		{
		}
	}
}
