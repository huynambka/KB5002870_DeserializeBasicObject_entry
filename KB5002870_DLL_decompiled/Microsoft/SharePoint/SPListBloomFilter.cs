using System.Collections.Generic;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "ListBloomFilter", ServerTypeId = "987C1FDF-B1CE-4E29-893F-16727D0D154C")]
[SubsetCallableType]
public sealed class SPListBloomFilter
{
	[ClientCallableProperty(SetProperty = false)]
	public int K => 7;

	[ClientCallableProperty(SetProperty = false)]
	public int MaxItemCount { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public int BloomFilterSize => 10000000;

	[ClientCallableProperty(SetProperty = false)]
	public List<int> IndexMap { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public List<string> HashedValueSet { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public int LastListItemIdProcessed { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public int ItemProcessedCount { get; internal set; }

	[ClientCallableProperty(SetProperty = false)]
	public double FalsePositiveRate { get; internal set; }
}
