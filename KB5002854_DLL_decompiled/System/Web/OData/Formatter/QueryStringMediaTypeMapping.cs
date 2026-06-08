using System.Collections.Specialized;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http;
using System.Web.OData.Properties;

namespace System.Web.OData.Formatter;

public class QueryStringMediaTypeMapping : MediaTypeMapping
{
	private static readonly Type _queryStringMediaTypeMappingType = typeof(QueryStringMediaTypeMapping);

	public string QueryStringParameterName { get; private set; }

	public QueryStringMediaTypeMapping(string queryStringParameterName, string mediaType)
		: base(mediaType)
	{
		if (queryStringParameterName == null)
		{
			throw Error.ArgumentNull("queryStringParameterName");
		}
		QueryStringParameterName = queryStringParameterName;
	}

	public QueryStringMediaTypeMapping(string queryStringParameterName, MediaTypeHeaderValue mediaType)
		: base(mediaType)
	{
		if (queryStringParameterName == null)
		{
			throw Error.ArgumentNull("queryStringParameterName");
		}
		QueryStringParameterName = queryStringParameterName;
	}

	public override double TryMatchMediaType(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		NameValueCollection queryString = GetQueryString(request.RequestUri);
		return DoesQueryStringMatch(queryString) ? 1 : 0;
	}

	private static NameValueCollection GetQueryString(Uri uri)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (uri == null)
		{
			throw Error.InvalidOperation(SRResources.NonNullUriRequiredForMediaTypeMapping, _queryStringMediaTypeMappingType.Name);
		}
		return new FormDataCollection(uri).ReadAsNameValueCollection();
	}

	private bool DoesQueryStringMatch(NameValueCollection queryString)
	{
		if (queryString != null)
		{
			string text = queryString[QueryStringParameterName];
			if (text != null && MediaTypeHeaderValue.TryParse(text, out var parsedValue) && ((MediaTypeMapping)this).MediaType.Equals(parsedValue))
			{
				return true;
			}
		}
		return false;
	}
}
