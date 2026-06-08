using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Library;

namespace Microsoft.SharePoint.Upgrade;

[ActionBaseType(typeof(SPSiteWssAction))]
[Guid("43B447BB-40EA-4f88-9356-A0229008AFE7")]
[Phase(0)]
[TargetSchemaVersion("15.0.36.0")]
[TargetUpgradableObject(typeof(SPSite))]
internal sealed class SPSiteWssSequence : SPSiteSequence
{
	public override bool NeedsUpgrade => base.NeedsUpgrade;

	public override void PreUpgrade()
	{
		EnsureMaintenanceLogFeature();
		base.PreUpgrade();
	}

	public override void Upgrade()
	{
		base.Upgrade();
	}

	public override void AddNextLevelObjects()
	{
		base.AddNextLevelObjects();
		SPWebWssBuffer sPWebWssBuffer = new SPWebWssBuffer(this, base.Session);
		sPWebWssBuffer.AddNextLevelObjects();
	}

	public override void PostUpgrade()
	{
		base.PostUpgrade();
	}

	internal static List<SPWebTemplate> GetWebTemplates(bool fRootWebs, SPContentDatabase contentDatabase, SPWeb web, SPUpgradeSession session)
	{
		List<SPWebTemplate> list = new List<SPWebTemplate>();
		SPSite site = web.Site;
		int cl = (session.V2VSiteUpgrade ? 15 : site.CompatibilityLevel);
		uint lcid = web.Language;
		SPWebTemplateCollection sPWebTemplateCollection = null;
		string strXmlWebTemplates = string.Empty;
		try
		{
			SPSecurity.RunAsUser(SPUserToken.SystemAccount, delegate
			{
				using SPRequest sPRequest = SPFarm.RequestNoAuth;
				strXmlWebTemplates = sPRequest.GetWebTemplates(lcid, cl);
			});
			sPWebTemplateCollection = new SPWebTemplateCollection(strXmlWebTemplates, lcid);
		}
		catch (SPException exception)
		{
			session.Log.WarningTag(2454494u, string.Format(CultureInfo.InvariantCulture, "Could not GetWebTemplates for LCID {0}.", new object[1] { lcid }), exception);
		}
		SPWebTemplate sPWebTemplate = null;
		try
		{
			sPWebTemplate = sPWebTemplateCollection[web.WebTemplate];
		}
		catch (ArgumentException ex)
		{
			session.Log.ErrorTag(2454495u, string.Format(CultureInfo.InvariantCulture, "Received exception when querying for WebTemplate ID {0} (Name: {1}, lcid: {2}) for [{3}], provisioned in ContentDatabase {4}: {5}.", web.WebTemplateId, web.WebTemplate, lcid, SPUpgradeSession.ObjectTitle(web), contentDatabase.Name, ex));
		}
		if (sPWebTemplate != null)
		{
			sPWebTemplate.UpgradeContext[typeof(uint)] = lcid;
			sPWebTemplate.UpgradeContext[typeof(SPContentDatabase)] = contentDatabase;
			sPWebTemplate.UpgradeContext[typeof(SPSite)] = site;
			sPWebTemplate.UpgradeContext[typeof(SPWeb)] = web;
			if (fRootWebs)
			{
				session.Log.DebugTag(2454496u, string.Format(CultureInfo.InvariantCulture, "Found root web/site collection template {0} (lcid: {1}) for [{2}] in ContentDatabase {3}.", sPWebTemplate.Name, lcid, SPUpgradeSession.ObjectTitle(web), contentDatabase.Name));
			}
			else
			{
				session.Log.DebugTag(2454497u, string.Format(CultureInfo.InvariantCulture, "Found subweb template {0} (lcid: {1}) for [{2}] in ContentDatabase {3}.", sPWebTemplate.Name, lcid, SPUpgradeSession.ObjectTitle(web), contentDatabase.Name));
			}
			sPWebTemplate.UpgradeRootWebs = fRootWebs;
			list.Add(sPWebTemplate);
		}
		else
		{
			session.Log.WarningTag(2454498u, string.Format(CultureInfo.InvariantCulture, "WebTemplate ID {0} (Name: {1}, lcid: {2}) for [{3}], provisioned in ContentDatabase {4}, is missing.", web.WebTemplateId, web.WebTemplate, lcid, SPUpgradeSession.ObjectTitle(web), contentDatabase.Name));
		}
		checked
		{
			if (SPWebTemplate.LanguageReplacementMapping.ContainsKey((int)lcid))
			{
				session.Log.WarningTag(22040605u, string.Format(CultureInfo.InvariantCulture, "Language ID {0} is not supported. It has been replaced with new language ID {1}. Please install new language package and re-run upgrade", new object[2]
				{
					lcid,
					SPWebTemplate.LanguageReplacementMapping[(int)lcid]
				}));
			}
			return list;
		}
	}

	private void EnsureMaintenanceLogFeature()
	{
		try
		{
			Guid maintenanceLogs = FeatureIds.MaintenanceLogs;
			Version version = Version.Parse("15.0.1.0");
			base.Log.VerboseTag(2454499u, "Ensuring maintenance log feature.");
			SPFeature sPFeature = base.Site.RootWeb.Features[maintenanceLogs];
			if (sPFeature == null)
			{
				base.Log.VerboseTag(2454528u, "Attempting to activate maintenance log feature.");
				base.Site.RootWeb.Features.Add(maintenanceLogs);
			}
			else if (sPFeature.Version < version)
			{
				base.Log.VerboseTag(2454529u, "Attempting to deactivate maintenance log feature.");
				base.Site.RootWeb.Features.Remove(maintenanceLogs);
				base.Log.VerboseTag(2454530u, "Attempting to reactivate maintenance log feature.");
				base.Site.RootWeb.Features.Add(maintenanceLogs);
			}
			base.SiteSession.MaintenanceLogsEnsured = true;
		}
		catch (SPException exception)
		{
			base.Log.ErrorTag(2454531u, "Could not ensure maintenance log feature. Not logging to content database.", exception);
		}
	}
}
