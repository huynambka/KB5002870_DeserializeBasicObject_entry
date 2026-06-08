using System;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.RankerTuning;

[Serializable]
public sealed class TunableRankingModel
{
	public Guid Id;

	public string Name;

	public bool IsBuiltIn;

	public Guid BaseModelId;

	public Guid SourceId;

	public DateTime LastModified;

	public Guid LastSavedModelId;

	public string[] StaticFeaturesToTune;

	public string[] DynamicFeaturesToTune;

	public int SessionId;

	public static char SemiColon = ';';

	internal bool IsInitialised
	{
		get
		{
			if (Id != Guid.Empty)
			{
				if (!IsBuiltIn)
				{
					return BaseModelId != Guid.Empty;
				}
				return true;
			}
			return false;
		}
	}

	public TunableRankingModel()
	{
		Id = Guid.Empty;
		Name = string.Empty;
		IsBuiltIn = false;
		BaseModelId = Guid.Empty;
		LastModified = DateTime.MinValue;
		LastSavedModelId = Guid.Empty;
		SourceId = Guid.Empty;
		StaticFeaturesToTune = new string[0];
		DynamicFeaturesToTune = new string[0];
	}

	public TunableRankingModel(RankingModel rankingModel)
	{
		Id = rankingModel.ID;
		Name = rankingModel.Name;
		IsBuiltIn = rankingModel.IsBuiltIn;
		BaseModelId = Guid.Empty;
		SourceId = rankingModel.ResultSourceId;
		LastModified = rankingModel.LastModified;
		StaticFeaturesToTune = new string[0];
		DynamicFeaturesToTune = new string[0];
		SessionId = -1;
	}

	public TunableRankingModel(Guid Id, string Name, bool IsBuiltIn, Guid BaseModelId, DateTime LastModified, Guid LastSavedModelId, Guid SourceId, string selectedStaticFeatures, string selectedStreams, int sessionId)
	{
		this.Id = Id;
		this.Name = Name;
		this.IsBuiltIn = IsBuiltIn;
		this.BaseModelId = BaseModelId;
		this.SourceId = SourceId;
		this.LastModified = LastModified;
		this.LastSavedModelId = LastSavedModelId;
		StaticFeaturesToTune = selectedStaticFeatures.Split(SemiColon);
		DynamicFeaturesToTune = selectedStreams.Split(SemiColon);
		SessionId = sessionId;
	}
}
