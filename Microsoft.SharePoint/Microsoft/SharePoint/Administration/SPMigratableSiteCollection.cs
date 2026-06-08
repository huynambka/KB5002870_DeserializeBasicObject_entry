using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000942 RID: 2370
	[Upgradable]
	[Guid("49ECB7D3-FA4E-48e4-87B9-52CD9B5F1E80")]
	[Obsolete("Gradual Upgrade is not supported in the current version of SharePoint.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public class SPMigratableSiteCollection : SPPersistedObject, ICollection<SPSite>, IEnumerable<SPSite>, IEnumerable, IMigratable
	{
		// Token: 0x17001BD9 RID: 7129
		// (get) Token: 0x06006282 RID: 25218 RVA: 0x002E5886 File Offset: 0x002E3A86
		// (set) Token: 0x06006283 RID: 25219 RVA: 0x002E588E File Offset: 0x002E3A8E
		public bool IsPaired { get; set; }

		// Token: 0x17001BDA RID: 7130
		// (get) Token: 0x06006284 RID: 25220 RVA: 0x002E5897 File Offset: 0x002E3A97
		public bool CanMigrate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001BDB RID: 7131
		// (get) Token: 0x06006285 RID: 25221 RVA: 0x002E589A File Offset: 0x002E3A9A
		public int Count
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return 0;
			}
		}

		// Token: 0x17001BDC RID: 7132
		// (get) Token: 0x06006286 RID: 25222 RVA: 0x002E589D File Offset: 0x002E3A9D
		public bool IsReadOnly
		{
			[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
			get
			{
				return false;
			}
		}

		// Token: 0x17001BDD RID: 7133
		// (get) Token: 0x06006287 RID: 25223 RVA: 0x002E58A0 File Offset: 0x002E3AA0
		public virtual SPUpgradeContext UpgradeContext
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06006288 RID: 25224 RVA: 0x002E58A3 File Offset: 0x002E3AA3
		public SPMigratableSiteCollection()
		{
		}

		// Token: 0x06006289 RID: 25225 RVA: 0x002E58AB File Offset: 0x002E3AAB
		public SPMigratableSiteCollection(string name, SPPersistedObject parent)
			: base(name, parent)
		{
		}

		// Token: 0x0600628A RID: 25226 RVA: 0x002E58B5 File Offset: 0x002E3AB5
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public IEnumerator<SPSite> GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600628B RID: 25227 RVA: 0x002E58B8 File Offset: 0x002E3AB8
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600628C RID: 25228 RVA: 0x002E58BB File Offset: 0x002E3ABB
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Add(SPSite item)
		{
		}

		// Token: 0x0600628D RID: 25229 RVA: 0x002E58BD File Offset: 0x002E3ABD
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Contains(SPSite item)
		{
			return false;
		}

		// Token: 0x0600628E RID: 25230 RVA: 0x002E58C0 File Offset: 0x002E3AC0
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void Clear()
		{
		}

		// Token: 0x0600628F RID: 25231 RVA: 0x002E58C2 File Offset: 0x002E3AC2
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public void CopyTo(SPSite[] array, int arrayIndex)
		{
		}

		// Token: 0x06006290 RID: 25232 RVA: 0x002E58C4 File Offset: 0x002E3AC4
		[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
		public bool Remove(SPSite item)
		{
			return false;
		}

		// Token: 0x06006291 RID: 25233 RVA: 0x002E58C7 File Offset: 0x002E3AC7
		public void Migrate()
		{
		}

		// Token: 0x06006292 RID: 25234 RVA: 0x002E58C9 File Offset: 0x002E3AC9
		public virtual void Migrate(bool includeChildren)
		{
		}

		// Token: 0x06006293 RID: 25235 RVA: 0x002E58CB File Offset: 0x002E3ACB
		public bool ValidateRootSite()
		{
			return false;
		}
	}
}
