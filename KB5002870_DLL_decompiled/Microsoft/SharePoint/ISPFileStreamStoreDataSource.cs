using System;
using Cobalt.BlobStorage;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal interface ISPFileStreamStoreDataSource
{
	long ContentAllocBsn { get; }

	long PreviewAllocBsn { get; }

	SPBasePermissions EffectivePermMask { get; }

	int? UserId { get; }

	string UserName { get; }

	SPRbsCollectionId RbsCollectionId { get; }

	Guid DatabaseId { get; }

	Guid SiteId { get; }

	Guid DocId { get; }

	Guid ParentId { get; }

	int HistVersion { get; }

	SPFileLevel Level { get; }

	long OldStreamLength { get; }

	string ServerRelativeUrl { get; }

	string FileExtension { get; }

	int? ContentVersion { get; }

	bool FileExists { get; }

	SPFileStreamSchema StreamSchema { get; }

	SqlSession SqlSession { get; }

	bool SiteHasSiteKeyEnabled { get; }

	bool DoesSupportPartition(byte partition);

	SPFileStreamStore CreateFileStreamStoreForContentAlloc(bool initiedFromNativeCode);

	SPFileStreamStore CreateFileStreamStoreForPreviewAlloc(bool initiedFromNativeCode);

	ExpectedStoreAccess GetExpectedAccess();

	long GetCurrentStoreBSN(byte partition);

	void UpdateBSN(long newCurrentStoreBSN, byte partition);
}
