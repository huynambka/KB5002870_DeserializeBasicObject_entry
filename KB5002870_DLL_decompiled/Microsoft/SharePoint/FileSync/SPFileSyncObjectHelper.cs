using System;
using System.Collections;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync;

internal static class SPFileSyncObjectHelper
{
	public static SPFile GetSPFile(SPWeb web, string resourceId)
	{
		return GetSPFile(web, SyncUtils.ToGuid(resourceId, "resourceId"));
	}

	public static SPFile GetSPFile(SPWeb web, Guid resourceGuid)
	{
		return GetSPFileSyncObjectWithExceptionHandling(web.GetFile, resourceGuid, delegate(Exception ex)
		{
			throw new SyncResourceNotFoundException("GetSPFile with resourceId:" + resourceGuid, ex);
		});
	}

	public static SPFile GetSPFile(SPWeb web, string parentFolderId, SPResourcePath filename)
	{
		SPFolder parentFolder = GetParentFolder(web, SyncUtils.ToGuid(parentFolderId, "parentFolderId"));
		return GetSPFileSyncObjectWithExceptionHandling(web.GetFile, SPResourcePath.Concat(parentFolder.ServerRelativePath, SPResourcePath.DirectorySeparator, filename), delegate(Exception ex)
		{
			throw new SyncResourceNotFoundException(string.Format(CultureInfo.InvariantCulture, "GetSPFile with parentFolderId:{0};filename:{1}", new object[2] { parentFolderId, filename }), ex);
		});
	}

	public static SPFolder GetSPFolder(SPWeb web, string resourceId)
	{
		return GetSPFolder(web, SyncUtils.ToGuid(resourceId, "resourceId"));
	}

	public static SPFolder GetSPFolder(SPWeb web, Guid resourceGuid)
	{
		return GetSPFileSyncObjectWithExceptionHandling(web.GetFolder, resourceGuid, delegate(Exception ex)
		{
			throw new SyncResourceNotFoundException("GetSPFolder with resourceId:" + resourceGuid, ex);
		});
	}

	public static SPFolder GetParentFolder(SPWeb web, Guid parentUniqueId)
	{
		return GetSPFileSyncObjectWithExceptionHandling(web.GetFolder, parentUniqueId, delegate(Exception ex)
		{
			throw new SyncParentResourceNotFoundException("GetParentFolder with parentUniqueId:" + parentUniqueId, ex);
		});
	}

	private static T GetSPFileSyncObjectWithExceptionHandling<T, ArgT>(Func<ArgT, T> func, ArgT argument, Action<Exception> errorHandler) where T : class, ISPFileSyncObject
	{
		T val = null;
		Exception ex = null;
		try
		{
			val = func(argument);
		}
		catch (SPException ex2)
		{
			ex = ex2;
		}
		catch (ArgumentException ex3)
		{
			ex = ex3;
		}
		catch (FileNotFoundException ex4)
		{
			ex = ex4;
		}
		if (val == null || !val.Exists)
		{
			ULS.SendTraceTag(5898891u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPFileSyncObjectHelper.GetSPFileSyncObjectWithExceptionHandling: Exception: {0}", ex);
			errorHandler(ex);
		}
		return val;
	}

	public static ISPFileSyncObject GetSPFileSyncObjectFromSyncChangeForUpdate(SPWeb web, SyncChange changeRecord)
	{
		ISPFileSyncObject iSPFileSyncObject = null;
		if (changeRecord.ItemType == SyncItemType.Document)
		{
			return GetSPFile(web, changeRecord.ResourceID);
		}
		if (changeRecord.ItemType == SyncItemType.Folder)
		{
			return GetSPFolder(web, changeRecord.ResourceID);
		}
		ULS.SendTraceTag(5898893u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPFileSyncObjectHelper.GetSPFileSyncObjectFromSyncChange: Invalid ItemType: [{0}]", changeRecord.ItemType);
		throw new SyncInvalidResourceTypeException("Crud: Invalid item type.");
	}

	public static SPFile GetSPFile(SPWeb web, SyncChange clientChange)
	{
		if (clientChange.WriteMode == WriteMode.Create && string.IsNullOrEmpty(clientChange.ResourceID))
		{
			if (!string.IsNullOrEmpty(clientChange.ParentResourceID) && !string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(clientChange.RelationshipName)))
			{
				return GetSPFile(web, clientChange.ParentResourceID, clientChange.RelationshipName);
			}
			throw new SyncBadRequestException();
		}
		return GetSPFile(web, clientChange.ResourceID);
	}

	public static SPFile GetSPFile(SPWeb web, BitsUploadInfo uploadInfo)
	{
		SPFile sPFile = null;
		if (uploadInfo.IsNewFile)
		{
			return GetSPFile(web, uploadInfo.ParentFolderId, uploadInfo.Filename);
		}
		return GetSPFile(web, uploadInfo.FileId);
	}

	internal static SPFolder CreateSPFolder(SyncRequestContext syncRequestContext, SPWeb web, string parentResourceId, SPResourcePath relationshipName, Guid originatorId, out string newETag)
	{
		return (SPFolder)CreateSPFileOrFolder(syncRequestContext, web, SPFileSystemObjectType.Folder, parentResourceId, relationshipName, originatorId, out newETag);
	}

	internal static SPFile CreateSPFile(SyncRequestContext syncRequestContext, SPWeb web, string parentResourceId, SPResourcePath relationshipName, out string newETag)
	{
		return (SPFile)CreateSPFileOrFolder(syncRequestContext, web, SPFileSystemObjectType.File, parentResourceId, relationshipName, Guid.Empty, out newETag);
	}

	private static object CreateSPFileOrFolder(SyncRequestContext syncRequestContext, SPWeb web, SPFileSystemObjectType FileSystemObjectType, string parentResourceId, SPResourcePath relationshipName, Guid originatorId, out string newETag)
	{
		if (!Guid.TryParse(parentResourceId, out var result))
		{
			throw new SyncArgumentOutOfRangeException("parentResourceId");
		}
		SPFolder parentFolder = GetParentFolder(web, result);
		try
		{
			switch (FileSystemObjectType)
			{
			case SPFileSystemObjectType.File:
			{
				object o = null;
				Hashtable hashtable = new Hashtable();
				hashtable["vti_bitsstubfile"] = true;
				SPUtility.UpdateArrayFromHashtable(ref o, hashtable);
				SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
				sPFileCollectionAddParameters.CheckRequiredFields = true;
				sPFileCollectionAddParameters.Overwrite = false;
				sPFileCollectionAddParameters.PropertiesArray = o;
				SPFileCollectionAddParameters sPFileCollectionAddParameters2 = sPFileCollectionAddParameters;
				byte[] buffer = new byte[0];
				using MemoryStream file = new MemoryStream(buffer);
				SPFile result2 = parentFolder.Files.Add(relationshipName, file, sPFileCollectionAddParameters2);
				newETag = sPFileCollectionAddParameters2.OutETag;
				return result2;
			}
			case SPFileSystemObjectType.Folder:
				if (string.Equals(SPResourcePath.GetDecodedUrlOrDefault(relationshipName), "RootFolder", StringComparison.OrdinalIgnoreCase) && (parentFolder.ParentFolder == null || parentFolder.UniqueId == parentFolder.ParentFolder.UniqueId))
				{
					throw new SyncResourceAlreadyExistsException();
				}
				return parentFolder.SubFolders.AddInternalCore(relationshipName, 0, overwrite: false, originatorId, out newETag);
			default:
				ULS.SendTraceTag(4317469u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CreateSPFileOrFolder - Requested resource is not of the expected type 'File | Folder' ({0}) FSObjType={1}", relationshipName, (int)FileSystemObjectType);
				throw new SyncInvalidResourceTypeException("Resource type of RelationshipName must be a File or Folder");
			}
		}
		catch (SPException ex)
		{
			if (ex.ErrorCode == -2130575257)
			{
				ULS.SendTraceTag(4485199u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CreateSPFileOrFolder - SPException ErrorCode=[{0}], FSObjType=[{1}]", ex.ErrorCode, (int)FileSystemObjectType);
				SyncResourceAlreadyExistsException ex2 = new SyncResourceAlreadyExistsException();
				ex2.ItemExistsStatus = SyncUtils.GetItemExistsStatus(syncRequestContext, web, parentResourceId, relationshipName);
				throw ex2;
			}
			ULS.SendTraceTag(6054356u, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CreateSPFileOrFolder - SPException ErrorCode=[{0}], FSObjType=[{1}]", ex.ErrorCode, (int)FileSystemObjectType);
			throw;
		}
	}
}
