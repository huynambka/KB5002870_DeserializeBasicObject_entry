using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetUpgradableObject(typeof(SPService))]
internal class SPServiceSequence : SPSequence
{
	private SPService m_service;

	private SPService Service
	{
		get
		{
			if (m_service == null)
			{
				m_service = base.UpgradableObject as SPService;
			}
			return m_service;
		}
	}

	public override bool CanUpgrade
	{
		get
		{
			SPServer sPServer = SPServer.Local;
			if (sPServer == null)
			{
				foreach (SPServer server in Service.Farm.Servers)
				{
					if (SPServer.IsLocalAddress(server.Address))
					{
						sPServer = server;
						break;
					}
				}
			}
			if (sPServer == null)
			{
				return false;
			}
			List<SPServiceInstance> list = new List<SPServiceInstance>();
			foreach (SPServiceInstance instance in Service.Instances)
			{
				if (instance.Server.Id == sPServer.Id)
				{
					list.Add(instance);
				}
			}
			foreach (SPServiceInstance item in list)
			{
				if (item.NeedsUpgrade)
				{
					return false;
				}
			}
			return base.CanUpgrade;
		}
	}
}
