using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class EliminateDescendantsSetOp : SetOperation
{
	public EliminateDescendantsSetOp()
	{
	}

	public EliminateDescendantsSetOp(string memberName)
		: base(memberName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitEliminateDescendantsSetOp(this);
	}

	public override object Clone()
	{
		EliminateDescendantsSetOp eliminateDescendantsSetOp = new EliminateDescendantsSetOp();
		eliminateDescendantsSetOp.CopyFrom(this);
		return eliminateDescendantsSetOp;
	}
}
