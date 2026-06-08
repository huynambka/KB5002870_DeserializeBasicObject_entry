using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration;

[Guid("42177D7E-659A-4cca-9012-E29D1E9E0A90")]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPEncryptedStringCollection : SPPersistedTypeCollection<SPEncryptedString>
{
	internal SPEncryptedStringCollection(SPFarm farm)
		: base(farm)
	{
	}
}
