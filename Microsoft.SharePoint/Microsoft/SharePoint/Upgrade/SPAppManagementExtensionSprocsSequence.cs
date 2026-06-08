using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200333B RID: 13115
	[BackwardsCompatibleSchemaVersion("4.0.0.0")]
	[Guid("001DD9B0-0BB5-4924-888F-B3192E549C29")]
	[Phase(102)]
	[ActionBaseType(typeof(SPAppManagementExtensionSprocsAction))]
	[TargetUpgradableObject(typeof(SPContentDatabase))]
	[ContentDatabaseExtension(typeof(SPAppManagementExtension))]
	[TargetSchemaVersion("16.0.5.0")]
	internal sealed class SPAppManagementExtensionSprocsSequence : SPWssDatabaseSprocsSequence
	{
		// Token: 0x17009EF2 RID: 40690
		// (get) Token: 0x0601EC82 RID: 126082 RVA: 0x00A99515 File Offset: 0x00A97715
		protected override string SqlFilePath
		{
			get
			{
				return SPUtility.GetCurrentGenericSetupPath("template\\sql\\appmngext.sql");
			}
		}

		// Token: 0x17009EF3 RID: 40691
		// (get) Token: 0x0601EC83 RID: 126083 RVA: 0x00A99521 File Offset: 0x00A97721
		protected override string SchemaName
		{
			get
			{
				return "am";
			}
		}

		// Token: 0x0601EC84 RID: 126084 RVA: 0x00A99528 File Offset: 0x00A97728
		public static Type GetContentDatabaseExtensionType()
		{
			return typeof(SPAppManagementExtension);
		}

		// Token: 0x17009EF4 RID: 40692
		// (get) Token: 0x0601EC85 RID: 126085 RVA: 0x00A99534 File Offset: 0x00A97734
		internal override string[] NonModifiableFunctions
		{
			get
			{
				if (this.m_nonModifiableFunctions == null)
				{
					this.m_nonModifiableFunctions = new string[0];
				}
				return this.m_nonModifiableFunctions;
			}
		}

		// Token: 0x17009EF5 RID: 40693
		// (get) Token: 0x0601EC86 RID: 126086 RVA: 0x00A99550 File Offset: 0x00A97750
		protected override Guid StoredProcedureChecksumId1
		{
			get
			{
				return SPAppManagementExtensionSprocsSequence.storedProcedureCheckSumId1;
			}
		}

		// Token: 0x17009EF6 RID: 40694
		// (get) Token: 0x0601EC87 RID: 126087 RVA: 0x00A99557 File Offset: 0x00A97757
		protected override Guid StoredProcedureChecksumId2
		{
			get
			{
				return SPAppManagementExtensionSprocsSequence.storedProcedureCheckSumId2;
			}
		}

		// Token: 0x040193E3 RID: 103395
		private string[] m_nonModifiableFunctions;

		// Token: 0x040193E4 RID: 103396
		private static Guid storedProcedureCheckSumId1 = new Guid("2A531174-72D9-4925-B329-173555F6F3E2");

		// Token: 0x040193E5 RID: 103397
		private static Guid storedProcedureCheckSumId2 = new Guid("2A531174-72D9-4925-B329-173555F6F3E3");
	}
}
