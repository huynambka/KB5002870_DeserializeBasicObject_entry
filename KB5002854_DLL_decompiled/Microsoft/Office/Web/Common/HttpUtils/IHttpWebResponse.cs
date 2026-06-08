using System;
using System.Net;

namespace Microsoft.Office.Web.Common.HttpUtils;

public interface IHttpWebResponse : IWebResponse, IDisposable
{
	CookieCollection Cookies { get; set; }

	string ContentEncoding { get; }

	string CharacterSet { get; }

	string Server { get; }

	DateTime LastModified { get; }

	HttpStatusCode StatusCode { get; }

	string StatusDescription { get; }

	Version ProtocolVersion { get; }

	string Method { get; }

	string GetResponseHeader(string headerName);
}
