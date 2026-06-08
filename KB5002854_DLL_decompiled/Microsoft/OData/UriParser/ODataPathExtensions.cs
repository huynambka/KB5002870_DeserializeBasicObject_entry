using System.Collections.Generic;
using System.Linq;
using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal static class ODataPathExtensions
{
	public static IEdmTypeReference EdmType(this ODataPath path)
	{
		return path.LastSegment.EdmType.ToTypeReference();
	}

	public static IEdmNavigationSource NavigationSource(this ODataPath path)
	{
		return path.LastSegment.TranslateWith(new DetermineNavigationSourceTranslator());
	}

	public static bool IsCollection(this ODataPath path)
	{
		return path.LastSegment.TranslateWith(new IsCollectionTranslator());
	}

	public static ODataPath AppendNavigationPropertySegment(this ODataPath path, IEdmNavigationProperty navigationProperty, IEdmNavigationSource navigationSource)
	{
		ODataPath oDataPath = new ODataPath(path);
		NavigationPropertySegment newSegment = new NavigationPropertySegment(navigationProperty, navigationSource);
		oDataPath.Add(newSegment);
		return oDataPath;
	}

	public static ODataPath AppendPropertySegment(this ODataPath path, IEdmStructuralProperty property)
	{
		ODataPath oDataPath = new ODataPath(path);
		PropertySegment newSegment = new PropertySegment(property);
		oDataPath.Add(newSegment);
		return oDataPath;
	}

	public static ODataPath AppendKeySegment(this ODataPath path, IEnumerable<KeyValuePair<string, object>> keys, IEdmEntityType edmType, IEdmNavigationSource navigationSource)
	{
		SplitEndingSegmentOfTypeHandler<TypeSegment> splitEndingSegmentOfTypeHandler = new SplitEndingSegmentOfTypeHandler<TypeSegment>();
		path.WalkWith(splitEndingSegmentOfTypeHandler);
		KeySegment newSegment = new KeySegment(keys, edmType, navigationSource);
		ODataPath firstPart = splitEndingSegmentOfTypeHandler.FirstPart;
		firstPart.Add(newSegment);
		foreach (ODataPathSegment item in splitEndingSegmentOfTypeHandler.LastPart)
		{
			firstPart.Add(item);
		}
		return firstPart;
	}

	public static ODataPath TrimEndingKeySegment(this ODataPath path)
	{
		SplitEndingSegmentOfTypeHandler<TypeSegment> splitEndingSegmentOfTypeHandler = new SplitEndingSegmentOfTypeHandler<TypeSegment>();
		SplitEndingSegmentOfTypeHandler<KeySegment> splitEndingSegmentOfTypeHandler2 = new SplitEndingSegmentOfTypeHandler<KeySegment>();
		path.WalkWith(splitEndingSegmentOfTypeHandler);
		splitEndingSegmentOfTypeHandler.FirstPart.WalkWith(splitEndingSegmentOfTypeHandler2);
		ODataPath firstPart = splitEndingSegmentOfTypeHandler2.FirstPart;
		foreach (ODataPathSegment item in splitEndingSegmentOfTypeHandler.LastPart)
		{
			firstPart.Add(item);
		}
		return firstPart;
	}

	public static ODataPath TrimEndingTypeSegment(this ODataPath path)
	{
		SplitEndingSegmentOfTypeHandler<TypeSegment> splitEndingSegmentOfTypeHandler = new SplitEndingSegmentOfTypeHandler<TypeSegment>();
		path.WalkWith(splitEndingSegmentOfTypeHandler);
		return splitEndingSegmentOfTypeHandler.FirstPart;
	}

	public static bool IsIndividualProperty(this ODataPath path)
	{
		ODataPathSegment lastSegment = path.TrimEndingTypeSegment().LastSegment;
		if (!(lastSegment is PropertySegment))
		{
			return lastSegment is DynamicPathSegment;
		}
		return true;
	}

	public static bool IsUndeclared(this ODataPath path)
	{
		ODataPathSegment lastSegment = path.TrimEndingTypeSegment().LastSegment;
		return lastSegment is DynamicPathSegment;
	}

	public static string ToContextUrlPathString(this ODataPath path)
	{
		return string.Concat(path.WalkWith(PathSegmentToContextUrlPathTranslator.DefaultInstance).ToArray()).TrimStart('/');
	}

	public static string ToResourcePathString(this ODataPath path, ODataUrlKeyDelimiter urlKeyDelimiter)
	{
		return string.Concat(path.WalkWith(new PathSegmentToResourcePathTranslator(urlKeyDelimiter)).ToArray()).TrimStart('/');
	}

	public static ODataSelectPath ToSelectPath(this ODataExpandPath path)
	{
		return new ODataSelectPath(path);
	}

	public static ODataExpandPath ToExpandPath(this ODataSelectPath path)
	{
		return new ODataExpandPath(path);
	}

	internal static IEdmNavigationSource TargetNavigationSource(this ODataPath path)
	{
		if (path == null)
		{
			return null;
		}
		return new ODataPathInfo(path).TargetNavigationSource;
	}
}
