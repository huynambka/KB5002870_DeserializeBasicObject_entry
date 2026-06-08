using System.Collections.Generic;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class Scenario
{
	public List<ScenarioDimension> Dimensions { get; set; }

	public string Name { get; set; }
}
