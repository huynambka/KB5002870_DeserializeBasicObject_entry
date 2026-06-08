using System.Net.Http;

namespace System.Web.Http.Hosting;

public interface IHostBufferPolicySelector
{
	bool UseBufferedInputStream(object hostContext);

	bool UseBufferedOutputStream(HttpResponseMessage response);
}
