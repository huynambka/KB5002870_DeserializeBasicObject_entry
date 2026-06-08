using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using AzureJobs.RemoteFunctions;

namespace AzureJobs.Results;

[DataContract]
public class BatchOperationResult
{
	[DataMember(Name = "jobId")]
	public readonly string JobId;

	[DataMember(Name = "batchId")]
	public readonly int BatchId;

	[DataMember(Name = "executionTime")]
	public readonly TimeSpan ExecutionTime;

	[DataMember(Name = "remoteFunctionsExpected")]
	public readonly int RemoteFunctionsExpected;

	[DataMember(Name = "remoteFunctionsExecuted")]
	public readonly int RemoteFunctionsExecuted;

	[DataMember(Name = "results")]
	public readonly IEnumerable<RemoteFunctionResult> Results;

	public readonly IEnumerable<RemoteFunction> FailedFunctions;

	public BatchOperationResult(string jobId, int batchId, TimeSpan executionTime, int remoteFunctionsExpected, IEnumerable<RemoteFunctionResult> results, IEnumerable<RemoteFunction> failedFunctions)
	{
		JobId = jobId;
		BatchId = batchId;
		ExecutionTime = executionTime;
		RemoteFunctionsExpected = remoteFunctionsExpected;
		RemoteFunctionsExecuted = checked(results.Count() - failedFunctions.Count());
		Results = results;
		FailedFunctions = failedFunctions;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[JobId={0}] [BatchId={1}] [SecondsElapsed={2}] [FunctionsExpected={3}] [FunctionsExecuted={4}]", JobId, BatchId, ExecutionTime, RemoteFunctionsExpected, RemoteFunctionsExecuted);
	}
}
