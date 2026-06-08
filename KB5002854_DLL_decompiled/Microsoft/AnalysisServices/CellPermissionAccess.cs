using System.Runtime.InteropServices;

namespace Microsoft.AnalysisServices;

[Guid("D42D5E20-42CF-4d5b-AD48-08AC68793304")]
public enum CellPermissionAccess
{
	Read,
	ReadContingent,
	ReadWrite
}
