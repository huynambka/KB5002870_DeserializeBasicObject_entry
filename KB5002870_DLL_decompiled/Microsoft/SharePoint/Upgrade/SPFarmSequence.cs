using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPFarmAction))]
[Guid("77E7F90E-1989-46c2-AD65-361A53DCB2E0")]
[TargetSchemaVersion("16.0.26.6")]
[TargetUpgradableObject(typeof(SPFarm))]
internal sealed class SPFarmSequence : SPPersistedObjectWssSequence
{
	private SPFarm m_farm;

	private SPFarm Farm
	{
		get
		{
			if (m_farm == null)
			{
				m_farm = base.UpgradableObject as SPFarm;
			}
			return m_farm;
		}
	}

	public override bool CanUpgrade
	{
		get
		{
			if (Farm.ConfigurationDatabase.NeedsUpgrade)
			{
				return false;
			}
			return base.CanUpgrade;
		}
	}

	private void RecordSqmData()
	{
		SQM.DpIncrementOne(SQMDP.DATAID_UPGRADEINPLACE);
	}

	public override void PreUpgrade()
	{
		RecordSqmData();
		base.PreUpgrade();
	}

	public override void PostUpgrade()
	{
		base.PostUpgrade();
	}

	public override void FinalizeUpgrade()
	{
		base.Log.DebugTag(2459607u, string.Format(CultureInfo.InvariantCulture, "No action needed in finalize upgrade. Gradual upgrade is not supported in the current version of SharePoint."));
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		if (!base.Session.MajorVersionUpgrade)
		{
			List<Guid> list = new List<Guid>();
			foreach (SPService service in Farm.Services)
			{
				if (!(null != service) || service.Applications == null)
				{
					continue;
				}
				foreach (SPServiceApplication application in service.Applications)
				{
					if (list.Contains(application.Id))
					{
						base.Log.DebugTag(2459608u, string.Format(CultureInfo.InvariantCulture, "Do not add duplicate entry of Service Application [{0}] to the upgrade hierarchy.", new object[1] { application }));
						continue;
					}
					list.Add(application.Id);
					base.Log.DebugTag(2459609u, string.Format(CultureInfo.InvariantCulture, "Adding Service Application [{0}] to the upgrade hierarchy.", new object[1] { application }));
					base.HierarchyManager.AddNextLevelObject(Farm, application);
				}
			}
			foreach (SPServiceApplicationProxyGroup serviceApplicationProxyGroup in Farm.ServiceApplicationProxyGroups)
			{
				if (!(serviceApplicationProxyGroup != null) || serviceApplicationProxyGroup.Proxies == null)
				{
					continue;
				}
				foreach (SPServiceApplicationProxy proxy in serviceApplicationProxyGroup.Proxies)
				{
					if (proxy.GetType().ToString().IndexOf("UserProfileApplicationProxy", StringComparison.InvariantCultureIgnoreCase) < 0)
					{
						base.Log.DebugTag(8736984u, string.Format(CultureInfo.InvariantCulture, "Skipping addition of Service Application Proxy [{0}] to the upgrade hierarchy.", new object[1] { proxy }));
						continue;
					}
					if (list.Contains(proxy.Id))
					{
						base.Log.DebugTag(8736985u, string.Format(CultureInfo.InvariantCulture, "Do not add duplicate entry of Service Application Proxy [{0}] to the upgrade hierarchy.", new object[1] { proxy }));
						continue;
					}
					list.Add(proxy.Id);
					base.Log.DebugTag(8736986u, string.Format(CultureInfo.InvariantCulture, "Adding Service Application Proxy [{0}] to the upgrade hierarchy.", new object[1] { proxy }));
					base.HierarchyManager.AddNextLevelObject(Farm, proxy);
				}
			}
		}
		if (SPServer.Local != null)
		{
			base.HierarchyManager.AddNextLevelObject(Farm, SPServer.Local);
		}
	}
}
