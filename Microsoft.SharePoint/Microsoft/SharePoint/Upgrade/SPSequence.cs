using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003060 RID: 12384
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPSequence : SPDelegate, IUpgrader, IHierarchyBuilder, IVersionCompatibleUpgrader
	{
		// Token: 0x17009A2A RID: 39466
		// (get) Token: 0x0601DF56 RID: 122710 RVA: 0x00A572FD File Offset: 0x00A554FD
		protected object UpgradableObject
		{
			get
			{
				return base.Object;
			}
		}

		// Token: 0x17009A2B RID: 39467
		// (get) Token: 0x0601DF57 RID: 122711 RVA: 0x00A57305 File Offset: 0x00A55505
		private string ObjectTitle
		{
			get
			{
				return SPUpgradeSession.ObjectTitle(base.Object);
			}
		}

		// Token: 0x17009A2C RID: 39468
		// (get) Token: 0x0601DF58 RID: 122712 RVA: 0x00A57312 File Offset: 0x00A55512
		protected SPHierarchyManager HierarchyManager
		{
			get
			{
				return base.Session.HierarchyManager;
			}
		}

		// Token: 0x17009A2D RID: 39469
		// (get) Token: 0x0601DF59 RID: 122713 RVA: 0x00A57320 File Offset: 0x00A55520
		protected internal Guid Id
		{
			get
			{
				if (this.m_Id.Equals(Guid.Empty))
				{
					if (this.ISchemaVersioned != null && base.Type.GetCustomAttributes(typeof(GuidAttribute), false).Length == 0)
					{
						throw new SPUpgradeException("Missing GuidAttribute on ISchemaVersioned sequence");
					}
					this.m_Id = base.Type.GUID;
				}
				return this.m_Id;
			}
		}

		// Token: 0x17009A2E RID: 39470
		// (get) Token: 0x0601DF5A RID: 122714 RVA: 0x00A57383 File Offset: 0x00A55583
		public override bool IsApplicable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009A2F RID: 39471
		// (get) Token: 0x0601DF5B RID: 122715 RVA: 0x00A57386 File Offset: 0x00A55586
		[Obsolete("use IsApplicable instead")]
		public virtual bool Applicable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17009A30 RID: 39472
		// (get) Token: 0x0601DF5C RID: 122716 RVA: 0x00A57389 File Offset: 0x00A55589
		public virtual bool ContinueOnFailure
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009A31 RID: 39473
		// (get) Token: 0x0601DF5D RID: 122717 RVA: 0x00A5738C File Offset: 0x00A5558C
		public virtual bool PlaceHolderSequence
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009A32 RID: 39474
		// (get) Token: 0x0601DF5E RID: 122718 RVA: 0x00A5738F File Offset: 0x00A5558F
		internal virtual bool LocalOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17009A33 RID: 39475
		// (get) Token: 0x0601DF5F RID: 122719 RVA: 0x00A57394 File Offset: 0x00A55594
		private bool UpgradableBuildBypassInternal
		{
			get
			{
				if (this.m_upgradableBuildBypassInternal == -1)
				{
					this.m_upgradableBuildBypassInternal = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "MS_InternalUse_Only_UpgradeableVersion", 0);
					base.Log.DebugTag(2459078U, "UpgradableBuildBypassInternal = " + this.m_upgradableBuildBypassInternal.ToString(CultureInfo.InvariantCulture));
				}
				return this.m_upgradableBuildBypassInternal != 0;
			}
		}

		// Token: 0x17009A34 RID: 39476
		// (get) Token: 0x0601DF60 RID: 122720 RVA: 0x00A57400 File Offset: 0x00A55600
		private bool UpgradableBuildBypass
		{
			get
			{
				if (this.m_upgradableBuildBypass == -1)
				{
					this.m_upgradableBuildBypass = SPUtilityInternal.GetLocalMachineRegistryValue<int>(SPUtilityInternal.VKEY_FPSEVer + "\\WSS", "TAPUpgradableBuildBypass", 0);
					base.Log.DebugTag(2459079U, "UpgradableBuildBypass = " + this.m_upgradableBuildBypass.ToString(CultureInfo.InvariantCulture));
				}
				return this.m_upgradableBuildBypass != 0;
			}
		}

		// Token: 0x17009A35 RID: 39477
		// (get) Token: 0x0601DF61 RID: 122721 RVA: 0x00A5746C File Offset: 0x00A5566C
		public virtual TriState IsBackwardsCompatible
		{
			get
			{
				if (this.ISchemaVersioned == null || !(this.ISchemaVersioned.TargetSchemaVersion != null))
				{
					if (base.Log.ShouldLog(LogLevel.Verbose))
					{
						base.Log.VerboseTag(2459084U, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = True because it is not ISchemaVersioned.", new object[] { this.ObjectTitle }));
					}
					return TriState.True;
				}
				Version version;
				if (this.ICompatibleSchemaVersioned != null)
				{
					version = this.ICompatibleSchemaVersioned.BackwardsCompatibleSchemaVersion;
				}
				else
				{
					version = this.ISchemaVersioned.TargetSchemaVersion;
				}
				Version version2 = this.ISchemaVersioned.SchemaVersion;
				if (version2 == null)
				{
					version2 = SPConstant.MinSupportedSchemaVersion;
					if (base.Log.ShouldLog(LogLevel.Info))
					{
						base.Log.InfoTag(2459080U, string.Format(CultureInfo.InvariantCulture, "[{0}] Using MinSupportedSchemaVersion fallback {1} because current schema version is null.", new object[] { this.ObjectTitle, version2 }));
					}
				}
				if (version2 > this.ISchemaVersioned.TargetSchemaVersion)
				{
					if (base.Log.ShouldLog(LogLevel.Warning))
					{
						base.Log.WarningTag(2459081U, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = NA, CurrentVersion = {1}, BackwardsCompatibleSchemaVersion = {2}, TargetSchemaVersion = {3}.", new object[]
						{
							this.ObjectTitle,
							version2,
							version,
							this.ISchemaVersioned.TargetSchemaVersion
						}));
					}
					return TriState.NA;
				}
				if (version2 >= version)
				{
					if (base.Log.ShouldLog(LogLevel.Verbose))
					{
						base.Log.VerboseTag(2459082U, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = True, CurrentVersion = {1}, BackwardsCompatibleSchemaVersion = {2}, TargetSchemaVersion = {3}.", new object[]
						{
							this.ObjectTitle,
							version2,
							version,
							this.ISchemaVersioned.TargetSchemaVersion
						}));
					}
					return TriState.True;
				}
				if (base.Log.ShouldLog(LogLevel.Info))
				{
					base.Log.InfoTag(2459083U, string.Format(CultureInfo.InvariantCulture, "[{0}] IsBackwardsCompatible = False, CurrentVersion = {1}, BackwardsCompatibleSchemaVersion = {2}, TargetSchemaVersion = {3}.", new object[]
					{
						this.ObjectTitle,
						version2,
						version,
						this.ISchemaVersioned.TargetSchemaVersion
					}));
				}
				return TriState.False;
			}
		}

		// Token: 0x17009A36 RID: 39478
		// (get) Token: 0x0601DF62 RID: 122722 RVA: 0x00A57688 File Offset: 0x00A55888
		public virtual bool CanUpgrade
		{
			get
			{
				Version version = null;
				Version version2 = null;
				Version version3 = null;
				if (this.IBuildVersioned != null && this.IBuildVersioned.BuildVersion == null)
				{
					base.Log.DebugTag(2459085U, "Missing BuildVersion.");
					if (base.GetType().Assembly != Assembly.GetExecutingAssembly())
					{
						base.Log.WarningTag(2459086U, "Override this.CanUpgrade method and specify an initial BuildVersion.");
					}
					base.Log.DebugTag(2459087U, string.Format(CultureInfo.InvariantCulture, "Defaulting to BuildVersion = {0}.", new object[] { SPConstant.MinSupportedBuildVersion }));
					this.IBuildVersioned.BuildVersion = SPConstant.MinSupportedBuildVersion;
				}
				if (this.ISchemaVersioned != null && this.ISchemaVersioned.SchemaVersion == null)
				{
					base.Log.DebugTag(2459088U, "Missing SchemaVersion.");
					base.Log.DebugTag(2459089U, string.Format(CultureInfo.InvariantCulture, "Defaulting to SchemaVersion = {0}.", new object[] { SPConstant.MinSupportedSchemaVersion }));
					this.ISchemaVersioned.SchemaVersion = SPConstant.MinSupportedSchemaVersion;
				}
				if (this.IBuildVersioned != null)
				{
					version = this.IBuildVersioned.BuildVersion;
				}
				if (this.ISchemaVersioned != null)
				{
					version2 = this.ISchemaVersioned.SchemaVersion;
					version3 = this.ISchemaVersioned.TargetSchemaVersion;
				}
				if (version != null && !this.UpgradableBuildBypassInternal)
				{
					Version version4 = this.IBuildVersioned.MinSupportedBuildVersion;
					if (version < version4)
					{
						string text = string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Sequence [{2}] cannot upgrade an object [{3}] whose build version [{0}] is too old. Upgrade requires [{1}] or higher.", new object[] { version, version4, this, this.UpgradableObject });
						base.Log.ErrorTag(2459090U, text);
						SPPersistedUpgradableObject sppersistedUpgradableObject = this.UpgradableObject as SPPersistedUpgradableObject;
						if (sppersistedUpgradableObject != null)
						{
							sppersistedUpgradableObject.UpgradeDeniedMessage = text;
						}
						return false;
					}
					if (version >= SPConstant.WSSCurrentStartBuildVersion)
					{
						version4 = (this.UpgradableBuildBypass ? SPConstant.SharePoint14Beta2BuildVersion : SPConstant.MinSupportedBetaVersion);
						if (this.IBuildVersioned.TargetBuildVersion < version4)
						{
							version4 = this.IBuildVersioned.TargetBuildVersion;
						}
						if (version < version4)
						{
							string text = string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Sequence [{2}] cannot upgrade an object [{3}] whose build version [{0}] is too old. Upgrade requires [{1}] or higher.", new object[]
							{
								version,
								SPConstant.MinSupportedBetaVersion,
								this,
								this.UpgradableObject
							});
							base.Log.ErrorTag(2459091U, text);
							SPPersistedUpgradableObject sppersistedUpgradableObject2 = this.UpgradableObject as SPPersistedUpgradableObject;
							if (sppersistedUpgradableObject2 != null)
							{
								sppersistedUpgradableObject2.UpgradeDeniedMessage = text;
							}
							return false;
						}
					}
				}
				if ((version != null && version > this.IBuildVersioned.TargetBuildVersion && this.ISchemaVersioned == null) || (version2 != null && version3 != null && version2 > this.ISchemaVersioned.TargetSchemaVersion))
				{
					SPDatabase spdatabase = this.UpgradableObject as SPDatabase;
					if (spdatabase != null)
					{
						string initialCatalog = spdatabase.ConnectionString.InitialCatalog;
						string dataSource = spdatabase.ConnectionString.DataSource;
						ULSEvent.eventWSSUncleanDatabase.Send(initialCatalog, dataSource);
					}
					base.Log.ErrorTag(2459092U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Upgrade object too new.  Current versions: (build version = {0}, schema version = {1}). Target versions: (build version = {2}, schema version = {3}).", new object[]
					{
						(version == null) ? "null" : version.ToString(),
						(version2 == null) ? "null" : version2.ToString(),
						(version == null) ? "null" : this.IBuildVersioned.TargetBuildVersion.ToString(),
						(version2 == null) ? "null" : this.ISchemaVersioned.TargetSchemaVersion.ToString()
					}));
					return false;
				}
				return true;
			}
		}

		// Token: 0x17009A37 RID: 39479
		// (get) Token: 0x0601DF63 RID: 122723 RVA: 0x00A57A70 File Offset: 0x00A55C70
		// (set) Token: 0x0601DF64 RID: 122724 RVA: 0x00A57C88 File Offset: 0x00A55E88
		public virtual bool NeedsUpgrade
		{
			get
			{
				if (this.IBuildVersioned != null)
				{
					if (this.IBuildVersioned.BuildVersion < this.IBuildVersioned.TargetBuildVersion)
					{
						if (base.Log.ShouldLog(LogLevel.Debug))
						{
							base.Log.DebugTag(2459093U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): [{0}] NeedsUpgrade = true, BuildVersion = {1}, TargetBuildVersion = {2}.", new object[]
							{
								this.ObjectTitle,
								this.IBuildVersioned.BuildVersion,
								this.IBuildVersioned.TargetBuildVersion
							}));
						}
						return true;
					}
				}
				else if (base.Log.ShouldLog(LogLevel.Debug))
				{
					base.Log.DebugTag(21304147U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): IBuildVersioned is null for {0}.", new object[] { this.ObjectTitle }));
				}
				if (this.ISchemaVersioned != null && this.ISchemaVersioned.TargetSchemaVersion != null)
				{
					if (this.ISchemaVersioned.SchemaVersion != null)
					{
						if (this.ISchemaVersioned.SchemaVersion < this.ISchemaVersioned.TargetSchemaVersion)
						{
							if (base.Log.ShouldLog(LogLevel.Debug))
							{
								base.Log.DebugTag(2459094U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): [{0}] NeedsUpgrade = true, SchemaVersion = {1}, TargetSchemaVersion = {2}.", new object[]
								{
									this.ObjectTitle,
									this.ISchemaVersioned.SchemaVersion,
									this.ISchemaVersioned.TargetSchemaVersion
								}));
							}
							return true;
						}
					}
					else if (base.Log.ShouldLog(LogLevel.Debug))
					{
						base.Log.DebugTag(7869347U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): [{0}] NeedsUpgrade = false, SchemaVersion = NULL, TargetSchemaVersion = {1}.", new object[]
						{
							this.ObjectTitle,
							this.ISchemaVersioned.TargetSchemaVersion
						}));
					}
				}
				if (base.Log.ShouldLog(LogLevel.Debug))
				{
					base.Log.DebugTag(21304148U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): NeedsUpgrade = false for [{0}]'s upgrader [{1}]", new object[]
					{
						this.ObjectTitle,
						base.GetType()
					}));
				}
				return false;
			}
			set
			{
				if (!value)
				{
					if (this.IBuildVersioned != null)
					{
						this.IBuildVersioned.BuildVersion = this.IBuildVersioned.TargetBuildVersion;
						base.Log.InfoTag(2459095U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): [{0}] NeedsUpgrade is setting to false by setting BuildVersion = {1}.", new object[]
						{
							this.ObjectTitle,
							this.IBuildVersioned.TargetBuildVersion
						}));
					}
					if (this.ISchemaVersioned != null && this.ISchemaVersioned.TargetSchemaVersion != null)
					{
						this.ISchemaVersioned.SchemaVersion = this.ISchemaVersioned.TargetSchemaVersion;
						base.Log.InfoTag(2459096U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): [{0}] NeedsUpgrade is setting to false by setting SchemaVersion = {1}.", new object[]
						{
							this.ObjectTitle,
							this.ISchemaVersioned.TargetSchemaVersion
						}));
						return;
					}
				}
				else if (base.Log.ShouldLog(LogLevel.Debug))
				{
					base.Log.DebugTag(21304149U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): [{0}] Setting NeedsUpgrade = true? Nothing to do.", new object[] { this.ObjectTitle }));
				}
			}
		}

		// Token: 0x0601DF65 RID: 122725 RVA: 0x00A57DAB File Offset: 0x00A55FAB
		public override void Initialize(object o)
		{
			base.Initialize(o);
			this.IBuildVersioned = this as IBuildVersioned;
			this.ISchemaVersioned = this as ISchemaVersioned;
			this.ICompatibleSchemaVersioned = this as ICompatibleSchemaVersioned;
		}

		// Token: 0x0601DF66 RID: 122726 RVA: 0x00A57DD8 File Offset: 0x00A55FD8
		public virtual void AddNextLevelObjects()
		{
			this.SetPostUpgradeDependencies();
		}

		// Token: 0x0601DF67 RID: 122727 RVA: 0x00A57DE0 File Offset: 0x00A55FE0
		public virtual void SetPreUpgradeDependencies()
		{
		}

		// Token: 0x0601DF68 RID: 122728 RVA: 0x00A57DE2 File Offset: 0x00A55FE2
		public virtual void SetPostUpgradeDependencies()
		{
		}

		// Token: 0x0601DF69 RID: 122729 RVA: 0x00A57DE4 File Offset: 0x00A55FE4
		public virtual void PreUpgrade()
		{
		}

		// Token: 0x0601DF6A RID: 122730 RVA: 0x00A57DE6 File Offset: 0x00A55FE6
		public virtual void Upgrade()
		{
		}

		// Token: 0x0601DF6B RID: 122731 RVA: 0x00A57DE8 File Offset: 0x00A55FE8
		public virtual void PostUpgrade()
		{
		}

		// Token: 0x0601DF6C RID: 122732 RVA: 0x00A57DEA File Offset: 0x00A55FEA
		public virtual void FinalizeUpgrade()
		{
		}

		// Token: 0x0601DF6D RID: 122733 RVA: 0x00A57DEC File Offset: 0x00A55FEC
		public string GetProperty(string name)
		{
			return base.Session.GetDelegateProperty(this.Id, name);
		}

		// Token: 0x04019090 RID: 102544
		internal IBuildVersioned IBuildVersioned;

		// Token: 0x04019091 RID: 102545
		internal ISchemaVersioned ISchemaVersioned;

		// Token: 0x04019092 RID: 102546
		internal ICompatibleSchemaVersioned ICompatibleSchemaVersioned;

		// Token: 0x04019093 RID: 102547
		private Guid m_Id = Guid.Empty;

		// Token: 0x04019094 RID: 102548
		private int m_upgradableBuildBypassInternal = -1;

		// Token: 0x04019095 RID: 102549
		private int m_upgradableBuildBypass = -1;
	}
}
