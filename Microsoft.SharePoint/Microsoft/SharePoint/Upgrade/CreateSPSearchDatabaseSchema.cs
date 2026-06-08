using System;
using System.IO;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032BD RID: 12989
	[TargetSchemaVersion("16.0.1.0")]
	internal class CreateSPSearchDatabaseSchema : SPSearchDatabaseAction
	{
		// Token: 0x17009E4C RID: 40524
		// (get) Token: 0x0601EA61 RID: 125537 RVA: 0x00A8952F File Offset: 0x00A8772F
		public override string Description
		{
			get
			{
				return "Provision spsearch.sql file in [spsearch] schema.";
			}
		}

		// Token: 0x0601EA62 RID: 125538 RVA: 0x00A89538 File Offset: 0x00A87738
		public override void Upgrade()
		{
			using (StreamReader fullSchemaStreamReader = SPSearchDatabaseExtension.GetFullSchemaStreamReader("Template\\sql\\spsearch.sql"))
			{
				base.ExecuteSql(fullSchemaStreamReader, 0);
			}
		}
	}
}
