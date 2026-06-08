using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020029E3 RID: 10723
	internal sealed class PrepareSql : SqlDenaliExtendedEvent
	{
		// Token: 0x170080C1 RID: 32961
		// (get) Token: 0x06019D38 RID: 105784 RVA: 0x0093D829 File Offset: 0x0093BA29
		// (set) Token: 0x06019D39 RID: 105785 RVA: 0x0093D831 File Offset: 0x0093BA31
		public int StatementHandle { get; set; }

		// Token: 0x170080C2 RID: 32962
		// (get) Token: 0x06019D3A RID: 105786 RVA: 0x0093D83A File Offset: 0x0093BA3A
		public override string EventName
		{
			get
			{
				return "sqlserver.prepare_sql";
			}
		}

		// Token: 0x06019D3B RID: 105787 RVA: 0x0093D844 File Offset: 0x0093BA44
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.StatementHandle = Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
