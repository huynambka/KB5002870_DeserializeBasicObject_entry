using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002927 RID: 10535
	internal sealed class HadrAgLeaseRenewal : SqlDenaliExtendedEvent
	{
		// Token: 0x17007B5C RID: 31580
		// (get) Token: 0x060191B2 RID: 102834 RVA: 0x0093106B File Offset: 0x0092F26B
		// (set) Token: 0x060191B3 RID: 102835 RVA: 0x00931073 File Offset: 0x0092F273
		public ulong NewTimeout { get; set; }

		// Token: 0x17007B5D RID: 31581
		// (get) Token: 0x060191B4 RID: 102836 RVA: 0x0093107C File Offset: 0x0092F27C
		// (set) Token: 0x060191B5 RID: 102837 RVA: 0x00931084 File Offset: 0x0092F284
		public string IdOrName { get; set; }

		// Token: 0x17007B5E RID: 31582
		// (get) Token: 0x060191B6 RID: 102838 RVA: 0x0093108D File Offset: 0x0092F28D
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_ag_lease_renewal";
			}
		}

		// Token: 0x060191B7 RID: 102839 RVA: 0x00931094 File Offset: 0x0092F294
		public override void SetData(int id, string value)
		{
			switch (id)
			{
			case 0:
				this.NewTimeout = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
				return;
			case 1:
				this.IdOrName = value;
				return;
			default:
				return;
			}
		}
	}
}
