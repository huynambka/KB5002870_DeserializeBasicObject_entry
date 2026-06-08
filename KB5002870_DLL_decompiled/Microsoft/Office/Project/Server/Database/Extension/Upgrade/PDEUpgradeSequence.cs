using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using Microsoft.Office.Project.Server.Administration;
using Microsoft.Office.Project.Server.Database.Upgrade;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.Database.Extension.Upgrade;

[ActionBaseType(typeof(PDEUpgraderAction))]
[BackwardsCompatibleSchemaVersion("4.0.0.0")]
[Guid("A3DF1728-45F9-4E78-8177-FB5A83CD3225")]
[TargetSchemaVersion("17.0.314.0")]
[TargetUpgradableObject(typeof(SPContentDatabase))]
public sealed class PDEUpgradeSequence : SPContentDatabaseExtensionUpgradeSequence, IBuildVersioned
{
	protected override Type ExtensionType => typeof(ProjectDatabaseExtension);

	public System.Version BuildVersion
	{
		get
		{
			return ((SPDatabaseSequence)this).GetVersion(ProjectDatabaseExtensionConstants.BuildVersionGuid, MinSupportedBuildVersion);
		}
		set
		{
			((SPDatabaseSequence)this).SetVersion(ProjectDatabaseExtensionConstants.BuildVersionGuid, value);
		}
	}

	public System.Version TargetBuildVersion => new System.Version(FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).FileVersion);

	public System.Version MinSupportedBuildVersion => ProjectDatabaseExtensionConstants.MininumSupportedBuildVersion;

	public bool ShouldSkipUpgraders { get; set; }

	public override bool IsApplicable
	{
		get
		{
			bool flag = ((SPSequence)this).IsApplicable;
			SPDatabase database = ((SPDatabaseSequence)this).Database;
			SPContentDatabase val = (SPContentDatabase)(object)((database is SPContentDatabase) ? database : null);
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				ULS.SendTraceTag(39678816u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Medium, "The current db {0} is not an instance of SPContentDatabase. Hence PDEUpgradeSequence returned parent's IsApplicable : {1}", ((SPPersistedObject)((SPDatabaseSequence)this).Database).Name, flag);
				return flag;
			}
			if (!isUnAttachedUpgradeSession())
			{
				try
				{
					flag = !val.WebApplication.IsAdministrationWebApplication;
					ULS.SendTraceTag(39678817u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Medium, "PDEUpgradeSequence overriding IsApplicable from {0} to {1} for database : {2}", ((SPSequence)this).IsApplicable, flag, ((SPPersistedObject)val).Name);
				}
				catch (Exception ex)
				{
					((SPDelegate)this).Log.ErrorTag(39678818u, "Exception while checking applicability of PDEUpgradeSequence on database {0}. Error : {1}", new object[2]
					{
						((SPPersistedObject)val).Name,
						ex
					});
				}
			}
			else
			{
				ULS.SendTraceTag(39678819u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Medium, "The current db {0} is unattached. PDEUpgradeSequence returned parent's IsApplicable : {1}", ((SPPersistedObject)val).Name, flag);
			}
			return flag;
		}
	}

	public static System.Version GetRestoredDatabaseVersion()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			ProjectDatabaseSqlScript backCompatProvisioningScript = ProjectDatabaseSqlScript.GetBackCompatProvisioningScript(DatabaseType.Content);
			string text = backCompatProvisioningScript.Lines.First();
			XElement xElement = XElement.Parse(text.Trim('-', ' '));
			return new System.Version(xElement.Value);
		}
		catch (Exception ex)
		{
			throw new SPUpgradeException("Failed to extract the schema version from the backcompat sql script", ex);
		}
	}

	public override void PostUpgrade()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ProjectDatabaseExtensionUpgradeSequence - PostUpgrade");
		try
		{
			PSDatabasePostUpgrade.PostUpgrade(((SPDatabaseSequence)this).Database);
			((SPContentDatabaseExtensionUpgradeSequence)this).PostUpgrade();
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private bool isUnAttachedUpgradeSession()
	{
		SPDatabase database = ((SPDatabaseSequence)this).Database;
		SPContentDatabase val = (SPContentDatabase)(object)((database is SPContentDatabase) ? database : null);
		bool flag = false;
		try
		{
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				flag = !val.IsAttachedToFarm;
				ULS.SendTraceTag(39678848u, ULSCat.msoulscat_PS_ProjectServerUpgrade, ULSTraceLevel.Medium, "PDEUpgradeSequence returned isUnAttachedUpgradeSession {0} for db {1}", flag, ((SPPersistedObject)val).Name);
			}
		}
		catch (Exception ex)
		{
			((SPDelegate)this).Log.ErrorTag(39678849u, "Exception while checking the isUnattachedProperty on database {0}. Error : {1}", new object[2]
			{
				((SPPersistedObject)val).Name,
				ex
			});
		}
		return flag;
	}
}
