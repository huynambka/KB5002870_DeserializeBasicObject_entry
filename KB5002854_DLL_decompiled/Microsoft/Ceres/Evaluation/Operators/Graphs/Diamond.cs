using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace Microsoft.Ceres.Evaluation.Operators.Graphs;

public class Diamond
{
	public OperatorBase Splitter => LeftPath[0].Source;

	public OperatorBase Merger => LeftPath[LeftPath.Count - 1].Target;

	public ReadOnlyCollection<Edge> LeftPath { get; private set; }

	public ReadOnlyCollection<Edge> RightPath { get; private set; }

	public IEnumerable<Edge> Edges => LeftPath.Concat(RightPath);

	public IEnumerable<OperatorBase> Operators => LeftPath.Select((Edge e) => e.Source).Concat(RightPath.Select((Edge e) => e.Target));

	public Diamond(IList<Edge> firstPath, IList<Edge> secondPath)
	{
		SetPaths(new List<Edge>(firstPath), new List<Edge>(secondPath));
	}

	public Diamond(IList<Edge> cycle)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 1; i < cycle.Count; i++)
		{
			if (cycle[i].Target == cycle[i - 1].Target)
			{
				num = i;
			}
			if (cycle[i].Source == cycle[i - 1].Source)
			{
				num2 = i;
			}
		}
		List<Edge> list = new List<Edge>();
		List<Edge> list2 = new List<Edge>();
		if (num >= num2)
		{
			for (int j = num2; j < num; j++)
			{
				list.Add(cycle[j]);
			}
			for (int num3 = num2 - 1; num3 >= 0; num3--)
			{
				list2.Add(cycle[num3]);
			}
			for (int num4 = cycle.Count - 1; num4 >= num; num4--)
			{
				list2.Add(cycle[num4]);
			}
		}
		else
		{
			for (int num5 = num2 - 1; num5 >= num; num5--)
			{
				list.Add(cycle[num5]);
			}
			for (int k = num2; k < cycle.Count; k++)
			{
				list2.Add(cycle[k]);
			}
			for (int l = 0; l < num; l++)
			{
				list2.Add(cycle[l]);
			}
		}
		SetPaths(list, list2);
	}

	private void SetPaths(List<Edge> firstPath, List<Edge> secondPath)
	{
		if (firstPath[0].Source != secondPath[0].Source)
		{
			throw new ArgumentException("The two paths does not start at the same operator");
		}
		int sourcePosition = firstPath[0].GetSourcePosition();
		int sourcePosition2 = secondPath[0].GetSourcePosition();
		if (sourcePosition < sourcePosition2)
		{
			LeftPath = firstPath.AsReadOnly();
			RightPath = secondPath.AsReadOnly();
		}
		else
		{
			LeftPath = secondPath.AsReadOnly();
			RightPath = firstPath.AsReadOnly();
		}
	}
}
