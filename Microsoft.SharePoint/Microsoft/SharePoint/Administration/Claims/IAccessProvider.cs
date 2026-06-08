using System;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Administration.Claims
{
	// Token: 0x02001B0E RID: 6926
	[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
	internal interface IAccessProvider
	{
		// Token: 0x17005444 RID: 21572
		// (get) Token: 0x06011386 RID: 70534
		string Name { get; }

		// Token: 0x17005445 RID: 21573
		// (get) Token: 0x06011387 RID: 70535
		X509Certificate2 SigningCertificate { get; }

		// Token: 0x17005446 RID: 21574
		// (get) Token: 0x06011388 RID: 70536
		SPX509Certificate2ReadOnlyCollection AdditionalSigningCertificates { get; }

		// Token: 0x17005447 RID: 21575
		// (get) Token: 0x06011389 RID: 70537
		Uri MetadataEndPoint { get; }
	}
}
