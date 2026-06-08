using System;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020F4 RID: 8436
	internal sealed class SPSqlQueryTimer : SPSqlQueryCounter
	{
		// Token: 0x17006333 RID: 25395
		// (get) Token: 0x06014B3D RID: 84797 RVA: 0x007FEFC5 File Offset: 0x007FD1C5
		public override string Name
		{
			get
			{
				return SPResourceMeasureConstants.SharePointDatabaseQueryTime;
			}
		}

		// Token: 0x17006334 RID: 25396
		// (get) Token: 0x06014B3E RID: 84798 RVA: 0x007FEFCC File Offset: 0x007FD1CC
		public override object Value
		{
			get
			{
				return base.TotalDuration / 1000L;
			}
		}

		// Token: 0x17006335 RID: 25397
		// (get) Token: 0x06014B3F RID: 84799 RVA: 0x007FEFE0 File Offset: 0x007FD1E0
		public override string ValueFieldName
		{
			get
			{
				return "SqlQueryTimeMilliseconds";
			}
		}
	}
}
