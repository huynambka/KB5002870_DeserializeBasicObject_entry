using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddFilterTopBottomSetOp : SetOperation
{
	public AddFilterTopBottomSetOp()
	{
	}

	public AddFilterTopBottomSetOp(int ftype, string hierarchy, Tuple tuple, string measure, string tupleCaption, string levelDepth, string level, double value1, string defaultMeasure)
	{
		base.TupleSet = ((tuple != null) ? tuple.ToString() : string.Empty);
		base.Name = "FilterTopBottom_" + ftype + base.TupleSet;
		base.Level = level;
		base.FilterType = ftype;
		base.FilterValue1 = value1;
		base.TupleCaption = tupleCaption;
		base.FilterHierarchy = hierarchy;
		base.FilterMeasure = measure;
		base.DefaultMeasure = defaultMeasure;
		base.LevelDepth = levelDepth;
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddFilterTopBottomSetOp(this);
	}

	public override object Clone()
	{
		AddFilterTopBottomSetOp addFilterTopBottomSetOp = new AddFilterTopBottomSetOp();
		addFilterTopBottomSetOp.CopyFrom(this);
		return addFilterTopBottomSetOp;
	}
}
