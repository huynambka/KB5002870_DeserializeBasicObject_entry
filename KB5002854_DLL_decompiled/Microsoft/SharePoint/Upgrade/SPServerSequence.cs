using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPServerAction))]
[BackwardsCompatibleSchemaVersion("15.0.4.0")]
[Guid("E64B3D3F-90D9-4CD8-9542-C138E39716C4")]
[TargetSchemaVersion("16.0.7.7")]
[TargetUpgradableObject(typeof(SPServer))]
internal sealed class SPServerSequence : SPPersistedObjectWssSequence, ICompatibleSchemaVersioned
{
	private SPServer m_server;

	private Version m_verCompatSchema;

	private SPServer Server
	{
		get
		{
			if (m_server == null)
			{
				m_server = base.UpgradableObject as SPServer;
			}
			return m_server;
		}
	}

	public override bool CanUpgrade
	{
		get
		{
			if (!Server.Id.Equals(SPServer.Local.Id))
			{
				return false;
			}
			return base.CanUpgrade;
		}
	}

	internal override bool LocalOnly => true;

	public Version BackwardsCompatibleSchemaVersion
	{
		get
		{
			if (m_verCompatSchema == null)
			{
				m_verCompatSchema = (SPUtility.GetAttribute(GetType(), typeof(BackwardsCompatibleSchemaVersionAttribute), bRequired: true) as BackwardsCompatibleSchemaVersionAttribute).BackwardsCompatibleSchemaVersion;
				if (m_verCompatSchema == null)
				{
					m_verCompatSchema = base.TargetSchemaVersion;
				}
			}
			return m_verCompatSchema;
		}
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		List<SPServiceInstance> list = new List<SPServiceInstance>();
		foreach (SPServiceInstance serviceInstance in Server.ServiceInstances)
		{
			if (serviceInstance.GetType().Equals(typeof(SPWebServiceInstance)))
			{
				base.Log.DebugTag(2459653u, string.Format(CultureInfo.InvariantCulture, "Web service Instance {0} added. Status = {1}", new object[2] { serviceInstance, serviceInstance.Status }));
				list.Add(serviceInstance);
			}
		}
		SPUpgradableComparer<SPServiceInstance> comparer = new SPUpgradableComparer<SPServiceInstance>();
		list.Sort(comparer);
		base.HierarchyManager.AddNextLevelObjects(Server, list);
	}
}
