using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002970 RID: 10608
	internal sealed class HadrWsfcChangeNotifierStatus : SqlDenaliExtendedEvent
	{
		// Token: 0x17007D22 RID: 32034
		// (get) Token: 0x06019587 RID: 103815 RVA: 0x009350A7 File Offset: 0x009332A7
		// (set) Token: 0x06019588 RID: 103816 RVA: 0x009350AF File Offset: 0x009332AF
		public SqlserverHadrWsfcChangeNotifierStatus CurrentStatus { get; set; }

		// Token: 0x17007D23 RID: 32035
		// (get) Token: 0x06019589 RID: 103817 RVA: 0x009350B8 File Offset: 0x009332B8
		public override string EventName
		{
			get
			{
				return "sqlserver.hadr_wsfc_change_notifier_status";
			}
		}

		// Token: 0x0601958A RID: 103818 RVA: 0x009350C0 File Offset: 0x009332C0
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.CurrentStatus = (SqlserverHadrWsfcChangeNotifierStatus)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
