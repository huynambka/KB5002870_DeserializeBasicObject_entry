using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.OpaqueVersionToken;
using Cobalt.SerializationElements.VersionToken;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class OpaqueVersionToken : VersionToken
{
	public Atom Data { get; private set; }

	[AutoRandomConstructor]
	public OpaqueVersionToken(Atom data)
	{
		Data = data;
	}

	public OpaqueVersionToken(RootElement rootElement)
		: base(rootElement)
	{
		OpaqueVersionTokenElement opaqueVersionTokenElement = rootElement.FindChild<OpaqueVersionTokenElement>();
		Data = opaqueVersionTokenElement.Data;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (object.ReferenceEquals(this, right))
		{
			return true;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		return Equals((VersionToken)right);
	}

	public override int GetHashCode()
	{
		return Data.GetHashCode();
	}

	public override string ToString()
	{
		return $"{GetHashCode()}";
	}

	public static bool operator ==(OpaqueVersionToken compare1, OpaqueVersionToken compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return true;
		}
		if (object.ReferenceEquals(compare1, null))
		{
			return false;
		}
		return compare1.Equals(compare2);
	}

	public static bool operator !=(OpaqueVersionToken compare1, OpaqueVersionToken compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if (object.ReferenceEquals(compare1, null))
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	protected override int OnGetHashCode()
	{
		return Data.GetHashCode();
	}

	public override bool Equals(VersionToken other)
	{
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		OpaqueVersionToken opaqueVersionToken = other as OpaqueVersionToken;
		if (object.ReferenceEquals(opaqueVersionToken, null))
		{
			return false;
		}
		return Data.Equals(opaqueVersionToken.Data);
	}

	public override int CompareTo(VersionToken other)
	{
		throw new NotSupportedException();
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new OpaqueVersionTokenElement
		{
			Data = Data
		});
	}
}
