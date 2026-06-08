using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002A55 RID: 10837
	internal sealed class SortWarning : SqlDenaliExtendedEvent
	{
		// Token: 0x170082DC RID: 33500
		// (get) Token: 0x0601A1E0 RID: 106976 RVA: 0x009425F7 File Offset: 0x009407F7
		// (set) Token: 0x0601A1E1 RID: 106977 RVA: 0x009425FF File Offset: 0x009407FF
		public SqlserverSortWarningType SortWarningType { get; set; }

		// Token: 0x170082DD RID: 33501
		// (get) Token: 0x0601A1E2 RID: 106978 RVA: 0x00942608 File Offset: 0x00940808
		public override string EventName
		{
			get
			{
				return "sqlserver.sort_warning";
			}
		}

		// Token: 0x0601A1E3 RID: 106979 RVA: 0x00942610 File Offset: 0x00940810
		public override void SetData(int id, string value)
		{
			if (id != 0)
			{
				return;
			}
			this.SortWarningType = (SqlserverSortWarningType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
		}
	}
}
