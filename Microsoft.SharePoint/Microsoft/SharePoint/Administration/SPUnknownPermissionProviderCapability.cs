using System;
using System.Globalization;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200073C RID: 1852
	internal class SPUnknownPermissionProviderCapability : SPCapability
	{
		// Token: 0x06004855 RID: 18517 RVA: 0x00237F82 File Offset: 0x00236182
		internal SPUnknownPermissionProviderCapability(Uri permissionRequestScope)
			: base(SPUnknownPermissionProviderCapability.CapabilityID, SPUnknownPermissionProviderCapability.CapabilityName, null, SPCapabilityStatus.Unavailable)
		{
			this.permissionRequestScope = permissionRequestScope;
		}

		// Token: 0x06004856 RID: 18518 RVA: 0x00237FA0 File Offset: 0x002361A0
		internal override string GetLogMessage()
		{
			return string.Format(CultureInfo.InvariantCulture, "No permission provider was found for permission request scope {0}", new object[] { this.permissionRequestScope });
		}

		// Token: 0x04002D45 RID: 11589
		internal static Guid CapabilityID = new Guid("{3934E469-2BCF-498D-830B-C2E44CD847C7}");

		// Token: 0x04002D46 RID: 11590
		internal static string CapabilityName = "Unknown Permission Provider";

		// Token: 0x04002D47 RID: 11591
		private Uri permissionRequestScope;
	}
}
