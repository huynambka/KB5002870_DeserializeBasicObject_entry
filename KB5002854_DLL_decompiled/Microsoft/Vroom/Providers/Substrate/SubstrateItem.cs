namespace Microsoft.Vroom.Providers.Substrate;

public class SubstrateItem
{
	public string Id { get; set; }

	public SharingDetail LastShared { get; set; }

	public ResourceReference ResourceReference { get; set; }

	public string SharingSubject { get; set; }

	public ResourceVisualization ResourceVisualization { get; set; }

	public ResourceStatistics ResourceStatistics { get; set; }

	public SharePointResourceDetails SharePointResourceDetails { get; set; }
}
