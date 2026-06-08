using System;
using System.Globalization;
using System.Xml.Serialization;

namespace Microsoft.PerformancePoint.Scorecards;

[Serializable]
public class AsKpi : ICloneable, IValidate
{
	private string name;

	private string id;

	private string description;

	private string displayFolder;

	[XmlAttribute]
	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value", Helper.GetString("NameCanNotBeNullOrEmpty", Helper.GetCurrentUICulture()));
			}
			name = value;
		}
	}

	[XmlAttribute]
	public string ID
	{
		get
		{
			return id;
		}
		set
		{
			if (string.IsNullOrEmpty(value))
			{
				throw new ArgumentNullException("value", Helper.GetString("IdCanNotBeNullOrEmpty", Helper.GetCurrentUICulture()));
			}
			id = value;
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

	[XmlAttribute]
	public string DisplayFolder
	{
		get
		{
			return displayFolder;
		}
		set
		{
			if (!string.IsNullOrEmpty(DisplayFolder))
			{
				FirstClassElement.ValidateFolder(DisplayFolder);
			}
			displayFolder = value;
		}
	}

	public AsKpi()
	{
	}

	internal AsKpi(AsKpi copy)
	{
		name = copy.Name;
		id = copy.ID;
		description = copy.Description;
		displayFolder = copy.DisplayFolder;
	}

	public AsKpi(string name, string id, string displayFolder, string description)
	{
		Name = name;
		ID = id;
		DisplayFolder = displayFolder;
		Description = description;
	}

	public object Clone()
	{
		return new AsKpi(this);
	}

	public void Validate()
	{
		if (string.IsNullOrEmpty(Name))
		{
			string msg = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
			{
				"Name",
				GetType()
			});
			throw new BpmException(msg);
		}
		if (string.IsNullOrEmpty(ID))
		{
			string msg2 = string.Format(CultureInfo.CurrentCulture, Helper.GetString("ErrorCode_Invalid_Objects_Fields", Helper.GetCurrentUICulture()), new object[2]
			{
				"ID",
				GetType()
			});
			throw new BpmException(msg2);
		}
		if (!string.IsNullOrEmpty(DisplayFolder))
		{
			FirstClassElement.ValidateFolder(DisplayFolder);
		}
	}
}
