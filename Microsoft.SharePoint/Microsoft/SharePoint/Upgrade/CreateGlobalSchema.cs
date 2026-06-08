using System;
using System.Globalization;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031E7 RID: 12775
	[TargetSchemaVersion("16.0.1.0")]
	internal class CreateGlobalSchema : SPGlobalExtensionUpgradeAction
	{
		// Token: 0x17009D60 RID: 40288
		// (get) Token: 0x0601E773 RID: 124787 RVA: 0x00A7D9B3 File Offset: 0x00A7BBB3
		public override string Description
		{
			get
			{
				return "Create the [global] schema.";
			}
		}

		// Token: 0x0601E774 RID: 124788 RVA: 0x00A7D9BC File Offset: 0x00A7BBBC
		public override void Upgrade()
		{
			base.ExecuteSql(string.Format(CultureInfo.InvariantCulture, "IF NOT EXISTS (SELECT * FROM sys.schemas WHERE name = '{0}') EXEC('CREATE SCHEMA {0}')", new object[] { "global" }));
		}
	}
}
