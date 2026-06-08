using System;

namespace Microsoft.SharePoint.WebPartPages;

internal struct CustomEnumType
{
	public Type enumType;

	public string[] resourceStrings;

	public CustomEnumType(Type type, string[] strings)
	{
		enumType = type;
		resourceStrings = strings;
	}
}
