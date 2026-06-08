using System;
using System.IO;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020030E5 RID: 12517
	[TargetSchemaVersion("16.0.1.0")]
	internal class CreateAppManagementSchema : SPAppManagementExtensionUpgradeAction
	{
		// Token: 0x17009B93 RID: 39827
		// (get) Token: 0x0601E458 RID: 123992 RVA: 0x00A7884B File Offset: 0x00A76A4B
		public override string Description
		{
			get
			{
				return "Provision appmngext.sql file in [am] schema.";
			}
		}

		// Token: 0x0601E459 RID: 123993 RVA: 0x00A78854 File Offset: 0x00A76A54
		public override void Upgrade()
		{
			using (StreamReader fullSchemaStreamReader = SPAppManagementExtension.GetFullSchemaStreamReader("Template\\sql\\appmngextstart.sql"))
			{
				base.ExecuteSql(fullSchemaStreamReader, 0);
			}
		}
	}
}
