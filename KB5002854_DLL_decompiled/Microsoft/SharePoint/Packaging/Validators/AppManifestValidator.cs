using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Packaging.Constants;

namespace Microsoft.SharePoint.Packaging.Validators;

internal class AppManifestValidator : IAppPackageValidator
{
	public bool IsValid(SPAppPackage appPackage, out string[] validationErrors)
	{
		if (appPackage == null)
		{
			throw new ArgumentNullException("appPackage");
		}
		bool flag = true;
		List<string> list = new List<string>(1);
		string error;
		bool flag2 = ValidateManifestMinVersion(appPackage.AppManifest.SharePointMinVersion, out error);
		flag = flag && flag2;
		if (!flag2)
		{
			list.Add(error);
		}
		error = "";
		bool flag3 = ValidateManifestMaxVersion(appPackage.AppManifest.SharePointMaxVersion, out error);
		flag = flag && flag3;
		if (!flag3)
		{
			list.Add(error);
		}
		validationErrors = list.ToArray();
		return flag;
	}

	private bool ValidateManifestMinVersion(Version minVersion, out string error)
	{
		if (SPFarm.Local.BuildVersion < minVersion)
		{
			error = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageMinVersionNotSupported", SPFarm.Local.BuildVersion, minVersion);
			return false;
		}
		error = "";
		return true;
	}

	private bool ValidateManifestMaxVersion(Version maxVersion, out string error)
	{
		if (maxVersion != null && AppPackageConstants.CurrentVersion > maxVersion)
		{
			error = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageMaxVersionNotSupported", AppPackageConstants.CurrentVersion, maxVersion);
			return false;
		}
		error = "";
		return true;
	}
}
