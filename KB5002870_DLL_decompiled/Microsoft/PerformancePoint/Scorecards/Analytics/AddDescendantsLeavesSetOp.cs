using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddDescendantsLeavesSetOp : SetOperation
{
	public AddDescendantsLeavesSetOp()
	{
	}

	public AddDescendantsLeavesSetOp(string memberName)
		: base(memberName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddDescendantsLeavesSetOp(this);
	}

	public override object Clone()
	{
		AddDescendantsLeavesSetOp addDescendantsLeavesSetOp = new AddDescendantsLeavesSetOp();
		addDescendantsLeavesSetOp.CopyFrom(this);
		return addDescendantsLeavesSetOp;
	}
}
