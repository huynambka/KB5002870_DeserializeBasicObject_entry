using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003343 RID: 13123
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPPersistedObjectSequence : SPActionSequence, ISchemaVersioned
	{
		// Token: 0x17009F0D RID: 40717
		// (get) Token: 0x0601ECC1 RID: 126145 RVA: 0x00A9AB03 File Offset: 0x00A98D03
		protected SPPersistedUpgradableObject PersistedUpgradableObject
		{
			get
			{
				return (SPPersistedUpgradableObject)base.UpgradableObject;
			}
		}

		// Token: 0x17009F0E RID: 40718
		// (get) Token: 0x0601ECC2 RID: 126146 RVA: 0x00A9AB10 File Offset: 0x00A98D10
		public Version TargetSchemaVersion
		{
			get
			{
				if (this.m_verSchema == null)
				{
					this.m_verSchema = ((TargetSchemaVersionAttribute)SPUtility.GetAttribute(base.GetType(), typeof(TargetSchemaVersionAttribute), true)).TargetSchemaVersion;
				}
				return this.m_verSchema;
			}
		}

		// Token: 0x0601ECC3 RID: 126147 RVA: 0x00A9AB4C File Offset: 0x00A98D4C
		protected Version GetVersion(Guid id)
		{
			Version version;
			if (!this.PersistedUpgradableObject.Versions.TryGetValue(id, out version))
			{
				version = null;
			}
			if (version == null)
			{
				base.Log.DebugTag(2459650U, "VERSION LOG (GET): Missing schema version for persisted object with id {0}.", new object[] { id });
				version = SPConstant.MinSupportedPersistedObjectSchemaVersion;
				if (version > this.TargetSchemaVersion)
				{
					base.Log.InfoTag(2459651U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Target schema version {0} for persisted object with id {1} is less than.minimum persisted object version {2}.", new object[] { this.TargetSchemaVersion, id, version }));
					version = this.TargetSchemaVersion;
				}
				base.Log.DebugTag(2459652U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Defaulting to version = {0} for persisted object {1} with version Id {2}.", new object[]
				{
					version,
					SPUpgradeSession.ObjectTitle(base.Object),
					id
				}));
			}
			else
			{
				base.Log.DebugTag(20492309U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version = {0} for persisted object {1} with version Id {2} from cached Versions.", new object[]
				{
					version,
					SPUpgradeSession.ObjectTitle(base.Object),
					id
				}));
			}
			return version;
		}

		// Token: 0x0601ECC4 RID: 126148 RVA: 0x00A9AC88 File Offset: 0x00A98E88
		protected void SetVersion(Guid id, Version version)
		{
			try
			{
				Version version2 = this.GetVersion(id);
				if (version == null)
				{
					base.Log.WarningTag(20492310U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to null from {1} on {2} -- skipping.", new object[]
					{
						Convert.ToString(version2),
						SPUpgradeSession.ObjectTitle(base.Object)
					}));
				}
				if (version2 != null && version != null)
				{
					if (version == version2)
					{
						base.Log.InfoTag(20492311U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} == {1} on {2} .", new object[]
						{
							Convert.ToString(version),
							Convert.ToString(version2),
							SPUpgradeSession.ObjectTitle(base.Object)
						}));
					}
					else if (version < version2)
					{
						base.Log.WarningTag(20492312U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} < {1} on {2} .", new object[]
						{
							Convert.ToString(version),
							Convert.ToString(version2),
							SPUpgradeSession.ObjectTitle(base.Object)
						}));
					}
				}
				base.Log.DebugTag(20492313U, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} from {1} on {2} with version Id {3} succeeded.", new object[]
				{
					Convert.ToString(version),
					Convert.ToString(version2),
					SPUpgradeSession.ObjectTitle(base.Object),
					id
				}));
			}
			catch (Exception ex)
			{
				base.Log.InfoTag(20492314U, "VERSION LOG: Prevent any possibility of behavior change. Exception: {0}", new object[] { ex.ToString() });
			}
			this.PersistedUpgradableObject.Versions[id] = version;
			if (!this.PersistedUpgradableObject.InCoreUpdate)
			{
				this.PersistedUpgradableObject.Update();
			}
		}

		// Token: 0x17009F0F RID: 40719
		// (get) Token: 0x0601ECC5 RID: 126149 RVA: 0x00A9AE70 File Offset: 0x00A99070
		// (set) Token: 0x0601ECC6 RID: 126150 RVA: 0x00A9AE7E File Offset: 0x00A9907E
		public virtual Version SchemaVersion
		{
			get
			{
				return this.GetVersion(base.Id);
			}
			set
			{
				this.SetVersion(base.Id, value);
			}
		}

		// Token: 0x040195B8 RID: 103864
		private Version m_verSchema;
	}
}
