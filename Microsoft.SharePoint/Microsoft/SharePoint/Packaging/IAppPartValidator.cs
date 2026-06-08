using System;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D75 RID: 7541
	internal interface IAppPartValidator
	{
		// Token: 0x06012A4E RID: 76366
		bool IsValid(SPAppPart appPart, out string[] validationErrors);
	}
}
