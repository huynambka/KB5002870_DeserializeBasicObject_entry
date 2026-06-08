using System;

namespace Microsoft.Office.Server.Search.WebControls;

[AttributeUsage(AttributeTargets.Property)]
public sealed class ExtenderControlPropertyAttribute : Attribute
{
	private static ExtenderControlPropertyAttribute Yes = new ExtenderControlPropertyAttribute(isScriptProperty: true);

	private static ExtenderControlPropertyAttribute No = new ExtenderControlPropertyAttribute(isScriptProperty: false);

	private static ExtenderControlPropertyAttribute Default = No;

	private bool _isScriptProperty;

	public bool IsScriptProperty => _isScriptProperty;

	public ExtenderControlPropertyAttribute()
		: this(isScriptProperty: true)
	{
	}

	public ExtenderControlPropertyAttribute(bool isScriptProperty)
	{
		_isScriptProperty = isScriptProperty;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(obj, this))
		{
			return true;
		}
		if (obj is ExtenderControlPropertyAttribute extenderControlPropertyAttribute)
		{
			return extenderControlPropertyAttribute._isScriptProperty == _isScriptProperty;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _isScriptProperty.GetHashCode();
	}

	public override bool IsDefaultAttribute()
	{
		return Equals(Default);
	}
}
