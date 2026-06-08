using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[Flags]
[SubsetCallableType]
public enum SPViewFlags : long
{
	None = 0L,
	Html = 1L,
	ClientModified = 2L,
	TabularView = 4L,
	Hidden = 8L,
	LockWeb = 0x10L,
	ReadOnly = 0x20L,
	FailIfEmpty = 0x40L,
	FreeForm = 0x80L,
	FileDialog = 0x100L,
	FileDialogTemplates = 0x200L,
	AggregationView = 0x400L,
	Grid = 0x800L,
	Recursive = 0x1000L,
	RecurrenceRowset = 0x2000L,
	Contributor = 0x4000L,
	Moderator = 0x8000L,
	Threaded = 0x10000L,
	Chart = 0x20000L,
	Personal = 0x40000L,
	Calendar = 0x80000L,
	Default = 0x100000L,
	FilesOnly = 0x200000L,
	Ordered = 0x400000L,
	Mobile = 0x800000L,
	DefaultMobile = 0x1000000L,
	IncludeVersions = 0x2000000L,
	Gantt = 0x4000000L,
	IncludeRootFolder = 0x8000000L,
	DefaultViewForContentType = 0x10000000L,
	HideUnapproved = 0x20000000L,
	RequiresClientIntegration = 0x40000000L,
	Unknown = 0x80000000L
}
