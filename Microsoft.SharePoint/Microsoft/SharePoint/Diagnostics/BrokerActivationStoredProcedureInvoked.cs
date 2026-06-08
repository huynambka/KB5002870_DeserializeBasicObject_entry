using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics
{
	// Token: 0x02002AFB RID: 11003
	internal sealed class BrokerActivationStoredProcedureInvoked : SqlExtendedEvent
	{
		// Token: 0x1700859D RID: 34205
		// (get) Token: 0x0601A7C9 RID: 108489 RVA: 0x00948BEC File Offset: 0x00946DEC
		// (set) Token: 0x0601A7CA RID: 108490 RVA: 0x00948BF4 File Offset: 0x00946DF4
		public ulong Count { get; set; }

		// Token: 0x1700859E RID: 34206
		// (get) Token: 0x0601A7CB RID: 108491 RVA: 0x00948BFD File Offset: 0x00946DFD
		// (set) Token: 0x0601A7CC RID: 108492 RVA: 0x00948C05 File Offset: 0x00946E05
		public ushort DatabaseId { get; set; }

		// Token: 0x1700859F RID: 34207
		// (get) Token: 0x0601A7CD RID: 108493 RVA: 0x00948C0E File Offset: 0x00946E0E
		public override string EventName
		{
			get
			{
				return "sqlserver.broker_activation_stored_procedure_invoked";
			}
		}

		// Token: 0x0601A7CE RID: 108494 RVA: 0x00948C18 File Offset: 0x00946E18
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
