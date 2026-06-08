using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002839 RID: 10297
	internal sealed class ExTerminatorCalled : SqlDenaliExtendedEvent
	{
		// Token: 0x170075B8 RID: 30136
		// (get) Token: 0x0601857C RID: 99708 RVA: 0x009240CB File Offset: 0x009222CB
		// (set) Token: 0x0601857D RID: 99709 RVA: 0x009240D3 File Offset: 0x009222D3
		public bool IsStackUnwind { get; set; }

		// Token: 0x170075B9 RID: 30137
		// (get) Token: 0x0601857E RID: 99710 RVA: 0x009240DC File Offset: 0x009222DC
		public override string EventName
		{
			get
			{
				return "sqlos.ex_terminator_called";
			}
		}

		// Token: 0x0601857F RID: 99711 RVA: 0x009240E4 File Offset: 0x009222E4
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.IsStackUnwind = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
		}
	}
}
