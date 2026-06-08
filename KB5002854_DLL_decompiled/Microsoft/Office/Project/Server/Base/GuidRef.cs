using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Base;

[Serializable]
internal class GuidRef : IComparable, ICloneable
{
	private Guid _guid;

	private int _hashCode;

	public Guid Id
	{
		get
		{
			return _guid;
		}
		set
		{
			_guid = value;
			_hashCode = _guid.GetHashCode();
		}
	}

	public GuidRef()
	{
	}

	public GuidRef(Guid guid)
	{
		_guid = guid;
		_hashCode = _guid.GetHashCode();
	}

	public GuidRef(string guid)
	{
		_guid = new Guid(guid);
		_hashCode = _guid.GetHashCode();
	}

	public static implicit operator Guid(GuidRef guidRef)
	{
		return guidRef.Id;
	}

	public override int GetHashCode()
	{
		return _hashCode;
	}

	public override bool Equals(object item)
	{
		return ((GuidRef)item)._guid == _guid;
	}

	public int CompareTo(object item)
	{
		return _guid.CompareTo(((GuidRef)item).Id);
	}

	public object Clone()
	{
		return new GuidRef(_guid);
	}

	public override string ToString()
	{
		return _guid.ToString(string.Empty, CultureInfo.InvariantCulture);
	}

	public static bool operator ==(GuidRef r1, GuidRef r2)
	{
		return r1.Equals(r2);
	}

	public static bool operator !=(GuidRef r1, GuidRef r2)
	{
		return !(r1 == r2);
	}

	public static bool operator <(GuidRef r1, GuidRef r2)
	{
		return r1.CompareTo(r2) < 0;
	}

	public static bool operator >(GuidRef r1, GuidRef r2)
	{
		return r1.CompareTo(r2) > 0;
	}
}
