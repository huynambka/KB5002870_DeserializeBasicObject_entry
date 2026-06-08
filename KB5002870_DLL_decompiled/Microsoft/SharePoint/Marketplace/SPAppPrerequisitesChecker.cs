using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using System.Xml.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace;

internal class SPAppPrerequisitesChecker
{
	private Dictionary<Uri, List<SPCapability>> missingScopeDependencyDictionary = new Dictionary<Uri, List<SPCapability>>();

	private SPAppPrerequisitesCheckingContext context;

	private ReadOnlyCollection<SPAppPermissionProvider> permissionProviders;

	internal SPAppPrerequisitesChecker(SPWeb web)
		: this(new SPAppPrerequisitesCheckingContext(web), SPAppPermissionProvider.CreateProviders())
	{
	}

	internal SPAppPrerequisitesChecker(SPAppPrerequisitesCheckingContext context, ReadOnlyCollection<SPAppPermissionProvider> permissionProviders)
	{
		this.context = context;
		this.permissionProviders = permissionProviders;
	}

	internal void Check(List<SPAppMetadata> appMetadataList)
	{
		using (new SPMonitoredScope("SPAppPrerequisitesChecker: Check for a list of apps"))
		{
			foreach (SPAppMetadata appMetadata in appMetadataList)
			{
				appMetadata.PrerequisitesMet = Check(appMetadata, out var _, shouldLog: false);
			}
		}
	}

	internal bool Check(SPAppMetadata appMetadata, out List<SPCapability> missingCapabilities)
	{
		using (new SPMonitoredScope("SPAppPrerequisitesChecker: Check for a single app"))
		{
			return Check(appMetadata, out missingCapabilities, shouldLog: true);
		}
	}

	internal bool Check(SPAppMetadata appMetadata, out List<SPCapability> disabledCapabilities, out List<SPCapability> unavailableCapabilities, out List<SPCapability> capabilitiesWithoutTenantLicense, out List<SPCapability> capabilitiesWithoutUserLicense)
	{
		List<SPCapability> missingCapabilities = null;
		bool result = Check(appMetadata, out missingCapabilities);
		disabledCapabilities = new List<SPCapability>();
		unavailableCapabilities = new List<SPCapability>();
		capabilitiesWithoutUserLicense = new List<SPCapability>();
		capabilitiesWithoutTenantLicense = new List<SPCapability>();
		foreach (SPCapability item in missingCapabilities)
		{
			switch (item.Status)
			{
			case SPCapabilityStatus.Disabled:
				disabledCapabilities.Add(item);
				break;
			case SPCapabilityStatus.Unavailable:
				unavailableCapabilities.Add(item);
				break;
			case SPCapabilityStatus.UnlicensedForTenant:
				capabilitiesWithoutTenantLicense.Add(item);
				break;
			case SPCapabilityStatus.UnlicensedForUser:
				capabilitiesWithoutUserLicense.Add(item);
				break;
			default:
				ULS.SendTraceTag(2368326u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Found an enabled capability in the missing capabilities: {0}", item.GetLogMessage());
				break;
			}
		}
		return result;
	}

	internal bool Check(SPAppMetadata appMetadata, out List<SPCapability> missingCapabilities, bool shouldLog)
	{
		missingCapabilities = new List<SPCapability>();
		try
		{
			List<Uri> list = null;
			SPAppPrerequisiteCollection sPAppPrerequisiteCollection = null;
			SPAppPrincipalDeploymentType appPrincipalTypeOutput = SPAppPrincipalDeploymentType.Internal;
			string permissionsXML = appMetadata.PermissionsXML;
			list = ((!string.IsNullOrWhiteSpace(permissionsXML)) ? SPAppPermissionProvider.ExtractPermissionScopesAndAppPrincipalType(permissionsXML, out appPrincipalTypeOutput) : new List<Uri>());
			if (shouldLog)
			{
				ULS.SendTraceTag(2762139u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Checked pre-reqs of app with asset id:'{0}' and principal type:'{1}'", appMetadata.AssetId, appPrincipalTypeOutput);
			}
			string preRequisites = appMetadata.PreRequisites;
			sPAppPrerequisiteCollection = ((!string.IsNullOrWhiteSpace(preRequisites)) ? new SPAppPrerequisiteCollection(preRequisites, shouldLog) : new SPAppPrerequisiteCollection());
			if (appMetadata.Catalog == SPAppMetadataCatalogType.OfficeOnline && (appPrincipalTypeOutput == SPAppPrincipalDeploymentType.AutoDeployedWebApplication || appPrincipalTypeOutput == SPAppPrincipalDeploymentType.RemoteWebApplication))
			{
				sPAppPrerequisiteCollection.Add(new SPAppPrerequisite(WellknownCapabilityID.AzureAccessControlServiceCapabilityID.ToString("B"), null, AppPrerequisiteType.Capability, shouldLog));
				sPAppPrerequisiteCollection.Add(new SPAppPrerequisite(WellknownCapabilityID.BECWebServiceCapabilityID.ToString("B"), null, AppPrerequisiteType.Capability, shouldLog));
				sPAppPrerequisiteCollection.Add(new SPAppPrerequisite(WellknownCapabilityID.InternetFacingEndpointCapabilityID.ToString("B"), null, AppPrerequisiteType.Feature, shouldLog));
			}
			if (appMetadata.SupportedLocales != null && appMetadata.SupportedLocales.Count > 0)
			{
				sPAppPrerequisiteCollection.Add(new SPAppLanguagePrerequisite(null, appMetadata.SupportedLocales));
			}
			AddMissingCapabilities(missingCapabilities, sPAppPrerequisiteCollection.CheckMissingCapabilities(context));
			if (list != null && list.Count > 0)
			{
				AddMissingCapabilities(missingCapabilities, CheckPermissionScopeDependencies(list, shouldLog));
			}
			if (missingCapabilities.Count > 0 && shouldLog)
			{
				LogMissingCapabilities(appMetadata, missingCapabilities);
			}
		}
		catch (SPException ex)
		{
			ULS.SendTraceTag(2368327u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught a SPException while checking prerequisites for App '{0}' with asset id '{1}': {2}", appMetadata.Title, appMetadata.AssetId, ex.ToString());
			missingCapabilities.Add(SPCapability.Unknown);
		}
		catch (XmlSchemaValidationException ex2)
		{
			ULS.SendTraceTag(2368328u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught an XmlSchemaValidationException while checking prerequisites for App '{0}' with asset id '{1}': {2}", appMetadata.Title, appMetadata.AssetId, ex2.ToString());
			missingCapabilities.Add(SPCapability.Unknown);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(2762140u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught an Exception while checking prerequisites for App '{0}' with asset id '{1}': {2}", appMetadata.Title, appMetadata.AssetId, ex3.ToString());
			throw;
		}
		return IsPrerequisitesCheckingPassed(missingCapabilities);
	}

	internal List<SPCapability> CheckPermissionScopeDependencies(List<Uri> permissionScopeList, bool shouldLog)
	{
		List<SPCapability> list = new List<SPCapability>();
		foreach (Uri permissionScope in permissionScopeList)
		{
			List<SPCapability> value = null;
			if (missingScopeDependencyDictionary.TryGetValue(permissionScope, out value))
			{
				list.AddRange(value);
				continue;
			}
			bool flag = false;
			List<SPCapability> list2 = new List<SPCapability>();
			foreach (SPAppPermissionProvider permissionProvider in permissionProviders)
			{
				if (permissionProvider.CanHandle(permissionScope))
				{
					try
					{
						list2.AddRange(permissionProvider.GetMissingDependencies(permissionScope, context, shouldLog));
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(2424987u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Caught an exception while on calling SPCapabilityChecker.GetMissingCapabilities(): {0}", ex.ToString());
						throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_CapabilityCheckerOrPermissionProviderError"), ex);
					}
					flag = true;
				}
			}
			if (flag)
			{
				list.AddRange(list2);
				missingScopeDependencyDictionary.Add(permissionScope, list2);
				continue;
			}
			SPCapability item = new SPUnknownPermissionProviderCapability(permissionScope);
			list.Add(item);
			missingScopeDependencyDictionary.Add(permissionScope, new List<SPCapability> { item });
		}
		return list;
	}

	private static void LogMissingCapabilities(SPAppMetadata appMetadata, List<SPCapability> missingCapabilities)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Prerequisites Checking for App '{0}' failed: \n", new object[1] { appMetadata.Title });
		foreach (SPCapability missingCapability in missingCapabilities)
		{
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}\n", new object[1] { missingCapability.GetLogMessage() });
		}
		SPUserEngagement.WriteLog("AppLifeCyclePrereqCheckFailure");
		ULS.SendTraceTag(2368329u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, stringBuilder.ToString());
	}

	private static bool IsPrerequisitesCheckingPassed(List<SPCapability> missingCapabilities)
	{
		return missingCapabilities.Count == 0;
	}

	private static void AddMissingCapabilities(List<SPCapability> missingCapabilities, List<SPCapability> capabilities)
	{
		foreach (SPCapability capability in capabilities)
		{
			if (capability.Status == SPCapabilityStatus.Enabled)
			{
				continue;
			}
			if (capability.Type == SPCapabilityType.Feature)
			{
				SPCapability sPCapability = missingCapabilities.Find((SPCapability c) => c.ID == capability.ID && c.Type == capability.Type);
				if (sPCapability == null)
				{
					missingCapabilities.Add(capability);
				}
				else if ((sPCapability.Version == null && capability.Version != null) || (sPCapability.Version != null && capability.Version != null && sPCapability.Version < capability.Version))
				{
					missingCapabilities.Remove(sPCapability);
					missingCapabilities.Add(capability);
				}
			}
			else
			{
				missingCapabilities.Add(capability);
			}
		}
	}
}
