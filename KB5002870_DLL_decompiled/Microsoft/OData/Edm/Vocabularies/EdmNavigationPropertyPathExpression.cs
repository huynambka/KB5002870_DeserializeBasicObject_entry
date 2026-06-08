using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmNavigationPropertyPathExpression : EdmPathExpression
{
	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.NavigationPropertyPath;

	public EdmNavigationPropertyPathExpression(string path)
		: base(path)
	{
	}

	public EdmNavigationPropertyPathExpression(params string[] pathSegments)
		: base(pathSegments)
	{
	}

	public EdmNavigationPropertyPathExpression(IEnumerable<string> pathSegments)
		: base(pathSegments)
	{
	}
}
