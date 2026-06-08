using System.Net.Http;
using System.Threading;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Hosting;

namespace System.Web.Http.Owin;

public class HttpMessageHandlerOptions
{
	public HttpMessageHandler MessageHandler { get; set; }

	public IHostBufferPolicySelector BufferPolicySelector { get; set; }

	public IExceptionLogger ExceptionLogger { get; set; }

	public IExceptionHandler ExceptionHandler { get; set; }

	public CancellationToken AppDisposing { get; set; }
}
