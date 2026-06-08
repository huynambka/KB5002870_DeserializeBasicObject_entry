using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetLevel : ResultLevel
{
	private readonly Level level;

	public override string Caption => level.Caption;

	public override string Description => level.Description;

	public override int LevelNumber => level.LevelNumber;

	public override long MemberCount => level.MemberCount;

	public override string Name => level.Name;

	public override ResultHierarchy ParentHierarchy => new CellSetHierarchy(level.ParentHierarchy);

	public override string UniqueName => level.UniqueName;

	public CellSetLevel(Level level)
	{
		this.level = level;
	}
}
