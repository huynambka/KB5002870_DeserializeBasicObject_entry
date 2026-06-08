using System.Collections.ObjectModel;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetAxis : ResultAxis
{
	private readonly Axis axis;

	private readonly bool isFilterAxis;

	private Collection<ResultTuple> tuples;

	private Collection<ResultHierarchy> hierarchies;

	public override string Name => axis.Name;

	public override bool IsFilterAxis => isFilterAxis;

	public override Collection<ResultTuple> Tuples
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (tuples != null)
			{
				return tuples;
			}
			tuples = new Collection<ResultTuple>();
			Enumerator enumerator = axis.Set.Tuples.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				Tuple current = ((Enumerator)(ref enumerator)).Current;
				tuples.Add(new CellSetTuple(current));
			}
			return tuples;
		}
	}

	public override Collection<ResultHierarchy> Hierarchies
	{
		get
		{
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (hierarchies != null)
			{
				return hierarchies;
			}
			hierarchies = new Collection<ResultHierarchy>();
			Enumerator enumerator = axis.Set.Hierarchies.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				Hierarchy current = ((Enumerator)(ref enumerator)).Current;
				hierarchies.Add(new CellSetHierarchy(current));
			}
			return hierarchies;
		}
	}

	public CellSetAxis(Axis axis)
		: this(axis, isFilterAxis: false)
	{
	}

	public CellSetAxis(Axis axis, bool isFilterAxis)
	{
		this.axis = axis;
		this.isFilterAxis = isFilterAxis;
	}
}
