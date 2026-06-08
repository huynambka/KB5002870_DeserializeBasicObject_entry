using System;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

internal interface IRecrawlProvider
{
	int GetFeedsSince(DateTime date);

	RecrawlProgress GetRecrawlProgress(Guid tenantId, DateTime date);

	void RecrawlTenant(Guid tenantId);
}
