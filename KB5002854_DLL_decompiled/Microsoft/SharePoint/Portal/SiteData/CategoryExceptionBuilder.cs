using System;
using System.Data;
using System.Security;

namespace Microsoft.SharePoint.Portal.SiteData;

internal class CategoryExceptionBuilder
{
	internal static AreaInternalErrorException AreaInternalErrorException(string message, Exception inner)
	{
		return new AreaInternalErrorException(message, inner);
	}

	internal static AreaInternalErrorException AreaInternalErrorException(string message)
	{
		return new AreaInternalErrorException(message, null);
	}

	internal static ProvisionAreaFailureException ProvisionAreaFailureException(string message, Exception inner)
	{
		return new ProvisionAreaFailureException(message, inner);
	}

	internal static ProvisionAreaFailureException ProvisionAreaFailureException(string message)
	{
		return new ProvisionAreaFailureException(message, null);
	}

	internal static WebOutOfSyncException WebOutOfSyncException(string message, Exception inner)
	{
		return new WebOutOfSyncException(message, inner);
	}

	internal static WebOutOfSyncException WebOutOfSyncException(string message)
	{
		return new WebOutOfSyncException(message, null);
	}

	internal static CrawlFolderNotSupportedException CrawlFolderNotSupportedException(string message, string folder, Exception inner)
	{
		return new CrawlFolderNotSupportedException(message, folder, inner);
	}

	internal static CrawlFolderNotSupportedException CrawlFolderNotSupportedException(string message, string folder)
	{
		return new CrawlFolderNotSupportedException(message, folder, null);
	}

	internal static CrawlBucketNotExistException CrawlBucketNotExistException(string message, long bucketid, Exception inner)
	{
		return new CrawlBucketNotExistException(message, bucketid, inner);
	}

	internal static CrawlBucketNotExistException CrawlBucketNotExistException(string message, long bucketid)
	{
		return new CrawlBucketNotExistException(message, bucketid, null);
	}

	internal static CrawlItemNotExistException CrawlItemNotExistException(string message, Guid ItemID, Exception inner)
	{
		return new CrawlItemNotExistException(message, ItemID, inner);
	}

	internal static CrawlItemNotExistException CrawlItemNotExistException(string message, Guid ItemID)
	{
		return new CrawlItemNotExistException(message, ItemID, null);
	}

	internal static KeywordDuplicateException KeywordDuplicateException(string message, string KeywordName, Exception inner)
	{
		return new KeywordDuplicateException(message, KeywordName, inner);
	}

	internal static KeywordDuplicateException KeywordDuplicateException(string message, string KeywordName)
	{
		return new KeywordDuplicateException(message, KeywordName, null);
	}

	internal static AreaDuplicateException AreaDuplicateException(string message, string AreaName, Exception inner)
	{
		return new AreaDuplicateException(message, AreaName, inner);
	}

	internal static AreaDuplicateException AreaDuplicateException(string message, string AreaName)
	{
		return new AreaDuplicateException(message, AreaName, null);
	}

	internal static GroupTitleDuplicateException GroupTitleDuplicateException(string message, string GroupTitle, Exception inner)
	{
		return new GroupTitleDuplicateException(message, GroupTitle, inner);
	}

	internal static GroupTitleDuplicateException GroupTitleDuplicateException(string message, string GroupTitle)
	{
		return new GroupTitleDuplicateException(message, GroupTitle, null);
	}

	internal static GroupNotExistException GroupNotExistException(string message, string GroupTitle, Exception inner)
	{
		return new GroupNotExistException(message, GroupTitle, inner);
	}

	internal static GroupNotExistException GroupNotExistException(string message, string GroupTitle)
	{
		return new GroupNotExistException(message, GroupTitle, null);
	}

	internal static AreaNotExistException AreaNotExistException(string message, Guid CatID, Exception inner)
	{
		return new AreaNotExistException(message, CatID, inner);
	}

	internal static AreaNotExistException AreaNotExistException(string message, Guid CatID)
	{
		return new AreaNotExistException(message, CatID, null);
	}

	internal static AreaTooDeepException AreaTooDeepException(string message, Guid CatID, Exception inner)
	{
		return new AreaTooDeepException(message, CatID, inner);
	}

	internal static AreaTooDeepException AreaTooDeepException(string message, Guid CatID)
	{
		return new AreaTooDeepException(message, CatID, null);
	}

	internal static ListingNotExistException ListingNotExistException(string message, Guid LstID, Exception inner)
	{
		return new ListingNotExistException(message, LstID, inner);
	}

	internal static ListingNotExistException ListingNotExistException(string message, Guid LstID)
	{
		return new ListingNotExistException(message, LstID, null);
	}

	internal static NotEnoughPrivilegeException NotEnoughPrivilegeException(string message, Guid CatOrLstID, Exception inner)
	{
		return new NotEnoughPrivilegeException(message, CatOrLstID, inner);
	}

	internal static NotEnoughPrivilegeException NotEnoughPrivilegeException(string message, Guid CatOrLstID)
	{
		return new NotEnoughPrivilegeException(message, CatOrLstID, null);
	}

	internal static TooManySynonymsException TooManySynonymsException(string message, Guid KeywordGuid, int Limit, Exception inner)
	{
		return new TooManySynonymsException(message, KeywordGuid, Limit, inner);
	}

	internal static TooManySynonymsException TooManySynonymsException(string message, Guid KeywordGuid, int Limit)
	{
		return new TooManySynonymsException(message, KeywordGuid, Limit, null);
	}

	internal static TooManyAudienceException TooManyAudienceException(string message, Guid LstID, int Limit, Exception inner)
	{
		return new TooManyAudienceException(message, LstID, Limit, inner);
	}

	internal static TooManyAudienceException TooManyAudienceException(string message, Guid LstID, int Limit)
	{
		return new TooManyAudienceException(message, LstID, Limit, null);
	}

	internal static DeepCrawlSuggestionFailureException DeepCrawlSuggestionFailureException(string message, string Title, string Url, Exception inner)
	{
		return new DeepCrawlSuggestionFailureException(message, Title, Url, inner);
	}

	internal static DeepCrawlSuggestionFailureException DeepCrawlSuggestionFailureException(string message, string Title, string Url)
	{
		return new DeepCrawlSuggestionFailureException(message, Title, Url, null);
	}

	internal static ArgumentOutOfRangeException ArgumentOutOfRangeException(string message)
	{
		return new ArgumentOutOfRangeException(message);
	}

	internal static NullReferenceException NullReferenceException(string message)
	{
		return new NullReferenceException(message);
	}

	internal static NotSupportedException NotSupportedException(string message)
	{
		return new NotSupportedException(message);
	}

	internal static ArgumentException ArgumentException(string message)
	{
		return new ArgumentException(message);
	}

	internal static ReadOnlyException ReadOnlyException(string message)
	{
		return new ReadOnlyException(message);
	}

	internal static SecurityException SecurityException(string message)
	{
		return new SecurityException(message);
	}

	internal static DuplicateNameException DuplicateNameException(string message)
	{
		return new DuplicateNameException(message);
	}
}
