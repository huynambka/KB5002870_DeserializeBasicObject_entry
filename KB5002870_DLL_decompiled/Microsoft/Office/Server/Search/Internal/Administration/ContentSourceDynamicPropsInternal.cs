using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace Microsoft.Office.Server.Search.Internal.Administration;

[DataContract]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[Serializable]
public sealed class ContentSourceDynamicPropsInternal : ICloneable
{
	[DataMember]
	public int crawlStatus;

	[DataMember]
	public DateTime crawlStarted;

	[DataMember]
	public DateTime crawlCompleted;

	[DataMember]
	public int successCount;

	[DataMember]
	public int warningCount;

	[DataMember]
	public int errorCount;

	[DataMember]
	public int deleteCount;

	[DataMember]
	public int levelHighErrorCount;

	[DataMember]
	public int levelImportantRecurringErrorCount;

	[DataMember]
	public int levelHighRecurringErrorCount;

	[DataMember]
	public int levelHighTotalCount;

	[DataMember]
	public int levelImportantTotalCount;

	[DataMember]
	public int continuousCrawlStatus;

	public object Clone()
	{
		ContentSourceDynamicPropsInternal contentSourceDynamicPropsInternal = new ContentSourceDynamicPropsInternal();
		contentSourceDynamicPropsInternal.crawlCompleted = crawlCompleted;
		contentSourceDynamicPropsInternal.crawlStarted = crawlStarted;
		contentSourceDynamicPropsInternal.crawlStatus = crawlStatus;
		contentSourceDynamicPropsInternal.successCount = successCount;
		contentSourceDynamicPropsInternal.warningCount = warningCount;
		contentSourceDynamicPropsInternal.errorCount = errorCount;
		contentSourceDynamicPropsInternal.deleteCount = deleteCount;
		contentSourceDynamicPropsInternal.levelHighErrorCount = levelHighErrorCount;
		contentSourceDynamicPropsInternal.levelImportantRecurringErrorCount = levelImportantRecurringErrorCount;
		contentSourceDynamicPropsInternal.levelHighRecurringErrorCount = levelHighRecurringErrorCount;
		contentSourceDynamicPropsInternal.levelHighTotalCount = levelHighTotalCount;
		contentSourceDynamicPropsInternal.levelImportantTotalCount = levelImportantTotalCount;
		contentSourceDynamicPropsInternal.continuousCrawlStatus = continuousCrawlStatus;
		return contentSourceDynamicPropsInternal;
	}
}
