using System;

namespace Microsoft.OData.UriParser;

public abstract class PathSegmentTranslator<T>
{
	public virtual T Translate(TypeSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(NavigationPropertySegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(EntitySetSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(SingletonSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(KeySegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(PropertySegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(OperationImportSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(OperationSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(DynamicPathSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(CountSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(NavigationPropertyLinkSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(ValueSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(BatchSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(BatchReferenceSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(MetadataSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual T Translate(PathTemplateSegment segment)
	{
		throw new NotImplementedException();
	}
}
