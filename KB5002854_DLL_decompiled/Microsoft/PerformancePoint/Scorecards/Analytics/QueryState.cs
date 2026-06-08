using System;
using System.Collections;
using System.Data;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards.Analytics;

[Serializable]
[XmlRoot(Namespace = "http://schemas.microsoft.com/performancepoint/2007/03/query")]
public class QueryState
{
	public enum AxisType
	{
		Filter,
		Columns,
		Rows,
		Pages,
		Sections,
		Chapters
	}

	public enum HierarchyType
	{
		Standard,
		Measure,
		Time
	}

	public const int NumberOfAxes = 6;

	private bool isEnabled;

	private RepositoryLocation datasourceLocation = new RepositoryLocation();

	private bool _showDatasourceFormatting = true;

	private bool _unknownFilterParameter;

	[XmlArray("Axes")]
	public Axis[] axes = new Axis[6];

	public bool IsEnabled
	{
		get
		{
			return isEnabled;
		}
		set
		{
			isEnabled = value;
		}
	}

	public bool UnknownFilterParameter
	{
		get
		{
			return _unknownFilterParameter;
		}
		set
		{
			_unknownFilterParameter = value;
		}
	}

	public int HierarchyCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < axes.Length; i++)
			{
				num += axes[i].HierarchyCount;
			}
			return num;
		}
	}

	public bool ShowDatasourceFormatting
	{
		get
		{
			return _showDatasourceFormatting;
		}
		set
		{
			_showDatasourceFormatting = value;
		}
	}

	[XmlElement]
	public RepositoryLocation DataSourceLocation
	{
		get
		{
			return datasourceLocation;
		}
		set
		{
			datasourceLocation = ((value == null) ? new RepositoryLocation() : value.Clone());
		}
	}

	public void Hierarchies(string[] hierarchies)
	{
		int num = 0;
		for (int i = 0; i < axes.Length; i++)
		{
			axes[i].Hierarchies(hierarchies, num);
			num += axes[i].HierarchyCount;
		}
	}

	public QueryState()
	{
		IsEnabled = true;
		for (int i = 0; i < axes.Length; i++)
		{
			axes[i] = new Axis((AxisType)i);
		}
	}

	public QueryState(RepositoryLocation location)
		: this()
	{
		DataSourceLocation = location;
	}

	public void MoveHierarchy(string hierarchyName, AxisType axisType)
	{
		MoveHierarchy(hierarchyName, axisType, -1);
	}

	public void MoveHierarchy(string hierarchyName, AxisType axisType, int hierarchyIndex)
	{
		int num = FindAxis(hierarchyName);
		MemberSet set;
		if (num == -1)
		{
			MemberSetFormula memberSetFormula = new MemberSetFormula(hierarchyName);
			memberSetFormula.AddDefaultMember();
			set = memberSetFormula;
		}
		else
		{
			if (axisType == (AxisType)num)
			{
				int crossJoinIndex = axes[num].GetCrossJoinIndex(hierarchyName);
				if (crossJoinIndex < hierarchyIndex)
				{
					hierarchyIndex--;
				}
			}
			set = axes[num].RemoveHierarchy(hierarchyName);
		}
		axes[(int)axisType].InsertMemberSet(set, hierarchyIndex);
	}

	public void SwapHierarchies(string hierarchyName1, string hierarchyName2)
	{
		int num = FindAxis(hierarchyName1);
		int num2 = FindAxis(hierarchyName2);
		if (num < 0 || num2 < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		if (hierarchyName1 != null && !hierarchyName1.Equals(hierarchyName2))
		{
			Axis axis = GetAxis((AxisType)num);
			Axis axis2 = GetAxis((AxisType)num2);
			int crossJoinIndex = axis.GetCrossJoinIndex(hierarchyName1);
			int crossJoinIndex2 = axis2.GetCrossJoinIndex(hierarchyName2);
			MemberSet set = axis.RemoveHierarchy(hierarchyName1);
			MemberSet set2 = axis2.RemoveHierarchy(hierarchyName2);
			if (crossJoinIndex < crossJoinIndex2)
			{
				axis.InsertMemberSet(set2, crossJoinIndex);
				axis2.InsertMemberSet(set, crossJoinIndex2);
			}
			else
			{
				axis2.InsertMemberSet(set, crossJoinIndex2);
				axis.InsertMemberSet(set2, crossJoinIndex);
			}
		}
	}

	public void RemoveHierarchy(string hierarchyName)
	{
		int num = FindAxis(hierarchyName);
		if (num != -1)
		{
			axes[num].RemoveHierarchy(hierarchyName);
		}
	}

	public Axis GetAxis(AxisType axisType)
	{
		Axis axis = axes[(int)axisType];
		axis.AxisType = axisType;
		return axis;
	}

	public MemberSet GetMemberSet(string hierarchyName)
	{
		int num = FindAxis(hierarchyName);
		if (num == -1)
		{
			return null;
		}
		return axes[num].GetMemberSet(hierarchyName);
	}

	public void ReplaceMemberSet(MemberSet memberSet)
	{
		if (memberSet == null)
		{
			throw new ArgumentNullException("memberSet");
		}
		int num = FindAxis(memberSet.HierarchyName);
		if (num != -1)
		{
			axes[num].InsertMemberSet(memberSet, -1);
		}
	}

	public void DrillDown(string hierarchyName, string memberName)
	{
		int num = FindAxis(hierarchyName);
		if (num < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		MemberSetFormula memberSetFormula = new MemberSetFormula(hierarchyName);
		memberSetFormula.AddChildren(memberName);
		axes[num].AddMemberSet(memberSetFormula);
	}

	public void DrillUp(string hierarchyName, string memberName)
	{
		int num = FindAxis(hierarchyName);
		if (num < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		MemberSetFormula memberSetFormula = new MemberSetFormula(hierarchyName);
		memberSetFormula.AddParentSiblings(memberName);
		axes[num].AddMemberSet(memberSetFormula);
	}

	public void Expand(string hierarchyName, string memberName)
	{
		int num = FindAxis(hierarchyName);
		if (num < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		MemberSetFormula memberSetFormula = (MemberSetFormula)axes[num].GetMemberSet(hierarchyName);
		if (memberSetFormula.OperationsCount == 1 && memberSetFormula.GetOperation(0) is AddDefaultMemberSetOp)
		{
			memberSetFormula = new MemberSetFormula(hierarchyName);
			memberSetFormula.AddMember(memberName);
		}
		memberSetFormula.Distinct = true;
		memberSetFormula.Hierarchize = true;
		memberSetFormula.AddChildren(memberName);
		axes[num].AddMemberSet(memberSetFormula);
	}

	public void Collapse(string hierarchyName, string memberName)
	{
		int num = FindAxis(hierarchyName);
		if (num < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		MemberSetFormula memberSetFormula = (MemberSetFormula)axes[num].GetMemberSet(hierarchyName);
		if (memberSetFormula.OperationsCount == 1 && memberSetFormula.GetOperation(0) is AddDefaultMemberSetOp)
		{
			memberSetFormula = new MemberSetFormula(hierarchyName);
			memberSetFormula.AddMember(memberName);
		}
		memberSetFormula.EliminateDescendants(memberName);
		axes[num].AddMemberSet(memberSetFormula);
	}

	public void Isolate(string hierarchyName, string memberName)
	{
		Isolate(hierarchyName, memberName, null);
	}

	public void Isolate(string hierarchyName, string memberName, string memberDefinition)
	{
		int num = FindAxis(hierarchyName);
		if (num < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		MemberSetFormula memberSetFormula = (MemberSetFormula)axes[num].GetMemberSet(hierarchyName);
		MemberSetFormula memberSetFormula2 = new MemberSetFormula(hierarchyName);
		memberSetFormula2.HierarchyType = memberSetFormula.HierarchyType;
		if (string.IsNullOrEmpty(memberDefinition))
		{
			memberSetFormula2.AddMember(memberName);
		}
		else
		{
			memberSetFormula2.AddCalcMember(memberName, memberDefinition);
		}
		axes[num].AddMemberSet(memberSetFormula2);
	}

	public void Eliminate(string hierarchyName, string memberName)
	{
		int num = FindAxis(hierarchyName);
		if (num < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		MemberSetFormula memberSetFormula = (MemberSetFormula)axes[num].GetMemberSet(hierarchyName);
		memberSetFormula.EliminateMember(memberName);
		memberSetFormula.Distinct = true;
		memberSetFormula.Hierarchize = ((HierarchyType.Measure != memberSetFormula.HierarchyType) ? true : false);
		axes[num].AddMemberSet(memberSetFormula);
	}

	public void CrossDrill(string drillFromHierarchyName, string drillFromMemberName, string drillToHierarchyName, string drillToMemberName, string drillToLevelName)
	{
		CrossDrill(drillFromHierarchyName, drillFromMemberName, null, drillToHierarchyName, drillToMemberName, drillToLevelName);
	}

	public void CrossDrill(string drillFromHierarchyName, string drillFromMemberName, string drillFromMemberDefinition, string drillToHierarchyName, string drillToMemberName, string drillToLevelName)
	{
		if (FindAxis(drillFromHierarchyName) < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		if (drillFromHierarchyName != null && !drillFromHierarchyName.Equals(drillToHierarchyName))
		{
			Isolate(drillFromHierarchyName, drillFromMemberName, drillFromMemberDefinition);
			if (FindAxis(drillToHierarchyName) != 0)
			{
				MoveHierarchy(drillToHierarchyName, AxisType.Filter);
			}
			SwapHierarchies(drillToHierarchyName, drillFromHierarchyName);
		}
		if (!string.IsNullOrEmpty(drillToMemberName))
		{
			int num = FindAxis(drillToHierarchyName);
			if (num < 0)
			{
				throw new ArgumentException(UnknownHierarchy());
			}
			MemberSetFormula memberSetFormula = new MemberSetFormula(drillToHierarchyName);
			memberSetFormula.AddDescendants(drillToMemberName, drillToLevelName);
			axes[num].AddMemberSet(memberSetFormula);
		}
	}

	public void Pivot()
	{
		Axis axis = axes[1];
		axes[1] = axes[2];
		axes[1].AxisType = AxisType.Columns;
		axes[2] = axis;
		axes[2].AxisType = AxisType.Rows;
	}

	public bool ReplaceMappedParameters(ParameterMessage message, ParameterMapping map, string parameterHierarchy)
	{
		DataTable values = message.Values;
		string hierarchyName = map.EndPointUniqueName;
		bool result = false;
		int num = FindAxis(map.EndPointUniqueName);
		if (!string.IsNullOrEmpty(parameterHierarchy) && !parameterHierarchy.Equals(map.EndPointUniqueName, StringComparison.OrdinalIgnoreCase) && num >= 0)
		{
			RemoveHierarchy(map.EndPointUniqueName);
			MoveHierarchy(parameterHierarchy, (AxisType)num);
			hierarchyName = parameterHierarchy;
		}
		MemberSet memberSet = GetMemberSet(hierarchyName);
		int num2 = -1;
		if (memberSet is MemberSetFormula)
		{
			MemberSetFormula memberSetFormula = new MemberSetFormula(hierarchyName);
			memberSetFormula.HierarchyType = memberSet.HierarchyType;
			if (values.Columns.Contains(Constants.MemberLevelDepthColumn))
			{
				MemberSetFormula memberSetFormula2 = (MemberSetFormula)memberSet;
				foreach (DataRow row in values.Rows)
				{
					string text = row[map.SourceColumnName] as string;
					string text2 = row[Constants.IsCalculatedMemberColumn] as string;
					if (!string.IsNullOrEmpty(text))
					{
						if (text2 != null && text2.Equals("true", StringComparison.OrdinalIgnoreCase))
						{
							string text3 = row[Constants.CalculatedMemberExpressionColumn] as string;
							string memberDisplayName = row[Constants.DefaultDisplayValueColumn] as string;
							if (!string.Equals(text3, "NULL", StringComparison.OrdinalIgnoreCase) || num == 0)
							{
								memberSetFormula.AddCalcMember(text, memberDisplayName, text3);
							}
						}
						else
						{
							memberSetFormula.AddMember(row[map.SourceColumnName] as string);
							result = true;
						}
					}
					string text4 = row[Constants.MemberLevelDepthColumn] as string;
					if (!string.IsNullOrEmpty(text4))
					{
						int num3 = int.Parse(text4, CultureInfo.CurrentCulture);
						if (num2 == -1 || num2 > num3)
						{
							num2 = num3;
						}
					}
				}
				foreach (SetOperation operations in memberSetFormula2.OperationsList)
				{
					if (operations != null && !string.IsNullOrEmpty(operations.Name) && operations.Name.IndexOf("Filter", StringComparison.Ordinal) >= 0 && operations.LevelDepth != null && operations.LevelDepth.Equals(num2.ToString(CultureInfo.CurrentCulture)))
					{
						memberSetFormula.AddOperation(operations);
					}
				}
			}
			else
			{
				foreach (DataRow row2 in values.Rows)
				{
					string value = row2[map.SourceColumnName] as string;
					if (!string.IsNullOrEmpty(value))
					{
						memberSetFormula.AddMember(row2[map.SourceColumnName] as string);
						result = true;
					}
				}
			}
			ReplaceMemberSet(memberSetFormula);
		}
		else if (memberSet is MemberList)
		{
			MemberList memberList = new MemberList(hierarchyName);
			memberList.HierarchyType = memberSet.HierarchyType;
			foreach (DataRow row3 in values.Rows)
			{
				string text5 = row3[map.SourceColumnName] as string;
				if (!string.IsNullOrEmpty(text5))
				{
					memberList.Add(row3[text5] as string);
				}
			}
			ReplaceMemberSet(memberList);
		}
		return result;
	}

	public int FindAxis(string hierarchyName)
	{
		for (int i = 0; i < 6; i++)
		{
			MemberSet memberSet = axes[i].GetMemberSet(hierarchyName);
			if (memberSet != null)
			{
				return i;
			}
		}
		return -1;
	}

	protected virtual void CopyFrom(QueryState element)
	{
		IsEnabled = element.IsEnabled;
		UnknownFilterParameter = element.UnknownFilterParameter;
		ShowDatasourceFormatting = element.ShowDatasourceFormatting;
		DataSourceLocation = element.DataSourceLocation;
		for (int i = 0; i < 6; i++)
		{
			axes[i] = (Axis)element.axes[i].Clone();
		}
	}

	public virtual object Clone()
	{
		QueryState queryState = new QueryState();
		queryState.CopyFrom(this);
		return queryState;
	}

	private static string UnknownHierarchy()
	{
		return Helper.GetString("QueryState_UnknownHierarchy", Helper.GetCurrentUICulture());
	}

	public void Filter(MemberSetFormula.FilterType operation, string hierarchy, Tuple tuple, string measure, string tupleCaption, string levelDepth, string level, double value1, double value2, string defaultMeasure)
	{
		int num = FindAxis(hierarchy);
		if (num < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		MemberSetFormula memberSetFormula = (MemberSetFormula)axes[num].GetMemberSet(hierarchy);
		memberSetFormula.AddFilter(operation, hierarchy, tuple, measure, tupleCaption, levelDepth, level, value1, value2, defaultMeasure);
		axes[num].AddMemberSet(memberSetFormula);
	}

	public ArrayList LoadFilters()
	{
		int num = 2;
		ArrayList arrayList = new ArrayList();
		for (int i = 0; i < axes[num].HierarchyCount; i++)
		{
			string hierarchy = axes[num].GetHierarchy(i);
			MemberSetFormula memberSetFormula = (MemberSetFormula)axes[num].GetMemberSet(hierarchy);
			SetOperationsList operationsList = memberSetFormula.OperationsList;
			for (int num2 = operationsList.Count - 1; num2 >= 0; num2--)
			{
				SetOperation setOperation = operationsList[num2];
				if (setOperation.Name.StartsWith("Filter", StringComparison.Ordinal))
				{
					arrayList.Add(setOperation.FilterType);
				}
			}
		}
		return arrayList;
	}

	public void ClearFilters()
	{
		for (int i = 1; i < 3; i++)
		{
			for (int j = 0; j < axes[i].HierarchyCount; j++)
			{
				string hierarchy = axes[i].GetHierarchy(j);
				MemberSetFormula memberSetFormula = (MemberSetFormula)axes[i].GetMemberSet(hierarchy);
				memberSetFormula.RemoveFilters();
				axes[i].AddMemberSet(memberSetFormula);
			}
		}
	}

	public void ClearFilters(int axis)
	{
		if (axis < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		for (int i = 0; i < axes[axis].HierarchyCount; i++)
		{
			string hierarchy = axes[axis].GetHierarchy(i);
			MemberSetFormula memberSetFormula = (MemberSetFormula)axes[axis].GetMemberSet(hierarchy);
			memberSetFormula.RemoveFilters();
			axes[axis].AddMemberSet(memberSetFormula);
		}
	}

	public void ClearFilters(string hierarchy)
	{
		int num = FindAxis(hierarchy);
		if (num < 0)
		{
			throw new ArgumentException(UnknownHierarchy());
		}
		MemberSetFormula memberSetFormula = (MemberSetFormula)axes[num].GetMemberSet(hierarchy);
		memberSetFormula.RemoveFilters();
		axes[num].AddMemberSet(memberSetFormula);
	}
}
