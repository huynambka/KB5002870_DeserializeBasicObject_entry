using System;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal sealed class MyNullable<T>
{
	private T _value;

	private bool _valueSet;

	internal T Value
	{
		get
		{
			if (!_valueSet)
			{
				throw new InvalidOperationException();
			}
			return _value;
		}
		set
		{
			_value = value;
			_valueSet = true;
		}
	}

	internal bool HasValue => _valueSet;

	internal MyNullable()
	{
		_valueSet = false;
	}

	internal void Clear()
	{
		_valueSet = false;
	}
}
