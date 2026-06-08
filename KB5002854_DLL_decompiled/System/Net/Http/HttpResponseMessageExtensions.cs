using System.ComponentModel;
using System.Web.Http;

namespace System.Net.Http;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class HttpResponseMessageExtensions
{
	public static bool TryGetContentValue<T>(this HttpResponseMessage response, out T value)
	{
		if (response == null)
		{
			throw Error.ArgumentNull("response");
		}
		HttpContent content = response.Content;
		ObjectContent val = (ObjectContent)(object)((content is ObjectContent) ? content : null);
		if (val != null && val.Value is T)
		{
			value = (T)val.Value;
			return true;
		}
		value = default(T);
		return false;
	}

	internal static void EnsureResponseHasRequest(this HttpResponseMessage response, HttpRequestMessage request)
	{
		if (response != null && response.RequestMessage == null)
		{
			response.RequestMessage = request;
		}
	}
}
