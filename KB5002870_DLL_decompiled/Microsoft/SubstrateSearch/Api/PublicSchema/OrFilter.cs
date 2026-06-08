using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class OrFilter : Filter
{
	public List<FilterContainer> Filters { get; set; }
}
