using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class VersionInfo : ICloneable
{
	private RepositoryLocation loc;

	private ElementVersion version = new ElementVersion();

	private VersionType versionType;

	[XmlAttribute]
	public virtual RepositoryLocation Location
	{
		get
		{
			return loc;
		}
		set
		{
			loc = value;
		}
	}

	[XmlElement]
	public virtual ElementVersion Version
	{
		get
		{
			return version;
		}
		set
		{
			version = value;
		}
	}

	[XmlAttribute]
	public virtual VersionType VersionType
	{
		get
		{
			return versionType;
		}
		set
		{
			versionType = value;
		}
	}

	public virtual object Clone()
	{
		return MemberwiseClone();
	}

	public virtual void CopyFrom(VersionInfo value)
	{
		if (value == null)
		{
			throw new ArgumentException(ClientResources.GetString("Parameter_Null"), ClientResources.GetString("Value"));
		}
		loc = value.loc;
		version = value.version;
		versionType = value.versionType;
	}

	public virtual void Validate()
	{
		Helper.ValidateIntField(version.Major, 0, int.MinValue, int.MaxValue, "Version Major", GetType().ToString(), Location, ClientResources.GetString("ErrorCode_InvalidVersionInfo"), ErrorCode.InvalidVersionInfo);
		Helper.ValidateIntField(version.Minor, 0, int.MinValue, int.MaxValue, "Version Minor", GetType().ToString(), Location, ClientResources.GetString("ErrorCode_InvalidVersionInfo"), ErrorCode.InvalidVersionInfo);
	}
}
