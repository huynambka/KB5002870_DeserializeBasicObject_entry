using System.IO;
using System.Net;
using System.Text;

namespace Microsoft.Office.Server.Search.Query.Http;

public abstract class HttpListenerResponseBase
{
	public virtual int StatusCode { get; set; }

	public virtual string StatusDescription { get; set; }

	public virtual string ContentType { get; set; }

	public virtual Encoding ContentEncoding { get; set; }

	public virtual Stream OutputStream { get; private set; }

	public virtual int ContentLength { get; set; }

	public virtual WebHeaderCollection Headers { get; set; }

	public virtual void AddHeader(string name, string value)
	{
	}

	public virtual void Close()
	{
	}
}
