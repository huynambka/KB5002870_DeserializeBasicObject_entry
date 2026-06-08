using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200039E RID: 926
	[Guid("280E2581-1E2B-40c7-80C2-2E0032BCFBE4")]
	[Upgradable]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPPersistedUpgradableObject : SPPersistedObject, IUpgradable, IUpgradable2
	{
		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06002C8E RID: 11406 RVA: 0x001EFF05 File Offset: 0x001EE105
		internal Dictionary<Guid, Version> Versions
		{
			get
			{
				if (this.m_Versions == null)
				{
					this.m_Versions = new Dictionary<Guid, Version>();
				}
				return this.m_Versions;
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06002C8F RID: 11407 RVA: 0x001EFF20 File Offset: 0x001EE120
		internal SPManager UpgradeManager
		{
			get
			{
				return SPManager.Instance;
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06002C90 RID: 11408 RVA: 0x001EFF28 File Offset: 0x001EE128
		public virtual bool CanUpgrade
		{
			get
			{
				if (this.m_CanUpgrade == null)
				{
					this.m_CanUpgrade = new bool?(this.UpgradeManager.CanUpgrade(this));
				}
				else
				{
					this.UpgradeManager.Log.VerboseTag(2458134U, string.Format(CultureInfo.InvariantCulture, "Using cached [{0}] CanUpgrade value: {1}.", new object[] { this, this.m_CanUpgrade }));
				}
				return this.m_CanUpgrade.Value;
			}
		}

		// Token: 0x17000C39 RID: 3129
		// (get) Token: 0x06002C91 RID: 11409 RVA: 0x001EFFA4 File Offset: 0x001EE1A4
		// (set) Token: 0x06002C92 RID: 11410 RVA: 0x001F0033 File Offset: 0x001EE233
		public virtual TriState IsBackwardsCompatible
		{
			get
			{
				if (!this.m_bCompatibilityInitialized || (this.m_tIsCompatible != TriState.True && SPThreadContext.Items["SCHEMA_TEST_IN_PROGRESS"] != null))
				{
					this.m_tIsCompatible = this.UpgradeManager.IsBackwardsCompatible(this, false);
					this.m_bCompatibilityInitialized = true;
				}
				else
				{
					this.UpgradeManager.Log.VerboseTag(2458135U, string.Format(CultureInfo.InvariantCulture, "Using cached [{0}] IsBackwardsCompatible value: {1}.", new object[] { this, this.m_tIsCompatible }));
				}
				return this.m_tIsCompatible;
			}
			set
			{
				this.m_tIsCompatible = value;
				this.m_bCompatibilityInitialized = true;
			}
		}

		// Token: 0x17000C3A RID: 3130
		// (get) Token: 0x06002C93 RID: 11411 RVA: 0x001F0043 File Offset: 0x001EE243
		public bool NeedsUpgradeIncludeChildren
		{
			get
			{
				return this.UpgradeManager.NeedsUpgrade(this, true);
			}
		}

		// Token: 0x17000C3B RID: 3131
		// (get) Token: 0x06002C94 RID: 11412 RVA: 0x001F0054 File Offset: 0x001EE254
		// (set) Token: 0x06002C95 RID: 11413 RVA: 0x001F00F0 File Offset: 0x001EE2F0
		public virtual bool NeedsUpgrade
		{
			get
			{
				if (this.m_NeedsUpgrade == null)
				{
					if (!base.WasCreated && !this.m_Invalidated)
					{
						this.m_NeedsUpgrade = new bool?(false);
					}
					else
					{
						this.m_NeedsUpgrade = new bool?(this.UpgradeManager.NeedsUpgrade(this, false));
					}
				}
				else
				{
					this.UpgradeManager.Log.VerboseTag(2458136U, string.Format(CultureInfo.InvariantCulture, "Using cached [{0}] NeedsUpgrade value: {1}.", new object[] { this, this.m_NeedsUpgrade }));
				}
				return this.m_NeedsUpgrade.Value;
			}
			set
			{
				if (!value)
				{
					this.m_NeedsUpgrade = new bool?(false);
					try
					{
						this.UpgradeManager.NeedsUpgradeFalse(this);
						return;
					}
					catch (SPUpdatedConcurrencyException ex)
					{
						this.UpgradeManager.Log.InfoTag(2458137U, string.Format(CultureInfo.InvariantCulture, "An attempt to set NeedsUpgradeFalse on the object {0} has failed with a concurrency exception.  One attempt will be made to retry the operation. Exception info: {1}.", new object[] { this, ex }));
						SPPersistedObject @object = base.Farm.GetObject(base.Id);
						this.UpgradeManager.NeedsUpgradeFalse(@object);
						return;
					}
					catch (Exception ex2)
					{
						this.UpgradeManager.Log.InfoTag(2458138U, string.Format(CultureInfo.InvariantCulture, "An attempt to set NeedsUpgradeFalse on the object {0} has failed with a unexpected exception.  Exception info: {1}.", new object[] { this, ex2 }));
						throw;
					}
				}
				if (!base.WasCreated)
				{
					this.m_NeedsUpgrade = new bool?(true);
				}
			}
		}

		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06002C96 RID: 11414 RVA: 0x001F01E0 File Offset: 0x001EE3E0
		internal bool NeedsUpgradeOutOfCompatibilityRange
		{
			get
			{
				return this.NeedsUpgrade && this.IsBackwardsCompatible != TriState.True;
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06002C97 RID: 11415 RVA: 0x001F01F8 File Offset: 0x001EE3F8
		public virtual SPUpgradeContext UpgradeContext
		{
			get
			{
				if (this.m_UpgradeContext == null)
				{
					this.m_UpgradeContext = new SPUpgradeContext();
				}
				return this.m_UpgradeContext;
			}
		}

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06002C98 RID: 11416 RVA: 0x001F0213 File Offset: 0x001EE413
		// (set) Token: 0x06002C99 RID: 11417 RVA: 0x001F021B File Offset: 0x001EE41B
		internal string UpgradeDeniedMessage { get; set; }

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x001F0224 File Offset: 0x001EE424
		// (set) Token: 0x06002C9B RID: 11419 RVA: 0x001F028C File Offset: 0x001EE48C
		public bool ShouldDeferUpgradeActions
		{
			get
			{
				string text = this.UpgradeContext["DeferUpgradeActions"];
				bool flag = text != null && 0 == string.Compare(text, "true", StringComparison.OrdinalIgnoreCase);
				ULS.SendTraceTag(3019096U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Verbose, "ShouldDeferUpgradeActions on object '{0}' is '{1}'.", new object[] { this.Name, flag });
				return flag;
			}
			set
			{
				if (value)
				{
					if (this.IsBackwardsCompatible == TriState.False)
					{
						string text = base.Farm.UpgradeContext["ForceDeferUpgradeActions"];
						if (text == null || 0 != string.Compare(text, "true", StringComparison.OrdinalIgnoreCase))
						{
							string text2 = string.Format(CultureInfo.InvariantCulture, "Upgrade actions on object '{0}' cannot be deferred when it is not backwards compatible.", new object[] { this.Name });
							ULS.SendTraceTag(3019097U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, text2);
							throw new SPUpgradeException(text2);
						}
						string text3 = string.Format(CultureInfo.InvariantCulture, "Upgrade actions on object '{0}' is not backwards compatible, but forcely disabled because 'ForceDeferUpgradeActions' is set in Farm UpgradeContext", new object[] { this.Name });
						ULS.SendTraceTag(3213091U, ULSCat.msoulscat_WSS_Database, ULSTraceLevel.Unexpected, text3);
					}
					this.UpgradeContext["DeferUpgradeActions"] = value.ToString();
					return;
				}
				this.UpgradeContext["DeferUpgradeActions"] = null;
			}
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x001F0378 File Offset: 0x001EE578
		private void SendSystemEvent(Guid Id, string error, bool critical)
		{
			if (SPPersistedUpgradableObject.s_objectsAlreadyRecorded == null)
			{
				SPVolatileCache<Guid, bool> spvolatileCache = new SPVolatileCache<Guid, bool>();
				Interlocked.CompareExchange<SPVolatileCache<Guid, bool>>(ref SPPersistedUpgradableObject.s_objectsAlreadyRecorded, spvolatileCache, null);
			}
			if (!SPPersistedUpgradableObject.s_objectsAlreadyRecorded.ContainsKey(Id))
			{
				SPPersistedUpgradableObject.s_objectsAlreadyRecorded[Id] = true;
				if (critical)
				{
					ULSEvent.eventULS5617.Send(error);
					return;
				}
				ULS.SendTraceTag(1667445864U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, error);
			}
		}

		// Token: 0x06002C9D RID: 11421 RVA: 0x001F03DC File Offset: 0x001EE5DC
		public void ValidateBackwardsCompatibility()
		{
			if (SPThreadContext.Items["SCHEMA_TEST_IN_PROGRESS"] != null)
			{
				return;
			}
			SPThreadContext.Items["SCHEMA_TEST_IN_PROGRESS"] = true;
			try
			{
				if (this.NeedsUpgrade)
				{
					if (this.IsBackwardsCompatible == TriState.True)
					{
						string text = SPResource.GetString(SPGlobal.ServerCulture, "CompatibleNeedsUpgrade", new object[] { this.ToString() });
						this.SendSystemEvent(base.Id, text, false);
					}
					else if (this.IsBackwardsCompatible == TriState.False)
					{
						string text = SPResource.GetString(SPGlobal.ServerCulture, "IncompatibleNeedsUpgrade", new object[] { this.Name });
						this.SendSystemEvent(base.Id, text, true);
						throw new SPUpgradeCompatibilityException(text);
					}
				}
				if (this.IsBackwardsCompatible == TriState.NA)
				{
					string text = SPResource.GetString(SPGlobal.ServerCulture, "UnsupportedUpgrade", new object[] { this.ToString() });
					this.SendSystemEvent(base.Id, text, true);
					throw new SPUpgradeCompatibilityException(text);
				}
			}
			catch (Exception ex)
			{
				if (!(ex is SPUpgradeCompatibilityException))
				{
					ULS.SendTraceTag(2097440U, ULSCat.msoulscat_WSS_Upgrade, ULSTraceLevel.Monitorable, "Unexpected error while verifying backwards compatibility for [{0}] [{1}]: {2}", new object[] { this, base.Id, ex });
				}
				throw;
			}
			finally
			{
				SPThreadContext.Items["SCHEMA_TEST_IN_PROGRESS"] = null;
			}
		}

		// Token: 0x06002C9E RID: 11422 RVA: 0x001F0560 File Offset: 0x001EE760
		public virtual void Upgrade()
		{
			this.Upgrade(true);
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x001F05BC File Offset: 0x001EE7BC
		public virtual void Upgrade(bool recursively)
		{
			SPObjectStatus originalStatus = this.Status;
			try
			{
				this.UpgradeManager.Log.InfoTag(2458139U, string.Format(CultureInfo.InvariantCulture, "Preparing to upgrade PersistedUpgradableObject: {0}.", new object[] { this.ToString() }));
				if (this.ConfigurationDatabase != null && this.Farm != null)
				{
					this.UpgradeManager.Upgrade(this, recursively);
				}
				else
				{
					this.UpgradeManager.Log.InfoTag(7890058U, string.Format(CultureInfo.InvariantCulture, "Configuration Database or Farm properties for PersistedUpgradableObject: {0} are null.", new object[] { this.ToString() }));
				}
			}
			finally
			{
				SPPersistedObject upgradeObj = base.Farm.GetObject(base.Id);
				SPObjectStatus status = upgradeObj.Status;
				if (status != SPObjectStatus.Online)
				{
					if (originalStatus == SPObjectStatus.Upgrading)
					{
						originalStatus = SPObjectStatus.Online;
					}
					if (base.ConfigurationDatabase != null && base.Farm != null)
					{
						this.UpgradeManager.Log.InfoTag(2458141U, string.Format(CultureInfo.InvariantCulture, "Resetting the status of PersistedUpgradableObject: {0} to {1}.", new object[]
						{
							this.ToString(),
							originalStatus
						}));
						try
						{
							base.RunWithConcurrencyRetries(delegate
							{
								this.Status = originalStatus;
								this.Update();
							});
							this.Invalidate();
							goto IL_02A7;
						}
						catch (Exception ex)
						{
							this.UpgradeManager.Log.InfoTag(2458142U, string.Format(CultureInfo.InvariantCulture, "An attempt to restore the status of the object, {0}, has failed with an exception.  One attempt will be made to retry the operation. Exception: {1}", new object[] { this, ex }));
							upgradeObj = base.Farm.GetObject(base.Id);
							upgradeObj.RunWithConcurrencyRetries(delegate
							{
								upgradeObj.Status = originalStatus;
								upgradeObj.Update();
							});
							this.Invalidate();
							goto IL_02A7;
						}
					}
					this.UpgradeManager.Log.InfoTag(2458143U, string.Format(CultureInfo.InvariantCulture, "The object, {0}, has no configuration database or farm.  Its status cannot be restored.  This object's pre-upgrade status was {1}.", new object[] { this, originalStatus }));
				}
				else
				{
					this.UpgradeManager.Log.InfoTag(7890059U, string.Format(CultureInfo.InvariantCulture, "Skip updating status of object {0}. Current status {1}.", new object[]
					{
						this.ToString(),
						originalStatus
					}));
				}
				IL_02A7:;
			}
			this.UpgradeManager.Log.InfoTag(2458144U, string.Format(CultureInfo.InvariantCulture, "Finished upgrading PersistedUpgradableObject: {0}.", new object[] { this.ToString() }));
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x001F08E0 File Offset: 0x001EEAE0
		public virtual void Invalidate()
		{
			this.UpgradeManager.Invalidate(this);
			this.m_CanUpgrade = null;
			this.InvalidateCompatibility();
			this.m_Invalidated = true;
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x001F0907 File Offset: 0x001EEB07
		internal void InvalidateCompatibility()
		{
			this.m_NeedsUpgrade = null;
			this.m_bCompatibilityInitialized = false;
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x001F091C File Offset: 0x001EEB1C
		public SPPersistedUpgradableObject()
		{
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x001F0924 File Offset: 0x001EEB24
		protected SPPersistedUpgradableObject(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x001F092E File Offset: 0x001EEB2E
		protected SPPersistedUpgradableObject(string name, SPPersistedObject parent, Guid id)
			: base(name, parent, id)
		{
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x001F0939 File Offset: 0x001EEB39
		internal SPPersistedUpgradableObject(ISPPersistedStoreProvider persistedStoreProvider)
			: base(persistedStoreProvider)
		{
		}

		// Token: 0x04002086 RID: 8326
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private Dictionary<Guid, Version> m_Versions;

		// Token: 0x04002087 RID: 8327
		private bool? m_CanUpgrade;

		// Token: 0x04002088 RID: 8328
		private bool? m_NeedsUpgrade;

		// Token: 0x04002089 RID: 8329
		private TriState m_tIsCompatible;

		// Token: 0x0400208A RID: 8330
		private bool m_bCompatibilityInitialized;

		// Token: 0x0400208B RID: 8331
		private bool m_Invalidated;

		// Token: 0x0400208C RID: 8332
		[Persisted(PersistedAttributeMergeType.NonMerge)]
		private SPUpgradeContext m_UpgradeContext;

		// Token: 0x0400208D RID: 8333
		private static SPVolatileCache<Guid, bool> s_objectsAlreadyRecorded;
	}
}
