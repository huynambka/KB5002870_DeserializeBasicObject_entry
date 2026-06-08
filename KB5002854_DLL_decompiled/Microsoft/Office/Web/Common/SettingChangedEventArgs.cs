using System;

namespace Microsoft.Office.Web.Common;

public class SettingChangedEventArgs : EventArgs
{
	public string Name { get; private set; }

	public bool Cancelled { get; private set; }

	public SettingChangedEventArgs(string name)
	{
		Name = name;
	}

	public void Cancel()
	{
		Cancelled = true;
	}
}
