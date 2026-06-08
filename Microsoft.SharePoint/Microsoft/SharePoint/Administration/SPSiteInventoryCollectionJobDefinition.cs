using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000BEB RID: 3051
	[Guid("1ecc664c-bc95-40bd-b1e9-db438f2c8d10")]
	[Obsolete("Site inventory collection is no longer necessary for the new analytics platform.")]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public sealed class SPSiteInventoryCollectionJobDefinition : SPAllSitesJobDefinition
	{
		// Token: 0x06008360 RID: 33632 RVA: 0x003AD0CC File Offset: 0x003AB2CC
		public SPSiteInventoryCollectionJobDefinition()
		{
		}

		// Token: 0x06008361 RID: 33633 RVA: 0x003AD0D4 File Offset: 0x003AB2D4
		internal SPSiteInventoryCollectionJobDefinition(string name, SPWebApplication webApplication)
			: base(name, webApplication)
		{
		}

		// Token: 0x170026F7 RID: 9975
		// (get) Token: 0x06008362 RID: 33634 RVA: 0x003AD0DE File Offset: 0x003AB2DE
		public override string DisplayName
		{
			get
			{
				return SPResource.GetString("SPSiteInventoryJobDefinitionTitle", new object[0]);
			}
		}

		// Token: 0x170026F8 RID: 9976
		// (get) Token: 0x06008363 RID: 33635 RVA: 0x003AD0F0 File Offset: 0x003AB2F0
		public override bool EnableBackup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170026F9 RID: 9977
		// (get) Token: 0x06008364 RID: 33636 RVA: 0x003AD0F3 File Offset: 0x003AB2F3
		public override string Description
		{
			get
			{
				return SPResource.GetString("SPSiteInventoryCollectionJobDefinitionDescription", new object[0]);
			}
		}

		// Token: 0x06008365 RID: 33637 RVA: 0x003AD105 File Offset: 0x003AB305
		public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
		{
		}

		// Token: 0x06008366 RID: 33638 RVA: 0x003AD107 File Offset: 0x003AB307
		public override void ProcessSite(SPSite site, SPJobState jobState)
		{
			throw new NotImplementedException();
		}

		// Token: 0x040049D8 RID: 18904
		public const string DefaultName = "job-site-inventory-usage-collection";

		// Token: 0x040049D9 RID: 18905
		internal const string DefaultSchedule = "daily between 03:00:00 and 06:00:00";
	}
}
