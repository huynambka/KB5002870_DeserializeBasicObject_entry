using System;

namespace Microsoft.OData.UriParser;

public abstract class PathSegmentHandler
{
	public virtual void Handle(ODataPathSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(TypeSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(NavigationPropertySegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(EntitySetSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(SingletonSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(KeySegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(PropertySegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(OperationImportSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(OperationSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(DynamicPathSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(CountSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(NavigationPropertyLinkSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(ValueSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(BatchSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(BatchReferenceSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(MetadataSegment segment)
	{
		throw new NotImplementedException();
	}

	public virtual void Handle(PathTemplateSegment segment)
	{
		throw new NotImplementedException();
	}
}
