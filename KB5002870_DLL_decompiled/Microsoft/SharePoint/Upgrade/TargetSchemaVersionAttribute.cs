using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Upgrade;

[AttributeUsage(AttributeTargets.Class)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class TargetSchemaVersionAttribute : Attribute, IComparable
{
	private string m_strFromBuild;

	private string m_strToBuild;

	private Version m_verSchema;

	private Version m_verFromBuild;

	private Version m_verToBuild;

	public bool BreaksSerialization { get; set; }

	public Version TargetSchemaVersion => m_verSchema;

	public string Schema
	{
		get
		{
			return m_verSchema.ToString();
		}
		set
		{
			m_verSchema = new Version(value);
		}
	}

	internal Version FromBuildVersion
	{
		get
		{
			if (m_verFromBuild == null && FromBuild != null)
			{
				m_verFromBuild = new Version(FromBuild);
			}
			return m_verFromBuild;
		}
	}

	internal Version ToBuildVersion
	{
		get
		{
			if (m_verToBuild == null && ToBuild != null)
			{
				m_verToBuild = new Version(ToBuild);
			}
			return m_verToBuild;
		}
	}

	public string FromBuild
	{
		get
		{
			return m_strFromBuild;
		}
		set
		{
			m_strFromBuild = value;
		}
	}

	public string ToBuild
	{
		get
		{
			return m_strToBuild;
		}
		set
		{
			m_strToBuild = value;
		}
	}

	public TargetSchemaVersionAttribute(string version)
	{
		m_verSchema = new Version(version);
	}

	internal TargetSchemaVersionAttribute()
	{
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public int CompareTo(object obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (typeof(TargetSchemaVersionAttribute).IsAssignableFrom(obj.GetType()))
		{
			TargetSchemaVersionAttribute targetSchemaVersionAttribute = (TargetSchemaVersionAttribute)obj;
			return TargetSchemaVersion.CompareTo(targetSchemaVersionAttribute.TargetSchemaVersion);
		}
		return TargetSchemaVersion.CompareTo(obj);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override bool Equals(object obj)
	{
		if (!(obj is TargetSchemaVersionAttribute))
		{
			return false;
		}
		return CompareTo(obj) == 0;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public override int GetHashCode()
	{
		return TargetSchemaVersion.GetHashCode();
	}

	public static bool operator <(TargetSchemaVersionAttribute v1, TargetSchemaVersionAttribute v2)
	{
		return v1.CompareTo(v2) < 0;
	}

	public static bool operator >(TargetSchemaVersionAttribute v1, TargetSchemaVersionAttribute v2)
	{
		return v1.CompareTo(v2) > 0;
	}
}
