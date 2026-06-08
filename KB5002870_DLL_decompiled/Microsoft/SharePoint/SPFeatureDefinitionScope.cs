using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "FeatureDefinitionScope")]
[SubsetCallableType]
public enum SPFeatureDefinitionScope
{
	None,
	Farm,
	Site,
	Web
}
