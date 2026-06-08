using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddDefaultMemberSetOp : SetOperation
{
	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddDefaultMemberOp(this);
	}

	public override object Clone()
	{
		AddDefaultMemberSetOp addDefaultMemberSetOp = new AddDefaultMemberSetOp();
		addDefaultMemberSetOp.CopyFrom(this);
		return addDefaultMemberSetOp;
	}
}
