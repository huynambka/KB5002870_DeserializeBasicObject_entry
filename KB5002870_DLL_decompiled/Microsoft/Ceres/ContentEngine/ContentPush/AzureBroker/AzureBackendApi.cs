using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;
using Microsoft.Ceres.CoreServices.Utils.Azure;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal sealed class AzureBackendApi : IAzureBackendApi
{
	private readonly IAzurePushApiClient client;

	private readonly string farmId;

	private readonly string ssaId;

	private readonly PerformanceCounter performanceCounter;

	private readonly ThreadLocal<X509Store> keyStore = new ThreadLocal<X509Store>(() => new X509Store(StoreName.My, StoreLocation.LocalMachine));

	internal X509Store KeyStore => keyStore.Value;

	public AzureBackendApi(IAzurePushApiClient client, string farmId, string ssaId, PerformanceCounter performanceCounter)
	{
		this.client = client;
		this.farmId = farmId;
		this.ssaId = ssaId.ToLowerInvariant().Replace("-", string.Empty);
		this.performanceCounter = performanceCounter;
	}

	public List<AzureFeedingItem> GetWork(int maxItems)
	{
		IEnumerable<Request> requests = client.Read(maxItems);
		return JsonReader.CreateFeedingItems(requests, farmId, ssaId, KeyStore, performanceCounter);
	}

	public List<AzureFeedingItem> GetWork(int maxItems, IDictionary<string, object> parameters)
	{
		IEnumerable<Request> requests = client.Read(maxItems, parameters);
		return JsonReader.CreateFeedingItems(requests, farmId, ssaId, KeyStore, performanceCounter);
	}

	public void UpdateStatus(IList<AzureFeedingItem> feedingItems)
	{
		List<IAzureRequest> replies = feedingItems.Select((AzureFeedingItem item) => new FeedReply(farmId, item)).Cast<IAzureRequest>().ToList();
		client.Write((IList<IAzureRequest>)replies);
	}
}
