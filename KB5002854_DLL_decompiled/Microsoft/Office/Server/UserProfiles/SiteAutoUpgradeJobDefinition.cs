using System.Collections.Generic;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;

namespace Microsoft.Office.Server.UserProfiles;

internal abstract class SiteAutoUpgradeJobDefinition : SPFilteredSitesJobDefinition
{
	public const uint DefaultUpgradeWaitDays = 90u;

	protected Dictionary<string, bool> subscriptionsDueToUpgrade;

	protected abstract int ExpectedTemplateId { get; }

	protected abstract ExpFeatureId ExperimentFeatureId { get; }

	protected HashSet<int> InstalledLanguages
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	protected abstract int TargetVersion { get; }

	public SiteAutoUpgradeJobDefinition()
	{
	}

	public SiteAutoUpgradeJobDefinition(string jobName, SPWebApplication webApplication)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
	}

	public override void ProcessSite(SPSite site, SPJobState jobState)
	{
	}

	protected bool CheckTemplate(SPSite site)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal bool ShouldV2VUpgradeSite(SPSite site, int targetVersion)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	protected abstract bool CustomUpgradeCheck(SPSite site);

	internal bool CanV2VUpgradeSite(SPSite site, int targetVersion, HashSet<int> installedLanguages)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	internal static void V2VUpgradeSiteWithHealthCheck(SPSite site, bool queueOnly, bool sendEmail)
	{
	}

	internal static HashSet<int> GetInstalledLanguages(int targetVersion)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
