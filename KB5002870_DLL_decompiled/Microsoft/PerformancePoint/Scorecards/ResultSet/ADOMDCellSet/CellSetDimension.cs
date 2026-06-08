using System.Collections.ObjectModel;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetDimension : ResultDimension
{
	private readonly Dimension dimension;

	private Collection<ResultHierarchy> attrHiers;

	private Collection<ResultHierarchy> hiers;

	public override Collection<ResultHierarchy> AttributeHierarchies
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (attrHiers != null)
			{
				return attrHiers;
			}
			attrHiers = new Collection<ResultHierarchy>();
			Enumerator enumerator = dimension.AttributeHierarchies.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				Hierarchy current = ((Enumerator)(ref enumerator)).Current;
				attrHiers.Add(new CellSetHierarchy(current));
			}
			return attrHiers;
		}
	}

	public override string Caption => dimension.Caption;

	public override string Description => dimension.Description;

	public override Collection<ResultHierarchy> Hierarchies
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (hiers != null)
			{
				return hiers;
			}
			hiers = new Collection<ResultHierarchy>();
			Enumerator enumerator = dimension.Hierarchies.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				Hierarchy current = ((Enumerator)(ref enumerator)).Current;
				hiers.Add(new CellSetHierarchy(current));
			}
			return hiers;
		}
	}

	public override string Name => dimension.Name;

	public override string UniqueName => dimension.UniqueName;

	public CellSetDimension(Dimension dimension)
	{
		this.dimension = dimension;
	}
}
