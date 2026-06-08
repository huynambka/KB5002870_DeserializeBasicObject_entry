using System.Runtime.Serialization;

namespace Microsoft.Ceres.SearchCore.Query.MarsLookupComponent.LookupService;

[DataContract]
public class GraphRankingFeatureData
{
	[DataMember(Name = "action")]
	public int Action;

	[DataMember(Name = "weight")]
	public double Weight;

	[DataMember(Name = "function", IsRequired = true)]
	public string Function;

	[DataMember(Name = "edgeCombination")]
	public string EdgeCombination;

	[OnDeserializing]
	private void OnDeserializing(StreamingContext context)
	{
		SetDefaults();
	}

	private void SetDefaults()
	{
		Action = -1;
		Weight = 1.0;
		EdgeCombination = "max";
	}
}
