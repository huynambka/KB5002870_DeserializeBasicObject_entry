using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(IsBeta = true, ValueObject = true)]
[SubsetCallableType]
public enum ScriptSafeExternalEmbedding
{
	None,
	AllowedDomains,
	All
}
