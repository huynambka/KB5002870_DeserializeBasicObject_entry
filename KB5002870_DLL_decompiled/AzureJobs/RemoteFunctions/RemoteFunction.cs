using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using AzureJobs.Results;

namespace AzureJobs.RemoteFunctions;

[DataContract]
public abstract class RemoteFunction
{
	[DataMember(Name = "version")]
	public string Version;

	[DataMember(Name = "environmentSettings")]
	public Dictionary<string, string> EnvironmentSettings;

	[DataMember(Name = "clientSettings")]
	public Dictionary<string, string> ClientSettings;

	protected abstract RemoteFunctionResult DefaultResult { get; }

	public abstract Task<RemoteFunctionResult> ExecuteAsync(AzureJobsRequestInfo azureJobsRequestInfo);

	public async Task<RemoteFunctionResult> ExecuteInternalAsync(AzureJobsRequestInfo azureJobsRequestInfo)
	{
		int num = default(int);
		_ = num;
		_ = 0;
		RemoteFunctionResult result;
		try
		{
			result = await ExecuteAsync(azureJobsRequestInfo);
		}
		catch (Exception exception)
		{
			result = DefaultResult;
			result.Exception = exception;
			result.Status = ExecutionStatus.Failure;
		}
		if (result == null)
		{
			result = DefaultResult;
			result.Exception = new TimeoutException("Remote Function Timed Out");
			result.Status = ExecutionStatus.Failure;
		}
		result.RequestGuid = azureJobsRequestInfo.RequestId;
		if (result.Exception == null)
		{
			AzureJobsLog.LogInformational("[Remote Function Successful] {0}", result);
		}
		else
		{
			AzureJobsLog.LogWarning("[Remote Function Failed] {0}", result.Exception.ToString());
		}
		return result;
	}
}
