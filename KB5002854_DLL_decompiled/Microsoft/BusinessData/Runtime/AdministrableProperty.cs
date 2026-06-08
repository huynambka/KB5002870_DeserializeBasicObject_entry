using System;

namespace Microsoft.BusinessData.Runtime;

public sealed class AdministrableProperty
{
	private string uiName;

	private string propertyName;

	private string uiDescription;

	private Type uiType;

	private Type propertyType;

	private bool isRequired;

	public string DisplayName => uiName;

	public Type DisplayType => uiType;

	public string Description => Description;

	public string PropertyName => propertyName;

	public Type PropertyType => propertyType;

	public bool IsRequired => isRequired;

	public AdministrableProperty(string displayName, string description, Type displayType, string propertyName, Type propertyType, bool isRequired)
	{
		if (displayName == null)
		{
			throw new ArgumentNullException("displayName");
		}
		if (description == null)
		{
			throw new ArgumentNullException("description");
		}
		if (displayType == null)
		{
			throw new ArgumentNullException("displayType");
		}
		if (propertyName == null)
		{
			throw new ArgumentNullException("propertyName");
		}
		if (propertyType == null)
		{
			throw new ArgumentNullException("propertyType");
		}
		this.isRequired = isRequired;
		this.propertyName = propertyName;
		this.propertyType = propertyType;
		uiName = displayName;
		uiType = displayType;
		uiDescription = description;
	}
}
