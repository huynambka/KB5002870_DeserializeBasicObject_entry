using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPSequence : SPDelegate, IUpgrader, IHierarchyBuilder, IVersionCompatibleUpgrader
{
	internal IBuildVersioned IBuildVersioned;

	internal ISchemaVersioned ISchemaVersioned;

	internal ICompatibleSchemaVersioned ICompatibleSchemaVersioned;

	private Guid m_Id = Guid.Empty;

	private int m_upgradableBuildBypassInternal = -1;

	private int m_upgradableBuildBypass = -1;

	protected object UpgradableObject => base.Object;

	private string ObjectTitle => SPUpgradeSession.ObjectTitle(base.Object);

	protected SPHierarchyManager HierarchyManager => base.Session.HierarchyManager;

	protected internal Guid Id
	{
		get
		{
			if (m_Id.Equals(Guid.Empty))
			{
				if (ISchemaVersioned != null && base.Type.GetCustomAttributes(typeof(GuidAttribute), inherit: false).Length == 0)
				{
					throw new SPUpgradeException("Missing GuidAttribute on ISchemaVersioned sequence");
				}
				m_Id = base.Type.GUID;
			}
			return m_Id;
		}
	}

	public override bool IsApplicable => true;

	[Obsolete("use IsApplicable instead")]
	public virtual bool Applicable => true;

	public virtual bool ContinueOnFailure => false;

	public virtual bool PlaceHolderSequence => false;

	internal virtual bool LocalOnly => false;

	private bool UpgradableBuildBypassInternal
	{
		get
		{
			if (m_upgradableBuildBypassInternal == -1)
			{
				m_upgradableBuildBypassInternal = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "MS_InternalUse_Only_UpgradeableVersion", 0);
				base.Log.DebugTag(2459078u, "UpgradableBuildBypassInternal = " + m_upgradableBuildBypassInternal.ToString(CultureInfo.InvariantCulture));
			}
			return m_upgradableBuildBypassInternal != 0;
		}
	}

	private bool UpgradableBuildBypass
	{
		get
		{
			if (m_upgradableBuildBypass == -1)
			{
				m_upgradableBuildBypass = SPUtilityInternal.GetLocalMachineRegistryValue(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "TAPUpgradableBuildBypass", 0);
				base.Log.DebugTag(2459079u, "UpgradableBuildBypass = " + m_upgradableBuildBypass.ToString(CultureInfo.InvariantCulture));
			}
			return m_upgradableBuildBypass != 0;
		}
	}

	public virtual TriState IsBackwardsCompatible
	{
		get
		{
			if (ISchemaVersioned != null && ISchemaVersioned.TargetSchemaVersion != null)
			{
				Version version = ((ICompatibleSchemaVersioned == null) ? ISchemaVersioned.TargetSchemaVersion : ICompatibleSchemaVersioned.BackwardsCompatibleSchemaVersion);
				Version version2 = ISchemaVersioned.SchemaVersion;
				if (version2 == null)
				{
					version2 = SPConstant.MinSupportedSchemaVersion;
					if (base.Log.ShouldLog(LogLevel.Info))
					{
						base.Log.InfoTag(2459080u, string.Format(CultureInfo.InvariantCulture, "[{0}] Using MinSupportedSchemaVersion fallback {1} because current schema version is null.", new object[2] { ObjectTitle, version2 }));
					}
				}
				if (version2 > ISchemaVersioned.TargetSchemaVersion)
				{
					if (base.Log.ShouldLog(LogLevel.Warning))
					{
						base.Log.WarningTag(2459081u, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = NA, CurrentVersion = {1}, BackwardsCompatibleSchemaVersion = {2}, TargetSchemaVersion = {3}.", ObjectTitle, version2, version, ISchemaVersioned.TargetSchemaVersion));
					}
					return TriState.NA;
				}
				if (version2 >= version)
				{
					if (base.Log.ShouldLog(LogLevel.Verbose))
					{
						base.Log.VerboseTag(2459082u, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = True, CurrentVersion = {1}, BackwardsCompatibleSchemaVersion = {2}, TargetSchemaVersion = {3}.", ObjectTitle, version2, version, ISchemaVersioned.TargetSchemaVersion));
					}
					return TriState.True;
				}
				if (base.Log.ShouldLog(LogLevel.Info))
				{
					base.Log.InfoTag(2459083u, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = False, CurrentVersion = {1}, BackwardsCompatibleSchemaVersion = {2}, TargetSchemaVersion = {3}.", ObjectTitle, version2, version, ISchemaVersioned.TargetSchemaVersion));
				}
				return TriState.False;
			}
			if (base.Log.ShouldLog(LogLevel.Verbose))
			{
				base.Log.VerboseTag(2459084u, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = True because it is not ISchemaVersioned.", new object[1] { ObjectTitle }));
			}
			return TriState.True;
		}
	}

	public virtual bool CanUpgrade
	{
		get
		{
			Version version = null;
			Version version2 = null;
			Version version3 = null;
			if (IBuildVersioned != null && IBuildVersioned.BuildVersion == null)
			{
				base.Log.DebugTag(2459085u, "Missing BuildVersion.");
				if (GetType().Assembly != Assembly.GetExecutingAssembly())
				{
					base.Log.WarningTag(2459086u, "Override this.CanUpgrade method and specify an initial BuildVersion.");
				}
				base.Log.DebugTag(2459087u, string.Format(CultureInfo.InvariantCulture, "Defaulting to BuildVersion = {0}.", new object[1] { SPConstant.MinSupportedBuildVersion }));
				IBuildVersioned.BuildVersion = SPConstant.MinSupportedBuildVersion;
			}
			if (ISchemaVersioned != null && ISchemaVersioned.SchemaVersion == null)
			{
				base.Log.DebugTag(2459088u, "Missing SchemaVersion.");
				base.Log.DebugTag(2459089u, string.Format(CultureInfo.InvariantCulture, "Defaulting to SchemaVersion = {0}.", new object[1] { SPConstant.MinSupportedSchemaVersion }));
				ISchemaVersioned.SchemaVersion = SPConstant.MinSupportedSchemaVersion;
			}
			if (IBuildVersioned != null)
			{
				version = IBuildVersioned.BuildVersion;
			}
			if (ISchemaVersioned != null)
			{
				version2 = ISchemaVersioned.SchemaVersion;
				version3 = ISchemaVersioned.TargetSchemaVersion;
			}
			if (version != null && !UpgradableBuildBypassInternal)
			{
				Version minSupportedBuildVersion = IBuildVersioned.MinSupportedBuildVersion;
				if (version < minSupportedBuildVersion)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Sequence [{2}] cannot upgrade an object [{3}] whose build version [{0}] is too old. Upgrade requires [{1}] or higher.", version, minSupportedBuildVersion, this, UpgradableObject);
					base.Log.ErrorTag(2459090u, text);
					SPPersistedUpgradableObject sPPersistedUpgradableObject = UpgradableObject as SPPersistedUpgradableObject;
					if (sPPersistedUpgradableObject != null)
					{
						sPPersistedUpgradableObject.UpgradeDeniedMessage = text;
					}
					return false;
				}
				if (version >= SPConstant.WSSCurrentStartBuildVersion)
				{
					minSupportedBuildVersion = (UpgradableBuildBypass ? SPConstant.SharePoint14Beta2BuildVersion : SPConstant.MinSupportedBetaVersion);
					if (IBuildVersioned.TargetBuildVersion < minSupportedBuildVersion)
					{
						minSupportedBuildVersion = IBuildVersioned.TargetBuildVersion;
					}
					if (version < minSupportedBuildVersion)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Sequence [{2}] cannot upgrade an object [{3}] whose build version [{0}] is too old. Upgrade requires [{1}] or higher.", version, SPConstant.MinSupportedBetaVersion, this, UpgradableObject);
						base.Log.ErrorTag(2459091u, text);
						SPPersistedUpgradableObject sPPersistedUpgradableObject2 = UpgradableObject as SPPersistedUpgradableObject;
						if (sPPersistedUpgradableObject2 != null)
						{
							sPPersistedUpgradableObject2.UpgradeDeniedMessage = text;
						}
						return false;
					}
				}
			}
			if ((version != null && version > IBuildVersioned.TargetBuildVersion && ISchemaVersioned == null) || (version2 != null && version3 != null && version2 > ISchemaVersioned.TargetSchemaVersion))
			{
				SPDatabase sPDatabase = UpgradableObject as SPDatabase;
				if (sPDatabase != null)
				{
					string initialCatalog = sPDatabase.ConnectionString.InitialCatalog;
					string dataSource = sPDatabase.ConnectionString.DataSource;
					ULSEvent.eventWSSUncleanDatabase.Send(initialCatalog, dataSource);
				}
				base.Log.ErrorTag(2459092u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Upgrade object too new.  Current versions: (build version = {0}, schema version = {1}). Target versions: (build version = {2}, schema version = {3}).", (version == null) ? "null" : version.ToString(), (version2 == null) ? "null" : version2.ToString(), (version == null) ? "null" : IBuildVersioned.TargetBuildVersion.ToString(), (version2 == null) ? "null" : ISchemaVersioned.TargetSchemaVersion.ToString()));
				return false;
			}
			return true;
		}
	}

	public virtual bool NeedsUpgrade
	{
		get
		{
			if (IBuildVersioned != null)
			{
				if (IBuildVersioned.BuildVersion < IBuildVersioned.TargetBuildVersion)
				{
					if (base.Log.ShouldLog(LogLevel.Debug))
					{
						base.Log.DebugTag(2459093u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): [{0}] NeedsUpgrade = true, BuildVersion = {1}, TargetBuildVersion = {2}.", new object[3] { ObjectTitle, IBuildVersioned.BuildVersion, IBuildVersioned.TargetBuildVersion }));
					}
					return true;
				}
			}
			else if (base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(21304147u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): IBuildVersioned is null for {0}.", new object[1] { ObjectTitle }));
			}
			if (ISchemaVersioned != null && ISchemaVersioned.TargetSchemaVersion != null)
			{
				if (ISchemaVersioned.SchemaVersion != null)
				{
					if (ISchemaVersioned.SchemaVersion < ISchemaVersioned.TargetSchemaVersion)
					{
						if (base.Log.ShouldLog(LogLevel.Debug))
						{
							base.Log.DebugTag(2459094u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): [{0}] NeedsUpgrade = true, SchemaVersion = {1}, TargetSchemaVersion = {2}.", new object[3] { ObjectTitle, ISchemaVersioned.SchemaVersion, ISchemaVersioned.TargetSchemaVersion }));
						}
						return true;
					}
				}
				else if (base.Log.ShouldLog(LogLevel.Debug))
				{
					base.Log.DebugTag(7869347u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): [{0}] NeedsUpgrade = false, SchemaVersion = NULL, TargetSchemaVersion = {1}.", new object[2] { ObjectTitle, ISchemaVersioned.TargetSchemaVersion }));
				}
			}
			if (base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(21304148u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): NeedsUpgrade = false for [{0}]'s upgrader [{1}]", new object[2]
				{
					ObjectTitle,
					GetType()
				}));
			}
			return false;
		}
		set
		{
			if (!value)
			{
				if (IBuildVersioned != null)
				{
					IBuildVersioned.BuildVersion = IBuildVersioned.TargetBuildVersion;
					base.Log.InfoTag(2459095u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): [{0}] NeedsUpgrade is setting to false by setting BuildVersion = {1}.", new object[2] { ObjectTitle, IBuildVersioned.TargetBuildVersion }));
				}
				if (ISchemaVersioned != null && ISchemaVersioned.TargetSchemaVersion != null)
				{
					ISchemaVersioned.SchemaVersion = ISchemaVersioned.TargetSchemaVersion;
					base.Log.InfoTag(2459096u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): [{0}] NeedsUpgrade is setting to false by setting SchemaVersion = {1}.", new object[2] { ObjectTitle, ISchemaVersioned.TargetSchemaVersion }));
				}
			}
			else if (base.Log.ShouldLog(LogLevel.Debug))
			{
				base.Log.DebugTag(21304149u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): [{0}] Setting NeedsUpgrade = true? Nothing to do.", new object[1] { ObjectTitle }));
			}
		}
	}

	public override void Initialize(object o)
	{
		base.Initialize(o);
		IBuildVersioned = this as IBuildVersioned;
		ISchemaVersioned = this as ISchemaVersioned;
		ICompatibleSchemaVersioned = this as ICompatibleSchemaVersioned;
	}

	public virtual void AddNextLevelObjects()
	{
		SetPostUpgradeDependencies();
	}

	public virtual void SetPreUpgradeDependencies()
	{
	}

	public virtual void SetPostUpgradeDependencies()
	{
	}

	public virtual void PreUpgrade()
	{
	}

	public virtual void Upgrade()
	{
	}

	public virtual void PostUpgrade()
	{
	}

	public virtual void FinalizeUpgrade()
	{
	}

	public string GetProperty(string name)
	{
		return base.Session.GetDelegateProperty(Id, name);
	}
}
