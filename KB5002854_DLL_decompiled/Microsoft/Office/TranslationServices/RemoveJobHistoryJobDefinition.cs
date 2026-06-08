using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.ConversionServices.Service;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.TranslationServices;

[Guid("4fe157c5-5ed3-47e5-9215-75623a06c9fa")]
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
