using System;
using System.Data;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class MemberProperty : ISubordinateObject
{
	private DataRow memberAxisRow;

	private int index = -1;

	private Member parentMember;

	private int hashCode;

	private bool hashCodeCalculated;

	public string Name
	{
		get
		{
			if (index >= memberAxisRow.Table.Columns.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return memberAxisRow.Table.Columns[index].ExtendedProperties["MemberPropertyUnqualifiedName"] as string;
		}
	}

	public string UniqueName
	{
		get
		{
			if (index >= memberAxisRow.Table.Columns.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return memberAxisRow.Table.Columns[index].Caption;
		}
	}

	public object Value
	{
		get
		{
			if (index >= memberAxisRow.Table.Columns.Count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			object property = AdomdUtils.GetProperty(memberAxisRow, index);
			if (property is DBNull)
			{
				return null;
			}
			return property;
		}
	}

	object ISubordinateObject.Parent => parentMember;

	int ISubordinateObject.Ordinal => index;

	Type ISubordinateObject.Type => typeof(MemberProperty);

	internal MemberProperty(DataRow memberAxisRow, int index, Member parentMember)
	{
		if (memberAxisRow == null)
		{
			throw new ArgumentNullException("memberAxisRow");
		}
		if (index >= memberAxisRow.Table.Columns.Count || index < 0)
		{
			throw new ArgumentOutOfRangeException("index");
		}
		this.memberAxisRow = memberAxisRow;
		this.index = index;
		this.parentMember = parentMember;
	}

	public override string ToString()
	{
		return Name;
	}

	public override int GetHashCode()
	{
		if (!hashCodeCalculated)
		{
			hashCode = AdomdUtils.GetHashCode(this);
			hashCodeCalculated = true;
		}
		return hashCode;
	}

	public override bool Equals(object obj)
	{
		return AdomdUtils.Equals(this, obj as ISubordinateObject);
	}

	public static bool operator ==(MemberProperty o1, MemberProperty o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(MemberProperty o1, MemberProperty o2)
	{
		return !(o1 == o2);
	}
}
