using System;

namespace Microsoft.AnalysisServices.Streaming.Azure;

internal interface IServerPool : IBaseServerPool, IDisposable
{
	string ManagementEndpoint { get; }

	string SubscriptionId { get; }

	string UserId { get; }

	bool IsPendingItemExists(Guid imageID);

	bool RemovePendingItem(Guid imageID);

	bool IncrementActiveItem(Guid imageID);

	bool DecrementActiveItem(Guid imageID);

	bool IsActiveItemExists(Guid imageID);

	bool GetItemStatus(Guid imageID, out LoadItemStatus status, out TaskWaitHandler handler);
}
