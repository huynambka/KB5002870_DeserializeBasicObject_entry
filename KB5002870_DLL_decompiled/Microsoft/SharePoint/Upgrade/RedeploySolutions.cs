using System;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("4.0.9.0")]
internal class RedeploySolutions : SPServerAction
{
	public override string Description => "Deploys the solutions so that files are deployed under the new setup directory.";

	public override void Upgrade()
	{
		SPServer sPServer = base.UpgradableObject as SPServer;
		base.Log.DebugTag(2455242u, "Redeploying solutions in the farm.");
		foreach (SPSolution solution in sPServer.Farm.Solutions)
		{
			base.Log.DebugTag(2455243u, string.Format(CultureInfo.InvariantCulture, "Checking solution {0}", new object[1] { solution.Name }));
			SPSolutionLanguagePack languagePack = solution.GetLanguagePack(0u);
			if (languagePack == null)
			{
				continue;
			}
			if (languagePack.DeploymentConfigs.Count > 0)
			{
				string text = string.Empty;
				try
				{
					languagePack.Synchronize();
					if (languagePack.LastOperationResult != SPSolutionOperationResult.DeploymentSucceeded)
					{
						text = languagePack.LastOperationResultDescription + " : " + languagePack.LastOperationDetails;
					}
					else
					{
						base.Log.DebugTag(2455244u, SPResource.GetString("SolutionDeploymentSucceeded"));
					}
				}
				catch (Exception ex)
				{
					text = ex.Message;
				}
				if (text.Length > 0)
				{
					base.Log.ErrorTag(2455245u, string.Format(CultureInfo.InvariantCulture, "Solution {0} failed to synchronize. Error message - {1}.", new object[2] { solution.Name, text }));
					base.Log.ErrorTag(2455246u, string.Format(CultureInfo.InvariantCulture, "Please synchronize it using stsadm -o syncsolution -name {0} command.", new object[1] { solution.Name }));
				}
				foreach (SPSolutionLanguagePack languagePack2 in solution.LanguagePacks)
				{
					text = string.Empty;
					if (languagePack2.LocaleId == 0)
					{
						continue;
					}
					if (languagePack2.DeploymentConfigs.Count > 0)
					{
						try
						{
							languagePack2.Synchronize();
							if (languagePack2.LastOperationResult != SPSolutionOperationResult.DeploymentSucceeded)
							{
								text = languagePack2.LastOperationResultDescription + " : " + languagePack2.LastOperationDetails;
							}
							else
							{
								base.Log.DebugTag(2455247u, SPResource.GetString("SolutionDeploymentSucceeded"));
							}
						}
						catch (Exception ex2)
						{
							text = ex2.Message;
						}
						if (text.Length > 0)
						{
							base.Log.ErrorTag(2455248u, string.Format(CultureInfo.InvariantCulture, "LanguagePack {0} for Solution {1} failed to synchronize. Error message - {2}.", new object[3] { languagePack2.LocaleId, solution.Name, text }));
							base.Log.ErrorTag(2455249u, string.Format(CultureInfo.InvariantCulture, "Please synchronize it using stsadm -o syncsolution -name {0} -lcid {1} command.", new object[2] { solution.Name, languagePack2.LocaleId }));
						}
					}
					else
					{
						base.Log.DebugTag(2455250u, string.Format(CultureInfo.InvariantCulture, "Skipping language pack {0} for solution {1} because it is not deployed in the farm.", new object[2] { languagePack2.LocaleId, solution.Name }));
					}
				}
			}
			else
			{
				base.Log.DebugTag(2455251u, string.Format(CultureInfo.InvariantCulture, "Skipping solution {0} because it is not deployed in the old farm", new object[1] { solution.Name }));
			}
		}
	}
}
