using System;
using System.IO;
using Microsoft.Office.Access.Services.OM;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Database;

internal static class ServerUpgradeVersionManager
{
	internal const string c_ProvisionScriptFileName = "ProvisionApplication.sql";

	internal const string c_ProvisionSqlSecurityScriptFileName = "ProvisionApplicationDBProviderSqlSecurity.sql";

	internal const string c_ProvisionSqlServerScriptFileName = "ProvisionSqlServerApplication.sql";

	internal const string c_UpgradeScriptsFileName = "UpgradeScripts.sql";

	internal static Version TargetSystemSchemaVersion => GetTargetSystemSchemaVersion();

	internal static Version TargetProtocolVersion => GetTargetProtocolVersion();

	internal static SqlString LoadProvisioningResource(Version systemSchemaVersion, string versionFreeResourceName)
	{
		string systemSchemaResourceName = GetSystemSchemaResourceName(systemSchemaVersion, versionFreeResourceName);
		try
		{
			return SqlString.ReadSqlScript(systemSchemaResourceName);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3409505u, ULSCat.msoulscat_ACCSRV_Database, ULSTraceLevel.Unexpected, "ServerUpgradeVersionManager.LoadProvisioningResource: Exception thrown while loading the provisioning script '{0}'. {{{1}}}.", systemSchemaResourceName, ex);
			if (ex is FileNotFoundException || ex is FileLoadException || ex is ArgumentNullException || ex is ArgumentException || ex is BadImageFormatException)
			{
				throw new VersioningException(AccessServerMessageId.ServerNotCompatibleWithClient);
			}
			throw;
		}
	}

	internal static string GetSystemSchemaResourceName(Version systemSchemaVersion, string versionFreeResourceName)
	{
		return systemSchemaVersion.ToString() + "." + versionFreeResourceName;
	}

	private static Version GetTargetSystemSchemaVersion()
	{
		return ApplicationHost.SessionHostInstance.GetServiceConfiguration().BestSystemSchemaVersion ?? ServerVersion.ServerSystemSchemaVersion;
	}

	private static Version GetTargetProtocolVersion()
	{
		return ApplicationHost.SessionHostInstance.GetServiceConfiguration().BestProtocolVersion ?? ServerVersion.ServerProtocolVersion;
	}
}
