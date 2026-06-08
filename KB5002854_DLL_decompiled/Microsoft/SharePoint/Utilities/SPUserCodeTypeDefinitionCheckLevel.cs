using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Utilities;

[SubsetCallableType]
public enum SPUserCodeTypeDefinitionCheckLevel
{
	Off,
	DiagnoseType,
	DiagnoseAll,
	Block
}
