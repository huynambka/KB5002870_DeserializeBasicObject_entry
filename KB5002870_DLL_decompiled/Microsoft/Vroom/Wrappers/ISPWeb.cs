using System;
using Microsoft.SharePoint;

namespace Microsoft.Vroom.Wrappers;

internal interface ISPWeb
{
	bool AllowUnsafeUpdates { get; set; }

	DateTimeOffset? Created { get; }

	string Description { get; }

	Guid Id { get; }

	bool IncludeStorageMetrics { get; set; }

	bool IsPoundPercentLegalInStorePath { get; }

	ISPListCollection Lists { get; }

	DateTimeOffset? Modified { get; }

	string Name { get; }

	ISPResourcePath Path { get; }

	ISPSite Site { get; set; }

	string Title { get; }

	[Obsolete("Use Path instead")]
	string Url { get; }

	int WebTemplateId { get; }

	ISPList GetDefaultDocumentLibrary();

	ISPFile GetFile(string serverRelativeUrl);

	ISPFile GetFile(Guid id);

	ISPFileOrFolder GetFileOrFolder(string serverRelativeUrl);

	ISPFolder GetFolder(SPResourcePath serverRelativePath);

	ISPFolder GetFolder(Guid id);

	string GetFullUrlFromUrl(string url);

	ISPListItem GetListItem(Guid id);

	ISPListCollection GetListsOfType(SPBaseType baseType);

	string GetServerRelativeUrlFromUniqueId(Guid id);

	ISPUser GetUserFromLoginName(string loginName);

	ISPUser GetUserFromLookupFieldValue(string fieldValue);

	ISPUser GetUserFromLookupId(int lookupId);
}
