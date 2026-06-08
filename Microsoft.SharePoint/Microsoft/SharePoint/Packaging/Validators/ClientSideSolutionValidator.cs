using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Packaging;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Internal;

namespace Microsoft.SharePoint.Packaging.Validators
{
	// Token: 0x02001DB9 RID: 7609
	internal class ClientSideSolutionValidator : IAppPackageValidator
	{
		// Token: 0x06012CF5 RID: 77045 RVA: 0x00737184 File Offset: 0x00735384
		public bool IsValid(SPAppPackage appPackage, out string[] validationErrors)
		{
			bool flag = true;
			List<string> list = new List<string>();
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled() && appPackage.AppManifest.IsClientSideSolution)
			{
				flag &= this.ValidateRelationshipTypes(appPackage, list);
				flag &= this.ValidatePropertiesSection(appPackage, list);
				flag &= this.ValidateNoRemoteEndpointSection(appPackage, list);
				flag &= this.ValidateNoAppPermissionsSection(appPackage, list);
				flag &= this.ValidateNoAppPrincipalSection(appPackage, list);
				flag &= this.ValidateNoAppPrerequisitesSection(appPackage, list);
			}
			validationErrors = list.ToArray();
			return flag;
		}

		// Token: 0x06012CF6 RID: 77046 RVA: 0x007371F8 File Offset: 0x007353F8
		private bool ValidateRelationshipTypes(SPAppPackage appPackage, List<string> errors)
		{
			bool flag = true;
			foreach (SPAppPart spappPart in appPackage.AppParts)
			{
				if (!spappPart.ManifestRelationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature") && (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideAssetUploadKillSwitch, "9/8/2017", "Kill switch for the turn on the client side asset upload to app catalog.") || !spappPart.ManifestRelationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-clientsideasset")) && !spappPart.ManifestRelationshipType.Equals("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon"))
				{
					flag = false;
					break;
				}
				PackageRelationshipCollection relationships = spappPart.BasePart.GetRelationships();
				foreach (PackageRelationship packageRelationship in relationships)
				{
					string relationshipType = packageRelationship.RelationshipType;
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
				errors.Add(SPResource.GetString(CultureInfo.CurrentUICulture, "ClientSolutionContainsInvalidRelationships", new object[0]));
			}
			return flag;
		}

		// Token: 0x06012CF7 RID: 77047 RVA: 0x007373BC File Offset: 0x007355BC
		private bool ValidatePropertiesSection(SPAppPackage appPackage, List<string> errors)
		{
			bool flag = true;
			flag &= this.ValidateCondition(appPackage.AppManifest.StartPageUrl == null, errors, "ClientSolutionContainsStartPage");
			flag &= this.ValidateCondition(appPackage.AppManifest.InstalledEventEndpoint == null, errors, "ClientSolutionContainsInstalledEventEndpoint");
			flag &= this.ValidateCondition(appPackage.AppManifest.UninstallingEventEndpoint == null, errors, "ClientSolutionContainsUninstallingEventEndpoint");
			flag &= this.ValidateCondition(appPackage.AppManifest.UpgradedEventEndpoint == null, errors, "ClientSolutionContainsUpgradedEventEndpoint");
			flag &= this.ValidateCondition(appPackage.AppManifest.WebTemplateId == null, errors, "ClientSolutionContainsWebTemplate");
			flag &= this.ValidateCondition(appPackage.AppManifest.WebTemplateFeatureId == null, errors, "ClientSolutionContainsWebTemplate");
			return flag & this.ValidateCondition(appPackage.AppManifest.SettingsPageUrl == null, errors, "ClientSolutionContainsSettingsPageUrl");
		}

		// Token: 0x06012CF8 RID: 77048 RVA: 0x007374A6 File Offset: 0x007356A6
		private bool ValidateNoRemoteEndpointSection(SPAppPackage appPackage, List<string> errors)
		{
			return this.ValidateCondition(appPackage.AppManifest.RemoteEndpoints == null, errors, "ClientSolutionContainsRemoteEndPoints");
		}

		// Token: 0x06012CF9 RID: 77049 RVA: 0x007374C2 File Offset: 0x007356C2
		private bool ValidateNoAppPermissionsSection(SPAppPackage appPackage, List<string> errors)
		{
			return this.ValidateCondition(appPackage.AppManifest.AppPermissionRequests == null, errors, "ClientSolutionContainsPermissionRequests");
		}

		// Token: 0x06012CFA RID: 77050 RVA: 0x007374DE File Offset: 0x007356DE
		private bool ValidateNoAppPrincipalSection(SPAppPackage appPackage, List<string> errors)
		{
			return this.ValidateCondition(appPackage.AppManifest.AppPrincipal == null, errors, "ClientSolutionContainsAppPrincipal");
		}

		// Token: 0x06012CFB RID: 77051 RVA: 0x007374FA File Offset: 0x007356FA
		private bool ValidateNoAppPrerequisitesSection(SPAppPackage appPackage, List<string> errors)
		{
			return this.ValidateCondition(appPackage.AppManifest.AppPrerequisites == null, errors, "ClientSolutionContainsPrerequisites");
		}

		// Token: 0x06012CFC RID: 77052 RVA: 0x00737516 File Offset: 0x00735716
		private bool ValidateCondition(bool condition, List<string> errors, string error)
		{
			if (!condition)
			{
				errors.Add(SPResource.GetString(CultureInfo.CurrentUICulture, error, new object[0]));
				return false;
			}
			return true;
		}
	}
}
