using System;
using System.Runtime.InteropServices;
using System.Xml.Serialization;
using Microsoft.AnalysisServices.Core;

namespace Microsoft.AnalysisServices;

[Guid("418EFEC0-6B8C-45ca-A1AE-91DB5FF682DC")]
public sealed class ServerProperty : ICloneable
{
	internal ServerPropertyCollection owningCollection;

	private string name = string.Empty;

	private string type = string.Empty;

	private string currentValue = string.Empty;

	private string defaultValue = string.Empty;

	private string pendingValue = string.Empty;

	private bool requiresRestart;

	private bool isReadOnly;

	private bool displayFlag = true;

	private ServerPropertyCategory category;

	private string units;

	public string Name
	{
		get
		{
			return name;
		}
		set
		{
			if (name != value)
			{
				if (owningCollection != null)
				{
					throw new InvalidOperationException(SR.PropertyCannotBeChangedForObjectInCollection("Name", typeof(ServerProperty).Name));
				}
				name = Utils.Trim(value);
			}
		}
	}

	public string Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public string Value
	{
		get
		{
			return currentValue;
		}
		set
		{
			currentValue = value;
		}
	}

	public string DefaultValue
	{
		get
		{
			return defaultValue;
		}
		set
		{
			defaultValue = value;
		}
	}

	public string PendingValue
	{
		get
		{
			return pendingValue;
		}
		set
		{
			pendingValue = value;
		}
	}

	public bool RequiresRestart
	{
		get
		{
			return requiresRestart;
		}
		set
		{
			requiresRestart = value;
		}
	}

	public bool IsReadOnly
	{
		get
		{
			return isReadOnly;
		}
		set
		{
			isReadOnly = value;
		}
	}

	public bool DisplayFlag
	{
		get
		{
			return displayFlag;
		}
		set
		{
			displayFlag = value;
		}
	}

	public ServerPropertyCategory Category
	{
		get
		{
			return category;
		}
		set
		{
			category = value;
		}
	}

	public string Units
	{
		get
		{
			return units;
		}
		set
		{
			units = value;
		}
	}

	[XmlIgnore]
	public string PropertyName
	{
		get
		{
			if (name == null)
			{
				return string.Empty;
			}
			return name.Substring(1 + name.LastIndexOf('\\'));
		}
	}

	[XmlIgnore]
	public string FolderName
	{
		get
		{
			if (name == null)
			{
				return string.Empty;
			}
			return name.Substring(0, 1 + name.LastIndexOf('\\'));
		}
	}

	object ICloneable.Clone()
	{
		return CopyTo(new ServerProperty());
	}

	public ServerProperty()
	{
	}

	public ServerProperty(string name, string value)
	{
		Name = name;
		Value = value;
	}

	public ServerProperty CopyTo(ServerProperty obj)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj == this)
		{
			throw new InvalidOperationException(SR.Copy_DestinationIsSelf);
		}
		obj.Name = Name;
		obj.Type = Type;
		obj.Value = Value;
		obj.DefaultValue = DefaultValue;
		obj.PendingValue = PendingValue;
		obj.RequiresRestart = RequiresRestart;
		obj.IsReadOnly = IsReadOnly;
		obj.DisplayFlag = DisplayFlag;
		obj.Category = Category;
		obj.Units = Units;
		return obj;
	}

	public ServerProperty Clone()
	{
		return CopyTo(new ServerProperty());
	}
}
