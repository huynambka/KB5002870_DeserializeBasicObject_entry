using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddMemberSetOp : SetOperation
{
	public AddMemberSetOp()
	{
	}

	public AddMemberSetOp(string memberName)
		: base(memberName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddMemberSetOp(this);
	}

	public override object Clone()
	{
		AddMemberSetOp addMemberSetOp = new AddMemberSetOp();
		addMemberSetOp.CopyFrom(this);
		return addMemberSetOp;
	}
}
