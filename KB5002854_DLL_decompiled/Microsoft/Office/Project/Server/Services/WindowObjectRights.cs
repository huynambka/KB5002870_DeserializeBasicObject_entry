using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Project.Server.Services;

[ComVisible(false)]
[Flags]
internal enum WindowObjectRights : uint
{
	Delete = 0x10000u,
	ReadControl = 0x20000u,
	WriteDac = 0x40000u,
	WriteOwner = 0x80000u,
	StandardRightsAll = 0x1F0000u,
	SpecificRightsAll = 0xFFFFu,
	GenericRead = 0x80000000u,
	GenericWrite = 0x40000000u,
	GenericExecute = 0x20000000u,
	GenericAll = 0x10000000u,
	StandardRightsExecute = 0x20000u,
	StandardRightsRead = 0x20000u,
	StandardRightsRequired = 0xF0000u,
	StandardRightsWrite = 0x20000u,
	WinstaAllAccess = 0x37Fu,
	WinstaEnumDesktops = 1u,
	WinstaReadAttributes = 2u,
	WinstaAccessClipboard = 4u,
	WinstaCreateDesktop = 8u,
	WinstaWriteAttributes = 0x10u,
	WinstaAccessGlobalAtoms = 0x20u,
	WinstaExitWindows = 0x40u,
	WinstaEnumerate = 0x100u,
	WinstaReadScreen = 0x200u,
	WinstaInteractiveGenericRead = 0x20303u,
	WinstaInteractiveGenericWrite = 0x2001Cu,
	WinstaInteractiveGenericExecute = 0x20060u,
	WinstaInteractiveGenericAll = 0xF037Fu,
	WinstaGenericRead = 0x20103u,
	WinstaGenericWrite = 0x2000Cu,
	WinstaGenericExecute = 0x20060u,
	WinstaGenericAll = 0xF016Fu,
	DesktopReadObjects = 1u,
	DesktopCreateWindow = 2u,
	DesktopCreateMenu = 4u,
	DesktopHookControl = 8u,
	DesktopJournalRecord = 0x10u,
	DesktopJournalPlayback = 0x20u,
	DesktopEnumerate = 0x40u,
	DesktopWriteObjects = 0x80u,
	DesktopSwitchDesktop = 0x100u,
	DesktopGenericRead = 0x20041u,
	DesktopGenericWrite = 0x200BEu,
	DesktopGenericExecute = 0x20100u,
	DesktopGenericAll = 0xF01FFu
}
