using System;
using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration.Query;

public interface ITenantSettings
{
	string GetProperty(Guid siteSubscriptionId, string propertyName);

	void SetProperty(Guid siteSubscriptionId, string propertyName, string propertyValue);

	IDictionary<string, string> GetDictionary(Guid siteSubscriptionId, string propertyName);

	void AddOrUpdateDictionary(Guid siteSubscriptionId, string propertyName, IDictionary<string, string> propertyValue);

	void AddOrUpdateKeyInDictionary(Guid siteSubscriptionId, string propertyName, string key, string value);
}
