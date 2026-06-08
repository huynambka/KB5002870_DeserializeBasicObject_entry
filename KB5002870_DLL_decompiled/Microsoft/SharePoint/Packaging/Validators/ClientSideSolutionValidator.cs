using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Packaging;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Packaging.Validators;

internal class ClientSideSolutionValidator : IAppPackageValidator
{
	public bool IsValid(SPAppPackage appPackage, out string[] validationErrors)
	{
		bool flag = true;
		List<string> list = new List<string>();
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled() && appPackage.AppManifest.IsClientSideSolution)
		{
			flag &= ValidateRelationshipTypes(appPackage, list);
			flag &= ValidatePropertiesSection(appPackage, list);
			flag &= ValidateNoRemoteEndpointSection(appPackage, list);
			flag &= ValidateNoAppPermissionsSection(appPackage, list);
			flag &= ValidateNoAppPrincipalSection(appPackage, list);
			flag &= ValidateNoAppPrerequisitesSection(appPackage, list);
		}
		validationErrors = list.ToArray();
		return flag;
	}

	private bool ValidateRelationshipTypes(SPAppPackage appPackage, List<string> errors)
	{
		bool flag = true;
		foreach (SPAppPart appPart in appPackage.AppParts)
		{
			if (!appPart.ManifestRelationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature") && (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideAssetUploadKillSwitch, "9/8/2017", "Kill switch for the turn on the client side asset upload to app catalog.") || !appPart.ManifestRelationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-clientsideasset")) && !appPart.ManifestRelationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon"))
			{
				flag = false;
				break;
			}
			PackageRelationshipCollection relationships = appPart.BasePart.GetRelationships();
			foreach (PackageRelationship item in relationships)
			{
				string relationshipType = item.RelationshipType;
				if (!relationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-elementmanifest", StringComparison.OrdinalIgnoreCase) && !relationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-elementfile", StringComparison.OrdinalIgnoreCase) && !relationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-resource", StringComparison.OrdinalIgnoreCase) && !relationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/content-resource", StringComparison.OrdinalIgnoreCase) && !relationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/content-defaultresource", StringComparison.OrdinalIgnoreCase) && !relationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/partconfiguration", StringComparison.OrdinalIgnoreCase) && (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideAssetUploadKillSwitch, "9/8/2017", "Kill switch for the turn on the client side asset upload to app catalog.") || !relationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/clientsideasset", StringComparison.OrdinalIgnoreCase)) && !relationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/feature-upgradeactions", StringComparison.OrdinalIgnoreCase))
				{
					flag = false;
					break;
				}
			}
			if (!flag)
			{
				break;
			}
		}
		if (!flag)
		{
			errors.Add(SPResource.GetString(CultureInfo.CurrentUICulture, "ClientSolutionContainsInvalidRelationships"));
		}
		return flag;
	}

	private bool ValidatePropertiesSection(SPAppPackage appPackage, List<string> errors)
	{
		bool flag = true;
		flag &= ValidateCondition(appPackage.AppManifest.StartPageUrl == null, errors, "ClientSolutionContainsStartPage");
		flag &= ValidateCondition(appPackage.AppManifest.InstalledEventEndpoint == null, errors, "ClientSolutionContainsInstalledEventEndpoint");
		flag &= ValidateCondition(appPackage.AppManifest.UninstallingEventEndpoint == null, errors, "ClientSolutionContainsUninstallingEventEndpoint");
		flag &= ValidateCondition(appPackage.AppManifest.UpgradedEventEndpoint == null, errors, "ClientSolutionContainsUpgradedEventEndpoint");
		flag &= ValidateCondition(appPackage.AppManifest.WebTemplateId == null, errors, "ClientSolutionContainsWebTemplate");
		flag &= ValidateCondition(appPackage.AppManifest.WebTemplateFeatureId == null, errors, "ClientSolutionContainsWebTemplate");
		return flag & ValidateCondition(appPackage.AppManifest.SettingsPageUrl == null, errors, "ClientSolutionContainsSettingsPageUrl");
	}

	private bool ValidateNoRemoteEndpointSection(SPAppPackage appPackage, List<string> errors)
	{
		return ValidateCondition(appPackage.AppManifest.RemoteEndpoints == null, errors, "ClientSolutionContainsRemoteEndPoints");
	}

	private bool ValidateNoAppPermissionsSection(SPAppPackage appPackage, List<string> errors)
	{
		return ValidateCondition(appPackage.AppManifest.AppPermissionRequests == null, errors, "ClientSolutionContainsPermissionRequests");
	}

	private bool ValidateNoAppPrincipalSection(SPAppPackage appPackage, List<string> errors)
	{
		return ValidateCondition(appPackage.AppManifest.AppPrincipal == null, errors, "ClientSolutionContainsAppPrincipal");
	}

	private bool ValidateNoAppPrerequisitesSection(SPAppPackage appPackage, List<string> errors)
	{
		return ValidateCondition(appPackage.AppManifest.AppPrerequisites == null, errors, "ClientSolutionContainsPrerequisites");
	}

	private bool ValidateCondition(bool condition, List<string> errors, string error)
	{
		if (!condition)
		{
			errors.Add(SPResource.GetString(CultureInfo.CurrentUICulture, error));
			return false;
		}
		return true;
	}
}
