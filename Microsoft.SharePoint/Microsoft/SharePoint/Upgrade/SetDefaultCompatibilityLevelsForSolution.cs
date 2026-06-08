using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020032E6 RID: 13030
	[TargetSchemaVersion("15.0.4.0")]
	internal class SetDefaultCompatibilityLevelsForSolution : SPServerAction
	{
		// Token: 0x17009E7F RID: 40575
		// (get) Token: 0x0601EADA RID: 125658 RVA: 0x00A8AD49 File Offset: 0x00A88F49
		public override string Description
		{
			get
			{
				return "Add compatibility level(s) for the deployed solutions.";
			}
		}

		// Token: 0x0601EADB RID: 125659 RVA: 0x00A8AD50 File Offset: 0x00A88F50
		public override void Upgrade()
		{
			SPServer spserver = base.UpgradableObject as SPServer;
			base.Log.DebugTag(2458514U, "Redeploying solutions in the farm.");
			foreach (SPSolution spsolution in spserver.Farm.Solutions)
			{
				base.Log.DebugTag(2458515U, string.Format(CultureInfo.InvariantCulture, "Checking solution {0}", new object[] { spsolution.Name }));
				SPSolutionLanguagePack languagePack = spsolution.GetLanguagePack(0U);
				if (!(languagePack == null))
				{
					if (languagePack.DeploymentConfigs.Count > 0)
					{
						List<int> list = languagePack.CompatibilityLevels;
						if (!list.Contains(16))
						{
							list.Add(16);
						}
						languagePack.CompatibilityLevels = list;
						using (IEnumerator<SPSolutionLanguagePack> enumerator2 = spsolution.LanguagePacks.GetEnumerator())
						{
							while (enumerator2.MoveNext())
							{
								SPSolutionLanguagePack spsolutionLanguagePack = enumerator2.Current;
								if (spsolutionLanguagePack.LocaleId != 0U)
								{
									list = spsolutionLanguagePack.CompatibilityLevels;
									if (!list.Contains(16))
									{
										list.Add(16);
									}
									spsolutionLanguagePack.CompatibilityLevels = list;
								}
							}
							continue;
						}
					}
					base.Log.DebugTag(2458516U, string.Format(CultureInfo.InvariantCulture, "Skipping solution {0} because it is not deployed in the old farm", new object[] { spsolution.Name }));
				}
			}
		}
	}
}
