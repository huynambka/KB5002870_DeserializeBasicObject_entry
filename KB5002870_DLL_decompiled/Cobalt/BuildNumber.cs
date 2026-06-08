using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using Cobalt.Serialization;
using Cobalt.SerializationElements.BuildNumber;

namespace Cobalt;

public struct BuildNumber : IComparable, ICobaltSerializable
{
	public static readonly BuildNumber CobaltBuildNumber;

	private readonly int _major;

	private readonly int _minor;

	private readonly int _build;

	private readonly int _pr;

	public int Major => _major;

	public int Minor => _minor;

	public int Build => _build;

	public int Pr => _pr;

	public bool IsNil
	{
		get
		{
			if (_major == 0 && _minor == 0 && _build == 0)
			{
				return _pr == 0;
			}
			return false;
		}
	}

	static BuildNumber()
	{
		CobaltBuildNumber = GetAssemblyBuildNumber(typeof(BuildNumber).Assembly);
	}

	public static BuildNumber GetAssemblyBuildNumber(Assembly assembly)
	{
		AssemblyFileVersionAttribute assemblyFileVersionAttribute = assembly.GetCustomAttributes<AssemblyFileVersionAttribute>().FirstOrDefault();
		if (assemblyFileVersionAttribute == null)
		{
			return default(BuildNumber);
		}
		return new BuildNumber(assemblyFileVersionAttribute.Version);
	}

	public BuildNumber(int major, int minor, int build, int pr)
	{
		_major = major;
		_minor = minor;
		_build = build;
		_pr = pr;
	}

	public BuildNumber(Version version)
	{
		_major = version.Major;
		_minor = version.Minor;
		_build = version.Build;
		_pr = version.Revision;
	}

	public BuildNumber(string value)
	{
		string[] array = value.Split('.');
		int.TryParse(array[0], out _major);
		int.TryParse(array[1], out _minor);
		int.TryParse(array[2], out _build);
		int.TryParse(array[3], out _pr);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.{3}", Major, Minor, Build, Pr);
	}

	public int CompareTo(object obj)
	{
		BuildNumber buildNumber;
		try
		{
			buildNumber = (BuildNumber)obj;
		}
		catch (Exception)
		{
			throw new ArgumentException("obj is not a BuildNumber");
		}
		if (_major > buildNumber.Major)
		{
			return 1;
		}
		if (_major < buildNumber.Major)
		{
			return -1;
		}
		if (_minor > buildNumber.Minor)
		{
			return 1;
		}
		if (_minor < buildNumber.Minor)
		{
			return -1;
		}
		if (_build > buildNumber.Build)
		{
			return 1;
		}
		if (_build < buildNumber.Build)
		{
			return -1;
		}
		if (_pr > buildNumber.Pr)
		{
			return 1;
		}
		if (_pr < buildNumber.Pr)
		{
			return -1;
		}
		return 0;
	}

	public static bool operator >(BuildNumber b1, BuildNumber b2)
	{
		return b1.CompareTo(b2) == 1;
	}

	public static bool operator <(BuildNumber b1, BuildNumber b2)
	{
		return b1.CompareTo(b2) == -1;
	}

	public static bool operator >=(BuildNumber b1, BuildNumber b2)
	{
		return b1.CompareTo(b2) >= 0;
	}

	public static bool operator <=(BuildNumber b1, BuildNumber b2)
	{
		return b1.CompareTo(b2) <= 0;
	}

	public static bool operator ==(BuildNumber b1, BuildNumber b2)
	{
		return b1.CompareTo(b2) == 0;
	}

	public static bool operator !=(BuildNumber b1, BuildNumber b2)
	{
		return b1.CompareTo(b2) != 0;
	}

	public override bool Equals(object right)
	{
		if (right == null)
		{
			return false;
		}
		if (GetType() != right.GetType())
		{
			return false;
		}
		return (BuildNumber)right == this;
	}

	public override int GetHashCode()
	{
		return Hashing.CombineHashes(_major, Hashing.CombineHashes(_minor, Hashing.CombineHashes(_build, _pr)));
	}

	public static BuildNumber Deserialize(SerializationReader reader)
	{
		BuildNumberElement buildNumberElement = BuildNumberElement.Deserialize(reader);
		return checked(new BuildNumber((int)buildNumberElement.Major, (int)buildNumberElement.Minor, (int)buildNumberElement.Build, (int)buildNumberElement.Pr));
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(checked(new BuildNumberElement
		{
			Major = (ulong)_major,
			Minor = (ulong)_minor,
			Build = (ulong)_build,
			Pr = (ulong)_pr
		}), idOfRootElement);
	}
}
