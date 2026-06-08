using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Guid("60DB137C-8F42-4bb1-AB4C-9CE3CEA261D5")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[Upgradable]
public class SPPrejoinedFarm : SPPersistedUpgradableObject
{
	private SPFarm m_farm;

	public new SPFarm Farm => m_farm;

	public SPPrejoinedFarm()
	{
	}

	public SPPrejoinedFarm(SPFarm farm)
		: base(string.Empty, farm)
	{
		m_farm = farm;
	}

	internal static SPPrejoinedFarm CreateInstance(SPFarm farm)
	{
		SPPrejoinedFarm sPPrejoinedFarm = (SPPrejoinedFarm)farm.GetObject(string.Empty, farm.Id, typeof(SPPrejoinedFarm));
		if (sPPrejoinedFarm != null)
		{
			throw new InvalidOperationException();
		}
		sPPrejoinedFarm = new SPPrejoinedFarm(farm);
		sPPrejoinedFarm.Update();
		return sPPrejoinedFarm;
	}

	internal static SPPrejoinedFarm GetInstance(SPFarm farm)
	{
		SPPrejoinedFarm sPPrejoinedFarm = (SPPrejoinedFarm)farm.GetObject(string.Empty, farm.Id, typeof(SPPrejoinedFarm));
		if (sPPrejoinedFarm == null)
		{
			sPPrejoinedFarm = new SPPrejoinedFarm(farm);
			sPPrejoinedFarm.NeedsUpgrade = true;
		}
		else
		{
			sPPrejoinedFarm.m_farm = farm;
		}
		return sPPrejoinedFarm;
	}
}
