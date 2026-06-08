using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003364 RID: 13156
	[ActionBaseType(typeof(SPWebApplicationAction))]
	[Guid("5B4E1EA0-E7C0-4295-B333-85B7FC50281E")]
	[TargetSchemaVersion("16.0.43.2")]
	[TargetUpgradableObject(typeof(SPWebApplication))]
	internal class SPWssWebApplicationSequence : SPPersistedObjectWssSequence
	{
		// Token: 0x17009F82 RID: 40834
		// (get) Token: 0x0601ED9D RID: 126365 RVA: 0x00AA061C File Offset: 0x00A9E81C
		private SPWebApplication WebApplication
		{
			get
			{
				if (this.m_webApp == null)
				{
					this.m_webApp = base.UpgradableObject as SPWebApplication;
				}
				return this.m_webApp;
			}
		}

		// Token: 0x0601ED9E RID: 126366 RVA: 0x00AA0644 File Offset: 0x00A9E844
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			if (SPManager.Instance.SkipDatabase)
			{
				base.Log.DebugTag(7627681U, string.Format(CultureInfo.InvariantCulture, "Web application [{0}] is skipping adding Content Databases to hierarchy", new object[] { this.WebApplication }));
				return;
			}
			if (this.WebApplication.ContentDatabases != null)
			{
				foreach (SPContentDatabase spcontentDatabase in this.WebApplication.ContentDatabases)
				{
					if (spcontentDatabase == null)
					{
						base.Log.DebugTag(2459811U, string.Format(CultureInfo.InvariantCulture, "Web application [{0}] has a null db in its content db collection", new object[] { this.WebApplication }));
					}
					else
					{
						spcontentDatabase.UpgradeContext[typeof(SPWebApplication)] = this.WebApplication;
					}
				}
			}
			base.HierarchyManager.AddNextLevelObjects(this.WebApplication, this.WebApplication.ContentDatabases);
		}

		// Token: 0x040195F1 RID: 103921
		private SPWebApplication m_webApp;
	}
}
