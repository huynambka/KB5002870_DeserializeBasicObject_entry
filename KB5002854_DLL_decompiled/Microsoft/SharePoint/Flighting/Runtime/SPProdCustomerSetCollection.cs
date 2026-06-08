using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Flighting.Runtime;

[Guid("13d34548-3c21-411e-816c-20a63be2cff1")]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPProdCustomerSetCollection : SPPersistedChildCollection<SPProdCustomerSet>
{
	internal SPProdCustomerSetCollection(SPFarm farm)
		: base((SPPersistedObject)farm)
	{
	}
}
