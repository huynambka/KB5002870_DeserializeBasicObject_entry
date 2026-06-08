using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Publishing.Internal;

internal interface ICachedListItem : ICachedObject, IDisposable, ICacheAble
{
	bool IsPublishingPage { get; }

	ICachedList ParentList { get; }

	int ListItemId { get; }

	Guid DefaultApprovalWorkflowId { get; }

	IList<CachedWorkflow> Workflows { get; }

	bool IsMajorVersion { get; }

	bool IsCheckedOutVersion { get; }

	SPCustomizedPageStatus FileCustomizedPageStatus { get; }

	SPLockType FileLockType { get; }

	bool HasFile { get; }

	SPFileLevel Level { get; }

	bool ModerationStatusHasValue { get; }

	SPModerationStatusType ModerationStatus { get; }

	DateTime StartDate { get; }

	bool IsCheckedOut { get; }

	int CheckedOutByUserId { get; }

	SPResourcePath FileServerRelativePath { get; }

	string FileUIVersionLabel { get; }

	int FileUIVersion { get; }

	bool IsScheduledItem { get; }

	DateTime EndDate { get; }

	string DisplayName { get; }

	bool HasMajorVersion { get; }

	bool HasMinorVersion { get; }

	string CheckedOutByUserLoginName { get; }

	string CheckedOutByUserName { get; }

	string CheckedOutByUserEmail { get; }

	string SaveSucceededField { get; }

	string SaveSucceededRequestDigest { get; }

	object this[string index] { get; }

	object this[Guid index] { get; }

	bool HasCheckedOutVersion { get; }

	object GetValueAsEnum(Guid fieldIndex, Type enumType, object defaultValue);

	object GetFieldContents(Guid index, bool refetchIfFieldNotFound);

	object GetFieldContents(string index, bool refetchIfFieldNotFound);
}
