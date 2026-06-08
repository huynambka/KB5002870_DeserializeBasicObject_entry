using System;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D74 RID: 7540
	internal interface IAppPackageValidator
	{
		// Token: 0x06012A4D RID: 76365
		bool IsValid(SPAppPackage appPackage, out string[] validationErrors);
	}
}
