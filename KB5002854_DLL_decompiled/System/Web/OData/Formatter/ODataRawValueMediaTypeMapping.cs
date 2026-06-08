using System.Linq;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Web.Http;
using System.Web.OData.Extensions;
using System.Web.OData.Routing;
using Microsoft.OData.UriParser;

namespace System.Web.OData.Formatter;

public abstract class ODataRawValueMediaTypeMapping : MediaTypeMapping
{
	protected ODataRawValueMediaTypeMapping(string mediaType)
		: base(mediaType)
	{
	}

	public override double TryMatchMediaType(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		return (IsRawValueRequest(request) && IsMatch(GetProperty(request))) ? 1 : 0;
	}

	protected abstract bool IsMatch(PropertySegment propertySegment);

	internal static bool IsRawValueRequest(HttpRequestMessage request)
	{
		ODataPath path = request.ODataProperties().Path;
		if (path != null)
		{
			return path.Segments.LastOrDefault() is ValueSegment;
		}
		return false;
	}

	private static PropertySegment GetProperty(HttpRequestMessage request)
	{
		ODataPath path = request.ODataProperties().Path;
		if (path == null || path.Segments.Count < 2)
		{
			return null;
		}
		ODataPathSegment obj = path.Segments[path.Segments.Count - 2];
		return (PropertySegment)(object)((obj is PropertySegment) ? obj : null);
	}
}
