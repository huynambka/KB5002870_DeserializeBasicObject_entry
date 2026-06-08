using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x020028F3 RID: 10483
	internal sealed class DatabasesLogShrink : SqlDenaliExtendedEvent
	{
		// Token: 0x17007A29 RID: 31273
		// (get) Token: 0x06018F18 RID: 102168 RVA: 0x0092E4D5 File Offset: 0x0092C6D5
		// (set) Token: 0x06018F19 RID: 102169 RVA: 0x0092E4DD File Offset: 0x0092C6DD
		public ulong Count { get; set; }

		// Token: 0x17007A2A RID: 31274
		// (get) Token: 0x06018F1A RID: 102170 RVA: 0x0092E4E6 File Offset: 0x0092C6E6
		// (set) Token: 0x06018F1B RID: 102171 RVA: 0x0092E4EE File Offset: 0x0092C6EE
		public uint DatabaseId { get; set; }

		// Token: 0x17007A2B RID: 31275
		// (get) Token: 0x06018F1C RID: 102172 RVA: 0x0092E4F7 File Offset: 0x0092C6F7
		public override string EventName
		{
			get
			{
				return "sqlserver.databases_log_shrink";
			}
		}

		// Token: 0x06018F1D RID: 102173 RVA: 0x0092E500 File Offset: 0x0092C700
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
				return;
			default:
				return;
			}
		}
	}
}
