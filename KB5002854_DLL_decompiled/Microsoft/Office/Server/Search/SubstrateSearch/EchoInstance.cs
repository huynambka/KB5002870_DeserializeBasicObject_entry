using System;

namespace Microsoft.Office.Server.Search.SubstrateSearch;

internal class EchoInstance
{
	private static EchoingManager<SearchRequestConfig> InternalEchoInstance;

	private static readonly object InternalEchoInstanceLock = new object();

	internal static void RequestEchoQuery(SearchRequestConfig echoParameters, Guid correlationId)
	{
		if (InternalEchoInstance == null)
		{
			lock (InternalEchoInstanceLock)
			{
				if (InternalEchoInstance == null)
				{
					string echoClientType = "Substrate";
					int queueCapacity = 5;
					int queueConsumers = 2;
					InternalEchoInstance = new EchoingManager<SearchRequestConfig>(delegate(SearchRequestConfig requestConfig)
					{
						SearchController.InternalExecuteSearch(requestConfig);
					}, echoClientType, queueCapacity, queueConsumers);
				}
			}
		}
		if (InternalEchoInstance != null)
		{
			InternalEchoInstance.DispatchEchoRequest(echoParameters, correlationId);
		}
	}
}
