using System;
using System.IO;
using System.Net;

namespace Microsoft.Office.Web.Common.HttpUtils;

public interface IWebResponse : IDisposable
{
	bool IsFromCache { get; }

	bool IsMutuallyAuthenticated { get; }

	long ContentLength { get; set; }

	string ContentType { get; set; }

	Uri ResponseUri { get; }

	WebHeaderCollection Headers { get; }

	bool SupportsHeaders { get; }

	void Close();

	Stream GetResponseStream();
}
