using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace AzureJobs.Configuration;

[DataContract]
public class BatchConfiguration
{
	[DataMember(Name = "environmentSettings")]
	public Dictionary<string, string> EnvironmentSettings { get; set; }

	[DataMember(Name = "clientSettings")]
	public Dictionary<string, string> ClientSettings { get; set; }

	[DataMember(Name = "maxRemoteFunctionExecutionTime")]
	public TimeSpan MaximumRemoteFunctionExecutionTime { get; set; }

	[DataMember(Name = "maxFunctions")]
	public int MaximumRemoteFunctionsPerBatch { get; set; }

	public BatchConfiguration()
		: this(TimeSpan.FromMinutes(10.0), 200)
	{
	}

	public BatchConfiguration(TimeSpan maxExecutionTime, int maxFunctions)
	{
		MaximumRemoteFunctionExecutionTime = maxExecutionTime;
		MaximumRemoteFunctionsPerBatch = maxFunctions;
	}
}
