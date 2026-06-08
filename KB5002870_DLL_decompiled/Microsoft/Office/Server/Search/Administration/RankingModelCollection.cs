using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.Search.Administration;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
public sealed class RankingModelCollection : IEnumerable
{
	private Dictionary<Guid, RankingModel> rankingModels;

	private List<RankingModel> allRankingModels;

	private RankingManager rankingManager;

	private bool isPopulated;

	public RankingModel this[Guid id]
	{
		get
		{
			if (rankingModels.ContainsKey(id))
			{
				return rankingModels[id];
			}
			throw new KeyNotFoundException(id.ToString());
		}
	}

	public int Count => rankingModels.Count;

	internal RankingModelCollection(RankingManager rankingManager)
	{
		this.rankingManager = rankingManager;
		Populate();
	}

	internal List<RankingModel>.Enumerator GetEnumeratorInternal()
	{
		EnsurePopulated();
		return allRankingModels.GetEnumerator();
	}

	private void EnsurePopulated()
	{
		if (!isPopulated)
		{
			Populate();
		}
	}

	private void Populate()
	{
		allRankingModels = rankingManager.GetRankingModels();
		rankingModels = new Dictionary<Guid, RankingModel>();
		foreach (RankingModel allRankingModel in allRankingModels)
		{
			allRankingModel.rankingManager = rankingManager;
			if (!rankingModels.ContainsKey(allRankingModel.ID))
			{
				rankingModels.Add(allRankingModel.ID, allRankingModel);
			}
		}
		isPopulated = true;
	}

	public IEnumerator GetEnumerator()
	{
		return new RankingModelsEnumerator(this);
	}

	public RankingModel CreateFromXML(string rankingModelXml)
	{
		EnsurePopulated();
		RankingModel rankingModel = new RankingModel(rankingManager, rankingModelXml);
		rankingManager.AddRankingModel(rankingModel);
		rankingModels.Add(rankingModel.ID, rankingModel);
		return rankingModel;
	}

	internal void Remove(RankingModel model)
	{
		EnsurePopulated();
		rankingManager.RemoveRankingModel(model);
		rankingModels.Remove(model.ID);
	}
}
