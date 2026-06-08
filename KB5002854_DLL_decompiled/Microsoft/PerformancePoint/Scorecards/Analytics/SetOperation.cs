using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[KnownType(typeof(AddAllMembersSetOp))]
[KnownType(typeof(AddCalcMemberSetOp))]
[KnownType(typeof(AddChildrenSetOp))]
[KnownType(typeof(AddDefaultMemberSetOp))]
[KnownType(typeof(AddDescendantsLeavesSetOp))]
[KnownType(typeof(AddDescendantsSetOp))]
[KnownType(typeof(AddDescendantsSubtreeSetOp))]
[KnownType(typeof(AddFilterSetOp))]
[KnownType(typeof(AddFilterTopBottomSetOp))]
[KnownType(typeof(AddMemberSetOp))]
[KnownType(typeof(AddNamedSetSetOp))]
[KnownType(typeof(AddParentSiblingsSetOp))]
[KnownType(typeof(EliminateDescendantsSetOp))]
[KnownType(typeof(EliminateMemberSetOp))]
[Serializable]
[XmlInclude(typeof(AddAllMembersSetOp))]
[XmlInclude(typeof(AddCalcMemberSetOp))]
[XmlInclude(typeof(AddChildrenSetOp))]
[XmlInclude(typeof(AddDefaultMemberSetOp))]
[XmlInclude(typeof(AddDescendantsLeavesSetOp))]
[XmlInclude(typeof(AddDescendantsSetOp))]
[XmlInclude(typeof(AddDescendantsSubtreeSetOp))]
[XmlInclude(typeof(AddFilterSetOp))]
[XmlInclude(typeof(AddFilterTopBottomSetOp))]
[XmlInclude(typeof(AddMemberSetOp))]
[XmlInclude(typeof(AddNamedSetSetOp))]
[XmlInclude(typeof(AddParentSiblingsSetOp))]
[XmlInclude(typeof(EliminateDescendantsSetOp))]
[XmlInclude(typeof(EliminateMemberSetOp))]
public abstract class SetOperation
{
	public string Name { get; set; }

	public double FilterValue1 { get; set; }

	public double FilterValue2 { get; set; }

	public string TupleSet { get; set; }

	public string TupleCaption { get; set; }

	public string FilterHierarchy { get; set; }

	public string FilterMeasure { get; set; }

	public string DefaultMeasure { get; set; }

	public string Level { get; set; }

	public string LevelDepth { get; set; }

	public int FilterType { get; set; }

	public string MemberDefinition { get; set; }

	protected SetOperation()
	{
	}

	protected SetOperation(string name)
	{
		Name = name;
	}

	public abstract void AcceptVisitor(IMemberSetVisitor visitor);

	protected virtual void CopyFrom(SetOperation element)
	{
		Name = element.Name;
		FilterValue1 = element.FilterValue1;
		FilterValue2 = element.FilterValue2;
		TupleSet = element.TupleSet;
		TupleCaption = element.TupleCaption;
		FilterHierarchy = element.FilterHierarchy;
		FilterMeasure = element.FilterMeasure;
		DefaultMeasure = element.DefaultMeasure;
		Level = element.Level;
		LevelDepth = element.LevelDepth;
		FilterType = element.FilterType;
		MemberDefinition = element.MemberDefinition;
	}

	public abstract object Clone();
}
