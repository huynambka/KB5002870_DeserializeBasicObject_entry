using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Packaging.Constants;

namespace Microsoft.SharePoint.Packaging.Validators
{
	// Token: 0x02001DBA RID: 7610
	internal class DefaultAppValidator : IAppPackageValidator
	{
		// Token: 0x06012CFE RID: 77054 RVA: 0x00737540 File Offset: 0x00735740
		public bool IsValid(SPAppPackage appPackage, out string[] validationErrors)
		{
			if (appPackage == null)
			{
				throw new ArgumentNullException("appPackage");
			}
			bool flag = true;
			List<string> list = new List<string>(8);
			flag &= this.ValidateStartPage(appPackage, list);
			flag &= this.ValidateWSPCount(appPackage, list);
			flag &= this.ValidateWebTemplate(appPackage, list);
			flag &= this.ValidateRemoteWebSiteCount(appPackage, list);
			if (!appPackage.AppManifest.IsClientSideSolution)
			{
				flag &= this.ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature", typeof(SPFeatureAppPart), 1, list);
				if (!SPKillSwitch.IsActivated(SPAppManifest.WebApiPermissionRequestsValidationKillSwitch, "10/24/17", "Enable WebApiPermissionRequests Package Validation"))
				{
					flag &= this.ValidateNoWebApiPermissionRequestsInNonClientSideSolution(appPackage, list);
				}
			}
			flag &= this.ValidateDatabaseCount(appPackage, list);
			flag &= this.ValidateSearchConfigCount(appPackage, list);
			flag &= this.ValidateLocalizedTitleLength(appPackage, list);
			flag &= this.ValidateSettingsPage(appPackage, list);
			validationErrors = list.ToArray();
			return flag;
		}

		// Token: 0x06012CFF RID: 77055 RVA: 0x0073760E File Offset: 0x0073580E
		private bool ValidateWSPCount(SPAppPackage appPackage, List<string> errors)
		{
			return this.ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp", typeof(SPUserCodeSolutionAppPart), 1, errors);
		}

		// Token: 0x06012D00 RID: 77056 RVA: 0x00737644 File Offset: 0x00735844
		private bool ValidateRelationshipMaxLimit(SPAppPackage appPackage, string relationshipTypeConstant, Type appPartType, int maxLimit, List<string> errors)
		{
			int num = appPackage.AppParts.Where<SPAppPart>((SPAppPart appPart) => appPartType.IsAssignableFrom(appPart.GetType())).Count<SPAppPart>();
			bool flag;
			if (num > maxLimit)
			{
				string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipType", new object[] { relationshipTypeConstant, maxLimit, num });
				errors.Add(@string);
				flag = false;
			}
			else
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x06012D01 RID: 77057 RVA: 0x007376C5 File Offset: 0x007358C5
		private bool ValidateRemoteWebSiteCount(SPAppPackage appPackage, List<string> errors)
		{
			return this.ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy", typeof(SPRemoteWebSiteAppPart), 1, errors);
		}

		// Token: 0x06012D02 RID: 77058 RVA: 0x007376DF File Offset: 0x007358DF
		private bool ValidateDatabaseCount(SPAppPackage appPackage, List<string> errors)
		{
			return this.ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac", typeof(SPDatabaseAppPart), 1, errors);
		}

		// Token: 0x06012D03 RID: 77059 RVA: 0x007376F9 File Offset: 0x007358F9
		private bool ValidateSearchConfigCount(SPAppPackage appPackage, List<string> errors)
		{
			return this.ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig", typeof(SPSearchConfigAppPart), 1, errors);
		}

		// Token: 0x06012D04 RID: 77060 RVA: 0x00737714 File Offset: 0x00735914
		private bool ValidateStartPage(SPAppPackage appPackage, List<string> errors)
		{
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled() && appPackage.AppManifest.IsClientSideSolution)
			{
				return true;
			}
			bool flag;
			string @string;
			if (appPackage.AppManifest.StartPageUrl == null)
			{
				flag = false;
				@string = SPResource.GetString(CultureInfo.CurrentUICulture, "ClientSolutionDoesNotContainStartPage", new object[0]);
			}
			else
			{
				flag = this.ValidateManifestUrl(appPackage.AppManifest.StartPageUrl, out @string);
			}
			if (!flag)
			{
				errors.Add(@string);
			}
			return flag;
		}

		// Token: 0x06012D05 RID: 77061 RVA: 0x00737788 File Offset: 0x00735988
		private bool ValidateWebTemplate(SPAppPackage appPackage, List<string> errors)
		{
			string webTemplateId = appPackage.AppManifest.WebTemplateId;
			if (webTemplateId == null)
			{
				return true;
			}
			bool flag = true;
			string text = null;
			foreach (string text2 in AppManifestConstants.DisallowedWebTemplates)
			{
				if (text2.Equals(webTemplateId, StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
					text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppDisabledWebTemplate", new object[] { webTemplateId });
					break;
				}
			}
			if (!flag)
			{
				errors.Add(text);
			}
			return flag;
		}

		// Token: 0x06012D06 RID: 77062 RVA: 0x00737804 File Offset: 0x00735A04
		private bool ValidateManifestUrl(Uri url, out string errorMessage)
		{
			errorMessage = null;
			if (url.IsAbsoluteUri)
			{
				return true;
			}
			string originalString = url.OriginalString;
			if (!originalString.StartsWith("~", StringComparison.OrdinalIgnoreCase))
			{
				errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppRelativeUrlMustUseToken", new object[] { url });
				return false;
			}
			if (originalString.StartsWith("~appWebUrl", StringComparison.OrdinalIgnoreCase) || originalString.StartsWith("~remoteAppUrl", StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppTokenInvalid", new object[] { originalString });
			return false;
		}

		// Token: 0x06012D07 RID: 77063 RVA: 0x00737890 File Offset: 0x00735A90
		private bool ValidateLocalizedTitleLength(SPAppPackage appPackage, List<string> errors)
		{
			bool flag = true;
			if (!string.IsNullOrEmpty(appPackage.AppManifest.TitleToken))
			{
				foreach (AppResourceEntry appResourceEntry in appPackage.AppManifest.GetResourceEntries())
				{
					if (string.Equals(appResourceEntry.Name, appPackage.AppManifest.TitleToken, StringComparison.Ordinal) && appResourceEntry.Value.Length > 256)
					{
						flag = false;
						CultureInfo cultureInfo = CultureInfo.GetCultureInfo(appResourceEntry.LanguageCultureId);
						errors.Add(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLocalizedTitleTooLong", new object[] { cultureInfo.DisplayName, cultureInfo.Name }));
					}
				}
			}
			return flag;
		}

		// Token: 0x06012D08 RID: 77064 RVA: 0x00737960 File Offset: 0x00735B60
		private bool ValidateSettingsPage(SPAppPackage appPackage, List<string> errors)
		{
			string empty = string.Empty;
			bool flag = appPackage.AppManifest.SettingsPageUrl == null || this.ValidateManifestUrl(appPackage.AppManifest.SettingsPageUrl, out empty);
			if (!flag)
			{
				errors.Add(empty);
			}
			return flag;
		}

		// Token: 0x06012D09 RID: 77065 RVA: 0x007379A8 File Offset: 0x00735BA8
		private bool ValidateNoWebApiPermissionRequestsInNonClientSideSolution(SPAppPackage appPackage, List<string> errors)
		{
			string text = string.Empty;
			bool flag = appPackage.AppManifest.WebApiPermissionRequests == null;
			if (!flag)
			{
				text = SPResource.GetString(CultureInfo.CurrentUICulture, "NonClientSolutionDoesNotWebApiPermissionRequests", new object[0]);
				errors.Add(text);
			}
			return flag;
		}
	}
}
