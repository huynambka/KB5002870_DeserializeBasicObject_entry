using System;

namespace Microsoft.Practices.Unity;

public abstract class NamedEventArgs : EventArgs
{
	private string name;

	public virtual string Name
	{
		get
		{
			return name;
		}
		set
		{
			name = value;
		}
	}

	protected NamedEventArgs()
	{
	}

	protected NamedEventArgs(string name)
	{
		this.name = name;
	}
}
