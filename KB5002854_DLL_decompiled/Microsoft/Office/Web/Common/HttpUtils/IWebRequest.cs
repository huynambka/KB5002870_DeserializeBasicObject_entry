using System;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common.HttpUtils;

public interface IWebRequest
{
	RequestCachePolicy CachePolicy { get; set; }

	string Method { get; set; }

	Uri RequestUri { get; }

	string ConnectionGroupName { get; set; }

	WebHeaderCollection Headers { get; set; }

	long ContentLength { get; set; }

	string ContentType { get; set; }

	ICredentials Credentials { get; set; }

	bool UseDefaultCredentials { get; set; }

	IWebProxy Proxy { get; set; }

	bool PreAuthenticate { get; set; }

	int Timeout { get; set; }

	Stream GetRequestStream();

	IWebResponse GetResponse();

	IAsyncResult BeginGetResponse(AsyncCallback callback, object state);

	IWebResponse EndGetResponse(IAsyncResult asyncResult);

	IAsyncResult BeginGetRequestStream(AsyncCallback callback, object state);

	Stream EndGetRequestStream(IAsyncResult asyncResult);

	Task<Stream> GetRequestStreamAsync();

	Task<IWebResponse> GetResponseAsync();

	void Abort();
}
