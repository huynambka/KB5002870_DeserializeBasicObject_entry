using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddParentSiblingsSetOp : SetOperation
{
	public AddParentSiblingsSetOp()
	{
	}

	public AddParentSiblingsSetOp(string memberName)
		: base(memberName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddParentSiblingsSetOp(this);
	}

	public override object Clone()
	{
		AddParentSiblingsSetOp addParentSiblingsSetOp = new AddParentSiblingsSetOp();
		addParentSiblingsSetOp.CopyFrom(this);
		return addParentSiblingsSetOp;
	}
}
