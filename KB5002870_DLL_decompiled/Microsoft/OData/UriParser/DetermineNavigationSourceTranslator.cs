using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class DetermineNavigationSourceTranslator : PathSegmentTranslator<IEdmNavigationSource>
{
	public override IEdmNavigationSource Translate(NavigationPropertyLinkSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return segment.NavigationSource;
	}

	public override IEdmNavigationSource Translate(TypeSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return segment.NavigationSource;
	}

	public override IEdmNavigationSource Translate(NavigationPropertySegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return segment.NavigationSource;
	}

	public override IEdmNavigationSource Translate(EntitySetSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return (IEdmNavigationSource)(object)segment.EntitySet;
	}

	public override IEdmNavigationSource Translate(SingletonSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return (IEdmNavigationSource)(object)segment.Singleton;
	}

	public override IEdmNavigationSource Translate(KeySegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return segment.NavigationSource;
	}

	public override IEdmNavigationSource Translate(PropertySegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		if (ExtensionMethods.AsElementType(segment.EdmType) is IEdmComplexType)
		{
			return segment.TargetEdmNavigationSource;
		}
		return null;
	}

	public override IEdmNavigationSource Translate(OperationImportSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return (IEdmNavigationSource)(object)segment.EntitySet;
	}

	public override IEdmNavigationSource Translate(OperationSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return (IEdmNavigationSource)(object)segment.EntitySet;
	}

	public override IEdmNavigationSource Translate(CountSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return null;
	}

	public override IEdmNavigationSource Translate(DynamicPathSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return null;
	}

	public override IEdmNavigationSource Translate(ValueSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return null;
	}

	public override IEdmNavigationSource Translate(BatchSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return null;
	}

	public override IEdmNavigationSource Translate(BatchReferenceSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return (IEdmNavigationSource)(object)segment.EntitySet;
	}

	public override IEdmNavigationSource Translate(MetadataSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return null;
	}
}
