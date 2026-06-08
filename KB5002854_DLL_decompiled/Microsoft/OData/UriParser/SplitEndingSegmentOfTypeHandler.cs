using System.Collections.Generic;
using System.Linq;

namespace Microsoft.OData.UriParser;

internal sealed class SplitEndingSegmentOfTypeHandler<T> : PathSegmentHandler where T : ODataPathSegment
{
	private readonly Queue<ODataPathSegment> first;

	private readonly Queue<ODataPathSegment> last;

	public ODataPath FirstPart => new ODataPath(first);

	public ODataPath LastPart => new ODataPath(last);

	public SplitEndingSegmentOfTypeHandler()
	{
		first = new Queue<ODataPathSegment>();
		last = new Queue<ODataPathSegment>();
	}

	public override void Handle(TypeSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(NavigationPropertySegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(EntitySetSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(SingletonSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(KeySegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(PropertySegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(OperationImportSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(OperationSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(DynamicPathSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(CountSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(NavigationPropertyLinkSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(ValueSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(BatchSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(BatchReferenceSegment segment)
	{
		CommonHandler(segment);
	}

	public override void Handle(MetadataSegment segment)
	{
		CommonHandler(segment);
	}

	private void CommonHandler(ODataPathSegment segment)
	{
		if (segment is T)
		{
			last.Enqueue(segment);
			return;
		}
		while (last.Any())
		{
			first.Enqueue(last.Dequeue());
		}
		first.Enqueue(segment);
	}
}
