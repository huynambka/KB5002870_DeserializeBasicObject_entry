using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class)]
public class PropertyAttribute : Attribute
{
	public Type PropertyType { get; private set; }

	public string XmlPropertyType { get; private set; }

	public PropertyAttribute(Type propertyType, string xmlPropertyType)
	{
		PropertyType = propertyType;
		XmlPropertyType = xmlPropertyType;
	}
}
