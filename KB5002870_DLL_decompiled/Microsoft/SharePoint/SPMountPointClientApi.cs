using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

[ClientCallableType(Name = "MountPoint", ServerTypeId = "{0489CFAD-CCD4-422D-9014-BE0F150E4389}")]
internal static class SPMountPointClientApi
{
	[ClientCallableMethod]
	internal static void CreateMountPoint(SPFolder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
		{
			if (folder == null)
			{
				CreateMountPointInOneDrive(name, targetSiteId, targetWebId, targetUniqueId);
			}
			else
			{
				CreateMountPointInFolder(folder, name, targetSiteId, targetWebId, targetUniqueId);
			}
			return;
		}
		throw new SPExperimentalFeatureException();
	}

	private static void CreateMountPointInFolder(SPFolder folder, string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMountPointClientApi.CreateMountPointInFolder", TaggingUtilities.ReserveTag(5910556u), TaggingUtilities.ReserveTag(5910557u), TaggingUtilities.ReserveTag(5910558u));
		ULS.SendTraceTag(6137376u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Creating mount point in Folder.");
		try
		{
			SPMountPointManager.CreateMountPoint(folder, name, targetSiteId, targetWebId, targetUniqueId);
			sPReliabilityMonitor.Success();
		}
		catch (ArgumentNullException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5895967u), ex);
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5895968u), ex2);
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3);
			throw;
		}
	}

	private static void CreateMountPointInOneDrive(string name, Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("SPMountPointClientApi.CreateMountPointInOneDrive", TaggingUtilities.ReserveTag(5910559u), TaggingUtilities.ReserveTag(5910560u), TaggingUtilities.ReserveTag(5910561u));
		ULS.SendTraceTag(6137377u, ULSCat.msoulscat_WSS_MountPoint, ULSTraceLevel.Medium, "Creating mount point in OneDrive.");
		try
		{
			SPList mySiteDocumentLibrary = MySiteUtility.GetMySiteDocumentLibrary();
			if (mySiteDocumentLibrary != null)
			{
				SPFolder rootFolder = mySiteDocumentLibrary.RootFolder;
				if (rootFolder != null)
				{
					SPMountPointManager.CreateMountPoint(rootFolder, name, targetSiteId, targetWebId, targetUniqueId);
					sPReliabilityMonitor.Success();
					return;
				}
				sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5895969u), "OneDrive document library root folder is null");
				throw new InvalidOperationException("Can not find OneDrive document library root folder");
			}
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5895970u), "OneDrive document library doesn't exist. The current user's MySite may not be provisioned yet.");
			throw new InvalidOperationException("Can not find OneDrive document library");
		}
		catch (ArgumentNullException ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5895971u), ex);
			throw;
		}
		catch (InvalidOperationException ex2)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6137549u), ex2);
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(ex3);
			throw;
		}
	}

	[ClientCallableMethod]
	internal static SPMountedFolderInfo GetMountedFolderInfo(Guid targetSiteId, Guid targetWebId, Guid targetUniqueId)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.AddToOneDrive))
		{
			if (SPMountPointManager.TryGetMountedFolderInfo(targetSiteId, targetWebId, targetUniqueId, out var mountedFolderInfo))
			{
				return mountedFolderInfo;
			}
			return null;
		}
		throw new SPExperimentalFeatureException();
	}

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
