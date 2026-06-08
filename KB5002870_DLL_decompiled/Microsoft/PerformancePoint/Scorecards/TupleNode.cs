using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class TupleNode : ICloneable
{
	private Tuple tuple;

	private TupleNodeCollection children = new TupleNodeCollection();

	[XmlElement]
	public Tuple Tuple
	{
		get
		{
			return tuple;
		}
		set
		{
			tuple = value;
		}
	}

	[XmlArray]
	public TupleNodeCollection Children => children;

	[XmlIgnore]
	public bool IsLeaf => children.Count == 0;

	[XmlIgnore]
	public bool IsPlaceholder => null == tuple;

	public TupleNode()
	{
	}

	public TupleNode(Tuple tuple)
	{
		this.tuple = tuple;
	}

	public virtual object Clone()
	{
		TupleNode tupleNode = new TupleNode();
		tupleNode.CopyFrom(this);
		return tupleNode;
	}

	protected virtual void CopyFrom(TupleNode element)
	{
		tuple = element.tuple;
		children = (TupleNodeCollection)element.children.Clone();
	}

	public virtual void Validate()
	{
		if (null != Tuple)
		{
			Tuple.Validate();
		}
		if (Children != null)
		{
			Children.Validate();
		}
	}

	public static TupleNode FromMemberNode(MemberNode memberNode)
	{
		if (memberNode == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("MemberNode"));
		}
		TupleNode tupleNode = new TupleNode();
		tupleNode.tuple = new Tuple(memberNode.Member);
		foreach (MemberNode child in memberNode.Children)
		{
			tupleNode.children.Add(FromMemberNode(child));
		}
		return tupleNode;
	}
}
