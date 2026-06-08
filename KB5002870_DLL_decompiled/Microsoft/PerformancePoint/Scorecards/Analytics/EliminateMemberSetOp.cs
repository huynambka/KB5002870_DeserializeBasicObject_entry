using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class EliminateMemberSetOp : SetOperation
{
	public EliminateMemberSetOp()
	{
	}

	public EliminateMemberSetOp(string memberName)
		: base(memberName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitEliminateMemberSetOp(this);
	}

	public override object Clone()
	{
		EliminateMemberSetOp eliminateMemberSetOp = new EliminateMemberSetOp();
		eliminateMemberSetOp.CopyFrom(this);
		return eliminateMemberSetOp;
	}
}
