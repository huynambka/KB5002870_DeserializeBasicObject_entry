using System;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedList : ICachedObject, IDisposable, ICacheAble
{
	Guid ListID { get; }

	SPResourcePath DefaultViewPath { get; }

	int WorkflowAssociationsCount { get; }

	bool EnableFolderCreation { get; }

	SPBaseType BaseType { get; }

	SPListTemplateType ListTemplateType { get; }

	SPResourcePath RootFolderPath { get; }

	SPResourcePath DisplayFormPath { get; }

	SPResourcePath EditFormPath { get; }

	SPResourcePath NewFormPath { get; }

	bool AllowDeletion { get; }

	bool RecordsUseListSetting { get; }

	bool RecordsAllowManualDeclareSetting { get; }

	SPBasePermissions DraftVisibility { get; }

	string GetQueryForView(Guid guid);

	string GetMetadataNavSettingsXml();
}
