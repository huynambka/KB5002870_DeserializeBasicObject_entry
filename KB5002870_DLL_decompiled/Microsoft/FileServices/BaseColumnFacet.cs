using Microsoft.FileServices.StsomWrappers;
using Microsoft.SharePoint;

namespace Microsoft.FileServices;

internal abstract class BaseColumnFacet
{
	internal abstract SPFieldType Type { get; }

	internal abstract void ApplyTo(ISPFieldWrapper field);
}
