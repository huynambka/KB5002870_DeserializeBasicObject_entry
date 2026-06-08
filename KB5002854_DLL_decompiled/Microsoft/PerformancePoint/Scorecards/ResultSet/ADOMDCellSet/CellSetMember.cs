using System.Collections.ObjectModel;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetMember : ResultMember
{
	private readonly Member member;

	private Collection<ResultMemberProperty> props;

	public override string Caption => member.Caption;

	public override long ChildCount => member.ChildCount;

	public override string Description => member.Description;

	public override bool DrilledDown => member.DrilledDown;

	public override int LevelDepth => member.LevelDepth;

	public override string LevelName => member.LevelName;

	public override Collection<ResultMemberProperty> MemberProperties
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (props != null)
			{
				return props;
			}
			props = new Collection<ResultMemberProperty>();
			Enumerator enumerator = member.MemberProperties.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				MemberProperty current = ((Enumerator)(ref enumerator)).Current;
				props.Add(new CellSetMemberProperty(current));
			}
			return props;
		}
	}

	public override string Name => member.Name;

	public override ResultMember Parent => new CellSetMember(member.Parent);

	public override string UniqueName => member.UniqueName;

	public CellSetMember(Member member)
	{
		this.member = member;
	}
}
