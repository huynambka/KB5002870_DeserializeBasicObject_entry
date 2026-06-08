using System;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

public interface IContentPushHelper
{
	string TransformJsonDocumentForFeedingMigration(Guid tenantId, string jsonContents);

	bool GetSearchConfigurationBoolProperty(string propertyName, bool defaultValue);

	int GetSearchConfigurationIntProperty(string propertyName, int defaultValue);
}
