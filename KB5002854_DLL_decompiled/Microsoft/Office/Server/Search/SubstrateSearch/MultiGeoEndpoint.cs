using System;
using Newtonsoft.Json;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

public class MultiGeoEndpoint
{
	public string DataLocation { get; set; }

	public Uri Endpoint { get; set; }

	public Guid SourceId { get; set; }

	public string SearchFarmEndpoint { get; set; }

	public string AfdEndpoint { get; set; }

	public Guid SiteId { get; set; }

	public Guid WebId { get; set; }

	public MultiGeoEndpoint(string geoLocation, Uri endpoint, Guid sourceId)
	{
		DataLocation = geoLocation;
		Endpoint = endpoint;
		SourceId = sourceId;
	}

	[JsonConstructor]
	internal MultiGeoEndpoint(string dataLocation, Uri endpoint, string sourceId)
		: this(dataLocation, endpoint, Guid.Empty)
	{
		if (Guid.TryParse(sourceId, out var result))
		{
			SourceId = result;
		}
	}

	internal MultiGeoEndpoint(string dataLocation, Uri endpoint, string sourceId, string searchFarmEndpoint, string afdEndpoint, Guid siteId, Guid webId)
		: this(dataLocation, endpoint, Guid.Empty)
	{
		if (Guid.TryParse(sourceId, out var result))
		{
			SourceId = result;
		}
		SearchFarmEndpoint = searchFarmEndpoint;
		AfdEndpoint = afdEndpoint;
		SiteId = siteId;
		WebId = webId;
	}
}
