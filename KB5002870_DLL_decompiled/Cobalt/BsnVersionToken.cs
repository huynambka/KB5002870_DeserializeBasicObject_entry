using System;
using Cobalt.Serialization;
using Cobalt.SerializationElements.BsnVersionToken;
using Cobalt.SerializationElements.VersionToken;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class BsnVersionToken : VersionToken
{
	public ulong BlobSequenceNumber { get; private set; }

	[AutoRandomConstructor]
	public BsnVersionToken(ulong bsn)
	{
		BlobSequenceNumber = bsn;
	}

	public BsnVersionToken(RootElement rootElement)
		: base(rootElement)
	{
		BsnVersionTokenElement bsnVersionTokenElement = rootElement.FindChild<BsnVersionTokenElement>();
		BlobSequenceNumber = bsnVersionTokenElement.Bsn;
	}

	public static bool TryParse(string value, out BsnVersionToken versionToken)
	{
		if (!ulong.TryParse(value, out var result))
		{
			versionToken = null;
			return false;
		}
		versionToken = new BsnVersionToken(result);
		return true;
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
		return BlobSequenceNumber.GetHashCode();
	}

	public override string ToString()
	{
		return $"{BlobSequenceNumber}";
	}

	public static bool operator ==(BsnVersionToken compare1, BsnVersionToken compare2)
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

	public static bool operator !=(BsnVersionToken compare1, BsnVersionToken compare2)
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

	protected override int OnGetHashCode()
	{
		return BlobSequenceNumber.GetHashCode();
	}

	public override bool Equals(VersionToken other)
	{
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		BsnVersionToken bsnVersionToken = other as BsnVersionToken;
		if (object.ReferenceEquals(bsnVersionToken, null))
		{
			return false;
		}
		return BlobSequenceNumber == bsnVersionToken.BlobSequenceNumber;
	}

	public override int CompareTo(VersionToken other)
	{
		BsnVersionToken bsnVersionToken = other as BsnVersionToken;
		if (object.ReferenceEquals(bsnVersionToken, null))
		{
			throw new ArgumentException("other must be a BsnVersionToken");
		}
		return BlobSequenceNumber.CompareTo(bsnVersionToken.BlobSequenceNumber);
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new BsnVersionTokenElement
		{
			Bsn = BlobSequenceNumber
		});
	}
}
