using System;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPAppManagementExtensionSprocsAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[ContentDatabaseExtension(typeof(SPAppManagementExtension))]
[Guid("001DD9B0-0BB5-4924-888F-B3192E549C29")]
[Phase(102)]
[TargetSchemaVersion("16.0.5.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
internal sealed class SPAppManagementExtensionSprocsSequence : SPWssDatabaseSprocsSequence
{
	private string[] m_nonModifiableFunctions;

	private static Guid storedProcedureCheckSumId1 = new Guid("2A531174-72D9-4925-B329-173555F6F3E2");

	private static Guid storedProcedureCheckSumId2 = new Guid("2A531174-72D9-4925-B329-173555F6F3E3");

	protected override string SqlFilePath => Microsoft.SharePoint.Utilities.SPUtility.GetCurrentGenericSetupPath("template\\sql\\appmngext.sql");

	protected override string SchemaName => "am";

	internal override string[] NonModifiableFunctions
	{
		get
		{
			if (m_nonModifiableFunctions == null)
			{
				m_nonModifiableFunctions = new string[0];
			}
			return m_nonModifiableFunctions;
		}
	}

	protected override Guid StoredProcedureChecksumId1 => storedProcedureCheckSumId1;

	protected override Guid StoredProcedureChecksumId2 => storedProcedureCheckSumId2;

	public static Type GetContentDatabaseExtensionType()
	{
		return typeof(SPAppManagementExtension);
	}
}
