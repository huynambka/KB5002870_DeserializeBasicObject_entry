using System;

namespace Microsoft.Office.Project.Server.BusinessLayer.QueueMsg;

[Flags]
[Serializable]
internal enum ReportingLookupTableChange
{
	LookupTable = 1,
	MaskStructure = 2,
	MaskValues = 4,
	LookupTableStructure = 8,
	LookupTableValues = 0x10,
	All = 0x1F
}
