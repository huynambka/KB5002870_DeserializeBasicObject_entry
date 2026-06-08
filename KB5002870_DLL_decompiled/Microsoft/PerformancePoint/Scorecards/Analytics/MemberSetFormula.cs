using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
public class MemberSetFormula : MemberSet
{
	public enum SetOperationType
	{
		AddChildren,
		AddDefaultMember,
		AddDescendantsLeaves,
		AddDescendants,
		AddDescendantsSubtree,
		AddMember,
		AddCalcMember,
		AddNamedSet,
		AddParentSiblings,
		AddAllMembers,
		EliminateDescendants,
		EliminateMember
	}

	public enum FilterType
	{
		ClearFilter,
		TopCount,
		TopPercent,
		TopSum,
		BottomCount,
		BottomPercent,
		BottomSum,
		Equal,
		NotEqual,
		GreaterThan,
		GreaterThanOrEqual,
		LessThan,
		LessThanOrEqual,
		Between,
		NotBetween
	}

	private readonly SetOperationsList operationsList = new SetOperationsList();

	private bool isFiltered;

	[XmlArray("Operations")]
	public SetOperationsList OperationsList => operationsList;

	[XmlIgnore]
	public int OperationsCount => operationsList.Count;

	public bool IsFiltered => isFiltered;

	public MemberSetFormula()
	{
	}

	public MemberSetFormula(string hierarchyName)
		: base(hierarchyName)
	{
	}

	public int AddOperation(SetOperationType setOp, string memberName, string levelName)
	{
		int result = -1;
		if (!string.IsNullOrEmpty(memberName))
		{
			switch (setOp)
			{
			case SetOperationType.AddChildren:
				result = AddChildren(memberName);
				break;
			case SetOperationType.AddDefaultMember:
				result = AddDefaultMember();
				break;
			case SetOperationType.AddDescendantsLeaves:
				result = AddDescendantsLeaves(memberName);
				break;
			case SetOperationType.AddDescendants:
				result = AddDescendants(memberName, levelName);
				break;
			case SetOperationType.AddDescendantsSubtree:
				result = AddDescendantsSubtree(memberName);
				break;
			case SetOperationType.AddMember:
				result = AddMember(memberName);
				break;
			case SetOperationType.AddCalcMember:
				result = AddCalcMember(memberName);
				break;
			case SetOperationType.AddNamedSet:
				result = AddNamedSet(memberName);
				break;
			case SetOperationType.AddParentSiblings:
				result = AddParentSiblings(memberName);
				break;
			case SetOperationType.AddAllMembers:
				result = AddAllMembers(levelName);
				break;
			case SetOperationType.EliminateDescendants:
				result = EliminateDescendants(memberName);
				break;
			case SetOperationType.EliminateMember:
				result = EliminateMember(memberName);
				break;
			}
		}
		return result;
	}

	public int AddChildren(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return AddOperation(new AddChildrenSetOp(memberName));
	}

	public int AddDefaultMember()
	{
		return AddOperation(new AddDefaultMemberSetOp());
	}

	public int AddDescendantsLeaves(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return AddOperation(new AddDescendantsLeavesSetOp(memberName));
	}

	public int AddDescendants(string memberName, string levelName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		if (string.IsNullOrEmpty(levelName))
		{
			throw new ArgumentNullException("levelName");
		}
		return AddOperation(new AddDescendantsSetOp(memberName, levelName));
	}

	public int AddDescendantsSubtree(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return AddOperation(new AddDescendantsSubtreeSetOp(memberName));
	}

	public int AddMember(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return AddOperation(new AddMemberSetOp(memberName));
	}

	public int AddCalcMember(string memberName)
	{
		return AddCalcMember(memberName, null);
	}

	public int AddCalcMember(string memberName, string memberDefinition)
	{
		return AddCalcMember(memberName, memberName, memberDefinition);
	}

	public int AddCalcMember(string memberName, string memberDisplayName, string memberDefinition)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return AddOperation(new AddCalcMemberSetOp(memberName, memberDisplayName, memberDefinition));
	}

	public int AddNamedSet(string namedSetName)
	{
		if (string.IsNullOrEmpty(namedSetName))
		{
			throw new ArgumentNullException("namedSetName");
		}
		return AddOperation(new AddNamedSetSetOp(namedSetName));
	}

	public int AddParentSiblings(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return AddOperation(new AddParentSiblingsSetOp(memberName));
	}

	public int AddAllMembers(string levelName)
	{
		if (string.IsNullOrEmpty(levelName))
		{
			throw new ArgumentNullException("levelName");
		}
		return AddOperation(new AddAllMembersSetOp(levelName));
	}

	public int EliminateDescendants(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return AddOperation(new EliminateDescendantsSetOp(memberName));
	}

	public int EliminateMember(string memberName)
	{
		if (string.IsNullOrEmpty(memberName))
		{
			throw new ArgumentNullException("memberName");
		}
		return AddOperation(new EliminateMemberSetOp(memberName));
	}

	public SetOperation GetOperation(int index)
	{
		if (operationsList.Count > index && index >= 0)
		{
			return operationsList[index];
		}
		return null;
	}

	public void VisitSetNodes(IMemberSetVisitor visitor)
	{
		if (visitor != null)
		{
			visitor.VisitMemberSet(this);
			for (int i = 0; i < operationsList.Count; i++)
			{
				SetOperation setOperation = operationsList[i];
				setOperation.AcceptVisitor(visitor);
			}
			visitor.LeaveMemberSet(this);
		}
	}

	protected virtual void CopyFrom(MemberSetFormula element)
	{
		base.CopyFrom(element);
		for (int i = 0; i < element.OperationsList.Count; i++)
		{
			operationsList.Add((SetOperation)element.OperationsList[i].Clone());
		}
	}

	public override object Clone()
	{
		MemberSetFormula memberSetFormula = new MemberSetFormula();
		memberSetFormula.CopyFrom(this);
		return memberSetFormula;
	}

	public void AddFilter(FilterType filterType, string hierarchy, Tuple tuple, string measure, string tupleCaption, string levelDepth, string level, double value1, double value2, string defaultMeasure)
	{
		isFiltered = true;
		switch (filterType)
		{
		case FilterType.TopCount:
			AddOperation(new AddFilterTopBottomSetOp(1, hierarchy, tuple, measure, tupleCaption, levelDepth, level, (int)value1, defaultMeasure));
			break;
		case FilterType.TopPercent:
			AddOperation(new AddFilterTopBottomSetOp(2, hierarchy, tuple, measure, tupleCaption, levelDepth, level, value1, defaultMeasure));
			break;
		case FilterType.TopSum:
			AddOperation(new AddFilterTopBottomSetOp(3, hierarchy, tuple, measure, tupleCaption, levelDepth, level, value1, defaultMeasure));
			break;
		case FilterType.BottomCount:
			AddOperation(new AddFilterTopBottomSetOp(4, hierarchy, tuple, measure, tupleCaption, levelDepth, level, (int)value1, defaultMeasure));
			break;
		case FilterType.BottomPercent:
			AddOperation(new AddFilterTopBottomSetOp(5, hierarchy, tuple, measure, tupleCaption, levelDepth, level, value1, defaultMeasure));
			break;
		case FilterType.BottomSum:
			AddOperation(new AddFilterTopBottomSetOp(6, hierarchy, tuple, measure, tupleCaption, levelDepth, level, value1, defaultMeasure));
			break;
		case FilterType.Equal:
			AddOperation(new AddFilterSetOp(hierarchy, tuple, measure, tupleCaption, 7, levelDepth, level, value1, value2, defaultMeasure));
			break;
		case FilterType.NotEqual:
			AddOperation(new AddFilterSetOp(hierarchy, tuple, measure, tupleCaption, 8, levelDepth, level, value1, value2, defaultMeasure));
			break;
		case FilterType.GreaterThan:
			AddOperation(new AddFilterSetOp(hierarchy, tuple, measure, tupleCaption, 9, levelDepth, level, value1, value2, defaultMeasure));
			break;
		case FilterType.GreaterThanOrEqual:
			AddOperation(new AddFilterSetOp(hierarchy, tuple, measure, tupleCaption, 10, levelDepth, level, value1, value2, defaultMeasure));
			break;
		case FilterType.LessThan:
			AddOperation(new AddFilterSetOp(hierarchy, tuple, measure, tupleCaption, 11, levelDepth, level, value1, value2, defaultMeasure));
			break;
		case FilterType.LessThanOrEqual:
			AddOperation(new AddFilterSetOp(hierarchy, tuple, measure, tupleCaption, 12, levelDepth, level, value1, value2, defaultMeasure));
			break;
		case FilterType.Between:
			AddOperation(new AddFilterSetOp(hierarchy, tuple, measure, tupleCaption, 13, levelDepth, level, value1, value2, defaultMeasure));
			break;
		case FilterType.NotBetween:
			AddOperation(new AddFilterSetOp(hierarchy, tuple, measure, tupleCaption, 14, levelDepth, level, value1, value2, defaultMeasure));
			break;
		}
	}

	public void RemoveFilter(FilterType filterType, Tuple tuple, int level)
	{
		switch (filterType)
		{
		case FilterType.TopCount:
			DeleteOperation("FilterTopCount" + tuple);
			break;
		case FilterType.BottomCount:
			DeleteOperation("FilterBottomCount" + tuple);
			break;
		}
	}

	public void RemoveFilters()
	{
		for (int num = operationsList.Count - 1; num >= 0; num--)
		{
			SetOperation setOperation = operationsList[num];
			if (setOperation.Name != null && setOperation.Name.StartsWith("Filter", StringComparison.Ordinal))
			{
				operationsList.RemoveAt(num);
			}
		}
	}

	public int AddOperation(SetOperation operation)
	{
		operationsList.Add(operation);
		return operationsList.Count - 1;
	}

	private bool InsertOperation(int index, SetOperation operation)
	{
		int count = operationsList.Count;
		if (index >= 0 && index < count)
		{
			operationsList.Insert(index, operation);
		}
		else
		{
			operationsList.Add(operation);
		}
		return operationsList.Count == count + 1;
	}

	private bool DeleteOperation(SetOperation operation)
	{
		return operationsList.Remove(operation);
	}

	private bool DeleteOperation(string opName)
	{
		SetOperation operation = GetOperation(GetOperationIndex(opName));
		return operationsList.Remove(operation);
	}

	private bool DeleteOperationAt(int index)
	{
		bool result = false;
		if (index >= 0 && index < operationsList.Count)
		{
			result = operationsList.Remove(operationsList[index]);
		}
		return result;
	}

	private int GetOperationIndex(string opName)
	{
		int num;
		for (num = operationsList.Count - 1; num >= 0; num--)
		{
			SetOperation setOperation = operationsList[num];
			if (setOperation.Name == opName)
			{
				break;
			}
		}
		return num;
	}
}
