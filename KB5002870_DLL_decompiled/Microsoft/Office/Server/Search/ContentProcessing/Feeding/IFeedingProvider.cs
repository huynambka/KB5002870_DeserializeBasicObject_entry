using System;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

public interface IFeedingProvider
{
	string Name { get; }

	int Id { get; }

	FeedingProviderStatus FeedTenant(Guid tenantId);

	FeedingProviderStatus GetFeedingProviderStatus(Guid tenantId, DateTime sinceDate, int tenantSize);
}
