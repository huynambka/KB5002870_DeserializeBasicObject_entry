using System;

namespace Microsoft.SharePoint;

internal interface ISPFileSyncObject
{
	string ETag { get; }

	bool Exists { get; }

	SPListItem Item { get; }

	string Name { get; }

	SPFolder ParentFolder { get; }

	void MoveTo(SPResourcePath newUrl, string etagMatch, Guid originatorId, out string newETag, SPList list);

	void SetProperty(object key, object value);

	void Update(string matchingETag, Guid originatorId, bool updateNoVersion, bool useIncomingCreatedTime, out string newETag);
}
