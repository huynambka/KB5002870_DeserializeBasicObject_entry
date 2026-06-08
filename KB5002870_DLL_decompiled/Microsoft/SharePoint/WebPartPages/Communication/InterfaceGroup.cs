namespace Microsoft.SharePoint.WebPartPages.Communication;

internal class InterfaceGroup
{
	private InterfaceProperties _interfaceProperties;

	private ConnectionType connectionType;

	public string InterfaceGroupName => _interfaceProperties.InterfaceName;

	internal ConnectionType ConnectionType => connectionType;

	public bool AllowCrossPageConnection => _interfaceProperties.AllowCrossPageConnection;

	public string IGMenuLabel => _interfaceProperties.MenuLabel;

	public string Description => _interfaceProperties.Description;

	public InterfaceProperties InterfaceProperties => _interfaceProperties;

	public bool IsASP
	{
		get
		{
			if (InterfaceProperties == null)
			{
				return false;
			}
			return !InterfaceProperties.IsV2Type;
		}
	}

	public int GroupMaxConnections => _interfaceProperties.MaxConnections;

	public ConnectionRunAt GroupRunAt => _interfaceProperties.RunAtOptions;

	public InterfaceGroup(InterfaceProperties iprops)
	{
		_interfaceProperties = iprops;
		if (iprops.IsProvider)
		{
			connectionType = ConnectionType.Provider;
		}
		else
		{
			connectionType = ConnectionType.Consumer;
		}
	}
}
