using System.Net.Http;
using System.Web.Http.Hosting;

namespace System.Web.Http.Owin;

public class OwinBufferPolicySelector : IHostBufferPolicySelector
{
	public bool UseBufferedInputStream(object hostContext)
	{
		return false;
	}

	public bool UseBufferedOutputStream(HttpResponseMessage response)
	{
		if (response == null)
		{
			throw Error.ArgumentNull("response");
		}
		HttpContent content = response.Content;
		if (content == null)
		{
			return false;
		}
		long? contentLength = content.Headers.ContentLength;
		if (contentLength.HasValue && contentLength.Value >= 0)
		{
			return false;
		}
		bool? transferEncodingChunked = response.Headers.TransferEncodingChunked;
		if (transferEncodingChunked.HasValue && transferEncodingChunked.Value)
		{
			return false;
		}
		if (content is StreamContent || content is PushStreamContent)
		{
			return false;
		}
		return true;
	}
}
