using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "AppLicenseCollection", ServerTypeId = "{47BEB529-4C4B-41ba-B717-28D18FBDF258}", CollectionChildItemType = typeof(SPAppLicense), ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.All)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public sealed class SPAppLicenseCollection : ReadOnlyCollection<SPAppLicense>
{
	internal SPAppLicenseCollection(IList<SPAppLicense> appLicenses)
		: base(appLicenses)
	{
	}

	internal Dictionary<SPAppLicenseKey, SPAppLicense> ToDictionary()
	{
		return this.ToDictionary((SPAppLicense license) => license.UniqueKey);
	}
}
