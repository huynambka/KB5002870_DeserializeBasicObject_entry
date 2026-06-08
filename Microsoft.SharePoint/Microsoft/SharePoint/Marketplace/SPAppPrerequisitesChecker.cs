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

namespace Microsoft.SharePoint.Marketplace
{
	// Token: 0x02001CF8 RID: 7416
	internal class SPAppPrerequisitesChecker
	{
		// Token: 0x06012548 RID: 75080 RVA: 0x00709085 File Offset: 0x00707285
		internal SPAppPrerequisitesChecker(SPWeb web)
			: this(new SPAppPrerequisitesCheckingContext(web), SPAppPermissionProvider.CreateProviders())
		{
		}

		// Token: 0x06012549 RID: 75081 RVA: 0x00709098 File Offset: 0x00707298
		internal SPAppPrerequisitesChecker(SPAppPrerequisitesCheckingContext context, ReadOnlyCollection<SPAppPermissionProvider> permissionProviders)
		{
			this.context = context;
			this.permissionProviders = permissionProviders;
		}

		// Token: 0x0601254A RID: 75082 RVA: 0x007090BC File Offset: 0x007072BC
		internal void Check(List<SPAppMetadata> appMetadataList)
		{
			using (new SPMonitoredScope("SPAppPrerequisitesChecker: Check for a list of apps"))
			{
				foreach (SPAppMetadata spappMetadata in appMetadataList)
				{
					List<SPCapability> list;
					spappMetadata.PrerequisitesMet = this.Check(spappMetadata, out list, false);
				}
			}
		}

		// Token: 0x0601254B RID: 75083 RVA: 0x00709138 File Offset: 0x00707338
		internal bool Check(SPAppMetadata appMetadata, out List<SPCapability> missingCapabilities)
		{
			bool flag;
			using (new SPMonitoredScope("SPAppPrerequisitesChecker: Check for a single app"))
			{
				flag = this.Check(appMetadata, out missingCapabilities, true);
			}
			return flag;
		}

		// Token: 0x0601254C RID: 75084 RVA: 0x00709178 File Offset: 0x00707378
		internal bool Check(SPAppMetadata appMetadata, out List<SPCapability> disabledCapabilities, out List<SPCapability> unavailableCapabilities, out List<SPCapability> capabilitiesWithoutTenantLicense, out List<SPCapability> capabilitiesWithoutUserLicense)
		{
			List<SPCapability> list = null;
			bool flag = this.Check(appMetadata, out list);
			disabledCapabilities = new List<SPCapability>();
			unavailableCapabilities = new List<SPCapability>();
			capabilitiesWithoutUserLicense = new List<SPCapability>();
			capabilitiesWithoutTenantLicense = new List<SPCapability>();
			foreach (SPCapability spcapability in list)
			{
				switch (spcapability.Status)
				{
				case SPCapabilityStatus.Unavailable:
					unavailableCapabilities.Add(spcapability);
					continue;
				case SPCapabilityStatus.Disabled:
					disabledCapabilities.Add(spcapability);
					continue;
				case SPCapabilityStatus.UnlicensedForUser:
					capabilitiesWithoutUserLicense.Add(spcapability);
					continue;
				case SPCapabilityStatus.UnlicensedForTenant:
					capabilitiesWithoutTenantLicense.Add(spcapability);
					continue;
				}
				ULS.SendTraceTag(2368326U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Found an enabled capability in the missing capabilities: {0}", new object[] { spcapability.GetLogMessage() });
			}
			return flag;
		}

		// Token: 0x0601254D RID: 75085 RVA: 0x0070926C File Offset: 0x0070746C
		internal bool Check(SPAppMetadata appMetadata, out List<SPCapability> missingCapabilities, bool shouldLog)
		{
			missingCapabilities = new List<SPCapability>();
			try
			{
				SPAppPrincipalDeploymentType spappPrincipalDeploymentType = SPAppPrincipalDeploymentType.Internal;
				string permissionsXML = appMetadata.PermissionsXML;
				List<Uri> list;
				if (string.IsNullOrWhiteSpace(permissionsXML))
				{
					list = new List<Uri>();
				}
				else
				{
					list = SPAppPermissionProvider.ExtractPermissionScopesAndAppPrincipalType(permissionsXML, out spappPrincipalDeploymentType);
				}
				if (shouldLog)
				{
					ULS.SendTraceTag(2762139U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Checked pre-reqs of app with asset id:'{0}' and principal type:'{1}'", new object[] { appMetadata.AssetId, spappPrincipalDeploymentType });
				}
				string preRequisites = appMetadata.PreRequisites;
				SPAppPrerequisiteCollection spappPrerequisiteCollection;
				if (string.IsNullOrWhiteSpace(preRequisites))
				{
					spappPrerequisiteCollection = new SPAppPrerequisiteCollection();
				}
				else
				{
					spappPrerequisiteCollection = new SPAppPrerequisiteCollection(preRequisites, shouldLog);
				}
				if (appMetadata.Catalog == SPAppMetadataCatalogType.OfficeOnline && (spappPrincipalDeploymentType == SPAppPrincipalDeploymentType.AutoDeployedWebApplication || spappPrincipalDeploymentType == SPAppPrincipalDeploymentType.RemoteWebApplication))
				{
					spappPrerequisiteCollection.Add(new SPAppPrerequisite(WellknownCapabilityID.AzureAccessControlServiceCapabilityID.ToString("B"), null, AppPrerequisiteType.Capability, shouldLog));
					spappPrerequisiteCollection.Add(new SPAppPrerequisite(WellknownCapabilityID.BECWebServiceCapabilityID.ToString("B"), null, AppPrerequisiteType.Capability, shouldLog));
					spappPrerequisiteCollection.Add(new SPAppPrerequisite(WellknownCapabilityID.InternetFacingEndpointCapabilityID.ToString("B"), null, AppPrerequisiteType.Feature, shouldLog));
				}
				if (appMetadata.SupportedLocales != null && appMetadata.SupportedLocales.Count > 0)
				{
					spappPrerequisiteCollection.Add(new SPAppLanguagePrerequisite(null, appMetadata.SupportedLocales));
				}
				SPAppPrerequisitesChecker.AddMissingCapabilities(missingCapabilities, spappPrerequisiteCollection.CheckMissingCapabilities(this.context));
				if (list != null && list.Count > 0)
				{
					SPAppPrerequisitesChecker.AddMissingCapabilities(missingCapabilities, this.CheckPermissionScopeDependencies(list, shouldLog));
				}
				if (missingCapabilities.Count > 0 && shouldLog)
				{
					SPAppPrerequisitesChecker.LogMissingCapabilities(appMetadata, missingCapabilities);
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(2368327U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught a SPException while checking prerequisites for App '{0}' with asset id '{1}': {2}", new object[]
				{
					appMetadata.Title,
					appMetadata.AssetId,
					ex.ToString()
				});
				missingCapabilities.Add(SPCapability.Unknown);
			}
			catch (XmlSchemaValidationException ex2)
			{
				ULS.SendTraceTag(2368328U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught an XmlSchemaValidationException while checking prerequisites for App '{0}' with asset id '{1}': {2}", new object[]
				{
					appMetadata.Title,
					appMetadata.AssetId,
					ex2.ToString()
				});
				missingCapabilities.Add(SPCapability.Unknown);
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(2762140U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught an Exception while checking prerequisites for App '{0}' with asset id '{1}': {2}", new object[]
				{
					appMetadata.Title,
					appMetadata.AssetId,
					ex3.ToString()
				});
				throw;
			}
			return SPAppPrerequisitesChecker.IsPrerequisitesCheckingPassed(missingCapabilities);
		}

		// Token: 0x0601254E RID: 75086 RVA: 0x0070951C File Offset: 0x0070771C
		internal List<SPCapability> CheckPermissionScopeDependencies(List<Uri> permissionScopeList, bool shouldLog)
		{
			List<SPCapability> list = new List<SPCapability>();
			foreach (Uri uri in permissionScopeList)
			{
				List<SPCapability> list2 = null;
				if (this.missingScopeDependencyDictionary.TryGetValue(uri, out list2))
				{
					list.AddRange(list2);
				}
				else
				{
					bool flag = false;
					List<SPCapability> list3 = new List<SPCapability>();
					foreach (SPAppPermissionProvider spappPermissionProvider in this.permissionProviders)
					{
						if (spappPermissionProvider.CanHandle(uri))
						{
							try
							{
								list3.AddRange(spappPermissionProvider.GetMissingDependencies(uri, this.context, shouldLog));
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(2424987U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Caught an exception while on calling SPCapabilityChecker.GetMissingCapabilities(): {0}", new object[] { ex.ToString() });
								throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "Marketplace_PrerequisitesChecking_CapabilityCheckerOrPermissionProviderError", new object[0]), ex);
							}
							flag = true;
						}
					}
					if (flag)
					{
						list.AddRange(list3);
						this.missingScopeDependencyDictionary.Add(uri, list3);
					}
					else
					{
						SPCapability spcapability = new SPUnknownPermissionProviderCapability(uri);
						list.Add(spcapability);
						this.missingScopeDependencyDictionary.Add(uri, new List<SPCapability> { spcapability });
					}
				}
			}
			return list;
		}

		// Token: 0x0601254F RID: 75087 RVA: 0x007096BC File Offset: 0x007078BC
		private static void LogMissingCapabilities(SPAppMetadata appMetadata, List<SPCapability> missingCapabilities)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Prerequisites Checking for App '{0}' failed: \n", new object[] { appMetadata.Title });
			foreach (SPCapability spcapability in missingCapabilities)
			{
				stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}\n", new object[] { spcapability.GetLogMessage() });
			}
			SPUserEngagement.WriteLog("AppLifeCyclePrereqCheckFailure", null);
			ULS.SendTraceTag(2368329U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, stringBuilder.ToString());
		}

		// Token: 0x06012550 RID: 75088 RVA: 0x00709774 File Offset: 0x00707974
		private static bool IsPrerequisitesCheckingPassed(List<SPCapability> missingCapabilities)
		{
			return missingCapabilities.Count == 0;
		}

		// Token: 0x06012551 RID: 75089 RVA: 0x007097B8 File Offset: 0x007079B8
		private static void AddMissingCapabilities(List<SPCapability> missingCapabilities, List<SPCapability> capabilities)
		{
			using (List<SPCapability>.Enumerator enumerator = capabilities.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SPCapability capability = enumerator.Current;
					if (capability.Status != SPCapabilityStatus.Enabled)
					{
						if (capability.Type == SPCapabilityType.Feature)
						{
							SPCapability spcapability = missingCapabilities.Find((SPCapability c) => c.ID == capability.ID && c.Type == capability.Type);
							if (spcapability == null)
							{
								missingCapabilities.Add(capability);
							}
							else if ((spcapability.Version == null && capability.Version != null) || (spcapability.Version != null && capability.Version != null && spcapability.Version < capability.Version))
							{
								missingCapabilities.Remove(spcapability);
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
		}

		// Token: 0x0400C173 RID: 49523
		private Dictionary<Uri, List<SPCapability>> missingScopeDependencyDictionary = new Dictionary<Uri, List<SPCapability>>();

		// Token: 0x0400C174 RID: 49524
		private SPAppPrerequisitesCheckingContext context;

		// Token: 0x0400C175 RID: 49525
		private ReadOnlyCollection<SPAppPermissionProvider> permissionProviders;
	}
}
