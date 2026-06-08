namespace Microsoft.Practices.Unity;

public class ParameterOverrides : OverrideCollection<ParameterOverride, string, object>
{
	protected override ParameterOverride MakeOverride(string key, object value)
	{
		return new ParameterOverride(key, value);
	}
}
