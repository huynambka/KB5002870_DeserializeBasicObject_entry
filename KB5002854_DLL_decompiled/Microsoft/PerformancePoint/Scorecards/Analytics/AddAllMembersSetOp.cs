using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddAllMembersSetOp : SetOperation
{
	public AddAllMembersSetOp()
	{
	}

	public AddAllMembersSetOp(string levelName)
		: base(levelName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddAllMembersSetOp(this);
	}

	public override object Clone()
	{
		AddAllMembersSetOp addAllMembersSetOp = new AddAllMembersSetOp();
		addAllMembersSetOp.CopyFrom(this);
		return addAllMembersSetOp;
	}
}
