using System;
using System.IO;
using System.IO.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001DA0 RID: 7584
	internal sealed class SPPackagePartBackedAppManifest : SPAppManifest
	{
		// Token: 0x06012BCB RID: 76747 RVA: 0x0072C8A4 File Offset: 0x0072AAA4
		internal SPPackagePartBackedAppManifest(PackagePart appManifestPackagePart)
		{
			if (appManifestPackagePart == null)
			{
				throw new ArgumentNullException("appManifestPackagePart");
			}
			this.appManifestPackagePart = appManifestPackagePart;
			using (new SPMonitoredScope("SPPackagePartBackedAppManifest: Validating the App manifest"))
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					this.appManifestXDoc = base.ValidateAndLoadManifest(this.appManifestPackagePart.GetStream());
				});
			}
			using (new SPMonitoredScope("SPPackagePartBackedAppManifest: Parsing the App manifest"))
			{
				base.ParseManifest();
			}
			using (new SPMonitoredScope("SPPackagePartBackedAppManifest: Parsing the App manifest resources"))
			{
				this.manifestResources = new SPAppResources(this.appManifestPackagePart);
				this.manifestResources.Initialize();
			}
		}

		// Token: 0x06012BCC RID: 76748 RVA: 0x0072C974 File Offset: 0x0072AB74
		internal override Stream GetStream()
		{
			return new SPAppStreamMonitoringWrapper(this.appManifestPackagePart.GetStream(), 131072L);
		}

		// Token: 0x06012BCD RID: 76749 RVA: 0x0072C98C File Offset: 0x0072AB8C
		internal override Uri GetExtractRelativeUri()
		{
			return this.appManifestPackagePart.Uri;
		}

		// Token: 0x0400C560 RID: 50528
		private PackagePart appManifestPackagePart;
	}
}
