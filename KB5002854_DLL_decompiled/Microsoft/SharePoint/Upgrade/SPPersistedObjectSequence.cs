using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPPersistedObjectSequence : SPActionSequence, ISchemaVersioned
{
	private Version m_verSchema;

	protected SPPersistedUpgradableObject PersistedUpgradableObject => (SPPersistedUpgradableObject)base.UpgradableObject;

	public Version TargetSchemaVersion
	{
		get
		{
			if (m_verSchema == null)
			{
				m_verSchema = ((TargetSchemaVersionAttribute)SPUtility.GetAttribute(GetType(), typeof(TargetSchemaVersionAttribute), bRequired: true)).TargetSchemaVersion;
			}
			return m_verSchema;
		}
	}

	public virtual Version SchemaVersion
	{
		get
		{
			return GetVersion(base.Id);
		}
		set
		{
			SetVersion(base.Id, value);
		}
	}

	protected Version GetVersion(Guid id)
	{
		if (!PersistedUpgradableObject.Versions.TryGetValue(id, out var value))
		{
			value = null;
		}
		if (value == null)
		{
			base.Log.DebugTag(2459650u, "VERSION LOG (GET): Missing schema version for persisted object with id {0}.", id);
			value = SPConstant.MinSupportedPersistedObjectSchemaVersion;
			if (value > TargetSchemaVersion)
			{
				base.Log.InfoTag(2459651u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Target schema version {0} for persisted object with id {1} is less than.minimum persisted object version {2}.", new object[3] { TargetSchemaVersion, id, value }));
				value = TargetSchemaVersion;
			}
			base.Log.DebugTag(2459652u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Defaulting to version = {0} for persisted object {1} with version Id {2}.", new object[3]
			{
				value,
				SPUpgradeSession.ObjectTitle(base.Object),
				id
			}));
		}
		else
		{
			base.Log.DebugTag(20492309u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (GET): Get version = {0} for persisted object {1} with version Id {2} from cached Versions.", new object[3]
			{
				value,
				SPUpgradeSession.ObjectTitle(base.Object),
				id
			}));
		}
		return value;
	}

	protected void SetVersion(Guid id, Version version)
	{
		try
		{
			Version version2 = GetVersion(id);
			if (version == null)
			{
				base.Log.WarningTag(20492310u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to null from {1} on {2} -- skipping.", new object[2]
				{
					Convert.ToString(version2),
					SPUpgradeSession.ObjectTitle(base.Object)
				}));
			}
			if (version2 != null && version != null)
			{
				if (version == version2)
				{
					base.Log.InfoTag(20492311u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} == {1} on {2} .", new object[3]
					{
						Convert.ToString(version),
						Convert.ToString(version2),
						SPUpgradeSession.ObjectTitle(base.Object)
					}));
				}
				else if (version < version2)
				{
					base.Log.WarningTag(20492312u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} < {1} on {2} .", new object[3]
					{
						Convert.ToString(version),
						Convert.ToString(version2),
						SPUpgradeSession.ObjectTitle(base.Object)
					}));
				}
			}
			base.Log.DebugTag(20492313u, string.Format(CultureInfo.InvariantCulture, "VERSION LOG (SET): Attempted to set Version to {0} from {1} on {2} with version Id {3} succeeded.", Convert.ToString(version), Convert.ToString(version2), SPUpgradeSession.ObjectTitle(base.Object), id));
		}
		catch (Exception ex)
		{
			base.Log.InfoTag(20492314u, "VERSION LOG: Prevent any possibility of behavior change. Exception: {0}", ex.ToString());
		}
		PersistedUpgradableObject.Versions[id] = version;
		if (!PersistedUpgradableObject.InCoreUpdate)
		{
			PersistedUpgradableObject.Update();
		}
	}
}
