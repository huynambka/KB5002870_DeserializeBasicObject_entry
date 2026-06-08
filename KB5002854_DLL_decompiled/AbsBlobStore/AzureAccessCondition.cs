using System;

namespace AbsBlobStore;

internal class AzureAccessCondition
{
	public DateTimeOffset? IfNotModifiedSinceTime { get; internal set; }

	public static AzureAccessCondition GenerateIfNotModifiedSinceCondition(DateTime dateTime)
	{
		AzureAccessCondition azureAccessCondition = new AzureAccessCondition();
		azureAccessCondition.IfNotModifiedSinceTime = dateTime;
		return azureAccessCondition;
	}
}
