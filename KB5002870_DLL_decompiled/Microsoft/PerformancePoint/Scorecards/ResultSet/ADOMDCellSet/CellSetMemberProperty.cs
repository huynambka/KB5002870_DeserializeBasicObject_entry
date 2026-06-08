using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetMemberProperty : ResultMemberProperty
{
	private readonly MemberProperty memberProperty;

	public override string Name => memberProperty.Name;

	public override string UniqueName => memberProperty.UniqueName;

	public override object Value => memberProperty.Value;

	public CellSetMemberProperty(MemberProperty memberProperty)
	{
		this.memberProperty = memberProperty;
	}
}
