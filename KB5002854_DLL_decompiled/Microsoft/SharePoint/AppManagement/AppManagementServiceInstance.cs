using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.SharePoint.Administration;

namespace Microsoft.SharePoint.AppManagement;

[Guid("b70aefcb-5592-4f8b-917b-0a83af9789a6")]
internal class AppManagementServiceInstance : SPIisWebServiceInstance
{
	public override string TypeName => SPResource.GetString(CultureInfo.CurrentUICulture, "AppManagementServiceTypeName");

	[EditorBrowsable(EditorBrowsableState.Never)]
	public AppManagementServiceInstance()
	{
	}

	internal AppManagementServiceInstance(SPServer server, AppManagementService service)
		: base(server, service)
	{
	}

	internal AppManagementServiceInstance(string name, SPServer server, AppManagementService service)
		: base(server, service)
	{
		Name = name;
	}

	public override bool ShouldProvision(SPServerRole serverRole)
	{
		if (SPServerRole.SingleServerFarm != serverRole && SPServerRole.WebFrontEnd != serverRole)
		{
			return SPServerRole.Application == serverRole;
		}
		return true;
	}
}
