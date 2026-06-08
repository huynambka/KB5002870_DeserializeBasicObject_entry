using Cobalt.Base.Graphing;

namespace Cobalt.OpcSchema;

public class DepthFirstPartTraverser : DepthFirstTraverser<PartRoot>
{
	public new PartIterator Iterator => base.Iterator as PartIterator;

	public DepthFirstPartTraverser(PackageRoot root)
		: base((GraphIterator<PartRoot>)new PartIterator(root), rootTraversalAtIteratorPosition: false)
	{
	}

	public DepthFirstPartTraverser(PartRoot root)
		: base((GraphIterator<PartRoot>)new PartIterator(root), rootTraversalAtIteratorPosition: false)
	{
	}
}
