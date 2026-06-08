using Microsoft.OData.Edm;
using Microsoft.OData.Metadata;

namespace Microsoft.OData.UriParser;

internal sealed class PathSegmentToStringTranslator : PathSegmentTranslator<string>
{
	internal static readonly PathSegmentToStringTranslator Instance = new PathSegmentToStringTranslator();

	private PathSegmentToStringTranslator()
	{
	}

	public override string Translate(TypeSegment segment)
	{
		return ExtensionMethods.FullTypeName(segment.EdmType);
	}

	public override string Translate(NavigationPropertySegment segment)
	{
		return ((IEdmNamedElement)segment.NavigationProperty).Name;
	}

	public override string Translate(PropertySegment segment)
	{
		return ((IEdmNamedElement)segment.Property).Name;
	}

	public override string Translate(OperationSegment segment)
	{
		return segment.Operations.OperationGroupFullName();
	}

	public override string Translate(OperationImportSegment segment)
	{
		return segment.OperationImports.OperationImportGroupFullName();
	}

	public override string Translate(DynamicPathSegment segment)
	{
		return segment.Identifier;
	}
}
