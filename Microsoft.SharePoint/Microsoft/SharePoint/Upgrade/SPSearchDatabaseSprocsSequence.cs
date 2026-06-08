using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200334B RID: 13131
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[Guid("79288d52-5c5d-48a7-9fdd-a10131b9e3bf")]
	[Phase(0)]
	[ActionBaseType(typeof(SPSearchDatabaseActionSprocs))]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	[ContentDatabaseExtension(typeof(SPSearchDatabaseExtension))]
	[TargetSchemaVersion("16.0.0.30")]
	internal sealed class SPSearchDatabaseSprocsSequence : SPWssDatabaseSprocsSequence
	{
		// Token: 0x17009F25 RID: 40741
		// (get) Token: 0x0601ECF0 RID: 126192 RVA: 0x00A9B8ED File Offset: 0x00A99AED
		protected override string SqlFilePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("template\\sql\\spsearch.sql");
			}
		}

		// Token: 0x17009F26 RID: 40742
		// (get) Token: 0x0601ECF1 RID: 126193 RVA: 0x00A9B8F9 File Offset: 0x00A99AF9
		protected override string SchemaName
		{
			get
			{
				return "spsearch";
			}
		}

		// Token: 0x0601ECF2 RID: 126194 RVA: 0x00A9B900 File Offset: 0x00A99B00
		public static Type GetContentDatabaseExtensionType()
		{
			return typeof(SPSearchDatabaseExtension);
		}
	}
}
