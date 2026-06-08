using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.Edm;

public class EdmPathExpression : EdmElement, IEdmPathExpression, IEdmExpression, IEdmElement
{
	private IEnumerable<string> pathSegments;

	private string path;

	public IEnumerable<string> PathSegments => pathSegments ?? (pathSegments = path.Split('/'));

	public string Path => path ?? (path = string.Join("/", pathSegments.ToArray()));

	public virtual EdmExpressionKind ExpressionKind => EdmExpressionKind.Path;

	public EdmPathExpression(string path)
	{
		EdmUtil.CheckArgumentNull(path, "path");
		this.path = path;
	}

	public EdmPathExpression(params string[] pathSegments)
		: this((IEnumerable<string>)pathSegments)
	{
	}

	public EdmPathExpression(IEnumerable<string> pathSegments)
	{
		EdmUtil.CheckArgumentNull(pathSegments, "pathSegments");
		if (pathSegments.Any((string segment) => segment.Contains("/")))
		{
			throw new ArgumentException(Strings.PathSegmentMustNotContainSlash);
		}
		this.pathSegments = pathSegments.ToList();
	}
}
