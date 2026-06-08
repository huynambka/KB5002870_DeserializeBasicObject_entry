using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading;
using System.Threading.Tasks;
using AzureJobs.Configuration;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using AzureJobs.RemoteFunctions;
using AzureJobs.Results;

namespace AzureJobs.Batching;

[DataContract]
public class BatchOperation
{
	[DataMember(Name = "functions")]
	public IEnumerable<RemoteFunction> RemoteFunctions { get; set; }

	[DataMember(Name = "jobId")]
	public string JobId { get; private set; }

	[DataMember(Name = "batchId")]
	public int BatchId { get; set; }

	[DataMember(Name = "configuration")]
	public BatchConfiguration Configuration { get; set; }

	public BatchOperation(string jobId, int batch, IEnumerable<RemoteFunction> functions, BatchConfiguration configuration)
	{
		JobId = jobId.ToLowerInvariant();
		BatchId = batch;
		RemoteFunctions = functions;
		Configuration = configuration;
	}

	public async Task<BatchOperationResult> ExecuteBatchAsync(AzureJobsRequestInfo info)
	{
		if (info == null)
		{
			throw new ArgumentNullException("info");
		}
		AzureJobsLog.LogInformational("[Starting Async Execution] [JobId={0}] [BatchId={1}] [FunctionCount={2}] {3}", JobId, BatchId, RemoteFunctions.Count(), info);
		if (Configuration.ClientSettings != null)
		{
			foreach (KeyValuePair<string, string> clientSetting in Configuration.ClientSettings)
			{
				AzureJobsLog.LogInformational("Configuration.ClientSettings[{0}] = {1}", clientSetting.Key, clientSetting.Value);
			}
		}
		Stopwatch watch = new Stopwatch();
		watch.Start();
		Dictionary<RemoteFunction, Task<RemoteFunctionResult>> tasks = new Dictionary<RemoteFunction, Task<RemoteFunctionResult>>();
		IEnumerable<RemoteFunctionResult> results;
		using (CancellationTokenSource maxExecutionTimeCancellationTokenSource = new CancellationTokenSource(Configuration.MaximumRemoteFunctionExecutionTime))
		{
			using CancellationTokenSource tokenSource = CancellationTokenSource.CreateLinkedTokenSource(maxExecutionTimeCancellationTokenSource.Token, info.CancellationToken);
			foreach (RemoteFunction remoteFunction in RemoteFunctions)
			{
				if (Configuration.EnvironmentSettings != null)
				{
					remoteFunction.EnvironmentSettings = Configuration.EnvironmentSettings;
				}
				if (Configuration.ClientSettings != null)
				{
					remoteFunction.ClientSettings = Configuration.ClientSettings;
				}
				AzureJobsRequestInfo azureJobsRequestInfo = new AzureJobsRequestInfo(tokenSource.Token, info.RequestId);
				tasks.Add(remoteFunction, remoteFunction.ExecuteInternalAsync(azureJobsRequestInfo));
			}
			results = await Task.WhenAll(tasks.Values);
		}
		List<RemoteFunction> failedFunctions = new List<RemoteFunction>();
		foreach (KeyValuePair<RemoteFunction, Task<RemoteFunctionResult>> item in tasks)
		{
			if (item.Value.Result.Status == ExecutionStatus.Failure)
			{
				failedFunctions.Add(item.Key);
			}
		}
		watch.Stop();
		BatchOperationResult result = new BatchOperationResult(JobId, BatchId, watch.Elapsed, RemoteFunctions.Count(), results, failedFunctions);
		AzureJobsLog.LogInformational("[Async Execution Complete] {0} {1}", result, info);
		return result;
	}
}
