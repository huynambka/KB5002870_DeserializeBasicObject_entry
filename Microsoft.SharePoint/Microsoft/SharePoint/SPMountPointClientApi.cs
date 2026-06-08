using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001D21 RID: 7457
	[ClientCallableType(Name = "MountPoint", ServerTypeId = "{0489CFAD-CCD4-422D-9014-BE0F150E4389}")]
	internal static class SPMountPointClientApi
	{
		// Token: 0x06012705 RID: 75525 RVA: 0x007142FE File Offset: 0x007124FE
		[ClientCallableMethod]
		internal static void CreateMountPoint(SPFolder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
			{
				throw new SPExperimentalFeatureException();
			}
			if (folder == null)
			{
				SPMountPointClientApi.CreateMountPointInOneDrive(name, targetSiteId, targetWebId, targetUniqueId);
				return;
			}
			SPMountPointClientApi.CreateMountPointInFolder(folder, name, targetSiteId, targetWebId, targetUniqueId);
		}

		// Token: 0x06012706 RID: 75526 RVA: 0x00714338 File Offset: 0x00712538
		private static void CreateMountPointInFolder(SPFolder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMountPointClientApi.CreateMountPointInFolder", TaggingUtilities.ReserveTag(5910556U), TaggingUtilities.ReserveTag(5910557U), TaggingUtilities.ReserveTag(5910558U), SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(6137376U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Creating mount point in Folder.");
				try
				{
					SPMountPointManager.CreateMountPoint(folder, name, targetSiteId, targetWebId, targetUniqueId);
					spreliabilityMonitor.Success(null);
				}
				catch (ArgumentNullException ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5895967U), ex, null);
					throw;
				}
				catch (InvalidOperationException ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5895968U), ex2, null);
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
		}

		// Token: 0x06012707 RID: 75527 RVA: 0x00714410 File Offset: 0x00712610
		private static void CreateMountPointInOneDrive(string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("SPMountPointClientApi.CreateMountPointInOneDrive", TaggingUtilities.ReserveTag(5910559U), TaggingUtilities.ReserveTag(5910560U), TaggingUtilities.ReserveTag(5910561U), SPLogType.Engagement, null))
			{
				ULS.SendTraceTag(6137377U, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Creating mount point in OneDrive.");
				try
				{
					SPList mySiteDocumentLibrary = MySiteUtility.GetMySiteDocumentLibrary();
					if (mySiteDocumentLibrary == null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5895970U), "OneDrive document library doesn't exist. The current user's MySite may not be provisioned yet.", null);
						throw new InvalidOperationException("Can not find OneDrive document library");
					}
					SPFolder rootFolder = mySiteDocumentLibrary.RootFolder;
					if (rootFolder == null)
					{
						spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5895969U), "OneDrive document library root folder is null", null);
						throw new InvalidOperationException("Can not find OneDrive document library root folder");
					}
					SPMountPointManager.CreateMountPoint(rootFolder, name, targetSiteId, targetWebId, targetUniqueId);
					spreliabilityMonitor.Success(null);
				}
				catch (ArgumentNullException ex)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5895971U), ex, null);
					throw;
				}
				catch (InvalidOperationException ex2)
				{
					spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6137549U), ex2, null);
					throw;
				}
				catch (Exception ex3)
				{
					spreliabilityMonitor.UnexpectedFailure(ex3, null);
					throw;
				}
			}
		}

		// Token: 0x06012708 RID: 75528 RVA: 0x00714544 File Offset: 0x00712744
		[ClientCallableMethod]
		internal static SPMountedFolderInfo GetMountedFolderInfo(Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
			{
				throw new SPExperimentalFeatureException();
			}
			SPMountedFolderInfo spmountedFolderInfo;
			if (SPMountPointManager.TryGetMountedFolderInfo(targetSiteId, targetWebId, targetUniqueId, out spmountedFolderInfo))
			{
				return spmountedFolderInfo;
			}
			return null;
		}

		// Token: 0x06012709 RID: 75529 RVA: 0x0071457E File Offset: 0x0071277E
		[ClientCallableMethod(RESTfulExtensionMethod = true, OperationType = OperationType.Read)]
		internal static IEnumerable<string> GetMountedFolderUrls(SPList list)
		{
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
			{
				return SPMountPointManager.GetMountedFolderUrls(list);
			}
			throw new SPExperimentalFeatureException();
		}
	}
}
