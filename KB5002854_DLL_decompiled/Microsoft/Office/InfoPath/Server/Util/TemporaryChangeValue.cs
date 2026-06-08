using System;

namespace Microsoft.Office.InfoPath.Server.Util;

internal class TemporaryChangeValue<V> : IDisposable
{
	internal delegate void SetValueDelegate(V value);

	private V _originalValue;

	private bool _valueChanged;

	private SetValueDelegate SetValue;

	internal TemporaryChangeValue(V value, V currentValue, SetValueDelegate setValue)
	{
		SetValue = setValue;
		if (!value.Equals(currentValue))
		{
			_originalValue = currentValue;
			_valueChanged = true;
			SetValue(value);
		}
	}

	void IDisposable.Dispose()
	{
		if (_valueChanged)
		{
			SetValue(_originalValue);
		}
	}
}
