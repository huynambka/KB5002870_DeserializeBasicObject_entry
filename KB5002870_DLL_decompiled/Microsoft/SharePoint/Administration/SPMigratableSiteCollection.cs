using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration;

[Guid("49ECB7D3-FA4E-48e4-87B9-52CD9B5F1E80")]
[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[Upgradable]
public class SPMigratableSiteCollection : SPPersistedObject, ICollection<SPSite>, IEnumerable<SPSite>, IEnumerable, IMigratable
{
	public bool IsPaired { get; set; }

	public bool CanMigrate => false;

	public int Count
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return 0;
		}
	}

	public bool IsReadOnly
	{
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		get
		{
			return false;
		}
	}

	public virtual SPUpgradeContext UpgradeContext => null;

	public SPMigratableSiteCollection()
	{
	}

	public SPMigratableSiteCollection(string name, SPPersistedObject parent)
		: base(name, parent)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public IEnumerator<SPSite> GetEnumerator()
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	IEnumerator IEnumerable.GetEnumerator()
	{
		return null;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Add(SPSite item)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Contains(SPSite item)
	{
		return false;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Clear()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void CopyTo(SPSite[] array, int arrayIndex)
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public bool Remove(SPSite item)
	{
		return false;
	}

	public void Migrate()
	{
	}

	public virtual void Migrate(bool includeChildren)
	{
	}

	public bool ValidateRootSite()
	{
		return false;
	}
}
