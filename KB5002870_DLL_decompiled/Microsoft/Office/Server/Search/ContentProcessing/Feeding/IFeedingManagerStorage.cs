using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

public interface IFeedingManagerStorage
{
	List<TenantFeedingStatus> GetFeedsInProgress();

	TenantFeedingStatus GetTenantFeedProgress(Guid tenantId);

	List<TenantFeedingStatus> GetFeedsScheduled(int capacity);

	void Save(TenantFeedingStatus tenantFeedingStatus);

	void ScheduleTenantForRefeed(Guid tenantId, int size, int priority);
}
