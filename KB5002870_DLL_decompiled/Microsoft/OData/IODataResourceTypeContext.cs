using Microsoft.OData.Edm;

namespace Microsoft.OData;

internal interface IODataResourceTypeContext
{
	string NavigationSourceName { get; }

	string NavigationSourceEntityTypeName { get; }

	string NavigationSourceFullTypeName { get; }

	EdmNavigationSourceKind NavigationSourceKind { get; }

	string ExpectedResourceTypeName { get; }

	bool IsMediaLinkEntry { get; }

	bool IsFromCollection { get; }
}
