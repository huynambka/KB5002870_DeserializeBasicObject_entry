using System;

namespace Microsoft.Office.Server.Search.WebControls;

[AttributeUsage(AttributeTargets.Property)]
public sealed class ClientPropertyNameAttribute : Attribute
{
	private string _propertyName;

	public string PropertyName => _propertyName;

	public ClientPropertyNameAttribute()
	{
	}

	public ClientPropertyNameAttribute(string propertyName)
	{
		_propertyName = propertyName;
	}

	public override bool IsDefaultAttribute()
	{
		return string.IsNullOrEmpty(PropertyName);
	}
}
