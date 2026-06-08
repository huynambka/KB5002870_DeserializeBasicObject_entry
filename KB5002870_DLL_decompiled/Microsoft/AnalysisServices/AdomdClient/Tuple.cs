using System;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Tuple : ISubordinateObject
{
	private Set axis;

	private int tupleOrdinal;

	private MemberCollection members;

	private int hashCode;

	private bool hashCodeCalculated;

	internal Set Axis => axis;

	public int TupleOrdinal => tupleOrdinal;

	public MemberCollection Members => members;

	object ISubordinateObject.Parent => Axis.ParentAxis;

	int ISubordinateObject.Ordinal => TupleOrdinal;

	Type ISubordinateObject.Type => typeof(Tuple);

	internal Tuple(AdomdConnection connection, Set axis, int tupleOrdinal, string cubeName)
	{
		this.axis = axis;
		this.tupleOrdinal = tupleOrdinal;
		members = new MemberCollection(connection, this, cubeName);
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

	public static bool operator ==(Tuple o1, Tuple o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Tuple o1, Tuple o2)
	{
		return !(o1 == o2);
	}
}
