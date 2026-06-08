using System;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents
{
	// Token: 0x02002801 RID: 10241
	internal enum SqlserverSqlShutdownOption
	{
		// Token: 0x04010118 RID: 65816
		FASTSHUTDOWN = 1,
		// Token: 0x04010119 RID: 65817
		NICESHUTDOWN = 3,
		// Token: 0x0401011A RID: 65818
		NOTSHUTDOWN = 0,
		// Token: 0x0401011B RID: 65819
		ORDERLYSHUTDOWN = 2
	}
}
