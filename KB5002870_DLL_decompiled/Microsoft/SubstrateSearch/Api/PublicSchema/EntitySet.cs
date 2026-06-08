using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class EntitySet
{
	public EntityType? Type { get; set; }

	public List<ResultSet> ResultSets { get; set; }
}
