using System;

namespace Microsoft.SubstrateSearch.Api.PublicSchema;

public class SpoMultiGeoTarget
{
	public string Name { get; set; }

	public Uri Endpoint { get; set; }

	public Guid SourceId { get; set; }

	public string Token { get; set; }

	public string GeoLocation { get; set; }
}
