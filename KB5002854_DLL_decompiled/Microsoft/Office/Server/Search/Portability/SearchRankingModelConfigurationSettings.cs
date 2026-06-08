using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.Office.Server.Search.Portability.Helpers;
using Microsoft.Office.Server.Search.Portability.SearchConfiguration;

namespace Microsoft.Office.Server.Search.Portability;

[DataContract]
internal sealed class SearchRankingModelConfigurationSettings : ISearchConfiguration
{
	[DataMember]
	internal readonly List<string> RankingModels;

	internal SearchRankingModelConfigurationSettings(List<string> rankingModels)
	{
		RankingModels = rankingModels;
	}

	public void Import(ISearchConfigurationPortabilityContext searchConfigurationPortabilityContext, SearchObjectOwner configurationOwner)
	{
		Import(searchConfigurationPortabilityContext.RankingManagerFactory.CreateRankingManager(configurationOwner, RankingFilter.Administration));
	}

	private void Import(RankingManager rankingManager)
	{
		Dictionary<Guid, RankingModel> dictionary = rankingManager.RankingModels.Cast<RankingModel>().ToDictionary((RankingModel rm) => rm.ID);
		foreach (string rankingModel2 in RankingModels)
		{
			RankingModel rankingModel = new RankingModel(rankingManager, rankingModel2);
			if (dictionary.TryGetValue(rankingModel.ID, out var value))
			{
				if (!value.IsBuiltIn)
				{
					value.RankingModelXML = rankingModel2;
					value.Update();
				}
			}
			else
			{
				rankingManager.RankingModels.CreateFromXML(rankingModel2);
			}
		}
	}

	public bool IsEquivalentConfiguration(ISearchConfiguration other)
	{
		if (other is SearchRankingModelConfigurationSettings searchRankingModelConfigurationSettings)
		{
			return !RankingModels.Except(searchRankingModelConfigurationSettings.RankingModels).Any();
		}
		return false;
	}

	public int GetConfigurationEqivalenceConsistentHash()
	{
		return RankingModels.Aggregate(0, (int current, string rankingModel) => current ^ rankingModel.GetHashCode());
	}
}
