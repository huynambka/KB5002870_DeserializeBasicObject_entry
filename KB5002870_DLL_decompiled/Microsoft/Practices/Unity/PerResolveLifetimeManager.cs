namespace Microsoft.Practices.Unity;

public class PerResolveLifetimeManager : LifetimeManager
{
	private readonly object value;

	public PerResolveLifetimeManager()
	{
	}

	internal PerResolveLifetimeManager(object value)
	{
		this.value = value;
	}

	public override object GetValue()
	{
		return value;
	}

	public override void SetValue(object newValue)
	{
	}

	public override void RemoveValue()
	{
	}
}
