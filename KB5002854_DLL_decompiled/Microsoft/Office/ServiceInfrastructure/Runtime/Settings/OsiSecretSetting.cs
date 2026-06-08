namespace Microsoft.Office.ServiceInfrastructure.Runtime.Settings;

public class OsiSecretSetting<T> : OsiClusterSpecificSetting<T>
{
	public OsiSecretSetting(string brsName, string name, string description, bool brsEnabled, bool iniEnabled, bool isSecret = true)
		: base(brsName, name, description, brsEnabled, iniEnabled, isSecret)
	{
	}
}
