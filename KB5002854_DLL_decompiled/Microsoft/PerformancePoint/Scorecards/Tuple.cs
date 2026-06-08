using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class Tuple : ICloneable
{
	private MemberCollection dimensionMembers = new MemberCollection();

	[XmlArray]
	public MemberCollection DimensionMembers => dimensionMembers;

	[XmlIgnore]
	public string UniqueName => dimensionMembers.ToString();

	public Tuple()
	{
	}

	public Tuple(Member member)
	{
		dimensionMembers.Add(member);
	}

	public virtual object Clone()
	{
		Tuple tuple = new Tuple();
		CollectionUtils.DeepCopyList(dimensionMembers, tuple.dimensionMembers);
		return tuple;
	}

	public static Tuple Add(Tuple a, Tuple b)
	{
		if (a == null && b == null)
		{
			throw new ArgumentException("Only one of the tuples can be null");
		}
		Tuple tuple;
		if (null == a)
		{
			tuple = (Tuple)b.Clone();
		}
		else if (null == b)
		{
			tuple = (Tuple)a.Clone();
		}
		else
		{
			tuple = (Tuple)a.Clone();
			tuple.DimensionMembers.AddRange(b.dimensionMembers);
		}
		return tuple;
	}

	public static Tuple operator +(Tuple a, Tuple b)
	{
		return Add(a, b);
	}

	public virtual void Validate()
	{
		foreach (Member dimensionMember in DimensionMembers)
		{
			dimensionMember.Validate();
		}
	}

	public bool ContainsDimension(string dimension)
	{
		foreach (Member dimensionMember in DimensionMembers)
		{
			if (string.Compare(dimensionMember.Dimension, dimension, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return true;
			}
		}
		return false;
	}

	public string SerializeToXml()
	{
		return dimensionMembers.SerializeToXml();
	}

	public static Tuple DeserializeFromXml(string xml)
	{
		Tuple tuple = new Tuple();
		tuple.dimensionMembers = MemberCollection.DeserializeFromXml(xml);
		return tuple;
	}

	public static bool operator ==(Tuple lhs, Tuple rhs)
	{
		return object.Equals(lhs, rhs);
	}

	public static bool operator !=(Tuple lhs, Tuple rhs)
	{
		return !object.Equals(lhs, rhs);
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
