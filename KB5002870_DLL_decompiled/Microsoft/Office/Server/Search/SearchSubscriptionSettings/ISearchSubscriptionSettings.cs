using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.SearchSubscriptionSettings;

public interface ISearchSubscriptionSettings
{
	IDictionary<string, object> GetSettings(Guid tenantId);
}
