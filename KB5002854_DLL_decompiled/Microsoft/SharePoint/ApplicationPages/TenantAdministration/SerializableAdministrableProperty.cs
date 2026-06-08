using System;

namespace Microsoft.SharePoint.ApplicationPages.TenantAdministration;

[Serializable]
public class SerializableAdministrableProperty
{
	private Type displayType;

	private Type propertyType;

	private string propertyName;

	private string controlID;

	private string uniqueID;

	private bool isRequired;

	public Type DisplayType
	{
		get
		{
			return displayType;
		}
		set
		{
			displayType = value;
		}
	}

	public Type PropertyType
	{
		get
		{
			return propertyType;
		}
		set
		{
			propertyType = value;
		}
	}

	public string PropertyName
	{
		get
		{
			return propertyName;
		}
		set
		{
			propertyName = value;
		}
	}

	public string ControlID
	{
		get
		{
			return controlID;
		}
		set
		{
			controlID = value;
		}
	}

	public string UniqueID
	{
		get
		{
			return uniqueID;
		}
		set
		{
			uniqueID = value;
		}
	}

	public bool IsRequired
	{
		get
		{
			return isRequired;
		}
		set
		{
			isRequired = value;
		}
	}

	public SerializableAdministrableProperty(Type dispType, Type propType, string propName, bool required)
	{
		if (dispType == null)
		{
			throw new ArgumentNullException("dispType");
		}
		if (propType == null)
		{
			throw new ArgumentNullException("propType");
		}
		if (string.IsNullOrEmpty(propName))
		{
			throw new ArgumentNullException("propName");
		}
		displayType = dispType;
		propertyType = propType;
		propertyName = propName;
		isRequired = required;
		uniqueID = string.Empty;
	}
}
