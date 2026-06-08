using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http;
using System.Web.OData.Extensions;
using System.Web.OData.Routing;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter;

public class ODataCountMediaTypeMapping : MediaTypeMapping
{
	public ODataCountMediaTypeMapping()
		: base("text/plain")
	{
	}

	public override double TryMatchMediaType(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return IsCountRequest(request) ? 1 : 0;
	}

	internal static bool IsCountRequest(HttpRequestMessage request)
	{
		ODataPath path = request.ODataProperties().Path;
		if (path != null)
		{
			return path.Segments.LastOrDefault() is CountSegment;
		}
		return false;
	}
}
