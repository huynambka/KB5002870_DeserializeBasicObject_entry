using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddCalcMemberSetOp : SetOperation
{
	public bool Aggregate { get; set; }

	public string Caption { get; set; }

	public AddCalcMemberSetOp()
	{
	}

	public AddCalcMemberSetOp(string memberName, string displayName, string memberDefinition)
		: base(memberName)
	{
		base.MemberDefinition = memberDefinition;
		Caption = displayName;
		Aggregate = true;
		if (memberDefinition != null && memberDefinition.Trim().StartsWith("aggregate", StringComparison.OrdinalIgnoreCase))
		{
			Aggregate = false;
		}
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddCalcMemberSetOp(this);
	}

	protected virtual void CopyFrom(AddCalcMemberSetOp element)
	{
		base.CopyFrom(element);
		Aggregate = element.Aggregate;
		Caption = element.Caption;
	}

	public override object Clone()
	{
		AddCalcMemberSetOp addCalcMemberSetOp = new AddCalcMemberSetOp();
		addCalcMemberSetOp.CopyFrom(this);
		return addCalcMemberSetOp;
	}
}
