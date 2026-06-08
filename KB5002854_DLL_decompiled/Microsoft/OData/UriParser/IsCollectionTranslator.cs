using System;
using Microsoft.OData.Edm;

namespace Microsoft.OData.UriParser;

internal sealed class IsCollectionTranslator : PathSegmentTranslator<bool>
{
	public override bool Translate(NavigationPropertySegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return EdmTypeSemantics.IsCollection(((IEdmProperty)segment.NavigationProperty).Type);
	}

	public override bool Translate(EntitySetSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return true;
	}

	public override bool Translate(KeySegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return false;
	}

	public override bool Translate(PropertySegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return false;
	}

	public override bool Translate(DynamicPathSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return false;
	}

	public override bool Translate(CountSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return false;
	}

	public override bool Translate(NavigationPropertyLinkSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return false;
	}

	public override bool Translate(BatchSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return false;
	}

	public override bool Translate(BatchReferenceSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return false;
	}

	public override bool Translate(ValueSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		throw new NotImplementedException(segment.ToString());
	}

	public override bool Translate(MetadataSegment segment)
	{
		ExceptionUtils.CheckArgumentNotNull(segment, "segment");
		return false;
	}
}
