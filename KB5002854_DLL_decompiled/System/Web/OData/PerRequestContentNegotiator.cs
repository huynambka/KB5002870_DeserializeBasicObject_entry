using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Web.OData;

internal class PerRequestContentNegotiator : IContentNegotiator
{
	private IContentNegotiator _innerContentNegotiator;

	public PerRequestContentNegotiator(IContentNegotiator innerContentNegotiator)
	{
		if (innerContentNegotiator == null)
		{
			throw Error.ArgumentNull("innerContentNegotiator");
		}
		_innerContentNegotiator = innerContentNegotiator;
	}

	public ContentNegotiationResult Negotiate(Type type, HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
	{
		MediaTypeHeaderValue mediaTypeHeaderValue = ((request.Content == null) ? null : request.Content.Headers.ContentType);
		List<MediaTypeFormatter> list = new List<MediaTypeFormatter>();
		foreach (MediaTypeFormatter formatter in formatters)
		{
			if (formatter != null)
			{
				list.Add(formatter.GetPerRequestFormatterInstance(type, request, mediaTypeHeaderValue));
			}
		}
		return _innerContentNegotiator.Negotiate(type, request, (IEnumerable<MediaTypeFormatter>)list);
	}
}
