using System.Net.Http;
using System.Net.Http.Formatting;

namespace System.Web.Http.Tracing;

internal interface IFormatterTracer
{
	HttpRequestMessage Request { get; }

	MediaTypeFormatter InnerFormatter { get; }
}
