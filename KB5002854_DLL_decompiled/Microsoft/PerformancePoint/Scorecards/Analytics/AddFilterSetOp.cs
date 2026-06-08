using System;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class AddFilterSetOp : SetOperation
{
	public AddFilterSetOp()
	{
	}

	public AddFilterSetOp(string hierarchy, Tuple tuple, string measure, string tupleCaption, int ftype, string levelDepth, string level, double value1, double value2, string defaultMeasure)
	{
		base.TupleSet = ((tuple != null) ? tuple.ToString() : string.Empty);
		base.Name = "FilterSetOp_" + ftype + base.TupleSet;
		base.Level = level;
		base.FilterType = ftype;
		base.FilterValue1 = value1;
		base.FilterValue2 = value2;
		base.TupleCaption = tupleCaption;
		base.FilterHierarchy = hierarchy;
		base.FilterMeasure = measure;
		base.DefaultMeasure = defaultMeasure;
		base.LevelDepth = levelDepth;
	}

	public override void AcceptVisitor(IMemberSetVisitor visitor)
	{
		visitor?.VisitAddFilterSetOp(this);
	}

	public override object Clone()
	{
		AddFilterSetOp addFilterSetOp = new AddFilterSetOp();
		addFilterSetOp.CopyFrom(this);
		return addFilterSetOp;
	}
}
