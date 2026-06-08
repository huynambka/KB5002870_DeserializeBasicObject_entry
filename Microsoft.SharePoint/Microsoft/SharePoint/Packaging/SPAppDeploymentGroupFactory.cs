using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D82 RID: 7554
	internal static class SPAppDeploymentGroupFactory
	{
		// Token: 0x06012A75 RID: 76405 RVA: 0x00724CE0 File Offset: 0x00722EE0
		internal static SPGraph<SPAppDeploymentGroup> Create(IEnumerable<SPAppPart> appParts, SPAppManifest appManifest)
		{
			if (appParts == null)
			{
				throw new ArgumentNullException("appParts");
			}
			SPGraph<SPAppDeploymentGroup> spgraph2;
			using (new SPMonitoredScope("Creating an App Deployment Group"))
			{
				List<SPAppDeploymentGroup> list = new List<SPAppDeploymentGroup>(4);
				List<SPAppPart> list2 = new List<SPAppPart>(4);
				SPAppDeploymentGroup spappDeploymentGroup = null;
				SPAppDeploymentGroup spappDeploymentGroup2 = null;
				foreach (SPAppPart spappPart in appParts)
				{
					string manifestRelationshipType;
					switch (manifestRelationshipType = spappPart.ManifestRelationshipType)
					{
					case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature":
						list2.Add(spappPart);
						continue;
					case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac":
					{
						SPDatabaseDeploymentGroup spdatabaseDeploymentGroup = new SPDatabaseDeploymentGroup(new List<SPAppPart>(1) { spappPart });
						spdatabaseDeploymentGroup.SetTaskState(appManifest.PackageType);
						list.Add(spdatabaseDeploymentGroup);
						continue;
					}
					case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp":
						spappDeploymentGroup = new SPUserCodeSolutionDeploymentGroup(new List<SPAppPart>(1) { spappPart });
						list.Add(spappDeploymentGroup);
						continue;
					case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-oemanifest":
					{
						SPOfficeExtensionDeploymentGroup spofficeExtensionDeploymentGroup = new SPOfficeExtensionDeploymentGroup(new List<SPAppPart>(1) { spappPart });
						spappPart.DeploymentGroup = spofficeExtensionDeploymentGroup;
						list.Add(spofficeExtensionDeploymentGroup);
						continue;
					}
					case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy":
					{
						SPRemoteWebSiteDeploymentGroup spremoteWebSiteDeploymentGroup = new SPRemoteWebSiteDeploymentGroup(new List<SPAppPart>(1) { spappPart });
						spremoteWebSiteDeploymentGroup.SetTaskState(appManifest.Version, appManifest.IsAutoDeployedPrincipal);
						list.Add(spremoteWebSiteDeploymentGroup);
						continue;
					}
					case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon":
					{
						SPIconDeploymentGroup spiconDeploymentGroup = new SPIconDeploymentGroup(new List<SPAppPart>(1) { spappPart });
						list.Add(spiconDeploymentGroup);
						continue;
					}
					case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig":
					{
						SPSearchConfigDeploymentGroup spsearchConfigDeploymentGroup = new SPSearchConfigDeploymentGroup(new List<SPAppPart>(1) { spappPart });
						list.Add(spsearchConfigDeploymentGroup);
						continue;
					}
					case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-workflow":
						spappDeploymentGroup2 = WorkflowDeploymentGroupFactory.Create(new List<SPAppPart>(1) { spappPart });
						list.Add(spappDeploymentGroup2);
						continue;
					}
					ULS.SendTraceTag(140631U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppDeploymentGroupFactory - Unknown apppart manifest relationship - URI: {0}, Relationship: {1}", new object[] { spappPart.PathUri, spappPart.ManifestRelationshipType });
				}
				if (list2.Count > 0)
				{
					SPTargetWebDeploymentGroup sptargetWebDeploymentGroup = new SPTargetWebDeploymentGroup(list2);
					if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
					{
						sptargetWebDeploymentGroup.IsClientSideSolution = appManifest.IsClientSideSolution;
					}
					list.Add(sptargetWebDeploymentGroup);
				}
				if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					if (appManifest.StartPageUrl != null)
					{
						SPQuickLaunchDeploymentGroup spquickLaunchDeploymentGroup = new SPQuickLaunchDeploymentGroup();
						list.Add(spquickLaunchDeploymentGroup);
					}
				}
				else
				{
					list.AddRange(SPAppDeploymentGroupFactory.GetUniversalDeploymentGroups());
				}
				List<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> list3 = new List<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>>();
				if (spappDeploymentGroup2 != null)
				{
					if (spappDeploymentGroup == null)
					{
						ULS.SendTraceTag(2924742U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "there was no user code solution part");
						throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoWorkflowsWithoutWeb", new object[0]));
					}
					list3.Add(new Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>(spappDeploymentGroup2, spappDeploymentGroup));
				}
				SPGraph<SPAppDeploymentGroup> spgraph = new SPGraph<SPAppDeploymentGroup>(list, list3);
				spgraph2 = spgraph;
			}
			return spgraph2;
		}

		// Token: 0x06012A76 RID: 76406 RVA: 0x0072507C File Offset: 0x0072327C
		private static IEnumerable<SPAppDeploymentGroup> GetUniversalDeploymentGroups()
		{
			List<SPAppDeploymentGroup> list = new List<SPAppDeploymentGroup>(1);
			SPQuickLaunchDeploymentGroup spquickLaunchDeploymentGroup = new SPQuickLaunchDeploymentGroup();
			list.Add(spquickLaunchDeploymentGroup);
			return list;
		}
	}
}
