using System;

namespace Microsoft.SharePoint.FileSync;

[Flags]
internal enum SyncKnowledgeFlags
{
	None = 0,
	SiteReadOnlyMode = 1,
	HasRequiredColumn = 2,
	RequiredColumnIsSet = 4,
	HasListSchemaChange = 8,
	ParsableFileEnumeration = 0x10,
	TombstoneEnumeration = 0x20
}
