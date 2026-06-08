using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class ElementVersion : ICloneable, IDiffable, IEquatable<ElementVersion>, IComparable<ElementVersion>
{
	private int _major;

	private int _minor;

	[XmlAttribute]
	public int Major
	{
		get
		{
			return _major;
		}
		set
		{
			_major = value;
		}
	}

	[XmlAttribute]
	public int Minor
	{
		get
		{
			return _minor;
		}
		set
		{
			_minor = value;
		}
	}

	public ElementVersion()
	{
		_major = 0;
		_minor = 0;
	}

	public ElementVersion(int major, int minor)
	{
		_major = major;
		_minor = minor;
	}

	public virtual void Validate()
	{
		Helper.ValidateIntField(_major, 0, int.MinValue, int.MaxValue, "Major", GetType().ToString(), RepositoryLocation.Empty(), Helper.GetString("ErrorCode_InvalidVersion", Helper.GetCurrentUICulture()), ErrorCode.InvalidVersion);
		Helper.ValidateIntField(_minor, 0, int.MinValue, int.MaxValue, "Minor", GetType().ToString(), RepositoryLocation.Empty(), Helper.GetString("ErrorCode_InvalidVersion", Helper.GetCurrentUICulture()), ErrorCode.InvalidVersion);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.CurrentUICulture, Helper.GetString("VersionFormat", Helper.GetCurrentUICulture()), new object[2] { _major, _minor });
	}

	public virtual object Clone()
	{
		return MemberwiseClone();
	}

	public DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is ElementVersion other))
		{
			throw new ArgumentException(Helper.GetString("ExpectingObject_TypeElementVersion", Helper.GetCurrentUICulture()), "oldValue");
		}
		DiffCollection diffCollection = new DiffCollection();
		if (!Equals(other))
		{
			diffCollection.Add(new Diff(Helper.GetString("FirstClassElement_RepositoryVersion_Name", Helper.GetCurrentUICulture()), oldValue.ToString(), ToString()));
		}
		return diffCollection;
	}

	public bool Equals(ElementVersion other)
	{
		if (other != null)
		{
			if (_major == other.Major)
			{
				return _minor == other.Minor;
			}
			return false;
		}
		return false;
	}

	public int CompareTo(ElementVersion other)
	{
		if (other == null)
		{
			throw new ArgumentNullException("other");
		}
		if (_major == other.Major)
		{
			return _minor.CompareTo(other.Minor);
		}
		return _major.CompareTo(other.Major);
	}
}
