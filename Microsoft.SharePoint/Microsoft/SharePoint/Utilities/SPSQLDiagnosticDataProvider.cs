using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02001FE8 RID: 8168
	internal abstract class SPSQLDiagnosticDataProvider : SPDiagnosticDataProvider
	{
		// Token: 0x06014262 RID: 82530 RVA: 0x007CD958 File Offset: 0x007CBB58
		public SPSQLDiagnosticDataProvider(SPDatabase database)
		{
			this.m_Database = database;
		}

		// Token: 0x0400D345 RID: 54085
		protected SPDatabase m_Database;
	}
}
