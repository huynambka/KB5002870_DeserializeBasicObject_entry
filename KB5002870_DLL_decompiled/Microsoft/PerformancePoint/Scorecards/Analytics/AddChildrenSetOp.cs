using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddChildrenSetOp : SetOperation
{
	public AddChildrenSetOp()
	{
	}

	public AddChildrenSetOp(string memberName)
		: base(memberName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddChildrenSetOp(this);
	}

	public override object Clone()
	{
		AddChildrenSetOp addChildrenSetOp = new AddChildrenSetOp();
		addChildrenSetOp.CopyFrom(this);
		return addChildrenSetOp;
	}
}
