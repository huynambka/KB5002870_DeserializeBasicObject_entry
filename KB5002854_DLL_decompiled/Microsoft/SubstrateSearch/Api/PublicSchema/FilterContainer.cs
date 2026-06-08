namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class FilterContainer
{
	public OrFilter Or { get; set; }

	public RangeFilter Range { get; set; }

	public TermFilter Term { get; set; }
}
