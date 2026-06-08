using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("66508CE8-5ACB-482e-B808-04AE2B227391")]
public enum PersistenceType
{
	NotPersisted,
	Metadata,
	All
}
