using System;
using System.Collections;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.FileSync
{
	// Token: 0x020033A0 RID: 13216
	internal static class SPFileSyncObjectHelper
	{
		// Token: 0x0601EF37 RID: 126775 RVA: 0x00AAB557 File Offset: 0x00AA9757
		public static SPFile GetSPFile(SPWeb web, string resourceId)
		{
			return SPFileSyncObjectHelper.GetSPFile(web, SyncUtils.ToGuid(resourceId, "resourceId"));
		}

		// Token: 0x0601EF38 RID: 126776 RVA: 0x00AAB590 File Offset: 0x00AA9790
		public static SPFile GetSPFile(SPWeb web, Guid resourceGuid)
		{
			return SPFileSyncObjectHelper.GetSPFileSyncObjectWithExceptionHandling<SPFile, Guid>(new Func<Guid, SPFile>(web.GetFile), resourceGuid, delegate(Exception ex)
			{
				throw new SyncResourceNotFoundException("GetSPFile with resourceId:" + resourceGuid, ex);
			});
		}

		// Token: 0x0601EF39 RID: 126777 RVA: 0x00AAB614 File Offset: 0x00AA9814
		public static SPFile GetSPFile(SPWeb web, string parentFolderId, SPResourcePath filename)
		{
			SPFolder parentFolder = SPFileSyncObjectHelper.GetParentFolder(web, SyncUtils.ToGuid(parentFolderId, "parentFolderId"));
			return SPFileSyncObjectHelper.GetSPFileSyncObjectWithExceptionHandling<SPFile, SPResourcePath>(new Func<SPResourcePath, SPFile>(web.GetFile), SPResourcePath.Concat(parentFolder.ServerRelativePath, SPResourcePath.DirectorySeparator, filename), delegate(Exception ex)
			{
				throw new SyncResourceNotFoundException(string.Format(CultureInfo.InvariantCulture, "GetSPFile with parentFolderId:{0};filename:{1}", new object[] { parentFolderId, filename }), ex);
			});
		}

		// Token: 0x0601EF3A RID: 126778 RVA: 0x00AAB67F File Offset: 0x00AA987F
		public static SPFolder GetSPFolder(SPWeb web, string resourceId)
		{
			return SPFileSyncObjectHelper.GetSPFolder(web, SyncUtils.ToGuid(resourceId, "resourceId"));
		}

		// Token: 0x0601EF3B RID: 126779 RVA: 0x00AAB6B8 File Offset: 0x00AA98B8
		public static SPFolder GetSPFolder(SPWeb web, Guid resourceGuid)
		{
			return SPFileSyncObjectHelper.GetSPFileSyncObjectWithExceptionHandling<SPFolder, Guid>(new Func<Guid, SPFolder>(web.GetFolder), resourceGuid, delegate(Exception ex)
			{
				throw new SyncResourceNotFoundException("GetSPFolder with resourceId:" + resourceGuid, ex);
			});
		}

		// Token: 0x0601EF3C RID: 126780 RVA: 0x00AAB71C File Offset: 0x00AA991C
		public static SPFolder GetParentFolder(SPWeb web, Guid parentUniqueId)
		{
			return SPFileSyncObjectHelper.GetSPFileSyncObjectWithExceptionHandling<SPFolder, Guid>(new Func<Guid, SPFolder>(web.GetFolder), parentUniqueId, delegate(Exception ex)
			{
				throw new SyncParentResourceNotFoundException("GetParentFolder with parentUniqueId:" + parentUniqueId, ex);
			});
		}

		// Token: 0x0601EF3D RID: 126781 RVA: 0x00AAB75C File Offset: 0x00AA995C
		private static T GetSPFileSyncObjectWithExceptionHandling<T, ArgT>(Func<ArgT, T> func, ArgT argument, Action<Exception> errorHandler) where T : class, ISPFileSyncObject
		{
			T t = default(T);
			Exception ex = null;
			try
			{
				t = func(argument);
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
			if (t == null || !t.Exists)
			{
				ULS.SendTraceTag(5898891U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPFileSyncObjectHelper.GetSPFileSyncObjectWithExceptionHandling: Exception: {0}", new object[] { ex });
				errorHandler(ex);
			}
			return t;
		}

		// Token: 0x0601EF3E RID: 126782 RVA: 0x00AAB7FC File Offset: 0x00AA99FC
		public static ISPFileSyncObject GetSPFileSyncObjectFromSyncChangeForUpdate(SPWeb web, SyncChange changeRecord)
		{
			ISPFileSyncObject ispfileSyncObject;
			if (changeRecord.ItemType == SyncItemType.Document)
			{
				ispfileSyncObject = SPFileSyncObjectHelper.GetSPFile(web, changeRecord.ResourceID);
			}
			else
			{
				if (changeRecord.ItemType != SyncItemType.Folder)
				{
					ULS.SendTraceTag(5898893U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "SPFileSyncObjectHelper.GetSPFileSyncObjectFromSyncChange: Invalid ItemType: [{0}]", new object[] { changeRecord.ItemType });
					throw new SyncInvalidResourceTypeException("Crud: Invalid item type.");
				}
				ispfileSyncObject = SPFileSyncObjectHelper.GetSPFolder(web, changeRecord.ResourceID);
			}
			return ispfileSyncObject;
		}

		// Token: 0x0601EF3F RID: 126783 RVA: 0x00AAB874 File Offset: 0x00AA9A74
		public static SPFile GetSPFile(SPWeb web, SyncChange clientChange)
		{
			if (clientChange.WriteMode != WriteMode.Create || !string.IsNullOrEmpty(clientChange.ResourceID))
			{
				return SPFileSyncObjectHelper.GetSPFile(web, clientChange.ResourceID);
			}
			if (!string.IsNullOrEmpty(clientChange.ParentResourceID) && !string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(clientChange.RelationshipName)))
			{
				return SPFileSyncObjectHelper.GetSPFile(web, clientChange.ParentResourceID, clientChange.RelationshipName);
			}
			throw new SyncBadRequestException();
		}

		// Token: 0x0601EF40 RID: 126784 RVA: 0x00AAB8DC File Offset: 0x00AA9ADC
		public static SPFile GetSPFile(SPWeb web, BitsUploadInfo uploadInfo)
		{
			SPFile spfile;
			if (uploadInfo.IsNewFile)
			{
				spfile = SPFileSyncObjectHelper.GetSPFile(web, uploadInfo.ParentFolderId, uploadInfo.Filename);
			}
			else
			{
				spfile = SPFileSyncObjectHelper.GetSPFile(web, uploadInfo.FileId);
			}
			return spfile;
		}

		// Token: 0x0601EF41 RID: 126785 RVA: 0x00AAB916 File Offset: 0x00AA9B16
		internal static SPFolder CreateSPFolder(SyncRequestContext syncRequestContext, SPWeb web, string parentResourceId, SPResourcePath relationshipName, Guid originatorId, out string newETag)
		{
			return (SPFolder)SPFileSyncObjectHelper.CreateSPFileOrFolder(syncRequestContext, web, SPFileSystemObjectType.Folder, parentResourceId, relationshipName, originatorId, out newETag);
		}

		// Token: 0x0601EF42 RID: 126786 RVA: 0x00AAB92B File Offset: 0x00AA9B2B
		internal static SPFile CreateSPFile(SyncRequestContext syncRequestContext, SPWeb web, string parentResourceId, SPResourcePath relationshipName, out string newETag)
		{
			return (SPFile)SPFileSyncObjectHelper.CreateSPFileOrFolder(syncRequestContext, web, SPFileSystemObjectType.File, parentResourceId, relationshipName, Guid.Empty, out newETag);
		}

		// Token: 0x0601EF43 RID: 126787 RVA: 0x00AAB944 File Offset: 0x00AA9B44
		private static object CreateSPFileOrFolder(SyncRequestContext syncRequestContext, SPWeb web, SPFileSystemObjectType FileSystemObjectType, string parentResourceId, SPResourcePath relationshipName, Guid originatorId, out string newETag)
		{
			Guid guid;
			if (!Guid.TryParse(parentResourceId, out guid))
			{
				throw new SyncArgumentOutOfRangeException("parentResourceId");
			}
			SPFolder parentFolder = SPFileSyncObjectHelper.GetParentFolder(web, guid);
			object obj2;
			try
			{
				if (FileSystemObjectType == SPFileSystemObjectType.File)
				{
					object obj = null;
					Hashtable hashtable = new Hashtable();
					hashtable["vti_bitsstubfile"] = true;
					SPUtility.UpdateArrayFromHashtable(ref obj, hashtable);
					SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters
					{
						CheckRequiredFields = true,
						Overwrite = false,
						PropertiesArray = obj
					};
					byte[] array = new byte[0];
					using (MemoryStream memoryStream = new MemoryStream(array))
					{
						SPFile spfile = parentFolder.Files.Add(relationshipName, memoryStream, spfileCollectionAddParameters);
						newETag = spfileCollectionAddParameters.OutETag;
						return spfile;
					}
				}
				if (FileSystemObjectType != SPFileSystemObjectType.Folder)
				{
					ULS.SendTraceTag(4317469U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CreateSPFileOrFolder - Requested resource is not of the expected type 'File | Folder' ({0}) FSObjType={1}", new object[]
					{
						relationshipName,
						(int)FileSystemObjectType
					});
					throw new SyncInvalidResourceTypeException("Resource type of RelationshipName must be a File or Folder");
				}
				if (string.Equals(SPResourcePath.GetDecodedUrlOrDefault(relationshipName), "RootFolder", StringComparison.OrdinalIgnoreCase) && (parentFolder.ParentFolder == null || parentFolder.UniqueId == parentFolder.ParentFolder.UniqueId))
				{
					throw new SyncResourceAlreadyExistsException();
				}
				SPFolder spfolder = parentFolder.SubFolders.AddInternalCore(relationshipName, 0, false, originatorId, out newETag);
				obj2 = spfolder;
			}
			catch (SPException ex)
			{
				if (ex.ErrorCode == -2130575257)
				{
					ULS.SendTraceTag(4485199U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CreateSPFileOrFolder - SPException ErrorCode=[{0}], FSObjType=[{1}]", new object[]
					{
						ex.ErrorCode,
						(int)FileSystemObjectType
					});
					throw new SyncResourceAlreadyExistsException
					{
						ItemExistsStatus = SyncUtils.GetItemExistsStatus(syncRequestContext, web, parentResourceId, relationshipName)
					};
				}
				ULS.SendTraceTag(6054356U, ULSCat.msoulscat_WSS_SkySync, ULSTraceLevel.High, "CreateSPFileOrFolder - SPException ErrorCode=[{0}], FSObjType=[{1}]", new object[]
				{
					ex.ErrorCode,
					(int)FileSystemObjectType
				});
				throw;
			}
			return obj2;
		}
	}
}
