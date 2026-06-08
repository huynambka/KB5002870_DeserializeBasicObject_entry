using System;
using System.Globalization;
using System.Runtime.Serialization;
using AzureJobs.Results;

namespace AzureJobs.RemoteFunctions;

[DataContract]
public class BlobDeleteResult : RemoteFunctionResult
{
	[DataMember(Name = "SiteId")]
	public Guid SiteId { get; private set; }

	[DataMember(Name = "AbsId")]
	public Guid AbsId { get; private set; }

	[DataMember(Name = "AbsLocatorId")]
	public string AbsLocatorId { get; private set; }

	[DataMember(Name = "Partition")]
	public byte Partition { get; private set; }

	[DataMember(Name = "Size")]
	public long ActualDeletedSize { get; internal set; }

	public long SingleBlobSize { get; internal set; }

	public DeleteJobType JobType { get; private set; }

	public BlobDeleteResult(Guid siteId, Guid absId, string absLocatorId, byte partition, DeleteJobType jobType)
	{
		SiteId = siteId;
		AbsId = absId;
		AbsLocatorId = absLocatorId;
		Partition = partition;
		SingleBlobSize = 0L;
		ActualDeletedSize = 0L;
		JobType = jobType;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "[SiteId={0}] [AbsId={1}] [AbsLocatorId={2}] [Partition={3}] [Size={4}] [SingleBlobSize={5}] [JobType{6}] {7}", SiteId, AbsId, AbsLocatorId, Partition, ActualDeletedSize, SingleBlobSize, JobType.ToString(), base.ToString());
	}
}
