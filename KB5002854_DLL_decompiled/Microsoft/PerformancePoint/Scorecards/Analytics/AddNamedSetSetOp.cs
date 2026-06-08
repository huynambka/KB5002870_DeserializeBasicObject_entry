using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddNamedSetSetOp : SetOperation
{
	public AddNamedSetSetOp()
	{
	}

	public AddNamedSetSetOp(string namedSetName)
		: base(namedSetName)
	{
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddNamedSetSetOp(this);
	}

	public override object Clone()
	{
		AddNamedSetSetOp addNamedSetSetOp = new AddNamedSetSetOp();
		addNamedSetSetOp.CopyFrom(this);
		return addNamedSetSetOp;
	}
}
