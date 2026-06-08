using System.Collections.ObjectModel;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetHierarchy : ResultHierarchy
{
	private readonly Hierarchy hierarchy;

	private Collection<ResultLevel> levels;

	public override string Caption => hierarchy.Caption;

	public override string DefaultMember => hierarchy.DefaultMember;

	public override string Description => hierarchy.Description;

	public override string DisplayFolder => hierarchy.DisplayFolder;

	public override Collection<ResultLevel> Levels
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (levels != null)
			{
				return levels;
			}
			levels = new Collection<ResultLevel>();
			Enumerator enumerator = hierarchy.Levels.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				Level current = ((Enumerator)(ref enumerator)).Current;
				levels.Add(new CellSetLevel(current));
			}
			return levels;
		}
	}

	public override string Name => hierarchy.Name;

	public override ResultDimension ParentDimension => new CellSetDimension(hierarchy.ParentDimension);

	public override string UniqueName => hierarchy.UniqueName;

	public CellSetHierarchy(Hierarchy hierarchy)
	{
		this.hierarchy = hierarchy;
	}
}
