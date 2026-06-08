using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Microsoft.Vroom.Helpers;

internal class RequestExecutor : IRequestExecutor
{
	private readonly HttpClient httpClient;

	internal RequestExecutor(HttpClient httpClient)
	{
		this.httpClient = httpClient;
	}

	public async Task<T> PostAndDeserializeJsonAsync<T>(string endpoint, HttpContent postData, CancellationToken cancellationToken = default(CancellationToken))
	{
		using (HttpResponseMessage response = await httpClient.PostAsync(endpoint, postData, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
		{
			if (response != null && response.Content != null)
			{
				return JsonConvert.DeserializeObject<T>(await response.Content.ReadAsStringAsync().ConfigureAwait(continueOnCapturedContext: false));
			}
		}
		return default(T);
	}
}
