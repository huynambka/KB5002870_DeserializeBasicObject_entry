using System;

namespace Microsoft.AnalysisServices.AdomdClient;

public sealed class Position : ISubordinateObject
{
	private MemberCollection members;

	private Tuple tuple;

	private int hashCode;

	private bool hashCodeCalculated;

	public int Ordinal => tuple.TupleOrdinal;

	public MemberCollection Members => members;

	object ISubordinateObject.Parent => tuple;

	int ISubordinateObject.Ordinal => Ordinal;

	Type ISubordinateObject.Type => typeof(Position);

	internal Position(AdomdConnection connection, Tuple tuple, string cubeName)
	{
		this.tuple = tuple;
		members = new MemberCollection(connection, tuple, cubeName);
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

	public static bool operator ==(Position o1, Position o2)
	{
		return object.Equals(o1, o2);
	}

	public static bool operator !=(Position o1, Position o2)
	{
		return !(o1 == o2);
	}
}
