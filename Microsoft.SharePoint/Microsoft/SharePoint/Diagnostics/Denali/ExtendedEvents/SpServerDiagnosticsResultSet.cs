using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A5B RID: 10843
	internal sealed class SpServerDiagnosticsResultSet : SqlDenaliExtendedEvent
	{
		// Token: 0x17008302 RID: 33538
		// (get) Token: 0x0601A232 RID: 107058 RVA: 0x00942B21 File Offset: 0x00940D21
		// (set) Token: 0x0601A233 RID: 107059 RVA: 0x00942B29 File Offset: 0x00940D29
		public SqlserverEventOpcode Opcode { get; set; }

		// Token: 0x17008303 RID: 33539
		// (get) Token: 0x0601A234 RID: 107060 RVA: 0x00942B32 File Offset: 0x00940D32
		// (set) Token: 0x0601A235 RID: 107061 RVA: 0x00942B3A File Offset: 0x00940D3A
		public ulong IntervalTime { get; set; }

		// Token: 0x17008304 RID: 33540
		// (get) Token: 0x0601A236 RID: 107062 RVA: 0x00942B43 File Offset: 0x00940D43
		public override string EventName
		{
			get
			{
				return "sqlserver.sp_server_diagnostics_result_set";
			}
		}

		// Token: 0x0601A237 RID: 107063 RVA: 0x00942B4C File Offset: 0x00940D4C
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Opcode = (SqlserverEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IntervalTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
