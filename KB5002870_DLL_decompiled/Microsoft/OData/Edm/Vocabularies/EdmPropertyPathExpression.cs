using System.Collections.Generic;

namespace Microsoft.OData.Edm.Vocabularies;

public class EdmPropertyPathExpression : EdmPathExpression
{
	public override EdmExpressionKind ExpressionKind => EdmExpressionKind.PropertyPath;

	public EdmPropertyPathExpression(string path)
		: base(path)
	{
	}

	public EdmPropertyPathExpression(params string[] pathSegments)
		: base(pathSegments)
	{
	}

	public EdmPropertyPathExpression(IEnumerable<string> pathSegments)
		: base(pathSegments)
	{
	}
}
