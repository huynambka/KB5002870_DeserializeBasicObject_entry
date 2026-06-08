using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade
{
	// Token: 0x020031BB RID: 12731
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
	public abstract class SPFarmAction : SPAction
	{
		// Token: 0x17009D25 RID: 40229
		// (get) Token: 0x0601E6D6 RID: 124630 RVA: 0x00A7A964 File Offset: 0x00A78B64
		public SPFarm Farm
		{
			get
			{
				return base.UpgradableObject as SPFarm;
			}
		}

		// Token: 0x0601E6D7 RID: 124631 RVA: 0x00A7A97E File Offset: 0x00A78B7E
		public override void Commit()
		{
		}

		// Token: 0x0601E6D8 RID: 124632 RVA: 0x00A7A980 File Offset: 0x00A78B80
		public override void Rollback()
		{
		}

		// Token: 0x0601E6D9 RID: 124633 RVA: 0x00A7A984 File Offset: 0x00A78B84
		protected static void RemoveSolution(Guid solutionId, IEnumerable<Guid> featureIds, SPFarm farm, SPLog log)
		{
			if (log == null)
			{
				throw new ArgumentNullException("log");
			}
			log.InfoTag(4469895U, "SPFarmAction::RemoveSolution -- Begin. SolutionId = {0}", new object[] { solutionId });
			if (farm != null)
			{
				SPSolutionCollection solutions = farm.Solutions;
				SPSolution spsolution = null;
				if (solutions != null)
				{
					spsolution = solutions.GetValue<SPSolution>(solutionId);
				}
				if (spsolution != null)
				{
					log.InfoTag(4469896U, "SPFarmAction::RemoveSolution -- Found solution with id '{0}', Name '{1}'. Removing.", new object[] { solutionId, spsolution.Name });
					if (featureIds != null)
					{
						using (IEnumerator<Guid> enumerator = featureIds.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								Guid guid = enumerator.Current;
								log.InfoTag(4469897U, "SPFarmAction::RemoveSolution -- Cleaning up solution association for feature {0}.", new object[] { guid });
								SPFeatureDefinition spfeatureDefinition = null;
								if (farm.FeatureDefinitions != null)
								{
									spfeatureDefinition = farm.FeatureDefinitions.GetValue<SPFeatureDefinition>(guid);
								}
								if (spfeatureDefinition != null)
								{
									if (spfeatureDefinition.SolutionId == solutionId || spfeatureDefinition.SolutionId == Guid.Empty)
									{
										log.InfoTag(4469898U, "SPFarmAction::RemoveSolution -- Found feature {0}. Removing solutionid.", new object[] { guid });
										spfeatureDefinition.RemoveSolutionId();
										spfeatureDefinition.Update();
										log.InfoTag(4469899U, "SPFarmAction::RemoveSolution -- Found feature {0}. Removed solutionid.", new object[] { guid });
									}
									else
									{
										log.WarningTag(4469900U, "SPFarmAction::RemoveSolution -- The feature {0} is associated wit a different solution '{1}'. Ignoring.", new object[] { guid, spfeatureDefinition.SolutionId });
									}
								}
								else
								{
									log.InfoTag(4469901U, "SPFarmAction::RemoveSolution -- Feature with id {0} not found in the farm. Skipping", new object[] { guid });
								}
								log.InfoTag(4469902U, "SPFarmAction::RemoveSolution -- Cleaned up solution association for feature {0}.", new object[] { guid });
							}
							goto IL_020B;
						}
					}
					log.InfoTag(4469903U, "SPFarmAction::RemoveSolution -- No features requiring solution dis-association provided.");
					IL_020B:
					if (spsolution.LanguagePacks != null && spsolution.LanguagePacks.Count > 0)
					{
						log.InfoTag(4469904U, "SPFarmAction::RemoveSolution -- Solution has {0} language packs. Removing one by one.", new object[] { spsolution.LanguagePacks.Count });
						List<uint> list = new List<uint>();
						foreach (SPSolutionLanguagePack spsolutionLanguagePack in spsolution.LanguagePacks)
						{
							list.Add(spsolutionLanguagePack.LocaleId);
						}
						for (int i = list.Count - 1; i >= 0; i--)
						{
							log.InfoTag(4469905U, "SPFarmAction::RemoveSolution -- Removing language pack with locale id {0}.", new object[] { list[i] });
							solutions.Remove(spsolution.Name, list[i]);
							log.InfoTag(4469906U, "SPFarmAction::RemoveSolution -- Removed language pack with locale id {0}.", new object[] { list[i] });
						}
						log.InfoTag(4469907U, "SPFarmAction::RemoveSolution -- Removed solution '{0}'.", new object[] { solutionId });
					}
					else
					{
						log.InfoTag(4469908U, "SPFarmAction::RemoveSolution -- Solution does not hav any Language Packs. Calling .Delete().");
						spsolution.Delete();
					}
					log.InfoTag(4469909U, "SPFarmAction::RemoveSolution -- Removed solution with id {0}.", new object[] { solutionId });
				}
				else
				{
					log.InfoTag(4469910U, "SPFarmAction::RemoveSolution -- Solution with id {0} was not found in the farm. Nothing to remove.", new object[] { solutionId });
				}
			}
			else
			{
				log.InfoTag(4469911U, "SPFarmAction::RemoveSolution -- Farm is null. Skipping solution delete");
			}
			log.InfoTag(4469912U, "SPFarmAction::RemoveSolution -- End. SolutionId = {0}", new object[] { solutionId });
		}
	}
}
