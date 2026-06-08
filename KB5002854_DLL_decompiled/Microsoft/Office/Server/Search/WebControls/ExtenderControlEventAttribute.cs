using System;

namespace Microsoft.Office.Server.Search.WebControls;

[AttributeUsage(AttributeTargets.Property, Inherited = true)]
public sealed class ExtenderControlEventAttribute : Attribute
{
	private static ExtenderControlEventAttribute Yes = new ExtenderControlEventAttribute(isScriptEvent: true);

	private static ExtenderControlEventAttribute No = new ExtenderControlEventAttribute(isScriptEvent: false);

	private static ExtenderControlEventAttribute Default = No;

	private bool _isScriptEvent;

	public bool IsScriptEvent => _isScriptEvent;

	public ExtenderControlEventAttribute()
		: this(isScriptEvent: true)
	{
	}

	public ExtenderControlEventAttribute(bool isScriptEvent)
	{
		_isScriptEvent = isScriptEvent;
	}

	public override bool Equals(object obj)
	{
		if (object.ReferenceEquals(obj, this))
		{
			return true;
		}
		if (obj is ExtenderControlEventAttribute extenderControlEventAttribute)
		{
			return extenderControlEventAttribute._isScriptEvent == _isScriptEvent;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _isScriptEvent.GetHashCode();
	}

	public override bool IsDefaultAttribute()
	{
		return Equals(Default);
	}
}
