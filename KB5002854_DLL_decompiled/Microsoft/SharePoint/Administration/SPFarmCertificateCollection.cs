using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPFarmCertificateCollection : SPPersistedTypeCollection<SPCertificate>
{
	public SPFarmCertificateCollection(SPFarm farm)
		: base(farm)
	{
	}
}
