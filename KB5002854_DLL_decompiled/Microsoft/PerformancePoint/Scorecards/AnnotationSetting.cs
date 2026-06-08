using System;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class AnnotationSetting : ICloneable
{
	private bool isAnnotationEnabled;

	private bool isAnnotationEnabledDefault;

	private bool isDeletionByAuthorEnabled;

	private bool isDeletionByAuthorEnabledDefault;

	private int maxAnnotationAllowed;

	private readonly int maxAnnotationAllowedDefault = 1000;

	[XmlAttribute]
	public bool IsAnnotationEnabled
	{
		get
		{
			return isAnnotationEnabled;
		}
		set
		{
			isAnnotationEnabled = value;
		}
	}

	[XmlAttribute]
	public bool IsAnnotationEnabledDefault
	{
		get
		{
			return isAnnotationEnabledDefault;
		}
		set
		{
			isAnnotationEnabledDefault = value;
		}
	}

	[XmlAttribute]
	public bool IsDeletionByAuthorEnabled
	{
		get
		{
			return isDeletionByAuthorEnabled;
		}
		set
		{
			isDeletionByAuthorEnabled = value;
		}
	}

	[XmlAttribute]
	public bool IsDeletionByAuthorEnabledDefault
	{
		get
		{
			return isDeletionByAuthorEnabledDefault;
		}
		set
		{
			isDeletionByAuthorEnabledDefault = value;
		}
	}

	[XmlAttribute]
	public int MaxAnnotationAllowed
	{
		get
		{
			return maxAnnotationAllowed;
		}
		set
		{
			if (value <= 0)
			{
				throw new ArgumentOutOfRangeException(string.Format(Helper.GetCurrentUICulture(), Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
				{
					"MaxAnnotationAllowed",
					GetType()
				}));
			}
			maxAnnotationAllowed = value;
		}
	}

	[XmlAttribute]
	public int MaxAnnotationAllowedDefault => maxAnnotationAllowedDefault;

	public AnnotationSetting()
	{
	}

	public AnnotationSetting(bool isAnnotationEnabled, bool isAnnotationEnabledDefault, bool isDeletionByAuthorEnabled, bool isDeletionByAuthorEnabledDefault, int maxAnnotationAllowed)
	{
		this.isAnnotationEnabled = isAnnotationEnabled;
		this.isAnnotationEnabledDefault = isAnnotationEnabledDefault;
		this.isDeletionByAuthorEnabled = isDeletionByAuthorEnabled;
		this.isDeletionByAuthorEnabledDefault = isDeletionByAuthorEnabledDefault;
		this.maxAnnotationAllowed = maxAnnotationAllowed;
	}

	internal AnnotationSetting(AnnotationSetting copy)
	{
		if (copy == null)
		{
			throw new ArgumentNullException("copy");
		}
		isAnnotationEnabled = copy.isAnnotationEnabled;
		isAnnotationEnabledDefault = copy.isAnnotationEnabledDefault;
		isDeletionByAuthorEnabled = copy.isDeletionByAuthorEnabled;
		isDeletionByAuthorEnabledDefault = copy.isDeletionByAuthorEnabledDefault;
		maxAnnotationAllowed = copy.maxAnnotationAllowed;
	}

	public object Clone()
	{
		return new AnnotationSetting(this);
	}
}
