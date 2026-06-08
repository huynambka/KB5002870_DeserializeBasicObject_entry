namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class SpoSearchRequest
{
	public SpoMultiGeoConfiguration MultiGeoConfiguration { get; set; }

	public string RawSpoRequestBody { get; set; }

	public PersonalRelevanceContext PersonalRelevanceContext { get; set; }

	public SpoWarmupMode WarmupMode { get; set; }

	public string ExoToken { get; set; }

	public SearchFarmEndpointType SearchFarmEndpointConfiguration { get; set; }

	public string Scenario { get; set; }

	public SpoSearchRequest()
	{
		WarmupMode = SpoWarmupMode.None;
	}
}
