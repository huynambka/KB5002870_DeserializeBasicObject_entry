using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Controls;

internal class BrowserSpecificField<Type>
{
	private Type[] _values;

	internal BrowserSpecificField()
	{
		_values = new Type[9];
	}

	internal void InitializeForAllBrowsers(Type value)
	{
		for (int i = 0; i < 9; i++)
		{
			_values[i] = value;
		}
	}

	internal Type Get(BrowserType browserType)
	{
		return _values[(int)browserType];
	}

	internal void Set(Type value, BrowserType browserType)
	{
		_values[(int)browserType] = value;
	}

	internal void SetForAllBrowsers(Type value)
	{
		for (int i = 0; i < 9; i++)
		{
			_values[i] = value;
		}
	}
}
