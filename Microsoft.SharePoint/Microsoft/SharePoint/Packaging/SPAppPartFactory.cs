using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO.Packaging;
using Microsoft.SharePoint.Administration.AppDeployment;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D8D RID: 7565
	internal static class SPAppPartFactory
	{
		// Token: 0x06012ADE RID: 76510 RVA: 0x00726AB8 File Offset: 0x00724CB8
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
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "extractDir" }));
			}
			ULS.SendTraceTag(1832285558U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Create SPAppPart : attempting to create an app part that has the realationship: {0}.", new object[] { relationship.RelationshipType });
			SPAppPart spappPart2;
			using (new SPMonitoredScope("Creating an App Part"))
			{
				SPAppPart spappPart = null;
				if (relationship.TargetMode != TargetMode.Internal)
				{
					ULS.SendTraceTag(1053076U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "App Packaging: Create SPAppPart: the relationship '{0}' with Source '{1}' and Target '{2}' has a TargetMode '{3}'. Skipping this relationship.", new object[] { relationship.RelationshipType, relationship.SourceUri, relationship.TargetUri, relationship.TargetMode });
					spappPart2 = null;
				}
				else
				{
					string relationshipType;
					if ((relationshipType = relationship.RelationshipType) != null)
					{
						if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6012566-1 == null)
						{
							<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6012566-1 = new Dictionary<string, int>(9)
							{
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-oemanifest", 0 },
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac", 1 },
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-wsp", 2 },
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature", 3 },
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy", 4 },
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-icon", 5 },
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-searchconfig", 6 },
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-workflow", 7 },
								{ "http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-clientsideasset", 8 }
							};
						}
						int num;
						if (<PrivateImplementationDetails>{9F70301D-3870-4DC8-9087-EB73B3C71230}.$$method0x6012566-1.TryGetValue(relationshipType, out num))
						{
							switch (num)
							{
							case 0:
							{
								PackagePart part = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateSPOfficeExtensionAppPart(part);
								break;
							}
							case 1:
							{
								PackagePart part2 = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateSPDatabaseAppPart(part2);
								break;
							}
							case 2:
							{
								PackagePart part3 = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateSPUserCodeSolutionAppPart(part3, extractDir);
								break;
							}
							case 3:
							{
								PackagePart part4 = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateSPFeatureAppPart(part4);
								break;
							}
							case 4:
							{
								PackagePart part5 = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateSPRemoteWebSiteAppPart(part5);
								break;
							}
							case 5:
							{
								PackagePart part6 = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateSPIconAppPart(part6);
								break;
							}
							case 6:
							{
								PackagePart part7 = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateSPSearchConfigAppPart(part7);
								break;
							}
							case 7:
							{
								PackagePart part8 = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateSPWorkflowAppPart(part8, package);
								break;
							}
							case 8:
							{
								PackagePart part9 = package.GetPart(relationship.TargetUri);
								spappPart = SPAppPartFactory.CreateClientSideAssetAppPart(part9);
								break;
							}
							default:
								goto IL_029A;
							}
							if (spappPart != null)
							{
								if (extract)
								{
									spappPart.Extract(extractDir);
								}
								using (new SPMonitoredScope("Validating an App Part"))
								{
									spappPart.Validate();
								}
							}
							return spappPart;
						}
					}
					IL_029A:
					ULS.SendTraceTag(1832285559U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "App Packaging: Create SPAppPart : the app part relationship: {0} is not recognized, skipping.", new object[] { relationship.RelationshipType });
					spappPart2 = null;
				}
			}
			return spappPart2;
		}

		// Token: 0x06012ADF RID: 76511 RVA: 0x00726E04 File Offset: 0x00725004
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
			foreach (PackageRelationship packageRelationship in relationships)
			{
				SPAppPart spappPart = SPAppPartFactory.Create(opcPackage, packageRelationship, extractDirectory, extract);
				if (spappPart != null)
				{
					list.Add(spappPart);
				}
			}
			return list;
		}

		// Token: 0x06012AE0 RID: 76512 RVA: 0x00726E8C File Offset: 0x0072508C
		private static SPAppPart CreateSPFeatureAppPart(PackagePart part)
		{
			return new SPFeatureAppPart(part);
		}

		// Token: 0x06012AE1 RID: 76513 RVA: 0x00726EA4 File Offset: 0x007250A4
		private static SPUserCodeSolutionAppPart CreateSPUserCodeSolutionAppPart(PackagePart userCodeSolutionPart, string extractDir)
		{
			SPUserCodeSolutionAppPart spuserCodeSolutionAppPart = new SPUserCodeSolutionAppPart(userCodeSolutionPart);
			spuserCodeSolutionAppPart.Load(extractDir);
			return spuserCodeSolutionAppPart;
		}

		// Token: 0x06012AE2 RID: 76514 RVA: 0x00726EC0 File Offset: 0x007250C0
		private static SPDatabaseAppPart CreateSPDatabaseAppPart(PackagePart databasePart)
		{
			return new SPDatabaseAppPart(databasePart);
		}

		// Token: 0x06012AE3 RID: 76515 RVA: 0x00726ED8 File Offset: 0x007250D8
		private static SPOfficeExtensionAppPart CreateSPOfficeExtensionAppPart(PackagePart officeExtensionPart)
		{
			return new SPOfficeExtensionAppPart(officeExtensionPart);
		}

		// Token: 0x06012AE4 RID: 76516 RVA: 0x00726EF0 File Offset: 0x007250F0
		private static SPAppPart CreateSPRemoteWebSiteAppPart(PackagePart webDeployPart)
		{
			return new SPRemoteWebSiteAppPart(webDeployPart);
		}

		// Token: 0x06012AE5 RID: 76517 RVA: 0x00726F08 File Offset: 0x00725108
		private static SPAppPart CreateSPIconAppPart(PackagePart iconPart)
		{
			return new SPIconAppPart(iconPart);
		}

		// Token: 0x06012AE6 RID: 76518 RVA: 0x00726F20 File Offset: 0x00725120
		private static SPAppPart CreateSPSearchConfigAppPart(PackagePart searchPart)
		{
			return new SPSearchConfigAppPart(searchPart);
		}

		// Token: 0x06012AE7 RID: 76519 RVA: 0x00726F35 File Offset: 0x00725135
		private static SPAppPart CreateSPWorkflowAppPart(PackagePart workflowPart, Package package)
		{
			return WorkflowAppPartFactory.Create(workflowPart, package);
		}

		// Token: 0x06012AE8 RID: 76520 RVA: 0x00726F3E File Offset: 0x0072513E
		private static SPAppPart CreateClientSideAssetAppPart(PackagePart clientSideAssetAppPart)
		{
			return new SPClientSideAssetAppPart(clientSideAssetAppPart);
		}
	}
}
