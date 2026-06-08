using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddDescendantsSubtreeSetOp : SetOperation
{
	public AddDescendantsSubtreeSetOp()
	{
	}

	public AddDescendantsSubtreeSetOp(string memberName)
		: base(memberName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddDescendantsSubtreeSetOp(this);
	}

	public override object Clone()
	{
		AddDescendantsSubtreeSetOp addDescendantsSubtreeSetOp = new AddDescendantsSubtreeSetOp();
		addDescendantsSubtreeSetOp.CopyFrom(this);
		return addDescendantsSubtreeSetOp;
	}
}
