using System;
using System.Globalization;

namespace Microsoft.Office.Access.Server;

internal struct Dependency : IEquatable<Dependency>
{
	private string m_name;

	private AccessServerObjectType m_objectType;

	internal string Name
	{
		get
		{
			return m_name;
		}
		set
		{
			m_name = value;
		}
	}

	internal AccessServerObjectType ObjectType
	{
		get
		{
			return m_objectType;
		}
		set
		{
			m_objectType = value;
		}
	}

	internal Dependency(string name, AccessServerObjectType objectType)
	{
		m_name = name;
		m_objectType = objectType;
	}

	public static bool operator ==(Dependency d1, Dependency d2)
	{
		return d1.Equals(d2);
	}

	public static bool operator !=(Dependency d1, Dependency d2)
	{
		return !d1.Equals(d2);
	}

	public override bool Equals(object obj)
	{
		return Equals((Dependency)obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public bool Equals(Dependency other)
	{
		if ((other.m_objectType == m_objectType || (other.m_objectType == AccessServerObjectType.Query && m_objectType == AccessServerObjectType.Entity) || (other.m_objectType == AccessServerObjectType.Entity && m_objectType == AccessServerObjectType.Query)) && string.Equals(m_name, other.Name, StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		return false;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "/{0}/{1:d}/", new object[2] { Name, ObjectType });
	}

	internal static bool TryParse(string input, out Dependency result)
	{
		if (!string.IsNullOrEmpty(input))
		{
			string[] array = input.Split('/');
			if (array.Length == 4)
			{
				try
				{
					AccessServerObjectType objectType = (AccessServerObjectType)Enum.Parse(typeof(AccessServerObjectType), array[2]);
					result = new Dependency(array[1], objectType);
					return true;
				}
				catch (ArgumentException)
				{
				}
			}
		}
		result = default(Dependency);
		return false;
	}
}
