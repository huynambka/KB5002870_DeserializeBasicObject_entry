using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x0200294C RID: 10572
	internal sealed class HadrDdlFailoverExecutionState : SqlDenaliExtendedEvent
	{
		// Token: 0x17007C5D RID: 31837
		// (get) Token: 0x060193D9 RID: 103385 RVA: 0x009334BE File Offset: 0x009316BE
		// (set) Token: 0x060193DA RID: 103386 RVA: 0x009334C6 File Offset: 0x009316C6
		public SqlserverHadrDdlFailoverExecutionState CurrentState { get; set; }

		// Token: 0x17007C5E RID: 31838
		// (get) Token: 0x060193DB RID: 103387 RVA: 0x009334CF File Offset: 0x009316CF
		// (set) Token: 0x060193DC RID: 103388 RVA: 0x009334D7 File Offset: 0x009316D7
		public string AgName { get; set; }

		// Token: 0x17007C5F RID: 31839
		// (get) Token: 0x060193DD RID: 103389 RVA: 0x009334E0 File Offset: 0x009316E0
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ddl_failover_execution_state";
			}
		}

		// Token: 0x060193DE RID: 103390 RVA: 0x009334E8 File Offset: 0x009316E8
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.CurrentState = (SqlserverHadrDdlFailoverExecutionState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.AgName = value;
				return;
			default:
				return;
			}
		}
	}
}
