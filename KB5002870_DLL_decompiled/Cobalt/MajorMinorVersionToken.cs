using System;
using System.Text.RegularExpressions;
using Cobalt.Serialization;
using Cobalt.SerializationElements.MajorMinorVersionToken;
using Cobalt.SerializationElements.VersionToken;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class MajorMinorVersionToken : VersionToken
{
	public uint Major { get; private set; }

	public uint Minor { get; private set; }

	[AutoRandomConstructor]
	public MajorMinorVersionToken(uint major, uint minor)
	{
		Major = major;
		Minor = minor;
	}

	public MajorMinorVersionToken(RootElement rootElement)
		: base(rootElement)
	{
		MajorMinorVersionTokenElement majorMinorVersionTokenElement = rootElement.FindChild<MajorMinorVersionTokenElement>();
		checked
		{
			Major = (uint)majorMinorVersionTokenElement.Major;
			Minor = (uint)majorMinorVersionTokenElement.Minor;
		}
	}

	public static MajorMinorVersionToken Parse(string value)
	{
		if (TryParse(value, out var versionToken))
		{
			return versionToken;
		}
		throw new FormatException("MajorMinorVersionToken not formatted correctly");
	}

	public static bool TryParse(string value, out MajorMinorVersionToken versionToken)
	{
		Regex regex = new Regex("(\\d+)\\.(\\d+)");
		Match match = regex.Match(value);
		if (!match.Success)
		{
			versionToken = null;
			return false;
		}
		versionToken = new MajorMinorVersionToken(uint.Parse(match.Groups[1].Value), uint.Parse(match.Groups[2].Value));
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
		return checked(Hashing.Hash((int)Major, (int)Minor));
	}

	public override string ToString()
	{
		return $"{Major}.{Minor}";
	}

	public static bool operator ==(MajorMinorVersionToken compare1, MajorMinorVersionToken compare2)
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

	public static bool operator !=(MajorMinorVersionToken compare1, MajorMinorVersionToken compare2)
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
		return checked(Hashing.Hash((int)Major, (int)Minor));
	}

	public override bool Equals(VersionToken other)
	{
		if (object.ReferenceEquals(this, other))
		{
			return true;
		}
		MajorMinorVersionToken majorMinorVersionToken = other as MajorMinorVersionToken;
		if (object.ReferenceEquals(majorMinorVersionToken, null))
		{
			return false;
		}
		if (Major == majorMinorVersionToken.Major)
		{
			return Minor == majorMinorVersionToken.Minor;
		}
		return false;
	}

	public override int CompareTo(VersionToken other)
	{
		MajorMinorVersionToken majorMinorVersionToken = other as MajorMinorVersionToken;
		if (object.ReferenceEquals(majorMinorVersionToken, null))
		{
			throw new ArgumentException("other must be a MajorMinorVersionToken");
		}
		if (Major > majorMinorVersionToken.Major)
		{
			return 1;
		}
		if (Major < majorMinorVersionToken.Major)
		{
			return -1;
		}
		return Minor.CompareTo(majorMinorVersionToken.Minor);
	}

	protected override void OnSerializeDerived(SerializationWriter writer)
	{
		writer.Write(new MajorMinorVersionTokenElement
		{
			Major = Major,
			Minor = Minor
		});
	}
}
