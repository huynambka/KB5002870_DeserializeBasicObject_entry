using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032DE RID: 13022
	[TargetSchemaVersion("4.0.9.0")]
	internal class RedeploySolutions : SPServerAction
	{
		// Token: 0x17009E77 RID: 40567
		// (get) Token: 0x0601EAC2 RID: 125634 RVA: 0x00A8A446 File Offset: 0x00A88646
		public override string Description
		{
			get
			{
				return "Deploys the solutions so that files are deployed under the new setup directory.";
			}
		}

		// Token: 0x0601EAC3 RID: 125635 RVA: 0x00A8A450 File Offset: 0x00A88650
		public override void Upgrade()
		{
			SPServer spserver = base.UpgradableObject as SPServer;
			base.Log.DebugTag(2455242U, "Redeploying solutions in the farm.");
			foreach (SPSolution spsolution in spserver.Farm.Solutions)
			{
				base.Log.DebugTag(2455243U, string.Format(CultureInfo.InvariantCulture, "Checking solution {0}", new object[] { spsolution.Name }));
				SPSolutionLanguagePack languagePack = spsolution.GetLanguagePack(0U);
				if (!(languagePack == null))
				{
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
								base.Log.DebugTag(2455244U, SPResource.GetString("SolutionDeploymentSucceeded", new object[0]));
							}
						}
						catch (Exception ex)
						{
							text = ex.Message;
						}
						if (text.Length > 0)
						{
							base.Log.ErrorTag(2455245U, string.Format(CultureInfo.InvariantCulture, "Solution {0} failed to synchronize. Error message - {1}.", new object[] { spsolution.Name, text }));
							base.Log.ErrorTag(2455246U, string.Format(CultureInfo.InvariantCulture, "Please synchronize it using stsadm -o syncsolution -name {0} command.", new object[] { spsolution.Name }));
						}
						using (IEnumerator<SPSolutionLanguagePack> enumerator2 = spsolution.LanguagePacks.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								SPSolutionLanguagePack spsolutionLanguagePack = enumerator2.Current;
								text = string.Empty;
								if (spsolutionLanguagePack.LocaleId != 0U)
								{
									if (spsolutionLanguagePack.DeploymentConfigs.Count > 0)
									{
										try
										{
											spsolutionLanguagePack.Synchronize();
											if (spsolutionLanguagePack.LastOperationResult != SPSolutionOperationResult.DeploymentSucceeded)
											{
												text = spsolutionLanguagePack.LastOperationResultDescription + " : " + spsolutionLanguagePack.LastOperationDetails;
											}
											else
											{
												base.Log.DebugTag(2455247U, SPResource.GetString("SolutionDeploymentSucceeded", new object[0]));
											}
										}
										catch (Exception ex2)
										{
											text = ex2.Message;
										}
										if (text.Length > 0)
										{
											base.Log.ErrorTag(2455248U, string.Format(CultureInfo.InvariantCulture, "LanguagePack {0} for Solution {1} failed to synchronize. Error message - {2}.", new object[] { spsolutionLanguagePack.LocaleId, spsolution.Name, text }));
											base.Log.ErrorTag(2455249U, string.Format(CultureInfo.InvariantCulture, "Please synchronize it using stsadm -o syncsolution -name {0} -lcid {1} command.", new object[] { spsolution.Name, spsolutionLanguagePack.LocaleId }));
										}
									}
									else
									{
										base.Log.DebugTag(2455250U, string.Format(CultureInfo.InvariantCulture, "Skipping language pack {0} for solution {1} because it is not deployed in the farm.", new object[] { spsolutionLanguagePack.LocaleId, spsolution.Name }));
									}
								}
							}
							continue;
						}
					}
					base.Log.DebugTag(2455251U, string.Format(CultureInfo.InvariantCulture, "Skipping solution {0} because it is not deployed in the old farm", new object[] { spsolution.Name }));
				}
			}
		}
	}
}
