using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.Office.Access.Server;

[XmlRoot(ElementName = "Version", Namespace = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServer/")]
[XmlType(TypeName = "VersionType", Namespace = "http://schemas.microsoft.com/office/Access/Server/WebServices/AccessServer/")]
public class AccessServicesVersion
{
	private int m_major;

	private int m_minor;

	[XmlAttribute]
	public int Major
	{
		get
		{
			return m_major;
		}
		set
		{
			m_major = value;
		}
	}

	[XmlAttribute]
	public int Minor
	{
		get
		{
			return m_minor;
		}
		set
		{
			m_minor = value;
		}
	}

	public AccessServicesVersion()
	{
	}

	internal AccessServicesVersion(int major, int minor)
	{
		m_major = major;
		m_minor = minor;
	}

	public static bool operator <=(AccessServicesVersion v1, AccessServicesVersion v2)
	{
		if (v1 == null)
		{
			throw new ArgumentNullException("v1");
		}
		return v1.CompareTo(v2) <= 0;
	}

	public static bool operator >=(AccessServicesVersion v1, AccessServicesVersion v2)
	{
		return v2 <= v1;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[2] { m_major, m_minor });
	}

	public int CompareTo(AccessServicesVersion value)
	{
		if (value == null)
		{
			return 1;
		}
		if (m_major != value.m_major)
		{
			if (m_major > value.m_major)
			{
				return 1;
			}
			return -1;
		}
		if (m_minor == value.m_minor)
		{
			return 0;
		}
		if (m_minor > value.m_minor)
		{
			return 1;
		}
		return -1;
	}
}
