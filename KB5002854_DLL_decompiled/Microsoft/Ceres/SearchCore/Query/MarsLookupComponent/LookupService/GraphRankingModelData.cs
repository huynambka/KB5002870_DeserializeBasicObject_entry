using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

[DataContract]
public class GraphRankingModelData
{
	[DataMember(Name = "features", IsRequired = true)]
	public IEnumerable<GraphRankingFeatureData> Features;

	[DataMember(Name = "actorCombination")]
	public string ActorCombination;

	[DataMember(Name = "featureCombination")]
	public string FeatureCombination;

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		SetDefaults();
	}

	private void SetDefaults()
	{
		ActorCombination = "max";
		FeatureCombination = "max";
	}
}
