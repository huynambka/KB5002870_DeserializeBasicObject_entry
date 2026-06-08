namespace Microsoft.AnalysisServices.BackEnd;

internal abstract class NodeContainer : MarkupTag
{
	private AttributeCollection attributes;

	private NodeCollection nodes;

	public AttributeCollection Attributes
	{
		get
		{
			if (attributes == null)
			{
				attributes = new AttributeCollection(this);
			}
			return attributes;
		}
	}

	public bool HasAttributes
	{
		get
		{
			if (attributes != null && attributes.Count != 0)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasChildNodes
	{
		get
		{
			if (nodes != null && nodes.Count != 0)
			{
				return true;
			}
			return false;
		}
	}

	public NodeCollection Nodes
	{
		get
		{
			if (nodes == null)
			{
				nodes = new NodeCollection(this);
			}
			return nodes;
		}
	}

	internal NodeContainer()
	{
	}
}
