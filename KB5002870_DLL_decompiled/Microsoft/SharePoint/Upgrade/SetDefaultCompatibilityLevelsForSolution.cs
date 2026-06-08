using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("15.0.4.0")]
internal class SetDefaultCompatibilityLevelsForSolution : SPServerAction
{
	public override string Description => "Add compatibility level(s) for the deployed solutions.";

	public override void Upgrade()
	{
		SPServer sPServer = base.UpgradableObject as SPServer;
		base.Log.DebugTag(2458514u, "Redeploying solutions in the farm.");
		foreach (SPSolution solution in sPServer.Farm.Solutions)
		{
			base.Log.DebugTag(2458515u, string.Format(CultureInfo.InvariantCulture, "Checking solution {0}", new object[1] { solution.Name }));
			SPSolutionLanguagePack languagePack = solution.GetLanguagePack(0u);
			if (languagePack == null)
			{
				continue;
			}
			if (languagePack.DeploymentConfigs.Count > 0)
			{
				List<int> compatibilityLevels = languagePack.CompatibilityLevels;
				if (!compatibilityLevels.Contains(16))
				{
					compatibilityLevels.Add(16);
				}
				languagePack.CompatibilityLevels = compatibilityLevels;
				foreach (SPSolutionLanguagePack languagePack2 in solution.LanguagePacks)
				{
					if (languagePack2.LocaleId != 0)
					{
						compatibilityLevels = languagePack2.CompatibilityLevels;
						if (!compatibilityLevels.Contains(16))
						{
							compatibilityLevels.Add(16);
						}
						languagePack2.CompatibilityLevels = compatibilityLevels;
					}
				}
			}
			else
			{
				base.Log.DebugTag(2458516u, string.Format(CultureInfo.InvariantCulture, "Skipping solution {0} because it is not deployed in the old farm", new object[1] { solution.Name }));
			}
		}
	}
}
