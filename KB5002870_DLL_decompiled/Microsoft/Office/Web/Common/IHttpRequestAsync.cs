using System;
using System.Collections.Generic;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace Microsoft.Office.Web.Common;

public interface IHttpRequestAsync : IDisposable
{
	X509Certificate2 ClientCertificate { get; set; }

	string ContentType { get; set; }

	CookieContainer CookieContainer { get; set; }

	bool ReadWebExceptionResponse { get; set; }

	bool AllowAutoRedirect { get; set; }

	List<HttpStatusCode> IgnorableHttpStatusCodes { get; }

	string Url { get; }

	Task<HttpRequestAsyncResult> StartAsTask(Exception delayedException, object state = null);
}
