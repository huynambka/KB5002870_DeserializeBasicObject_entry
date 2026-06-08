using System.Collections.ObjectModel;
using Microsoft.AnalysisServices.AdomdClient;

namespace Microsoft.PerformancePoint.Scorecards.ResultSet.ADOMDCellSet;

public class CellSetTuple : ResultTuple
{
	private readonly Tuple tuple;

	private Collection<ResultMember> members;

	public override int Ordinal => tuple.TupleOrdinal;

	public override Collection<ResultMember> Members
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			if (members != null)
			{
				return members;
			}
			members = new Collection<ResultMember>();
			Enumerator enumerator = tuple.Members.GetEnumerator();
			while (((Enumerator)(ref enumerator)).MoveNext())
			{
				Member current = ((Enumerator)(ref enumerator)).Current;
				members.Add(new CellSetMember(current));
			}
			return members;
		}
	}

	public CellSetTuple(Tuple tuple)
	{
		this.tuple = tuple;
	}
}
