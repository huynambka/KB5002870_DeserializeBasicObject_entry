using System;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public abstract class SPFarmAction : SPAction
{
	public SPFarm Farm => base.UpgradableObject as SPFarm;

	public override void Commit()
	{
	}

	public override void Rollback()
	{
	}

	protected static void RemoveSolution(Guid solutionId, IEnumerable<Guid> featureIds, SPFarm farm, SPLog log)
	{
		if (log == null)
		{
			throw new ArgumentNullException("log");
		}
		log.InfoTag(4469895u, "SPFarmAction::RemoveSolution -- Begin. SolutionId = {0}", solutionId);
		if (farm != null)
		{
			SPSolutionCollection solutions = farm.Solutions;
			SPSolution sPSolution = null;
			if (solutions != null)
			{
				sPSolution = solutions.GetValue<SPSolution>(solutionId);
			}
			if (sPSolution != null)
			{
				log.InfoTag(4469896u, "SPFarmAction::RemoveSolution -- Found solution with id '{0}', Name '{1}'. Removing.", solutionId, sPSolution.Name);
				if (featureIds != null)
				{
					foreach (Guid featureId in featureIds)
					{
						log.InfoTag(4469897u, "SPFarmAction::RemoveSolution -- Cleaning up solution association for feature {0}.", featureId);
						SPFeatureDefinition sPFeatureDefinition = null;
						if (farm.FeatureDefinitions != null)
						{
							sPFeatureDefinition = farm.FeatureDefinitions.GetValue<SPFeatureDefinition>(featureId);
						}
						if (sPFeatureDefinition != null)
						{
							if (sPFeatureDefinition.SolutionId == solutionId || sPFeatureDefinition.SolutionId == Guid.Empty)
							{
								log.InfoTag(4469898u, "SPFarmAction::RemoveSolution -- Found feature {0}. Removing solutionid.", featureId);
								sPFeatureDefinition.RemoveSolutionId();
								sPFeatureDefinition.Update();
								log.InfoTag(4469899u, "SPFarmAction::RemoveSolution -- Found feature {0}. Removed solutionid.", featureId);
							}
							else
							{
								log.WarningTag(4469900u, "SPFarmAction::RemoveSolution -- The feature {0} is associated wit a different solution '{1}'. Ignoring.", featureId, sPFeatureDefinition.SolutionId);
							}
						}
						else
						{
							log.InfoTag(4469901u, "SPFarmAction::RemoveSolution -- Feature with id {0} not found in the farm. Skipping", featureId);
						}
						log.InfoTag(4469902u, "SPFarmAction::RemoveSolution -- Cleaned up solution association for feature {0}.", featureId);
					}
				}
				else
				{
					log.InfoTag(4469903u, "SPFarmAction::RemoveSolution -- No features requiring solution dis-association provided.");
				}
				if (sPSolution.LanguagePacks != null && sPSolution.LanguagePacks.Count > 0)
				{
					log.InfoTag(4469904u, "SPFarmAction::RemoveSolution -- Solution has {0} language packs. Removing one by one.", sPSolution.LanguagePacks.Count);
					List<uint> list = new List<uint>();
					foreach (SPSolutionLanguagePack languagePack in sPSolution.LanguagePacks)
					{
						list.Add(languagePack.LocaleId);
					}
					for (int num = list.Count - 1; num >= 0; num--)
					{
						log.InfoTag(4469905u, "SPFarmAction::RemoveSolution -- Removing language pack with locale id {0}.", list[num]);
						solutions.Remove(sPSolution.Name, list[num]);
						log.InfoTag(4469906u, "SPFarmAction::RemoveSolution -- Removed language pack with locale id {0}.", list[num]);
					}
					log.InfoTag(4469907u, "SPFarmAction::RemoveSolution -- Removed solution '{0}'.", solutionId);
				}
				else
				{
					log.InfoTag(4469908u, "SPFarmAction::RemoveSolution -- Solution does not hav any Language Packs. Calling .Delete().");
					sPSolution.Delete();
				}
				log.InfoTag(4469909u, "SPFarmAction::RemoveSolution -- Removed solution with id {0}.", solutionId);
			}
			else
			{
				log.InfoTag(4469910u, "SPFarmAction::RemoveSolution -- Solution with id {0} was not found in the farm. Nothing to remove.", solutionId);
			}
		}
		else
		{
			log.InfoTag(4469911u, "SPFarmAction::RemoveSolution -- Farm is null. Skipping solution delete");
		}
		log.InfoTag(4469912u, "SPFarmAction::RemoveSolution -- End. SolutionId = {0}", solutionId);
	}
}
