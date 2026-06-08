using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.VersionToken;

namespace Cobalt;

[AutoRandomFromDerived(new Type[] { typeof(MajorMinorVersionToken) })]
[RoundtripTestSerialization]
public abstract class VersionToken : IEquatable<VersionToken>, IComparable<VersionToken>, ICobaltSerializable, ICloneable
{
	private class HeaderImpl : BinaryHeader
	{
		private static readonly byte[] _signature = new Guid("66E1092A-017B-4C37-BCAA-1DF9E106E67A").ToByteArray();

		public override byte[] Signature => _signature;

		public override bool HasVersionNumbers => false;
	}

	private static readonly HeaderImpl Header = new HeaderImpl();

	public static VersionToken Deserialize(SerializationReader reader)
	{
		RootElement rootElement = RootElement.Deserialize(reader);
		return VersionTokenTypeFactory.CreateInstance(rootElement.TheVersionTokenType, rootElement);
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		RootElement rootElement = new RootElement();
		rootElement.TheVersionTokenType = VersionTokenTypeFactory.GetTypeId(this);
		RootElement element = rootElement;
		writer.WriteStart(element, idOfRootElement);
		OnSerializeDerived(writer);
		writer.WriteEnd(element);
	}

	protected VersionToken(RootElement rootElement)
	{
	}

	protected abstract void OnSerializeDerived(SerializationWriter writer);

	public override int GetHashCode()
	{
		return OnGetHashCode();
	}

	public object Clone()
	{
		return this;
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

	public static bool operator ==(VersionToken compare1, VersionToken compare2)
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

	public static bool operator !=(VersionToken compare1, VersionToken compare2)
	{
		if (object.ReferenceEquals(compare1, compare2))
		{
			return false;
		}
		if (compare1 == null)
		{
			return true;
		}
		return !compare1.Equals(compare2);
	}

	public Atom Serialize()
	{
		return CobaltSerializable.Serialize(this, Header);
	}

	public static VersionToken Deserialize(Atom data)
	{
		if (data == null || data.Length == 0)
		{
			return null;
		}
		return CobaltSerializable.Deserialize<VersionToken>(data, Header);
	}

	public static bool TryParse(string value, out VersionToken versionToken)
	{
		if (MajorMinorVersionToken.TryParse(value, out var versionToken2))
		{
			versionToken = versionToken2;
			return true;
		}
		if (BsnVersionToken.TryParse(value, out var versionToken3))
		{
			versionToken = versionToken3;
			return true;
		}
		versionToken = null;
		return false;
	}

	protected VersionToken()
	{
	}

	protected abstract int OnGetHashCode();

	public abstract bool Equals(VersionToken other);

	public abstract int CompareTo(VersionToken other);
}
