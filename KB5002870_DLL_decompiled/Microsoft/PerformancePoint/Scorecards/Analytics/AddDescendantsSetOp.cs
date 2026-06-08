using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddDescendantsSetOp : SetOperation
{
	public string LevelName { get; set; }

	public AddDescendantsSetOp()
	{
	}

	public AddDescendantsSetOp(string memberName, string levelName)
		: base(memberName)
	{
		LevelName = levelName;
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddDescendantsSetOp(this);
	}

	protected virtual void CopyFrom(AddDescendantsSetOp element)
	{
		base.CopyFrom(element);
		LevelName = element.LevelName;
	}

	public override object Clone()
	{
		AddDescendantsSetOp addDescendantsSetOp = new AddDescendantsSetOp();
		addDescendantsSetOp.CopyFrom(this);
		return addDescendantsSetOp;
	}
}
