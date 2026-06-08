using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

internal sealed class AxisHierarchyMemberCollection : IMemberCollectionInternal
{
	private AdomdConnection connection;

	private DataTable memberHierarchyDataTable;

	private string cubeName;

	private Level parentLevel;

	private Member parentMember;

	private string catalog;

	private string sessionId;

	public int Count => memberHierarchyDataTable.Rows.Count;

	public bool IsSynchronized => false;

	public object SyncRoot => memberHierarchyDataTable.Rows.SyncRoot;

	public Member this[int index]
	{
		get
		{
			if (index < 0 || index >= Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return new Member(connection, memberHierarchyDataTable.Rows[index], parentLevel, parentMember, MemberOrigin.InternalMemberQuery, cubeName, null, index, catalog, sessionId);
		}
	}

	internal AxisHierarchyMemberCollection(AdomdConnection connection, DataTable memberHierarchyDataTable, string cubeName, Level parentLevel, Member parentMember)
	{
		this.connection = connection;
		this.memberHierarchyDataTable = memberHierarchyDataTable;
		this.cubeName = cubeName;
		this.parentLevel = parentLevel;
		this.parentMember = parentMember;
		catalog = this.connection.CatalogConnectionStringProperty;
		sessionId = this.connection.SessionID;
	}

	public Member Find(string index)
	{
		if (index == null)
		{
			throw new ArgumentNullException("index");
		}
		if (!memberHierarchyDataTable.Columns.Contains("MEMBER_NAME"))
		{
			throw new NotSupportedException();
		}
		string dataTableFilter = AdomdUtils.GetDataTableFilter("MEMBER_NAME", index);
		DataRow[] array = memberHierarchyDataTable.Select(dataTableFilter);
		if (array.Length > 0)
		{
			return new Member(connection, array[0], parentLevel, parentMember, MemberOrigin.InternalMemberQuery, cubeName, null, -1, catalog, sessionId);
		}
		return null;
	}
}
