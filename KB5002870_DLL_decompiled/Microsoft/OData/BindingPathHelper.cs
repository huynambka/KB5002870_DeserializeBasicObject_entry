using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.UriParser;

namespace Microsoft.OData;

internal static class BindingPathHelper
{
	public static bool MatchBindingPath(IEdmPathExpression bindingPath, List<ODataPathSegment> parsedSegments)
	{
		List<string> list = bindingPath.PathSegments.ToList();
		if (list.Count == 1)
		{
			return true;
		}
		int num = list.Count - 2;
		for (int num2 = parsedSegments.Count - 1; num2 >= 0; num2--)
		{
			ODataPathSegment oDataPathSegment = parsedSegments[num2];
			if (oDataPathSegment is PropertySegment || (oDataPathSegment is NavigationPropertySegment && oDataPathSegment.TargetEdmNavigationSource is IEdmContainedEntitySet))
			{
				if (num < 0 || string.CompareOrdinal(list[num], oDataPathSegment.Identifier) != 0)
				{
					return false;
				}
				num--;
			}
			else if (oDataPathSegment is TypeSegment)
			{
				if (num >= 0 && list[num].Contains("."))
				{
					if (string.CompareOrdinal(list[num], ExtensionMethods.FullTypeName(ExtensionMethods.AsElementType(oDataPathSegment.EdmType))) != 0)
					{
						return false;
					}
					num--;
				}
			}
			else if (oDataPathSegment is EntitySetSegment || oDataPathSegment is SingletonSegment || oDataPathSegment is NavigationPropertySegment)
			{
				break;
			}
		}
		if (num != -1)
		{
			return false;
		}
		return true;
	}
}
