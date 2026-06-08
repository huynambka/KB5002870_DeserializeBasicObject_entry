using System.Collections;

namespace Microsoft.AnalysisServices.BackEnd;

internal class NodeCollection : CollectionBase
{
	private NodeContainer parent;

	public MarkupTag this[int index] => (MarkupTag)base.InnerList[index];

	internal NodeCollection(NodeContainer parent)
	{
		this.parent = parent;
	}

	internal void Add(MarkupTag node)
	{
		node.SetParent(parent);
		base.InnerList.Add(node);
	}

	public int IndexOf(MarkupTag node)
	{
		return base.InnerList.IndexOf(node);
	}

	internal void Insert(int index, MarkupTag node)
	{
		base.InnerList.Insert(index, node);
	}

	internal void Remove(MarkupTag node)
	{
		base.InnerList.Remove(node);
	}
}
