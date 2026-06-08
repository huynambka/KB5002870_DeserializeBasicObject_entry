using System;
using System.Diagnostics;
using System.Linq;
using Microsoft.Office.Access.Services.Design;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal class ApplicationDatabaseUpgrader2
{
	private SystemSchemaUpgrader m_systemSchemaUpgrader;

	private ProtocolUpgrader m_protocolUpgrader;

	internal ApplicationDatabaseUpgrader2()
	{
		m_systemSchemaUpgrader = new SystemSchemaUpgrader();
		m_protocolUpgrader = new ProtocolUpgrader();
	}

	public bool UpgradeIfNecessary(IDatabaseConfiguration dbConfig, Version systemSchemaVersion, Version protocolVersion)
	{
		bool flag = m_systemSchemaUpgrader.NeedUpgrade(systemSchemaVersion);
		bool flag2 = m_protocolUpgrader.NeedUpgrade(protocolVersion);
		if (flag || flag2)
		{
			using (new DesignLock(dbConfig))
			{
				if (flag)
				{
					flag = m_systemSchemaUpgrader.Upgrade(systemSchemaVersion, dbConfig);
				}
				if (flag2)
				{
					flag2 = m_protocolUpgrader.Upgrade(protocolVersion, dbConfig);
				}
				if (flag)
				{
					SystemSchemaUpgradeActions2.RecompileAllDataMacros(dbConfig);
				}
			}
		}
		if (!flag)
		{
			return flag2;
		}
		return true;
	}

	[Conditional("DEBUG")]
	private static void CheckBestVersionsHaveUpgraders()
	{
		if (SystemSchemaUpgradeActions.List.Last().Version != ServerVersion.ServerSystemSchemaVersion || ProtocolUpgradeActions.List.Last().Version != ServerVersion.ServerProtocolVersion)
		{
			ULS.SendExceptionExTag(6350153u, ULSCat.msoulscat_ACCSRV_Database, new VersioningException(), null, "Latest version number out of sync with upgrader list. Please ensure that the version numbers in the following files match: %accsrv%\\core\\database\\SystemSchemaUpgradeActions.cs with %accsrv%\\core\\dll\\Constants.h, and %accsrv%\\core\\database\\ProtocolUpgradeActions.cs with %otools%\\inc\\axl\\ProtocolVersion.h.");
		}
	}
}
