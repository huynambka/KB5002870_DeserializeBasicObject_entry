using System;
using System.Globalization;

namespace Microsoft.Office.Access.Services;

internal struct Dependency : IEquatable<Dependency>
{
	private string m_name;

	private AccessObjectType m_objectType;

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

	internal AccessObjectType ObjectType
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

	internal Dependency(string name, AccessObjectType objectType)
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
		if ((other.m_objectType == m_objectType || (other.m_objectType == AccessObjectType.Query && m_objectType == AccessObjectType.Table) || (other.m_objectType == AccessObjectType.Table && m_objectType == AccessObjectType.Query)) && string.Equals(m_name, other.Name, StringComparison.OrdinalIgnoreCase))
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
					AccessObjectType objectType = (AccessObjectType)Enum.Parse(typeof(AccessObjectType), array[2]);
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
