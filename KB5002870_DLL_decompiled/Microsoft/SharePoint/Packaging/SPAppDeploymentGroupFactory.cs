using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal static class SPAppDeploymentGroupFactory
{
	internal static SPGraph<SPAppDeploymentGroup> Create(IEnumerable<SPAppPart> appParts, SPAppManifest appManifest)
	{
		if (appParts == null)
		{
			throw new ArgumentNullException("appParts");
		}
		using (new SPMonitoredScope("Creating an App Deployment Group"))
		{
			List<SPAppDeploymentGroup> list = new List<SPAppDeploymentGroup>(4);
			List<SPAppPart> list2 = new List<SPAppPart>(4);
			SPAppDeploymentGroup sPAppDeploymentGroup = null;
			SPAppDeploymentGroup sPAppDeploymentGroup2 = null;
			foreach (SPAppPart appPart in appParts)
			{
				switch (appPart.ManifestRelationshipType)
				{
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature":
					list2.Add(appPart);
					break;
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac":
				{
					List<SPAppPart> list9 = new List<SPAppPart>(1);
					list9.Add(appPart);
					SPDatabaseDeploymentGroup sPDatabaseDeploymentGroup = new SPDatabaseDeploymentGroup(list9);
					sPDatabaseDeploymentGroup.SetTaskState(appManifest.PackageType);
					list.Add(sPDatabaseDeploymentGroup);
					break;
				}
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp":
				{
					List<SPAppPart> list8 = new List<SPAppPart>(1);
					list8.Add(appPart);
					sPAppDeploymentGroup = new SPUserCodeSolutionDeploymentGroup(list8);
					list.Add(sPAppDeploymentGroup);
					break;
				}
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-oemanifest":
				{
					List<SPAppPart> list7 = new List<SPAppPart>(1);
					list7.Add(appPart);
					SPOfficeExtensionDeploymentGroup item3 = (SPOfficeExtensionDeploymentGroup)(appPart.DeploymentGroup = new SPOfficeExtensionDeploymentGroup(list7));
					list.Add(item3);
					break;
				}
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy":
				{
					List<SPAppPart> list6 = new List<SPAppPart>(1);
					list6.Add(appPart);
					SPRemoteWebSiteDeploymentGroup sPRemoteWebSiteDeploymentGroup = new SPRemoteWebSiteDeploymentGroup(list6);
					sPRemoteWebSiteDeploymentGroup.SetTaskState(appManifest.Version, appManifest.IsAutoDeployedPrincipal);
					list.Add(sPRemoteWebSiteDeploymentGroup);
					break;
				}
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon":
				{
					List<SPAppPart> list5 = new List<SPAppPart>(1);
					list5.Add(appPart);
					SPIconDeploymentGroup item2 = new SPIconDeploymentGroup(list5);
					list.Add(item2);
					break;
				}
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig":
				{
					List<SPAppPart> list4 = new List<SPAppPart>(1);
					list4.Add(appPart);
					SPSearchConfigDeploymentGroup item = new SPSearchConfigDeploymentGroup(list4);
					list.Add(item);
					break;
				}
				case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-workflow":
				{
					List<SPAppPart> list3 = new List<SPAppPart>(1);
					list3.Add(appPart);
					sPAppDeploymentGroup2 = WorkflowDeploymentGroupFactory.Create(list3);
					list.Add(sPAppDeploymentGroup2);
					break;
				}
				default:
					ULS.SendTraceTag(140631u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "SPAppDeploymentGroupFactory - Unknown apppart manifest relationship - URI: {0}, Relationship: {1}", appPart.PathUri, appPart.ManifestRelationshipType);
					break;
				}
			}
			if (list2.Count > 0)
			{
				SPTargetWebDeploymentGroup sPTargetWebDeploymentGroup = new SPTargetWebDeploymentGroup(list2);
				if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					sPTargetWebDeploymentGroup.IsClientSideSolution = appManifest.IsClientSideSolution;
				}
				list.Add(sPTargetWebDeploymentGroup);
			}
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				if (appManifest.StartPageUrl != null)
				{
					SPQuickLaunchDeploymentGroup item4 = new SPQuickLaunchDeploymentGroup();
					list.Add(item4);
				}
			}
			else
			{
				list.AddRange(GetUniversalDeploymentGroups());
			}
			List<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>> list10 = new List<Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>>();
			if (sPAppDeploymentGroup2 != null)
			{
				if (sPAppDeploymentGroup == null)
				{
					ULS.SendTraceTag(2924742u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "there was no user code solution part");
					throw new InvalidOperationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppLifecycleOM_NoWorkflowsWithoutWeb"));
				}
				list10.Add(new Tuple<SPAppDeploymentGroup, SPAppDeploymentGroup>(sPAppDeploymentGroup2, sPAppDeploymentGroup));
			}
			return new SPGraph<SPAppDeploymentGroup>(list, list10);
		}
	}

	private static IEnumerable<SPAppDeploymentGroup> GetUniversalDeploymentGroups()
	{
		List<SPAppDeploymentGroup> list = new List<SPAppDeploymentGroup>(1);
		SPQuickLaunchDeploymentGroup item = new SPQuickLaunchDeploymentGroup();
		list.Add(item);
		return list;
	}
}
