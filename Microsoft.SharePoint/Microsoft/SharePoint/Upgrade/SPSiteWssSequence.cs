using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x02003352 RID: 13138
	[TargetSchemaVersion("15.0.36.0")]
	[Phase(0)]
	[ActionBaseType(typeof(SPSiteWssAction))]
	[TargetUpgradableObject(typeof(SPSite))]
	[Guid("43B447BB-40EA-4f88-9356-A0229008AFE7")]
	internal sealed class SPSiteWssSequence : SPSiteSequence
	{
		// Token: 0x0601ED1D RID: 126237 RVA: 0x00A9C64C File Offset: 0x00A9A84C
		public override void PreUpgrade()
		{
			this.EnsureMaintenanceLogFeature();
			base.PreUpgrade();
		}

		// Token: 0x0601ED1E RID: 126238 RVA: 0x00A9C65A File Offset: 0x00A9A85A
		public override void Upgrade()
		{
			base.Upgrade();
		}

		// Token: 0x0601ED1F RID: 126239 RVA: 0x00A9C664 File Offset: 0x00A9A864
		public override void AddNextLevelObjects()
		{
			base.AddNextLevelObjects();
			SPWebWssBuffer spwebWssBuffer = new SPWebWssBuffer(this, base.Session);
			spwebWssBuffer.AddNextLevelObjects();
		}

		// Token: 0x0601ED20 RID: 126240 RVA: 0x00A9C68A File Offset: 0x00A9A88A
		public override void PostUpgrade()
		{
			base.PostUpgrade();
		}

		// Token: 0x17009F41 RID: 40769
		// (get) Token: 0x0601ED21 RID: 126241 RVA: 0x00A9C692 File Offset: 0x00A9A892
		public override bool NeedsUpgrade
		{
			get
			{
				return base.NeedsUpgrade;
			}
		}

		// Token: 0x0601ED22 RID: 126242 RVA: 0x00A9C6EC File Offset: 0x00A9A8EC
		internal static List<SPWebTemplate> GetWebTemplates(bool fRootWebs, SPContentDatabase contentDatabase, SPWeb web, SPUpgradeSession session)
		{
			List<SPWebTemplate> list = new List<SPWebTemplate>();
			SPSite site = web.Site;
			int cl = (session.V2VSiteUpgrade ? 15 : site.CompatibilityLevel);
			uint lcid = web.Language;
			SPWebTemplateCollection spwebTemplateCollection = null;
			string strXmlWebTemplates = string.Empty;
			try
			{
				SPSecurity.RunAsUser(SPUserToken.SystemAccount, delegate
				{
					using (SPRequest requestNoAuth = SPFarm.RequestNoAuth)
					{
						strXmlWebTemplates = requestNoAuth.GetWebTemplates(lcid, cl);
					}
				});
				spwebTemplateCollection = new SPWebTemplateCollection(strXmlWebTemplates, lcid);
			}
			catch (SPException ex)
			{
				session.Log.WarningTag(2454494U, string.Format(CultureInfo.InvariantCulture, "Could not GetWebTemplates for LCID {0}.", new object[] { lcid }), ex);
			}
			SPWebTemplate spwebTemplate = null;
			try
			{
				spwebTemplate = spwebTemplateCollection[web.WebTemplate];
			}
			catch (ArgumentException ex2)
			{
				session.Log.ErrorTag(2454495U, string.Format(CultureInfo.InvariantCulture, "Received exception when querying for WebTemplate ID {0} (Name: {1}, lcid: {2}) for [{3}], provisioned in ContentDatabase {4}: {5}.", new object[]
				{
					web.WebTemplateId,
					web.WebTemplate,
					lcid,
					SPUpgradeSession.ObjectTitle(web),
					contentDatabase.Name,
					ex2
				}));
			}
			if (spwebTemplate != null)
			{
				spwebTemplate.UpgradeContext[typeof(uint)] = lcid;
				spwebTemplate.UpgradeContext[typeof(SPContentDatabase)] = contentDatabase;
				spwebTemplate.UpgradeContext[typeof(SPSite)] = site;
				spwebTemplate.UpgradeContext[typeof(SPWeb)] = web;
				if (fRootWebs)
				{
					session.Log.DebugTag(2454496U, string.Format(CultureInfo.InvariantCulture, "Found root web/site collection template {0} (lcid: {1}) for [{2}] in ContentDatabase {3}.", new object[]
					{
						spwebTemplate.Name,
						lcid,
						SPUpgradeSession.ObjectTitle(web),
						contentDatabase.Name
					}));
				}
				else
				{
					session.Log.DebugTag(2454497U, string.Format(CultureInfo.InvariantCulture, "Found subweb template {0} (lcid: {1}) for [{2}] in ContentDatabase {3}.", new object[]
					{
						spwebTemplate.Name,
						lcid,
						SPUpgradeSession.ObjectTitle(web),
						contentDatabase.Name
					}));
				}
				spwebTemplate.UpgradeRootWebs = fRootWebs;
				list.Add(spwebTemplate);
			}
			else
			{
				session.Log.WarningTag(2454498U, string.Format(CultureInfo.InvariantCulture, "WebTemplate ID {0} (Name: {1}, lcid: {2}) for [{3}], provisioned in ContentDatabase {4}, is missing.", new object[]
				{
					web.WebTemplateId,
					web.WebTemplate,
					lcid,
					SPUpgradeSession.ObjectTitle(web),
					contentDatabase.Name
				}));
			}
			checked
			{
				if (SPWebTemplate.LanguageReplacementMapping.ContainsKey((int)lcid))
				{
					session.Log.WarningTag(22040605U, string.Format(CultureInfo.InvariantCulture, "Language ID {0} is not supported. It has been replaced with new language ID {1}. Please install new language package and re-run upgrade", new object[]
					{
						lcid,
						SPWebTemplate.LanguageReplacementMapping[(int)lcid]
					}));
				}
				return list;
			}
		}

		// Token: 0x0601ED23 RID: 126243 RVA: 0x00A9CA5C File Offset: 0x00A9AC5C
		private void EnsureMaintenanceLogFeature()
		{
			try
			{
				Guid maintenanceLogs = FeatureIds.MaintenanceLogs;
				Version version = Version.Parse("15.0.1.0");
				base.Log.VerboseTag(2454499U, "Ensuring maintenance log feature.");
				SPFeature spfeature = base.Site.RootWeb.Features[maintenanceLogs];
				if (spfeature == null)
				{
					base.Log.VerboseTag(2454528U, "Attempting to activate maintenance log feature.");
					base.Site.RootWeb.Features.Add(maintenanceLogs);
				}
				else if (spfeature.Version < version)
				{
					base.Log.VerboseTag(2454529U, "Attempting to deactivate maintenance log feature.");
					base.Site.RootWeb.Features.Remove(maintenanceLogs);
					base.Log.VerboseTag(2454530U, "Attempting to reactivate maintenance log feature.");
					base.Site.RootWeb.Features.Add(maintenanceLogs);
				}
				base.SiteSession.MaintenanceLogsEnsured = true;
			}
			catch (SPException ex)
			{
				base.Log.ErrorTag(2454531U, "Could not ensure maintenance log feature. Not logging to content database.", ex);
			}
		}
	}
}
