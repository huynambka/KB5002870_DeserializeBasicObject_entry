namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class Result
{
	public string Id { get; set; }

	public Provenance Provenance { get; set; }

	public string ReferenceId { get; set; }

	public string InstUrlSuffix { get; set; }

	public Result()
	{
		Provenance = Provenance.None;
	}
}
