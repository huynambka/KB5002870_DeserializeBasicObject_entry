using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Web.Script.Serialization;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.CoreServices.Utils.Azure;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzurePushApi;

internal sealed class AzurePushApiHttpClient : AbstractAzureApiHttpClient, IAzurePushApiClient
{
	private enum AzurePushQueueType
	{
		ContentPushQueue,
		MigrationQueue,
		OfficeGraphQueue
	}

	private sealed class GetWorkRequest : IAzureRequest
	{
		private readonly string payload;

		public string RelativeUri { get; private set; }

		public string RequestMethod => "POST";

		public string ContentType => "application/json";

		public IEnumerable<Tuple<string, string>> ExtraHeaders => Enumerable.Empty<Tuple<string, string>>();

		public bool HasBinaryContent => false;

		public bool FinalizeForReply()
		{
			return true;
		}

		public string GetStringContent()
		{
			return payload;
		}

		public byte[] GetBinaryContent()
		{
			return null;
		}

		public GetWorkRequest(string relativeUri, string payload)
		{
			RelativeUri = relativeUri;
			this.payload = payload;
		}
	}

	private readonly AzurePushQueueType QueueType;

	private readonly string farmId;

	private readonly string constellationId;

	private AzurePushApiHttpClient(HttpMessageHandler messageHandler, IAzureBackendApiConfiguration config, string nodeName, string loggingComponentName, AzurePushQueueType queueType, string constellationId, int connectionLimit)
		: base(messageHandler, (IAzureApiConfiguration)config, nodeName, string.Format(CultureInfo.InvariantCulture, "{0} {1}: ", new object[2]
		{
			loggingComponentName,
			string.IsNullOrEmpty(constellationId) ? ((IAzureApiConfiguration)config).FarmId : (((IAzureApiConfiguration)config).FarmId + " " + constellationId)
		}))
	{
		QueueType = queueType;
		farmId = ((IAzureApiConfiguration)config).FarmId;
		this.constellationId = constellationId;
		((AbstractAzureApiHttpClient)this).ConnectionLimit = Math.Max(2, connectionLimit);
	}

	internal static AzurePushApiHttpClient CreateAzureBrokerApiHttpClient(HttpMessageHandler messageHandler, IAzureBackendApiConfiguration config, string nodeName, string constellationId)
	{
		int num = ((config.NumberOfFlows > 0) ? config.NumberOfFlows : 8);
		int num2 = ((config.NumberOfGetWorkThreads > 0) ? config.NumberOfGetWorkThreads : num);
		int num3 = ((config.NumberOfSendUpdateThreads > 0) ? config.NumberOfSendUpdateThreads : num);
		int connectionLimit = num3 + num2;
		return new AzurePushApiHttpClient(messageHandler, config, nodeName, "Azure Broker", AzurePushQueueType.ContentPushQueue, Verify.NotNull<string>(constellationId), connectionLimit);
	}

	internal static AzurePushApiHttpClient CreateMigrationBrokerApiHttpClient(HttpMessageHandler messageHandler, IAzureBackendApiConfiguration config, string nodeName, int connectionLimit)
	{
		return new AzurePushApiHttpClient(messageHandler, config, nodeName, "Azure Migration Broker", AzurePushQueueType.MigrationQueue, null, connectionLimit);
	}

	internal static AzurePushApiHttpClient CreateOfficeGraphAzureBrokerApiHttpClient(HttpMessageHandler messageHandler, IAzureBackendApiConfiguration config, int connectionLimit, string nodeName)
	{
		return new AzurePushApiHttpClient(messageHandler, config, nodeName, "Office Graph Azure Broker", AzurePushQueueType.OfficeGraphQueue, null, connectionLimit);
	}

	private string GetRelativeUri(int maxItems)
	{
		return QueueType switch
		{
			AzurePushQueueType.ContentPushQueue => $"index-internal/queue/{farmId}/{constellationId}?count={maxItems}", 
			AzurePushQueueType.MigrationQueue => $"index-internal/migration?count={maxItems}", 
			AzurePushQueueType.OfficeGraphQueue => $"index-internal/queue/OfficeGraph?count={maxItems}", 
			_ => throw new ArgumentException("Unknown queue type", QueueType.ToString()), 
		};
	}

	public IEnumerable<Request> Read(int maxItems)
	{
		string relativeUri = GetRelativeUri(maxItems);
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(7423174u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "{0}Getting max {1} to work on.", new object[2]
			{
				((AbstractAzureApiHttpClient)this).LogPrefix,
				maxItems
			});
		}
		return HandleResponse(((AbstractAzureApiHttpClient)this).ReadData(relativeUri, true));
	}

	public IEnumerable<Request> Read(int maxItems, IDictionary<string, object> parameters)
	{
		return HandleResponse(((AbstractAzureApiHttpClient)this).SendData((IList<IAzureRequest>)(object)new IAzureRequest[1] { MakeRequest(maxItems, parameters) }, (string)null, false, false));
	}

	private IEnumerable<Request> HandleResponse(HttpResponseMessage response)
	{
		int counter = 0;
		List<Operation> list = ((AbstractAzureApiHttpClient)this).ParseRequestJson<List<Operation>>(response.Content.ReadAsStreamAsync().Result);
		if (list == null)
		{
			return Enumerable.Empty<Request>();
		}
		return list.Select((Operation op) => new Request(op, counter++));
	}

	private IAzureRequest MakeRequest(int maxItems, IDictionary<string, object> parameters)
	{
		JavaScriptSerializer javaScriptSerializer = new JavaScriptSerializer();
		return (IAzureRequest)(object)new GetWorkRequest(GetRelativeUri(maxItems), javaScriptSerializer.Serialize(parameters));
	}

	public void Write(IAzureRequest reply)
	{
		IAzureRequest[] array = (IAzureRequest[])(object)new IAzureRequest[1] { reply };
		((AbstractAzureApiHttpClient)this).SendData((IList<IAzureRequest>)array, ((object)EnumUtils.Count<IAzureRequest>(typeof(ResultState), (IEnumerable<IAzureRequest>)array, (Func<IAzureRequest, object>)((IAzureRequest r) => ((IReply)r).State))).ToString(), false, false);
	}

	public void Write(IList<IAzureRequest> replies)
	{
		((AbstractAzureApiHttpClient)this).SendData(replies, ((object)EnumUtils.Count<IAzureRequest>(typeof(ResultState), (IEnumerable<IAzureRequest>)replies, (Func<IAzureRequest, object>)((IAzureRequest r) => ((IReply)r).State))).ToString(), false, true);
	}
}
