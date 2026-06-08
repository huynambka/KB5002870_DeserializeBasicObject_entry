using System;
using System.Collections.Specialized;
using System.IO;
using System.Net;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.Http;

public abstract class HttpListenerRequestBase
{
	public virtual NameValueCollection Headers { get; private set; }

	public virtual NameValueCollection QueryString { get; private set; }

	public virtual Stream InputStream { get; private set; }

	public virtual string ContentType { get; private set; }

	public virtual Encoding ContentEncoding { get; private set; }

	public virtual int ContentLength { get; private set; }

	public virtual string RawUrl { get; private set; }

	public virtual Uri Url { get; private set; }

	public virtual IPEndPoint RemoteEndPoint { get; private set; }

	public virtual string UserHostAddress { get; private set; }

	public virtual IPEndPoint LocalEndPoint { get; private set; }
}
