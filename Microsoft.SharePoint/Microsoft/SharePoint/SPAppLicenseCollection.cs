using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Security.Permissions;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint
{
	// Token: 0x020038B5 RID: 14517
	[ClientCallableType(Name = "AppLicenseCollection", ServerTypeId = "{47BEB529-4C4B-41ba-B717-28D18FBDF258}", CollectionChildItemType = typeof(SPAppLicense), ValueObject = true, ClientLibraryTargets = ClientLibraryTargets.All)]
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	public sealed class SPAppLicenseCollection : ReadOnlyCollection<SPAppLicense>
	{
		// Token: 0x06021A3B RID: 137787 RVA: 0x00BBC2DF File Offset: 0x00BBA4DF
		internal SPAppLicenseCollection(IList<SPAppLicense> appLicenses)
			: base(appLicenses)
		{
		}

		// Token: 0x06021A3C RID: 137788 RVA: 0x00BBC2F0 File Offset: 0x00BBA4F0
		internal Dictionary<SPAppLicenseKey, SPAppLicense> ToDictionary()
		{
			return this.ToDictionary<SPAppLicense, SPAppLicenseKey>((SPAppLicense license) => license.UniqueKey);
		}
	}
}
