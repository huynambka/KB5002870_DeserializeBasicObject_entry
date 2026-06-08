using System.Security.Permissions;
using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.PowerShell;

namespace Microsoft.Office.Server.Search.Cmdlet;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class AdminComponentPipeBind : SPCmdletPipeBind<AdminComponent>
{
	private AdminComponent pipedObject;

	public AdminComponentPipeBind(string inputString)
	{
	}

	public AdminComponentPipeBind(AdminComponent inputObject)
		: base(inputObject)
	{
	}

	protected override void Discover(AdminComponent adminComponent)
	{
		pipedObject = adminComponent;
	}

	public override AdminComponent Read()
	{
		return pipedObject;
	}

	public AdminComponent Read(SearchServiceApplicationPipeBind searchAppPipeBind)
	{
		if (pipedObject != null)
		{
			return pipedObject;
		}
		SearchServiceApplication val = ((SPCmdletPipeBind<SearchServiceApplication>)searchAppPipeBind)?.Read();
		if (!((SPPersistedObject)(object)val != (SPPersistedObject)null))
		{
			return null;
		}
		return val.AdminComponent;
	}
}
