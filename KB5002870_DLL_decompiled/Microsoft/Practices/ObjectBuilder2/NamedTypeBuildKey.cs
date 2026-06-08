using System;
using System.Globalization;

namespace Microsoft.Practices.ObjectBuilder2;

public class NamedTypeBuildKey
{
	private readonly Type type;

	private readonly string name;

	public Type Type => type;

	public string Name => name;

	public NamedTypeBuildKey(Type type, string name)
	{
		this.type = type;
		this.name = ((!string.IsNullOrEmpty(name)) ? name : null);
	}

	public NamedTypeBuildKey(Type type)
		: this(type, null)
	{
	}

	public static NamedTypeBuildKey Make<T>()
	{
		return new NamedTypeBuildKey(typeof(T));
	}

	public static NamedTypeBuildKey Make<T>(string name)
	{
		return new NamedTypeBuildKey(typeof(T), name);
	}

	public override bool Equals(object obj)
	{
		NamedTypeBuildKey namedTypeBuildKey = obj as NamedTypeBuildKey;
		if (namedTypeBuildKey == null)
		{
			return false;
		}
		return this == namedTypeBuildKey;
	}

	public override int GetHashCode()
	{
		int num = ((type != null) ? type.GetHashCode() : 0);
		int num2 = ((name != null) ? name.GetHashCode() : 0);
		return (num + 37) ^ (num2 + 17);
	}

	public static bool operator ==(NamedTypeBuildKey left, NamedTypeBuildKey right)
	{
		bool flag = object.ReferenceEquals(left, null);
		bool flag2 = object.ReferenceEquals(right, null);
		if (flag && flag2)
		{
			return true;
		}
		if (flag || flag2)
		{
			return false;
		}
		if (left.type == right.type)
		{
			return string.Compare(left.name, right.name, StringComparison.Ordinal) == 0;
		}
		return false;
	}

	public static bool operator !=(NamedTypeBuildKey left, NamedTypeBuildKey right)
	{
		return !(left == right);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "Build Key[{0}, {1}]", type, name ?? "null");
	}
}
public class NamedTypeBuildKey<T> : NamedTypeBuildKey
{
	public NamedTypeBuildKey()
		: base(typeof(T), null)
	{
	}

	public NamedTypeBuildKey(string name)
		: base(typeof(T), name)
	{
	}
}
