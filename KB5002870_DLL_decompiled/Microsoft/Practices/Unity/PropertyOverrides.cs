namespace Microsoft.Practices.Unity;

public class PropertyOverrides : OverrideCollection<PropertyOverride, string, object>
{
	protected override PropertyOverride MakeOverride(string key, object value)
	{
		return new PropertyOverride(key, value);
	}
}
