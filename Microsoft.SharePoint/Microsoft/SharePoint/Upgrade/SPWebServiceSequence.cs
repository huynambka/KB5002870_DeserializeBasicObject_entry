using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x0200335F RID: 13151
	[Guid("6D64D383-411D-4cb9-80B6-3CD67E216F68")]
	[TargetSchemaVersion("16.0.25.0")]
	[ActionBaseType(typeof(SPWebServiceAction))]
	[TargetUpgradableObject(typeof(SPWebService))]
	internal class SPWebServiceSequence : SPPersistedObjectWssSequence
	{
		// Token: 0x17009F69 RID: 40809
		// (get) Token: 0x0601ED66 RID: 126310 RVA: 0x00A9DC70 File Offset: 0x00A9BE70
		private SPWebService WebService
		{
			get
			{
				if (this.m_webService == null)
				{
					this.m_webService = base.UpgradableObject as SPWebService;
				}
				return this.m_webService;
			}
		}

		// Token: 0x0601ED67 RID: 126311 RVA: 0x00A9DC98 File Offset: 0x00A9BE98
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			List<SPWebApplication> list = new List<SPWebApplication>(this.WebService.WebApplications);
			SPUpgradableComparer<SPWebApplication> spupgradableComparer = new SPUpgradableComparer<SPWebApplication>(SPWebServiceSequence.s_rgSortedTypes);
			list.Sort(spupgradableComparer);
			base.HierarchyManager.AddNextLevelObjects(this.WebService, list);
		}

		// Token: 0x040195E0 RID: 103904
		private SPWebService m_webService;

		// Token: 0x040195E1 RID: 103905
		internal static readonly Type[] s_rgSortedTypes = new Type[]
		{
			typeof(SPAdministrationWebApplication),
			typeof(SPWebApplication)
		};
	}
}
