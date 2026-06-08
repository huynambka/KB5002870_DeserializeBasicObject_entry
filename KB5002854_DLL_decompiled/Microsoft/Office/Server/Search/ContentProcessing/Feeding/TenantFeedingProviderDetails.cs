using System;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

public class TenantFeedingProviderDetails
{
	public bool IsDone { get; private set; }

	public Guid TenantId { get; private set; }

	public string FeedingProviderName { get; private set; }

	public int FeedingProviderId { get; private set; }

	public int FeedingAttempts { get; private set; }

	public int Size { get; private set; }

	public int DocumentsSucceeded { get; private set; }

	public int DocumentsFailed { get; private set; }

	public DateTime LastUpdated { get; private set; }

	public TenantFeedingProviderDetails(Guid tenantId, int feedingProviderId, string feedingProviderName, int feedingAttempts, int size, int documentsSucceeded, int documentsFailed, DateTime lastUpdated, bool isDone)
	{
		LastUpdated = lastUpdated;
		DocumentsFailed = documentsFailed;
		DocumentsSucceeded = documentsSucceeded;
		Size = size;
		FeedingAttempts = feedingAttempts;
		FeedingProviderName = feedingProviderName;
		FeedingProviderId = feedingProviderId;
		TenantId = tenantId;
		IsDone = isDone;
	}
}
