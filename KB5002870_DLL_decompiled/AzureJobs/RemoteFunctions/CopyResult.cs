using System;
using System.Runtime.Serialization;
using AzureJobs.Results;

namespace AzureJobs.RemoteFunctions;

[DataContract]
public class CopyResult : RemoteFunctionResult
{
	[DataMember(Name = "siteId")]
	public readonly string SiteId;

	[DataMember(Name = "absId")]
	public readonly string AbsId;

	[DataMember(Name = "primaryTargetAbsLocatorId")]
	public readonly string PrimaryTargetAbsLocatorId;

	[DataMember(Name = "drTargetAbsLocatorId")]
	public readonly string DrTargetAbsLocatorId;

	[DataMember(Name = "primaryTargetContainerUri")]
	public readonly Uri PrimaryTargetContainerUri;

	[DataMember(Name = "drTargetContainerUri")]
	public readonly Uri DrTargetContainerUri;

	[DataMember(Name = "primaryTargetContentMD5")]
	public readonly string PrimaryTargetContentMD5;

	[DataMember(Name = "drTargetContentMD5")]
	public readonly string DrTargetContentMD5;

	public CopyResult(string siteId, string absId, string primaryTargetAbsLocatorId, string drTargetAbsLocatorId, Uri primaryTargetContainerUri, Uri drTargetContainerUri, string primaryTargetContentMD5, string drTargetContentMD5)
	{
		SiteId = siteId;
		AbsId = absId;
		PrimaryTargetAbsLocatorId = primaryTargetAbsLocatorId;
		DrTargetAbsLocatorId = drTargetAbsLocatorId;
		PrimaryTargetContainerUri = primaryTargetContainerUri;
		DrTargetContainerUri = drTargetContainerUri;
		PrimaryTargetContentMD5 = primaryTargetContentMD5;
		DrTargetContentMD5 = drTargetContentMD5;
	}
}
