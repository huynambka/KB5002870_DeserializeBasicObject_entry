using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace AzureJobs.Results;

[DataContract]
public abstract class RemoteFunctionResult
{
	[DataMember(Name = "exception")]
	public Exception Exception;

	[DataMember(Name = "status")]
	public ExecutionStatus Status;

	[DataMember(Name = "RequestId")]
	public Guid RequestGuid;

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[Status={0}] [RequestGuid={1}] [Exception={2}]", new object[3] { Status, RequestGuid, Exception });
	}
}
