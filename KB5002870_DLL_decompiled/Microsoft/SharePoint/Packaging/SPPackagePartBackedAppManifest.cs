using System;
using System.IO;
using System.IO.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal sealed class SPPackagePartBackedAppManifest : SPAppManifest
{
	private PackagePart appManifestPackagePart;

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
				appManifestXDoc = ValidateAndLoadManifest(this.appManifestPackagePart.GetStream());
			});
		}
		using (new SPMonitoredScope("SPPackagePartBackedAppManifest: Parsing the App manifest"))
		{
			ParseManifest();
		}
		using (new SPMonitoredScope("SPPackagePartBackedAppManifest: Parsing the App manifest resources"))
		{
			manifestResources = new SPAppResources(this.appManifestPackagePart);
			manifestResources.Initialize();
		}
	}

	internal override Stream GetStream()
	{
		return new SPAppStreamMonitoringWrapper(appManifestPackagePart.GetStream(), 131072L);
	}

	internal override Uri GetExtractRelativeUri()
	{
		return appManifestPackagePart.Uri;
	}
}
