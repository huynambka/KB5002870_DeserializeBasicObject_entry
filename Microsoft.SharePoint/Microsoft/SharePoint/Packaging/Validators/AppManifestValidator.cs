using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Packaging.Constants;

namespace Microsoft.SharePoint.Packaging.Validators
{
	// Token: 0x02001DB8 RID: 7608
	internal class AppManifestValidator : IAppPackageValidator
	{
		// Token: 0x06012CF1 RID: 77041 RVA: 0x00737058 File Offset: 0x00735258
		public bool IsValid(SPAppPackage appPackage, out string[] validationErrors)
		{
			if (appPackage == null)
			{
				throw new ArgumentNullException("appPackage");
			}
			bool flag = true;
			List<string> list = new List<string>(1);
			string text;
			bool flag2 = this.ValidateManifestMinVersion(appPackage.AppManifest.SharePointMinVersion, out text);
			flag = flag && flag2;
			if (!flag2)
			{
				list.Add(text);
			}
			text = "";
			bool flag3 = this.ValidateManifestMaxVersion(appPackage.AppManifest.SharePointMaxVersion, out text);
			flag = flag && flag3;
			if (!flag3)
			{
				list.Add(text);
			}
			validationErrors = list.ToArray();
			return flag;
		}

		// Token: 0x06012CF2 RID: 77042 RVA: 0x007370D4 File Offset: 0x007352D4
		private bool ValidateManifestMinVersion(Version minVersion, out string error)
		{
			if (SPFarm.Local.BuildVersion < minVersion)
			{
				error = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageMinVersionNotSupported", new object[]
				{
					SPFarm.Local.BuildVersion,
					minVersion
				});
				return false;
			}
			error = "";
			return true;
		}

		// Token: 0x06012CF3 RID: 77043 RVA: 0x00737128 File Offset: 0x00735328
		private bool ValidateManifestMaxVersion(Version maxVersion, out string error)
		{
			if (maxVersion != null && AppPackageConstants.CurrentVersion > maxVersion)
			{
				error = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageMaxVersionNotSupported", new object[]
				{
					AppPackageConstants.CurrentVersion,
					maxVersion
				});
				return false;
			}
			error = "";
			return true;
		}
	}
}
