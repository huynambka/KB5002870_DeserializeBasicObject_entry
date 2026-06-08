using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class AxisTupleMemberCollection : IMemberCollectionInternal
{
	private Tuple tuple;

	private AdomdConnection connection;

	private IDSFDataSet internalAxisMembers;

	private string cubeName;

	public int Count => internalAxisMembers.Count;

	public bool IsSynchronized => false;

	public object SyncRoot => internalAxisMembers.SyncRoot;

	public Member this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			DataTable dataTable = internalAxisMembers[index];
			return new Member(connection, dataTable.Rows[tuple.TupleOrdinal], null, null, MemberOrigin.UserQuery, cubeName, tuple, index, null, null);
		}
	}

	internal AxisTupleMemberCollection(AdomdConnection connection, Tuple tuple, string cubeName)
	{
		this.connection = connection;
		this.tuple = tuple;
		internalAxisMembers = tuple.Axis.AxisDataset;
		this.cubeName = cubeName;
	}

	public Member Find(string index)
	{
		int num = 0;
		foreach (DataTable internalAxisMember in internalAxisMembers)
		{
			if (internalAxisMember.Columns.Contains("UName") && internalAxisMember.Rows[tuple.TupleOrdinal]["UName"].ToString() == index)
			{
				return new Member(connection, internalAxisMember.Rows[tuple.TupleOrdinal], null, null, MemberOrigin.UserQuery, cubeName, tuple, num, null, null);
			}
			num++;
		}
		return null;
	}
}
