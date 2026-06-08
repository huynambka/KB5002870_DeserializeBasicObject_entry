using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.GlobalEnums;
using Microsoft.Office.Server.Upgrade;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Taxonomy.Upgrade;

[ActionBaseType(typeof(TaxonomyDatabaseAction))]
[BackwardsCompatibleSchemaVersion("15.0.25.0")]
[Guid("5D1C5410-68A3-4537-AB9D-84FFC1ED1008")]
[Phase(0)]
[TargetSchemaVersion("16.0.10.0")]
[TargetUpgradableObject(typeof(MetadataWebServiceDatabase))]
internal sealed class TaxonomyDatabaseSequence : SPDatabaseSequence, IBuildVersioned
{
	internal const string TargetSchemaVersionString = "16.0.10.0";

	private static readonly Version LastVersionWithLegacyBehavior = new Version(15, 0, 27, 0);

	private static Version currentBuildVersion;

	private SqlSession SqlSession => SqlSession.GetSession(((SPDatabaseSequence)this).DatabaseConnectionString, SPFeatureId.SPDatabase_Taxonomy);

	internal MetadataWebServiceDatabase UpgradingMetadataDatabase => (MetadataWebServiceDatabase)((SPSequence)this).UpgradableObject;

	protected override string DatabaseConnectionString => ((SPDatabase)UpgradingMetadataDatabase).DatabaseConnectionString;

	public static Version ExecutingAssemblyVersion
	{
		get
		{
			if (null == currentBuildVersion)
			{
				currentBuildVersion = new Version(FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion);
			}
			return currentBuildVersion;
		}
	}

	public Version BuildVersion
	{
		get
		{
			return ((SPDatabaseSequence)this).GetVersion(Guid.Empty, (Version)null);
		}
		set
		{
			((SPDatabaseSequence)this).SetVersion(Guid.Empty, value);
		}
	}

	public Version MinSupportedBuildVersion => Constant.Moss2007RtmVersion;

	public Version TargetBuildVersion => ExecutingAssemblyVersion;

	public override void PreUpgrade()
	{
		((SPActionSequence)this).PreUpgrade();
		ULS.SendTraceTag(6842331u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Start upgrading MetadataWebServiceDatabase ...");
	}

	public override void Upgrade()
	{
		Version schemaVersion = ((SPDatabaseSequence)this).SchemaVersion;
		((SPDatabaseSequence)this).Upgrade();
		if (schemaVersion < LastVersionWithLegacyBehavior)
		{
			((SPDelegate)this).Log.DebugTag(6842332u, "Executing script to update the stored procs");
			SqlSession.ExecuteScript(Path.Combine(MetadataDatabaseUpgradeSqlScripts.SqlScriptPath, "taxupdateprocs.sql"));
			ULS.SendTraceTag(6842333u, ULSCat.msoulscat_OSRV_Taxonomy, ULSTraceLevel.High, "Finish upgrading MetadataWebServiceDatabase.");
		}
	}

	public override void PostUpgrade()
	{
		((SPActionSequence)this).PostUpgrade();
	}
}
