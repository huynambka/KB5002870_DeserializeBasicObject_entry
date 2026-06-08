using System;

namespace Microsoft.Office.Access.SharedClient;

[NumericValues]
public enum RecordStatus
{
	Normal,
	Deleted,
	Error,
	Fixup
}
