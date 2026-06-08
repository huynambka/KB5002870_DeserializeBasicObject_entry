using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class SPCustomConnectorPipeBind : SPCmdletPipeBind<CustomConnector>
{
	private CustomConnector pipedObject;

	public SPCustomConnectorPipeBind(CustomConnector inputObject)
		: base(inputObject)
	{
	}

	public SPCustomConnectorPipeBind(string protocol)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		pipedObject = new CustomConnector(protocol);
	}

	protected override void Discover(CustomConnector customConnector)
	{
		pipedObject = customConnector;
	}

	public override CustomConnector Read()
	{
		return pipedObject;
	}
}
