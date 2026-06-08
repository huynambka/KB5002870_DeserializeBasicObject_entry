using System.Collections.Generic;
using System.Threading.Tasks;
using AzureJobs.Configuration;
using AzureJobs.Messaging;
using AzureJobs.RemoteFunctions;
using AzureJobs.Results;

namespace AzureJobs.Processor;

public interface IAzureJobsProcessor
{
	Task<BatchOperationResult> ProcessMessageAsync(AzureJobsRequestInfo requestInfo);

	Task<bool> AddFunctionsAsync(string jobId, IEnumerable<RemoteFunction> functions, BatchConfiguration config, AzureJobsRequestInfo requestInfo);
}
