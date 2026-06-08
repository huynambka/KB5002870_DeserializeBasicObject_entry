using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Word.Server.Service;

[Guid("1522f67f-e71a-4490-be9d-6d218219f25d")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class RemoveJobHistoryJobDefinition : Microsoft.Office.ConversionServices.Service.RemoveJobHistoryJobDefinition
{
	public override string DisplayName => ResourceHelper.GetString(LocStringId.RemoveJobHistoryJobDefinitionTitle);

	public override string Description => ResourceHelper.GetString(LocStringId.RemoveJobHistoryJobDefinitionDescription);

	public RemoveJobHistoryJobDefinition()
	{
	}

	internal RemoveJobHistoryJobDefinition(string name, SPIisWebService service)
		: base(name, service)
	{
	}
}
