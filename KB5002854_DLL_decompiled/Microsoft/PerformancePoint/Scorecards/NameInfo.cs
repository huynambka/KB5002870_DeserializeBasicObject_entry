using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class NameInfo : ICloneable, IDiffable, IComparable<NameInfo>
{
	private string displayName;

	private string uniqueName;

	private string description;

	[XmlAttribute]
	public string DisplayName
	{
		get
		{
			if (!string.IsNullOrEmpty(displayName))
			{
				return displayName;
			}
			return uniqueName;
		}
		set
		{
			displayName = value;
		}
	}

	[XmlAttribute]
	public string UniqueName
	{
		get
		{
			return uniqueName;
		}
		set
		{
			uniqueName = value;
		}
	}

	[XmlAttribute]
	public string Description
	{
		get
		{
			return description;
		}
		set
		{
			description = value;
		}
	}

	public NameInfo()
	{
	}

	protected NameInfo(NameInfo template)
	{
		if (template == null)
		{
			throw new ArgumentNullException("template");
		}
		displayName = template.displayName;
		uniqueName = template.uniqueName;
		description = template.description;
	}

	public NameInfo(string displayName, string uniqueName, string description)
	{
		this.displayName = displayName;
		this.uniqueName = uniqueName;
		this.description = description;
	}

	public virtual object Clone()
	{
		return new NameInfo(this);
	}

	public override string ToString()
	{
		return DisplayName;
	}

	public virtual void Validate()
	{
		if (displayName != null && displayName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidNameInfo"), new object[2]
			{
				"DisplayName",
				GetType()
			}), ErrorCode.ErrorCode_InvalidNameInfo);
		}
		if (uniqueName != null && uniqueName.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidNameInfo"), new object[2]
			{
				"UniqueName",
				GetType()
			}), ErrorCode.ErrorCode_InvalidNameInfo);
		}
		if (description != null && description.Length > Constants.TextLength)
		{
			throw new BpmException(string.Format(CultureInfo.CurrentCulture, ClientResources.GetString("ErrorCode_InvalidNameInfo"), new object[2]
			{
				"Description",
				GetType()
			}), ErrorCode.ErrorCode_InvalidNameInfo);
		}
	}

	public virtual DiffCollection Diff(object oldValue)
	{
		if (!(oldValue is NameInfo nameInfo))
		{
			throw new NotSupportedException();
		}
		DiffCollection diffCollection = new DiffCollection();
		Helper.CheckDiff(diffCollection, ClientResources.GetString("NameInfo_DisplayName"), displayName, nameInfo.displayName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("NameInfo_UniqueName"), uniqueName, nameInfo.uniqueName);
		Helper.CheckDiff(diffCollection, ClientResources.GetString("NameInfo_Description"), description, nameInfo.description);
		return diffCollection;
	}

	public int CompareTo(NameInfo other)
	{
		if (other != null)
		{
			return string.Compare(displayName, other.DisplayName, StringComparison.CurrentCulture);
		}
		return 1;
	}
}
