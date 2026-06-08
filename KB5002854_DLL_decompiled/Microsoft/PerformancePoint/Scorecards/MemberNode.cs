using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class MemberNode : ICloneable
{
	private Member member;

	private MemberNodeCollection children = new MemberNodeCollection();

	[NonSerialized]
	private object tag;

	private ScorecardNodeTypes nodeType = ScorecardNodeTypes.Member;

	[XmlElement]
	public Member Member
	{
		get
		{
			return member;
		}
		set
		{
			member = value;
		}
	}

	[XmlArray]
	public MemberNodeCollection Children => children;

	[XmlIgnore]
	public object Tag
	{
		get
		{
			return tag;
		}
		set
		{
			tag = value;
		}
	}

	[XmlAttribute]
	public ScorecardNodeTypes NodeType
	{
		get
		{
			return nodeType;
		}
		set
		{
			nodeType = value;
		}
	}

	[XmlIgnore]
	public bool IsLeaf => children.Count == 0;

	[XmlIgnore]
	public bool IsPlaceholder => null == member;

	public MemberNode()
	{
	}

	public MemberNode(Member member)
	{
		this.member = member;
	}

	public virtual object Clone()
	{
		MemberNode memberNode = new MemberNode();
		memberNode.CopyFrom(this);
		return memberNode;
	}

	protected virtual void CopyFrom(MemberNode element)
	{
		member = element.member;
		children = (MemberNodeCollection)element.children.Clone();
	}

	public virtual void Validate()
	{
		if (Member != null)
		{
			Member.Validate();
		}
		if (Children != null)
		{
			Children.Validate();
		}
	}
}
