using System;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Microsoft.Vroom.Helpers;

public interface IWebRequestExecutor
{
	Task<bool> ExecuteRequestWithNoResponseBody(Request request, CancellationToken cancellationToken = default(CancellationToken));

	Task<byte[]> ExecuteRequestAndGetBytesAsync(Request request, CancellationToken cancellationToken = default(CancellationToken));

	Task<T> ExecuteRequestAndGetBytesWithCallbackAsync<T>(Request request, Func<HttpWebResponse, byte[], T> onSuccess, Func<T> onExpectedFailure = null);

	Task<T> ExecuteRequestAndDeserializeJsonAsync<T>(Request request, CancellationToken cancellationToken = default(CancellationToken));

	Task<XDocument> ExecuteRequestAndParseXDocumentAsync(Request request, CancellationToken cancellationToken = default(CancellationToken));

	Task<string> ExecuteRequestAndGetStringAsync(Request request, CancellationToken cancellationToken = default(CancellationToken));

	Task<HttpResponseMessage> ExecuteRequestAndGetRawResponseAsync(Request request, CancellationToken cancellationToken = default(CancellationToken));
}
