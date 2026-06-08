using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Packaging;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging;

internal static class SPAppPartFactory
{
	internal static SPAppPart Create(Package package, PackageRelationship relationship, string extractDir, bool extract)
	{
		if (package == null)
		{
			throw new ArgumentNullException("package");
		}
		if (relationship == null)
		{
			throw new ArgumentNullException("relationship");
		}
		if (string.IsNullOrEmpty(extractDir))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "extractDir"));
		}
		ULS.SendTraceTag(1832285558u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Create SPAppPart : attempting to create an app part that has the realationship: {0}.", relationship.RelationshipType);
		using (new SPMonitoredScope("Creating an App Part"))
		{
			SPAppPart sPAppPart = null;
			if (relationship.TargetMode != TargetMode.Internal)
			{
				ULS.SendTraceTag(1053076u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Packaging: Create SPAppPart: the relationship '{0}' with Source '{1}' and Target '{2}' has a TargetMode '{3}'. Skipping this relationship.", relationship.RelationshipType, relationship.SourceUri, relationship.TargetUri, relationship.TargetMode);
				return null;
			}
			switch (relationship.RelationshipType)
			{
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-oemanifest":
			{
				PackagePart part9 = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateSPOfficeExtensionAppPart(part9);
				break;
			}
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac":
			{
				PackagePart part8 = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateSPDatabaseAppPart(part8);
				break;
			}
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp":
			{
				PackagePart part7 = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateSPUserCodeSolutionAppPart(part7, extractDir);
				break;
			}
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature":
			{
				PackagePart part6 = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateSPFeatureAppPart(part6);
				break;
			}
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy":
			{
				PackagePart part5 = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateSPRemoteWebSiteAppPart(part5);
				break;
			}
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon":
			{
				PackagePart part4 = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateSPIconAppPart(part4);
				break;
			}
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig":
			{
				PackagePart part3 = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateSPSearchConfigAppPart(part3);
				break;
			}
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-workflow":
			{
				PackagePart part2 = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateSPWorkflowAppPart(part2, package);
				break;
			}
			case "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-clientsideasset":
			{
				PackagePart part = package.GetPart(relationship.TargetUri);
				sPAppPart = CreateClientSideAssetAppPart(part);
				break;
			}
			default:
				ULS.SendTraceTag(1832285559u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "App Packaging: Create SPAppPart : the app part relationship: {0} is not recognized, skipping.", relationship.RelationshipType);
				return null;
			}
			if (sPAppPart != null)
			{
				if (extract)
				{
					sPAppPart.Extract(extractDir);
				}
				using (new SPMonitoredScope("Validating an App Part"))
				{
					sPAppPart.Validate();
				}
			}
			return sPAppPart;
		}
	}

	internal static List<SPAppPart> CreateAppParts(Package opcPackage, SPAppManifest appManifest, PackagePart appManifestPackagePart, string extractDirectory, bool extract)
	{
		if (opcPackage == null)
		{
			throw new ArgumentNullException("opcPackage");
		}
		if (appManifest == null)
		{
			throw new ArgumentNullException("appManifest");
		}
		PackageRelationshipCollection relationships = appManifestPackagePart.GetRelationships();
		List<SPAppPart> list = new List<SPAppPart>(4);
		foreach (PackageRelationship item in relationships)
		{
			SPAppPart sPAppPart = Create(opcPackage, item, extractDirectory, extract);
			if (sPAppPart != null)
			{
				list.Add(sPAppPart);
			}
		}
		return list;
	}

	private static SPAppPart CreateSPFeatureAppPart(PackagePart part)
	{
		return new SPFeatureAppPart(part);
	}

	private static SPUserCodeSolutionAppPart CreateSPUserCodeSolutionAppPart(PackagePart userCodeSolutionPart, string extractDir)
	{
		SPUserCodeSolutionAppPart sPUserCodeSolutionAppPart = new SPUserCodeSolutionAppPart(userCodeSolutionPart);
		sPUserCodeSolutionAppPart.Load(extractDir);
		return sPUserCodeSolutionAppPart;
	}

	private static SPDatabaseAppPart CreateSPDatabaseAppPart(PackagePart databasePart)
	{
		return new SPDatabaseAppPart(databasePart);
	}

	private static SPOfficeExtensionAppPart CreateSPOfficeExtensionAppPart(PackagePart officeExtensionPart)
	{
		return new SPOfficeExtensionAppPart(officeExtensionPart);
	}

	private static SPAppPart CreateSPRemoteWebSiteAppPart(PackagePart webDeployPart)
	{
		return new SPRemoteWebSiteAppPart(webDeployPart);
	}

	private static SPAppPart CreateSPIconAppPart(PackagePart iconPart)
	{
		return new SPIconAppPart(iconPart);
	}

	private static SPAppPart CreateSPSearchConfigAppPart(PackagePart searchPart)
	{
		return new SPSearchConfigAppPart(searchPart);
	}

	private static SPAppPart CreateSPWorkflowAppPart(PackagePart workflowPart, Package package)
	{
		return WorkflowAppPartFactory.Create(workflowPart, package);
	}

	private static SPAppPart CreateClientSideAssetAppPart(PackagePart clientSideAssetAppPart)
	{
		return new SPClientSideAssetAppPart(clientSideAssetAppPart);
	}
}
