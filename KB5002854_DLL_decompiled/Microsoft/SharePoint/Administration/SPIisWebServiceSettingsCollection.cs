using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("442E668B-17D5-4DD7-8898-D1D1BE709EC2")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPIisWebServiceSettingsCollection : SPPersistedChildCollection<SPIisWebServiceSettings>
{
	internal SPIisWebServiceSettingsCollection(SPFarm parent)
		: base((SPPersistedObject)parent)
	{
	}
}
