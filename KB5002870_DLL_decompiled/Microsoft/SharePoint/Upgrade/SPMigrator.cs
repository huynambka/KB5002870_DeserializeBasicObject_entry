using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPMigrator : SPDelegate, IMigrator
{
	private object ToObject => base.Object;

	public override bool IsApplicable => base.IsApplicable;

	public virtual bool CanMigrate
	{
		get
		{
			bool flag = true;
			if (ToObject is IUpgradable upgradable)
			{
				flag = !upgradable.NeedsUpgrade;
				if (!flag)
				{
					throw new SPUpgradeException(SPResource.GetString("NoSideBySidePendingInPlaceUpgrade"));
				}
			}
			return flag;
		}
	}

	public abstract void Migrate();
}
