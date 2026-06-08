using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A5A RID: 10842
	internal sealed class SpServerDiagnosticsComponentResult : SqlDenaliExtendedEvent
	{
		// Token: 0x170082FE RID: 33534
		// (get) Token: 0x0601A229 RID: 107049 RVA: 0x00942A92 File Offset: 0x00940C92
		// (set) Token: 0x0601A22A RID: 107050 RVA: 0x00942A9A File Offset: 0x00940C9A
		public SqlserverSpServerDiagnosticsComponent Component { get; set; }

		// Token: 0x170082FF RID: 33535
		// (get) Token: 0x0601A22B RID: 107051 RVA: 0x00942AA3 File Offset: 0x00940CA3
		// (set) Token: 0x0601A22C RID: 107052 RVA: 0x00942AAB File Offset: 0x00940CAB
		public SqlserverSpServerDiagnosticsState State { get; set; }

		// Token: 0x17008300 RID: 33536
		// (get) Token: 0x0601A22D RID: 107053 RVA: 0x00942AB4 File Offset: 0x00940CB4
		// (set) Token: 0x0601A22E RID: 107054 RVA: 0x00942ABC File Offset: 0x00940CBC
		public string Data { get; set; }

		// Token: 0x17008301 RID: 33537
		// (get) Token: 0x0601A22F RID: 107055 RVA: 0x00942AC5 File Offset: 0x00940CC5
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_server_diagnostics_component_result";
			}
		}

		// Token: 0x0601A230 RID: 107056 RVA: 0x00942ACC File Offset: 0x00940CCC
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Component = (SqlserverSpServerDiagnosticsComponent)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.State = (SqlserverSpServerDiagnosticsState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 2:
				this.Data = value;
				return;
			default:
				return;
			}
		}
	}
}
