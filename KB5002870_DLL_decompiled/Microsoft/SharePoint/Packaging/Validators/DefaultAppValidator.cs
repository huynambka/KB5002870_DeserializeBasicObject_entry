using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Packaging.Constants;

namespace Microsoft.SharePoint.Packaging.Validators;

internal class DefaultAppValidator : IAppPackageValidator
{
	public bool IsValid(SPAppPackage appPackage, out string[] validationErrors)
	{
		if (appPackage == null)
		{
			throw new ArgumentNullException("appPackage");
		}
		bool flag = true;
		List<string> list = new List<string>(8);
		flag &= ValidateStartPage(appPackage, list);
		flag &= ValidateWSPCount(appPackage, list);
		flag &= ValidateWebTemplate(appPackage, list);
		flag &= ValidateRemoteWebSiteCount(appPackage, list);
		if (!appPackage.AppManifest.IsClientSideSolution)
		{
			flag &= ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature", typeof(SPFeatureAppPart), 1, list);
			if (!SPKillSwitch.IsActivated(SPAppManifest.WebApiPermissionRequestsValidationKillSwitch, "10/24/17", "Enable WebApiPermissionRequests Package Validation"))
			{
				flag &= ValidateNoWebApiPermissionRequestsInNonClientSideSolution(appPackage, list);
			}
		}
		flag &= ValidateDatabaseCount(appPackage, list);
		flag &= ValidateSearchConfigCount(appPackage, list);
		flag &= ValidateLocalizedTitleLength(appPackage, list);
		flag &= ValidateSettingsPage(appPackage, list);
		validationErrors = list.ToArray();
		return flag;
	}

	private bool ValidateWSPCount(SPAppPackage appPackage, List<string> errors)
	{
		return ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp", typeof(SPUserCodeSolutionAppPart), 1, errors);
	}

	private bool ValidateRelationshipMaxLimit(SPAppPackage appPackage, string relationshipTypeConstant, Type appPartType, int maxLimit, List<string> errors)
	{
		bool flag = false;
		int num = appPackage.AppParts.Where((SPAppPart appPart) => appPartType.IsAssignableFrom(appPart.GetType())).Count();
		if (num > maxLimit)
		{
			string item = SPResource.GetString(CultureInfo.CurrentUICulture, "WrongNumberofRelationshipType", relationshipTypeConstant, maxLimit, num);
			errors.Add(item);
			return false;
		}
		return true;
	}

	private bool ValidateRemoteWebSiteCount(SPAppPackage appPackage, List<string> errors)
	{
		return ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy", typeof(SPRemoteWebSiteAppPart), 1, errors);
	}

	private bool ValidateDatabaseCount(SPAppPackage appPackage, List<string> errors)
	{
		return ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac", typeof(SPDatabaseAppPart), 1, errors);
	}

	private bool ValidateSearchConfigCount(SPAppPackage appPackage, List<string> errors)
	{
		return ValidateRelationshipMaxLimit(appPackage, "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig", typeof(SPSearchConfigAppPart), 1, errors);
	}

	private bool ValidateStartPage(SPAppPackage appPackage, List<string> errors)
	{
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled() && appPackage.AppManifest.IsClientSideSolution)
		{
			return true;
		}
		bool flag = true;
		string errorMessage;
		if (appPackage.AppManifest.StartPageUrl == null)
		{
			flag = false;
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "ClientSolutionDoesNotContainStartPage");
		}
		else
		{
			flag = ValidateManifestUrl(appPackage.AppManifest.StartPageUrl, out errorMessage);
		}
		if (!flag)
		{
			errors.Add(errorMessage);
		}
		return flag;
	}

	private bool ValidateWebTemplate(SPAppPackage appPackage, List<string> errors)
	{
		string webTemplateId = appPackage.AppManifest.WebTemplateId;
		if (webTemplateId == null)
		{
			return true;
		}
		bool flag = true;
		string item = null;
		string[] disallowedWebTemplates = AppManifestConstants.DisallowedWebTemplates;
		foreach (string text in disallowedWebTemplates)
		{
			if (text.Equals(webTemplateId, StringComparison.OrdinalIgnoreCase))
			{
				flag = false;
				item = SPResource.GetString(CultureInfo.CurrentUICulture, "AppDisabledWebTemplate", webTemplateId);
				break;
			}
		}
		if (!flag)
		{
			errors.Add(item);
		}
		return flag;
	}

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
			errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppRelativeUrlMustUseToken", url);
			return false;
		}
		if (originalString.StartsWith("~appWebUrl", StringComparison.OrdinalIgnoreCase) || originalString.StartsWith("~remoteAppUrl", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}
		errorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "AppTokenInvalid", originalString);
		return false;
	}

	private bool ValidateLocalizedTitleLength(SPAppPackage appPackage, List<string> errors)
	{
		bool result = true;
		if (!string.IsNullOrEmpty(appPackage.AppManifest.TitleToken))
		{
			foreach (AppResourceEntry resourceEntry in appPackage.AppManifest.GetResourceEntries())
			{
				if (string.Equals(resourceEntry.Name, appPackage.AppManifest.TitleToken, StringComparison.Ordinal) && resourceEntry.Value.Length > 256)
				{
					result = false;
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(resourceEntry.LanguageCultureId);
					errors.Add(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLocalizedTitleTooLong", cultureInfo.DisplayName, cultureInfo.Name));
				}
			}
		}
		return result;
	}

	private bool ValidateSettingsPage(SPAppPackage appPackage, List<string> errors)
	{
		string errorMessage = string.Empty;
		bool flag = appPackage.AppManifest.SettingsPageUrl == null || ValidateManifestUrl(appPackage.AppManifest.SettingsPageUrl, out errorMessage);
		if (!flag)
		{
			errors.Add(errorMessage);
		}
		return flag;
	}

	private bool ValidateNoWebApiPermissionRequestsInNonClientSideSolution(SPAppPackage appPackage, List<string> errors)
	{
		string empty = string.Empty;
		bool flag = appPackage.AppManifest.WebApiPermissionRequests == null;
		if (!flag)
		{
			empty = SPResource.GetString(CultureInfo.CurrentUICulture, "NonClientSolutionDoesNotWebApiPermissionRequests");
			errors.Add(empty);
		}
		return flag;
	}
}
