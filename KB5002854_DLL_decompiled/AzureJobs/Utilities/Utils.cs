using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AzureJobs.Batching;
using AzureJobs.Configuration;
using AzureJobs.Messaging;
using AzureJobs.RemoteFunctions;

namespace AzureJobs.Utilities;

public static class Utils
{
	public static async Task<bool> CreateAndSendJob(string jobId, IEnumerable<RemoteFunction> functions, IEnumerable<IMessageProvider> providers, BatchConfiguration config, AzureJobsRequestInfo azureJobsRequestInfo)
	{
		IMessageProvider gapiPoolProvider = new MessageProviderPool(providers);
		IEnumerable<BatchOperation> batches = GetBatches(jobId, functions.ToList(), config);
		return await SendBatchesToProvider(batches, gapiPoolProvider, azureJobsRequestInfo);
	}

	public static async Task<bool> SendBatchesToProvider(IEnumerable<BatchOperation> batches, IMessageProvider provider, AzureJobsRequestInfo azureJobsRequestInfo)
	{
		bool isSuccess = true;
		foreach (BatchOperation batch in batches)
		{
			try
			{
				AbstractMessage message = new DefaultMessage(SerializationUtils.Serializer.SerializeToString(batch));
				isSuccess = await provider.AddMessageAsync(message, azureJobsRequestInfo, null);
			}
			catch (Exception)
			{
				isSuccess = false;
			}
		}
		return isSuccess;
	}

	public static IEnumerable<BatchOperation> GetBatches(string jobId, IEnumerable<RemoteFunction> functions, BatchConfiguration config)
	{
		List<BatchOperation> list = new List<BatchOperation>();
		for (int i = 0; i < functions.Count(); i = checked(i + config.MaximumRemoteFunctionsPerBatch))
		{
			list.Add(new BatchOperation(jobId, list.Count, functions.Skip(i).Take(config.MaximumRemoteFunctionsPerBatch).ToArray(), config));
		}
		return list;
	}

	public static string GenerateBlobName(Guid siteId, Guid absId)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}", new object[2]
		{
			siteId.ToString("D"),
			absId.ToString("D")
		});
	}
}
