using System;

namespace Microsoft.Office.Project.Server.Interfaces;

[Flags]
internal enum EngineSessionState
{
	Initialized = 0,
	OpenedProject = 1,
	Reconnected = 2,
	WriteLocked = 4,
	DocumentIsDirty = 8,
	InVisibilityModeSync = 0x10,
	InStatusApprovalsOrPreview = 0x20
}
