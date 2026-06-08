using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Xml;
using Cobalt;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.CoordinatedStreamBuffer;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;
using Microsoft.SharePoint.Win32;

namespace Microsoft.SharePoint.Deployment;

internal sealed class FileSerializer : DeploymentSerializationSurrogate
{
	private static readonly long LargeFileThreshold = 2147483648L;

	private static byte[] ShreddedOneNoteSeedFileByteArray = new byte[157]
	{
		228, 82, 92, 123, 140, 216, 167, 77, 174, 177,
		83, 120, 208, 41, 150, 211, 237, 8, 106, 11,
		252, 10, 222, 65, 142, 216, 57, 1, 37, 64,
		16, 199, 0, 0, 0, 0, 0, 0, 0, 0,
		0, 0, 0, 0, 0, 0, 0, 0, 47, 233,
		141, 99, 212, 166, 193, 75, 154, 54, 179, 252,
		37, 17, 165, 183, 0, 0, 0, 0, 214, 3,
		66, 0, 12, 149, 147, 81, 94, 0, 78, 79,
		70, 130, 208, 179, 55, 166, 16, 85, 193, 180,
		124, 147, 31, 111, 178, 95, 68, 185, 248, 23,
		226, 1, 96, 228, 97, 172, 2, 0, 12, 86,
		12, 149, 147, 81, 94, 0, 78, 79, 70, 130,
		208, 179, 55, 166, 16, 85, 193, 128, 174, 229,
		134, 244, 165, 22, 166, 72, 144, 218, 86, 0,
		208, 4, 92, 130, 1, 0, 0, 0, 0, 0,
		0, 0, 3, 5, 85, 235, 1
	};

	private static List<string> OneNoteExtensions = new List<string> { ".one", ".onetmp", ".onetoc2" };

	private static Guid FileSourcePathKillSwtich = new Guid("a3252133-aad7-4427-8944-8d5d77af936f");

	internal static FileInfo GetFileInfo(ImportStreamingContext importContext, string fileName)
	{
		ImportDataFileManager importFileManager = importContext.ImportFileManager;
		string dataFilePath = importFileManager.DataFilePath;
		string path = Path.Combine(dataFilePath, fileName);
		string fullPath = Path.GetFullPath(path);
		if (!fullPath.StartsWith(dataFilePath, StringComparison.OrdinalIgnoreCase))
		{
			throw new UnauthorizedAccessException(string.Format(CultureInfo.InvariantCulture, "The filename [{0}] is invalid.", new object[1] { fileName }));
		}
		string fileName2 = Path.Combine(importFileManager.DataFilePath, fileName);
		return new FileInfo(fileName2);
	}

	internal static void CheckUpdateVersion(SPImportSettings settings, bool isSystemObject, ref bool existsInDb, ref bool isFirstVersion, out bool delete)
	{
		delete = false;
		if (existsInDb && isFirstVersion)
		{
			switch (settings.UpdateVersions)
			{
			case SPUpdateVersions.Append:
				isFirstVersion = false;
				break;
			case SPUpdateVersions.Overwrite:
				if (!isSystemObject)
				{
					delete = true;
					existsInDb = false;
				}
				break;
			}
		}
		if (!existsInDb && !isFirstVersion)
		{
			isFirstVersion = true;
		}
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		if (HandleDelete(obj as DeploymentObject))
		{
			return null;
		}
		Guid guid = new Guid(info.GetString("Id"));
		if (IsListItem(base.InfoHelper))
		{
			base.ImportObjectManager.FileInfoCache.Add(guid, base.InfoHelper);
			return null;
		}
		string text = info.GetString("Url");
		InitializeLoggerObject(SPDeploymentObjectType.File, "Url");
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingFromUrl", text));
		if (base.InfoHelper.Contains("FailureMessage"))
		{
			string message = SPResource.GetString("ImportedItemFailedOnExport", info.GetString("FailureMessage"));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, message);
			return null;
		}
		bool fileExistsInDb = false;
		bool isDeleted = false;
		SPResourcePath destFilePath = null;
		SPWeb parentWeb = GetParentWeb(base.InfoHelper);
		SPFile file = GetFile(parentWeb, out isDeleted, out fileExistsInDb, out destFilePath);
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", SPResourcePath.GetDecodedUrlOrDefault(destFilePath)));
		Guid targetId = base.ImportObjectManager.GetTargetId(guid);
		if (!ShouldImportFile(fileExistsInDb, isDeleted, parentWeb))
		{
			if (!isDeleted)
			{
				return null;
			}
			return file;
		}
		return CreateOrUpdateFileAndAssocData(file, base.LoggerObject, parentWeb, targetId, ref destFilePath, fileExistsInDb, base.InfoHelper, base.InfoHelper, context, selector);
	}

	private static bool IsListItem(SerializationInfoHelper infoHelper)
	{
		bool result = false;
		if (infoHelper.Contains("ListId") && infoHelper.Contains("ListItemIntId"))
		{
			int num = 0;
			num = infoHelper.Info.GetInt32("ListItemIntId");
			if (num > 0)
			{
				result = true;
			}
		}
		else if (infoHelper.Contains("ListId") && infoHelper.Contains("InDocumentLibrary"))
		{
			result = true;
		}
		return result;
	}

	private bool ShouldImportFile(bool fileExistsInDb, bool isDeleted, SPWeb web)
	{
		bool result = true;
		SerializationInfo info = base.InfoHelper.Info;
		if (fileExistsInDb)
		{
			if (isDeleted)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, SPResource.GetString("ItemAlreadyExistsInRecycleBin"));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("ImportIgnoringItem"));
				result = false;
			}
			else if (base.ImportSettings.UpdateVersions == SPUpdateVersions.Ignore)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("IgnoringItem"));
				result = false;
			}
		}
		bool flag = false;
		string value = string.Empty;
		string value2 = null;
		bool flag2 = base.InfoHelper.Contains("Versions");
		if (base.InfoHelper.Contains("IsGhosted"))
		{
			flag = info.GetBoolean("IsGhosted");
		}
		if (base.InfoHelper.Contains("SetupPath"))
		{
			value = info.GetString("SetupPath");
		}
		if (base.InfoHelper.Contains("FileValue"))
		{
			value2 = info.GetString("FileValue");
		}
		if (!flag2 && string.IsNullOrEmpty(value2))
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("IgnoringItem"));
			result = false;
		}
		if (!SecurityCheck.OnFileImport(base.ImportContext, flag && !string.IsNullOrEmpty(value), fileExistsInDb, web, null))
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("AccessDenied"));
			result = false;
		}
		return result;
	}

	internal static SPFile CreateOrUpdateFileAndAssocData(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, ref SPResourcePath filePath, bool fileExistsInDb, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, StreamingContext context, ISurrogateSelector selector)
	{
		SPFile sPFile = null;
		sPFile = (infoHelper.Contains("Versions") ? CreateOrUpdateFileVersions(fileOrListItem, loggerObject, web, id, ref filePath, fileExistsInDb, infoHelper, context) : CreateOrUpdateFile(fileOrListItem, loggerObject, web, id, ref filePath, fileExistsInDb, isFirstVersion: true, hasWebParts: false, infoHelper, infoHelperListitem, context));
		if (sPFile != null)
		{
			UpdateFileAssocData(sPFile, loggerObject, web, id, filePath, infoHelper, context, selector);
		}
		return sPFile;
	}

	internal static SPFile CreateOrUpdateFile(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, ref SPResourcePath filePath, bool fileExistsInDb, bool isFirstVersion, bool hasWebParts, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, StreamingContext context)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		SPImportSettings settings = importStreamingContext.Settings;
		SerializationInfo info = infoHelper.Info;
		new Guid(infoHelper.Info.GetString("Id"));
		bool flag = false;
		string value = string.Empty;
		SPFile sPFile = fileOrListItem as SPFile;
		if (infoHelper.Contains("IsGhosted"))
		{
			flag = info.GetBoolean("IsGhosted");
		}
		if (infoHelper.Contains("SetupPath"))
		{
			value = info.GetString("SetupPath");
		}
		bool isSystemObject = IsSystemFile(objectManager, id);
		if (IsListItem(infoHelper) || fileOrListItem is SPListItem)
		{
			CheckUpdateVersion(settings, isSystemObject, ref fileExistsInDb, ref isFirstVersion, out var delete);
			if (delete && !DeleteFileForOverride(loggerObject, web, filePath, settings))
			{
				fileExistsInDb = true;
				isFirstVersion = false;
				delete = false;
			}
			if (fileExistsInDb && hasWebParts)
			{
				int num = 0;
				string value2 = info.GetString("Version");
				num = GetVersionFromVersionString(value2);
				if (num % SPFile.MAX_MINORVERSION == 0)
				{
					WebPartSerializer webPartSerializer = new WebPartSerializer();
					webPartSerializer.DeleteMinorWebParts(objectManager, id);
				}
			}
		}
		if (flag && !string.IsNullOrEmpty(value))
		{
			sPFile = SetGhostedFile(fileOrListItem, loggerObject, web, id, filePath, infoHelper, infoHelperListitem, fileExistsInDb, context);
			if (fileExistsInDb && settings.RetainObjectIdentity && sPFile != null)
			{
				filePath = sPFile.ServerRelativePath;
			}
		}
		else
		{
			sPFile = UploadFileData(fileOrListItem, loggerObject, web, id, filePath, fileExistsInDb, infoHelper, infoHelperListitem, GetMetaInfo(infoHelper), context);
		}
		if (!filePath.DecodedUrl.Contains("/_w/") && !filePath.DecodedUrl.Contains("/_t/"))
		{
			filePath = RenameFileIfNeeded(sPFile, loggerObject, filePath, web, infoHelper, objectManager);
		}
		return sPFile;
	}

	private static SPFile SetGhostedFile(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid existId, SPResourcePath fileUrl, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, bool fileExistsInDb, StreamingContext context)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		SPImportSettings settings = importStreamingContext.Settings;
		string text = infoHelper.Info.GetString("SetupPath");
		SPListItem sPListItem = fileOrListItem as SPListItem;
		byte b = (byte)web.Site.CompatibilityLevel;
		bool flag = false;
		Guid pguidDocId = Guid.Empty;
		if (!fileExistsInDb)
		{
			bool disableAfterEvents = false;
			bool useSecurityMappingDirectly = objectManager.ImportSettings.UseSecurityMappingDirectly;
			bool preserveDeletedUserMetadataReferences = objectManager.ImportSettings.PreserveDeletedUserMetadataReferences;
			try
			{
				int iAuthorId = 0;
				string authorLogin = null;
				try
				{
					if (preserveDeletedUserMetadataReferences)
					{
						string value = infoHelper.Info.GetString("SetupPathUser");
						int sourceUserId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
						ImportObjectManager.ImportUser importUser = objectManager.GetImportUser(sourceUserId);
						if (importUser != null)
						{
							iAuthorId = importUser.DestId;
							authorLogin = importUser.Login;
						}
					}
					else
					{
						SPUser sPUser = null;
						sPUser = objectManager.GetUser(infoHelper, web, "SetupPathUser");
						if (sPUser != null)
						{
							iAuthorId = sPUser.ID;
							authorLogin = sPUser.LoginName;
						}
					}
				}
				catch (SPException ex)
				{
					ULS.SendTraceTag(2885656u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Author field for FileSerializer. UseSecurityMappingDirectly = {0}. {1}", useSecurityMappingDirectly.ToString(), ex.ToString());
					if (!useSecurityMappingDirectly)
					{
						throw;
					}
				}
				int iVersion = 0;
				if (infoHelper.Contains("Version"))
				{
					string value2 = infoHelper.Info.GetString("Version");
					iVersion = GetVersionFromVersionString(value2);
				}
				MetaInfoHandler metaInfo = GetMetaInfo(infoHelper);
				metaInfo.ScrubClean();
				string text2 = metaInfo.ToString();
				object varProperties = null;
				if (!string.IsNullOrEmpty(text2))
				{
					varProperties = web.Request.ParseMetaInfo(text2);
				}
				Guid empty = Guid.Empty;
				bool flag2 = false;
				SPResourcePath sPResourcePath = web.Path;
				int lDoclibRowId = 0;
				if (sPListItem != null)
				{
					empty = sPListItem.ParentList.ID;
					sPResourcePath = web.GetWebRelativeUrlFromUrl(fileUrl, includeQueryString: true, canonicalizeUrl: false);
					lDoclibRowId = sPListItem.ID;
					flag2 = true;
					web.Request.SetVar(web.Url, "IgnoreDeletedFields", "TRUE");
				}
				else
				{
					empty = GetListId(infoHelper, web, objectManager);
				}
				if (!flag2 && empty != Guid.Empty)
				{
					string value3 = null;
					if (!objectManager.ListIdToRootFolderUrlMap.TryGetValue(empty, out value3))
					{
						SqlSession sqlSession = objectManager.SqlSession;
						SqlParameter Url;
						using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_DeplGetDocLibRootFolderUrl(web.Site.ID, empty, out Url);
						sqlSession.ExecuteNonQuery(sPSqlCommand);
						object value4 = Url.Value;
						value3 = value4.ToString();
						objectManager.ListIdToRootFolderUrlMap[empty] = value3;
					}
					if (!string.IsNullOrEmpty(value3) && !fileUrl.DecodedUrl.StartsWith("/" + value3 + "/Forms/", StringComparison.OrdinalIgnoreCase))
					{
						flag2 = true;
						sPResourcePath = web.GetWebRelativeUrlFromUrl(fileUrl, includeQueryString: true, canonicalizeUrl: false);
					}
				}
				Guid objectId = new Guid(infoHelper.Info.GetString("Id"));
				pguidDocId = objectManager.GetTargetId(objectId);
				disableAfterEvents = web.Request.SetDisableAfterEvents(objectManager.ImportSettings.SuppressAfterEvents);
				web.Request.SetGhostedFile(text, b, iVersion, ref empty, ref pguidDocId, lDoclibRowId, iAuthorId, authorLogin, fileUrl.DecodedUrl, sPResourcePath.DecodedUrl, flag2, isMigration: true, isPublishing: false, varProperties, 0L);
			}
			catch (Exception ex2)
			{
				settings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, string.Format(CultureInfo.InvariantCulture, "Setup path: '{0}'; Setup Version:  '{1}'", new object[2] { text, b }));
				if (ex2 is COMException { ErrorCode: -2147024816 })
				{
					string text3 = "File already exists";
					settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, text3);
					ULS.SendTraceTag(18675273u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text3);
				}
				else
				{
					settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex2, throwNewException: false);
				}
				if (settings.HaltOnNonfatalError)
				{
					throw;
				}
				return null;
			}
			finally
			{
				web.Request.SetDisableAfterEvents(disableAfterEvents);
			}
		}
		else
		{
			if (sPListItem != null)
			{
				bool bPublish = false;
				if (infoHelper.Contains("Version"))
				{
					int num = 0;
					string value5 = infoHelper.Info.GetString("Version");
					num = GetVersionFromVersionString(value5);
					if (num % SPFile.MAX_MINORVERSION == 0)
					{
						bPublish = true;
					}
				}
				int ulID = sPListItem.ID;
				object objAttachmentNames = null;
				object objAttachmentContents = null;
				if (text != sPListItem.File.SetupPath)
				{
					flag = true;
				}
				try
				{
					bool enableVersioning = sPListItem.ParentList.EnableVersioning;
					sPListItem.AddOrUpdateItem(bAdd: false, bSystem: false, bPreserveItemVersion: false, !enableVersioning, bMigration: true, bPublish, bCheckOut: false, bCheckin: false, Guid.Empty, ref ulID, ref objAttachmentNames, ref objAttachmentContents, settings.SuppressAfterEvents);
				}
				catch (Exception exception)
				{
					settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, exception, throwNewException: false);
					if (settings.HaltOnWarning)
					{
						throw;
					}
				}
			}
			try
			{
				SPFile sPFile = fileOrListItem as SPFile;
				if (sPFile == null)
				{
					SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(fileUrl, includeQueryString: true, canonicalizeUrl: false);
					sPFile = new SPFile(web, webRelativeUrlFromUrl);
				}
				if (text != sPFile.SetupPath)
				{
					flag = true;
				}
				sPFile.RevertContentStream();
			}
			catch (Exception exception2)
			{
				settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, exception2, throwNewException: false);
				if (settings.HaltOnWarning)
				{
					throw;
				}
				return null;
			}
		}
		if (flag)
		{
			if (pguidDocId == Guid.Empty)
			{
				pguidDocId = existId;
			}
			UploadFileData(fileOrListItem, loggerObject, web, pguidDocId, fileUrl, fileExistsInDb: true, infoHelper, infoHelperListitem, GetMetaInfo(infoHelper), context);
		}
		if (fileExistsInDb && settings.RetainObjectIdentity)
		{
			return new SPFile(web, existId);
		}
		return new SPFile(web, web.GetWebRelativeUrlFromUrl(fileUrl, includeQueryString: true, canonicalizeUrl: false));
	}

	internal static SPUser GetUserFromXml(XmlElement element, SPImportSettings settings, SPWeb web, string attributeName, ImportObjectManager objectManager)
	{
		SPUser result = null;
		if (objectManager.ShouldImportAuthorEditorInfo() && element.HasAttribute(attributeName))
		{
			string attribute = element.GetAttribute(attributeName);
			int userid = Convert.ToInt32(attribute, CultureInfo.InvariantCulture);
			int num = objectManager.ConvertToDestUserId(userid);
			if (num != -1)
			{
				try
				{
					result = web.SiteUsers.GetByID(num);
				}
				catch (SPException exception)
				{
					result = null;
					settings.Logger.Log(DeploymentLogSeverity.Warning, exception, throwNewException: false);
					if (settings.HaltOnWarning)
					{
						throw;
					}
				}
			}
		}
		return result;
	}

	internal static int GetUserIdFromXml(XmlElement element, string attributeName)
	{
		int result = 0;
		if (element.HasAttribute(attributeName))
		{
			string attribute = element.GetAttribute(attributeName);
			result = Convert.ToInt32(attribute, CultureInfo.InvariantCulture);
		}
		return result;
	}

	internal static MetaInfoHandler GetMetaInfo(SerializationInfoHelper infoHelper)
	{
		MetaInfoHandler metaInfoHandler = new MetaInfoHandler();
		SerializationInfo info = infoHelper.Info;
		if (!infoHelper.Contains("Properties"))
		{
			return metaInfoHandler;
		}
		ArrayList arrayList = (ArrayList)info.GetValue("Properties", typeof(ArrayList));
		if (arrayList == null)
		{
			return metaInfoHandler;
		}
		foreach (object item in arrayList)
		{
			SerializationInfoHelper infoHelper2 = new SerializationInfoHelper((SerializationInfo)item);
			MetaInfoProperty property = new MetaInfoProperty(infoHelper2);
			metaInfoHandler.Add(property);
		}
		metaInfoHandler.ScrubClean();
		return metaInfoHandler;
	}

	internal static bool CheckInFile(SPFile file, SPLoggerObject loggerObject, int editorId, SPImportSettings settings)
	{
		if (file != null && file.Level == SPFileLevel.Checkout)
		{
			try
			{
				settings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, SPResource.GetString("PageStateWaitScreenCheckingIn"));
				file.CheckIn(SPResource.GetString("DeploymentForcingCheckin"), SPCheckinType.MinorCheckIn, bIsMigrate: true, editorId);
			}
			catch (Exception innerEx)
			{
				SPException ex = new SPException(SPResource.GetString("CannotForceCheckinFile"), innerEx);
				settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex, throwNewException: false);
				if (settings.HaltOnNonfatalError)
				{
					throw ex;
				}
				return false;
			}
		}
		return true;
	}

	internal static SPFileStream GetTargetFileStream(SPImportSettings settings, FileInfo fileInfo, string fileValue, SPWeb web, SPLoggerObject loggerObject)
	{
		return GetTargetFileStream(settings, fileInfo, fileValue, web, loggerObject, null);
	}

	internal static SPFileStream GetTargetFileStream(SPImportSettings settings, FileInfo fileInfo, string fileValue, SPWeb web, SPLoggerObject loggerObject, SerializationInfoHelper infoHelper)
	{
		using Stream stream = GetTargetStream(settings, fileInfo, fileValue, web, loggerObject, infoHelper);
		return SPFile.CloneStreamToSPFileStream(web, stream, stream.Length);
	}

	private static Stream GetTargetStream(SPImportSettings settings, FileInfo fileInfo, string fileValue, SPWeb web, SPLoggerObject loggerObject, SerializationInfoHelper infoHelper)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (fileInfo == null)
		{
			return new SPFileStream(web, 0);
		}
		Stream stm = null;
		if (settings.UseBlob == BlobType.Blob)
		{
			if (string.IsNullOrEmpty(fileValue))
			{
				return new SPFileStream(web, 0);
			}
			try
			{
				string manifestMD = null;
				string manifestIV = null;
				if (infoHelper != null)
				{
					if (infoHelper.Contains("MD5Hash"))
					{
						manifestMD = infoHelper.Info.GetString("MD5Hash");
					}
					if (infoHelper.Contains("InitializationVector"))
					{
						manifestIV = infoHelper.Info.GetString("InitializationVector");
					}
				}
				settings.AzureHelper.DownloadToStreamRequireSnapshot(web, settings.AzureContainerSourceUri, fileValue, manifestMD, manifestIV, out stm, out var dateTimeOffset, out var contentMD, out var bytesInAzure);
				settings.Logger.Log(DeploymentLogSeverity.Important, loggerObject, string.Format(CultureInfo.InvariantCulture, "{0}: SnapShotTime == {1}; MD5 == {2}; Size == {3} bytes", fileValue, dateTimeOffset, contentMD, bytesInAzure));
				return stm;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6553802u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, fileValue + " : Streaming from blob failed unexpectedly with error {0}", ex.ToString());
				settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex, throwNewException: false);
				stm?.Dispose();
				return null;
			}
		}
		stm = fileInfo.OpenRead();
		if (!SPKillSwitch.IsActivated(new Guid("a6424897-0651-420a-a786-3f38d2177d1b"), "02/15/2018", "EncryptCopyLocalData") && settings.EncryptionMethod == SPMigrationJobEncryptionMethod.AES256CBC)
		{
			using (stm)
			{
				byte[] array = new byte[16];
				stm.Read(array, 0, array.Length);
				using Aes aes = new AesCryptoServiceProvider();
				aes.Key = settings.Key;
				aes.IV = array;
				using CryptoStream cryptoStream = new CryptoStream(stm, aes.CreateDecryptor(), CryptoStreamMode.Read);
				Stream stream = new MemoryStream();
				cryptoStream.CopyTo(stream);
				stream.Seek(0L, SeekOrigin.Begin);
				return stream;
			}
		}
		return stm;
	}

	internal static SPFile UploadFileData(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid fileId, SPResourcePath filePath, FileInfo fileInfo, string fileValue, int authorId, string authorLoginName, int editorId, string editorLoginName, string checkinComment, DateTime timeCreated, DateTime timeLastModified, MetaInfoHandler metaInfo, int iVersion, bool isFirstVersion, int listItemId, string listInternalName, bool hasNoExecuteFlag, ImportObjectManager objectManager, SerializationInfoHelper infoHelper)
	{
		SPImportSettings importSettings = objectManager.ImportSettings;
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (fileOrListItem == null)
		{
			throw new ArgumentNullException("fileOrListItem");
		}
		SPFile sPFile = fileOrListItem as SPFile;
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		using (Stream stream = GetTargetStream(importSettings, fileInfo, fileValue, web, loggerObject, infoHelper))
		{
			stopwatch.Stop();
			long downloadTime = (long)stopwatch.Elapsed.TotalMilliseconds;
			if (importSettings.UseBlob == BlobType.File)
			{
				throw new NotImplementedException();
			}
			if (!isFirstVersion && !CheckInFile(sPFile, loggerObject, editorId, importSettings))
			{
				return null;
			}
			stopwatch.Restart();
			sPFile = CreateOrUpdateFileWithGuid(stream, loggerObject, web, fileId, filePath, authorId, authorLoginName, editorId, editorLoginName, checkinComment, timeCreated, timeLastModified, metaInfo, (int)stream.Length, iVersion, isFirstVersion, importSettings, listItemId, listInternalName, hasNoExecuteFlag, objectManager);
			stopwatch.Stop();
			if (sPFile != null)
			{
				long creationTime = (long)stopwatch.Elapsed.TotalMilliseconds;
				importSettings.Logger.Statistics.IncrementFileStats(stream.Length, downloadTime, creationTime);
				importSettings.Logger.RealTimeLogger.LogJobProgress(importSettings.Logger.Statistics);
			}
		}
		return sPFile;
	}

	private static SPFile CreateOrUpdateFileWithGuid(Stream spstm, SPLoggerObject loggerObject, SPWeb web, Guid fileId, SPResourcePath filePath, int authorId, string authorLoginName, int editorId, string editorLoginName, string checkinComment, DateTime timeCreated, DateTime timeLastModified, MetaInfoHandler metaInfo, int length, int iVersion, bool isFirstVersion, SPImportSettings settings, int listItemId, string listInternalName, bool hasNoExecuteFlag, ImportObjectManager objectManager)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = (settings.IsMigrationJob ? new SPReliabilityMonitor("FileSerializer_Create", TaggingUtilities.ReserveTag(6865954u), TaggingUtilities.ReserveTag(6865955u), TaggingUtilities.ReserveTag(6865984u), settings.JobId.ToString(), settings.SubscriptionId, null, null, SPLogType.Diagnostic) : null);
		SPFile sPFile = null;
		string text = metaInfo.ToString();
		object obj = null;
		if (!string.IsNullOrEmpty(text))
		{
			obj = web.Request.ParseMetaInfo(text);
		}
		SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(filePath, includeQueryString: true, canonicalizeUrl: false);
		bool disableAfterEvents = false;
		try
		{
			if (settings.UserToken != null && settings.MigrationType == SPMigrationType.Copy && objectManager.ExportSettings.IncludeVersions != SPIncludeVersions.All && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
			{
				SPFileCollectionAddParameters sPFileCollectionAddParameters = new SPFileCollectionAddParameters();
				sPFileCollectionAddParameters.LastModifiedTime = timeLastModified;
				sPFileCollectionAddParameters.PropertiesArray = obj;
				sPFileCollectionAddParameters.CheckInComment = checkinComment;
				sPFileCollectionAddParameters.Overwrite = false;
				SPFileCollectionAddParameters sPFileCollectionAddParameters2 = sPFileCollectionAddParameters;
				sPFile = web.Files.Add(webRelativeUrlFromUrl, spstm, sPFileCollectionAddParameters2);
				if (sPFile.Item != null)
				{
					try
					{
						SPUser sPUser = ((settings.MigrationType == SPMigrationType.Copy) ? web.CurrentUser : web.SiteUsers.GetByID(authorId));
						SPUser byID = web.SiteUsers.GetByID(editorId);
						sPFile.Item[SPBuiltInFieldId.Author] = new SPFieldUserValue(web, sPUser.ID, sPUser.Name);
						sPFile.Item[SPBuiltInFieldId.Editor] = new SPFieldUserValue(web, byID.ID, byID.Name);
						sPFile.Item.SystemUpdate();
					}
					catch (Exception arg)
					{
						ULS.SendTraceTag(24654489u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, $"Failed to set the author/editor for the file: {sPFile.Name}. Exception: {arg}");
					}
				}
				if (sPFileCollectionAddParameters2.OutVirusCheckStatus != SPVirusCheckStatus.Clean && sPFileCollectionAddParameters2.OutVirusCheckStatus != SPVirusCheckStatus.Cleaned)
				{
					settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, sPFileCollectionAddParameters2.OutVirusCheckMessage);
					throw new SPException(sPFileCollectionAddParameters2.OutVirusCheckMessage);
				}
			}
			else
			{
				disableAfterEvents = web.Request.SetDisableAfterEvents(settings.SuppressAfterEvents);
				Stream stream = spstm;
				long bytesToCopy = spstm.Length;
				int docLength = length;
				int num = (settings.PreserveVersionHistory ? iVersion : 0);
				if (settings.MigrationType == SPMigrationType.Copy && !settings.IsMove)
				{
					timeCreated = DateTime.UtcNow;
					if (objectManager.CopyJobUser != null)
					{
						authorId = objectManager.CopyJobUser.ID;
						authorLoginName = objectManager.CopyJobUser.LoginName;
					}
					else if (settings.UserToken != null)
					{
						string claimsUserLoginName = settings.UserToken.GetClaimsUserLoginName();
						SPUser byLoginNoThrow = web.SiteUsers.GetByLoginNoThrow(claimsUserLoginName);
						if (byLoginNoThrow != null)
						{
							objectManager.CopyJobUser = byLoginNoThrow;
							authorId = byLoginNoThrow.ID;
							authorLoginName = byLoginNoThrow.LoginName;
						}
						else
						{
							ULS.SendTraceTag(33854688u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, $"Unable to get user by login {claimsUserLoginName}. Use original file creator instead.");
						}
					}
				}
				bool flag = num % SPFile.MAX_MINORVERSION == 0;
				string item = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(filePath)).ToLowerInvariant();
				bool flag2 = OneNoteExtensions.Contains(item);
				bool flag3 = false;
				bool flag4 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationLargeFileImport) && (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationEnableLargeFileImportForAll) || spstm.Length >= LargeFileThreshold || (flag2 && !SPKillSwitch.IsActivated(new Guid("470f07b4-4071-4092-bb3f-ef5a44b417b8"), "11/30/2017", "UseSetStreamForOneNoteFiles"))) && (settings.UpdateVersions == SPUpdateVersions.Overwrite || settings.MigrationType == SPMigrationType.Copy);
				if (flag4)
				{
					stream = new MemoryStream(0);
					bytesToCopy = 0L;
					docLength = 0;
					num = (flag ? (num - 1) : num);
					if (flag2)
					{
						flag3 = PackagingFormat.IsPackage(spstm);
						if (flag3)
						{
							stream = new MemoryStream(ShreddedOneNoteSeedFileByteArray);
							bytesToCopy = stream.Length;
							docLength = (int)stream.Length;
						}
					}
				}
				uint pdwVirusCheckStatus;
				string pVirusCheckMessage;
				using (SPFileStream sPFileStream = SPFile.CloneStreamToSPFileStream(web, stream, bytesToCopy))
				{
					ILockBytes lockBytes = sPFileStream.LockBytes;
					web.Request.CreateOrUpdateFileAndItem(web.Url, SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), ref fileId, lockBytes, docLength, (!isFirstVersion) ? 1 : 0, authorLoginName, editorLoginName, authorId, editorId, num, (timeCreated == DateTime.MinValue) ? null : ((object)(ulong)timeCreated.Ticks), (timeLastModified == DateTime.MinValue) ? null : ((object)(ulong)timeLastModified.Ticks), obj, checkinComment, listItemId, listInternalName, hasNoExecuteFlag ? 1 : 0, out pdwVirusCheckStatus, out pVirusCheckMessage);
				}
				if ((byte)pdwVirusCheckStatus != 0 && (byte)pdwVirusCheckStatus != 3)
				{
					settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, pVirusCheckMessage);
					throw new SPException(pVirusCheckMessage);
				}
				sPFile = new SPFile(web, webRelativeUrlFromUrl);
				byte[] array = null;
				if (sPFile != null && flag3)
				{
					array = sPFile.OpenBinary();
				}
				if (flag4)
				{
					try
					{
						SPFileSaveBinaryParameters sPFileSaveBinaryParameters = new SPFileSaveBinaryParameters();
						sPFileSaveBinaryParameters.TimeCreated = timeCreated;
						sPFileSaveBinaryParameters.UseTimeCreated = true;
						sPFileSaveBinaryParameters.TimeLastModified = timeLastModified;
						sPFileSaveBinaryParameters.UseTimeLastModified = true;
						sPFileSaveBinaryParameters.CheckInComment = checkinComment;
						sPFileSaveBinaryParameters.Properties = obj;
						sPFileSaveBinaryParameters.CreateVersion = flag;
						sPFileSaveBinaryParameters.IsPublish = flag;
						sPFileSaveBinaryParameters.IsBackgroundSave = true;
						sPFileSaveBinaryParameters.IsMigrate = true;
						SPFileSaveBinaryParameters sPFileSaveBinaryParameters2 = sPFileSaveBinaryParameters;
						_ = spstm.Length;
						_ = LargeFileThreshold;
						ULS.SendTraceTag(23725125u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Setting content stream.");
						if (spstm.CanSeek)
						{
							spstm.Seek(0L, SeekOrigin.Begin);
						}
						sPFile.SetStream(null, spstm, sPFileSaveBinaryParameters2);
						if (sPFileSaveBinaryParameters2.OutVirusCheckStatus != SPVirusCheckStatus.Clean && sPFileSaveBinaryParameters2.OutVirusCheckStatus != SPVirusCheckStatus.Cleaned)
						{
							settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, sPFileSaveBinaryParameters2.OutVirusCheckMessage);
							throw new SPException(sPFileSaveBinaryParameters2.OutVirusCheckMessage);
						}
					}
					catch (Exception arg2)
					{
						if (sPFile != null && sPFile.Length == 0)
						{
							ULS.SendTraceTag(23725126u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, $"Failed to set stream for the new file. Delete the empty file. Exception: {arg2}");
							sPFile.Delete();
						}
						else if (sPFile != null && flag3)
						{
							try
							{
								byte[] array2 = sPFile.OpenBinary();
								if (array2 != null && array != null && array2.Length == array.Length && PackagingFormat.IsPackage(sPFile.OpenBinaryStream()) && array2.SequenceEqual(array))
								{
									sPFile.Delete();
								}
							}
							catch (Exception arg3)
							{
								ULS.SendTraceTag(25003162u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, $"Failed to delete the OneNote seed file. Exception: {arg3}");
							}
						}
						throw;
					}
					finally
					{
						if (flag4)
						{
							_ = spstm.Length;
							_ = LargeFileThreshold;
						}
					}
				}
			}
			sPReliabilityMonitor?.Success(new Dictionary<string, object>
			{
				{ "FileSize", length },
				{
					"FileExt",
					Path.GetExtension(sPFile.Name)
				}
			});
		}
		catch (UnauthorizedAccessException)
		{
			SPException ex2 = new SPException(SPResource.GetString("AccessDenied"), -2147213285);
			DeploymentLogSeverity severity = DeploymentLogSeverity.Error;
			settings.Logger.Log(severity, loggerObject, ex2, throwNewException: false);
			sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6865985u), ex2);
			if (settings.HaltOnWarning)
			{
				throw ex2;
			}
			sPFile = null;
		}
		catch (Exception ex3)
		{
			if (sPReliabilityMonitor != null)
			{
				if (DeploymentLogger.IsExpectedFailure(ex3))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6865986u), ex3);
				}
				else
				{
					sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6865987u), ex3);
				}
			}
			if (ex3 is SPException { ErrorCode: var errorCode } ex4)
			{
				switch (errorCode)
				{
				case -2130575257:
				case -2130245363:
					if (webRelativeUrlFromUrl.DecodedUrl.Contains("/_w/") || webRelativeUrlFromUrl.DecodedUrl.Contains("/_t/"))
					{
						settings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, ex3, throwNewException: false);
						break;
					}
					ULS.SendTraceTag(18675274u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "File or folder already exists! Message: {0}", new object[1] { ex3.Message }));
					throw;
				case -2147352567:
				case -2147286782:
				case -2130246326:
					objectManager.SetRetryState(ex4.ErrorCode);
					break;
				case -2147024893:
				{
					string text2 = string.Format(CultureInfo.InvariantCulture, "Check that both the path to the file at URL {0} and the parent folder exist", new object[1] { webRelativeUrlFromUrl });
					settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, text2);
					ULS.SendTraceTag(23116002u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}\r\n{1}", new object[2] { text2, ex3.StackTrace }));
					break;
				}
				default:
					settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex3, throwNewException: false);
					break;
				}
			}
			else if (ex3 is DirectoryNotFoundException)
			{
				string text3 = string.Format(CultureInfo.InvariantCulture, "The directory was not found; {0}; check that both the file at {1} and the parent folder exists", new object[2] { ex3.Message, webRelativeUrlFromUrl });
				settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, text3);
				ULS.SendTraceTag(23116003u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}\r\n{1}", new object[2] { text3, ex3.StackTrace }));
			}
			else
			{
				settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex3, throwNewException: false);
			}
			if (settings.HaltOnNonfatalError || DeploymentLogger.IsQuotaError(ex3))
			{
				throw;
			}
			sPFile = null;
		}
		finally
		{
			if (settings.UserToken == null || settings.MigrationType != SPMigrationType.Copy || settings.IsMove || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
			{
				web.Request.SetDisableAfterEvents(disableAfterEvents);
			}
		}
		return sPFile;
	}

	private static bool DeleteFileForOverride(SPLoggerObject loggerObject, SPWeb web, SPResourcePath fileUrl, SPImportSettings settings)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		bool disableAfterEvents = false;
		try
		{
			SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(fileUrl, includeQueryString: true, canonicalizeUrl: false);
			settings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, SPResource.GetString("DeletingItem"));
			Guid pgOriginatorId = Guid.Empty;
			disableAfterEvents = web.Request.SetDisableAfterEvents(settings.SuppressAfterEvents);
			web.Request.DeleteUrl(web.Url, SPResourcePath.ToStorePath(webRelativeUrlFromUrl), (DeleteFlags)0, null, 3u, ref pgOriginatorId, out var _);
			result = true;
		}
		catch (Exception innerEx)
		{
			SPException ex = new SPException(SPResource.GetString("CannotDeleteFile"), innerEx);
			settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex, throwNewException: false);
			if (settings.HaltOnWarning)
			{
				throw ex;
			}
			result = false;
		}
		finally
		{
			web.Request.SetDisableAfterEvents(disableAfterEvents);
		}
		return result;
	}

	internal static SPFile UploadFileData(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, SPResourcePath filePath, bool fileExistsInDb, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, MetaInfoHandler metaInfo, StreamingContext context)
	{
		SerializationInfo info = infoHelper.Info;
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		string text = info.GetString("FileValue");
		FileInfo fileInfo = GetFileInfo(importStreamingContext, text);
		int authorId = 0;
		int editorId = 0;
		string authorLoginName = null;
		string editorLoginName = null;
		if (objectManager.ImportSettings.PreserveDeletedUserMetadataReferences)
		{
			ImportObjectManager.ImportUser importUser = objectManager.GetImportUser(infoHelperListitem, web, "Author");
			if (importUser != null)
			{
				authorId = importUser.DestId;
				authorLoginName = importUser.Login;
			}
			ImportObjectManager.ImportUser importUser2 = objectManager.GetImportUser(infoHelperListitem, web, "ModifiedBy");
			if (importUser2 != null)
			{
				editorId = importUser2.DestId;
				editorLoginName = importUser2.Login;
			}
		}
		else
		{
			SPUser user = objectManager.GetUser(infoHelperListitem, web, "Author");
			if (user != null)
			{
				authorId = user.ID;
				authorLoginName = user.LoginName;
			}
			SPUser user2 = objectManager.GetUser(infoHelperListitem, web, "ModifiedBy");
			if (user2 != null)
			{
				editorId = user2.ID;
				editorLoginName = user2.LoginName;
			}
		}
		DateTime timeCreated = DateTime.MinValue;
		DateTime timeLastModified = DateTime.MinValue;
		string checkinComment = null;
		string text2 = info.GetString("Version");
		int versionFromVersionString = GetVersionFromVersionString(text2);
		int listItemId = 0;
		string listInternalName = null;
		SPListItem sPListItem = fileOrListItem as SPListItem;
		bool result = false;
		if (objectManager.ShouldImportAuthorEditorInfo())
		{
			if (sPListItem != null)
			{
				timeLastModified = (DateTime)sPListItem["Modified"];
			}
			else if (infoHelper.Contains("TimeLastModified"))
			{
				timeLastModified = info.GetDateTime("TimeLastModified");
			}
			if (sPListItem != null)
			{
				timeCreated = (DateTime)sPListItem["Created"];
			}
			else if (infoHelper.Contains("TimeCreated"))
			{
				timeCreated = info.GetDateTime("TimeCreated");
			}
		}
		if (infoHelper.Contains("CheckinComment"))
		{
			checkinComment = info.GetString("CheckinComment");
		}
		if (infoHelper.Contains("NoExecute") && !bool.TryParse(info.GetString("NoExecute"), out result))
		{
			result = false;
		}
		if (sPListItem != null)
		{
			listItemId = sPListItem.ID;
			listInternalName = sPListItem.ParentList.InternalName;
			string text3 = infoHelperListitem.Info.GetString("Version");
			if (!text2.Equals(text3))
			{
				SPException ex = new SPException(string.Format(CultureInfo.InvariantCulture, "Cannot import version {0} because only version {1} was exported.", new object[2] { text3, text2 }));
				objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex, throwNewException: false);
				if (objectManager.ImportSettings.HaltOnNonfatalError)
				{
					throw ex;
				}
				return null;
			}
		}
		else
		{
			Guid listId = GetListId(infoHelper, web, objectManager);
			if (!listId.Equals(Guid.Empty) && IsListItem(infoHelper))
			{
				listInternalName = listId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
			}
		}
		return UploadFileData(fileOrListItem, loggerObject, web, id, filePath, fileInfo, text, authorId, authorLoginName, editorId, editorLoginName, checkinComment, timeCreated, timeLastModified, metaInfo, versionFromVersionString, !fileExistsInDb, listItemId, listInternalName, result, objectManager, infoHelper);
	}

	private static ArrayList GetFileVersionList(SerializationInfoHelper fileInfoHelper)
	{
		ArrayList arrayList = null;
		if (fileInfoHelper.Contains("Versions"))
		{
			arrayList = (ArrayList)fileInfoHelper.Info.GetValue("Versions", typeof(ArrayList));
		}
		else
		{
			arrayList = new ArrayList();
			arrayList.Add(fileInfoHelper.Info);
		}
		return arrayList;
	}

	internal static void UpdateFileAssocData(SPFile file, SPLoggerObject loggerObject, SPWeb web, Guid id, SPResourcePath filePath, SerializationInfoHelper infoHelper, StreamingContext context, ISurrogateSelector selector)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		SerializationInfo info = infoHelper.Info;
		SPImportSettings settings = importStreamingContext.Settings;
		Guid guid = new Guid(infoHelper.Info.GetString("Id"));
		id = objectManager.GetTargetId(guid);
		if (infoHelper.Contains("WebParts") && !settings.IgnoreWebParts)
		{
			string linksXml = string.Empty;
			if (infoHelper.Contains("Links"))
			{
				linksXml = info.GetString("Links");
			}
			string originalParentWebUrl = null;
			if (infoHelper.Contains("ParentWebUrl"))
			{
				originalParentWebUrl = info.GetString("ParentWebUrl");
			}
			UpdateWebPartData(web, file, loggerObject, info.GetString("WebParts"), context, selector, (filePath == null) ? file.ServerRelativePath : filePath, id, linksXml, originalParentWebUrl);
		}
		else if (!settings.IgnoreWebParts && file != null && file.ServerRelativeUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
		{
			bool flag = infoHelper.Contains("Versions");
			bool flag2 = false;
			bool flag3 = false;
			if (!flag)
			{
				int versionFromVersionString = GetVersionFromVersionString(info.GetString("Version"));
				if (versionFromVersionString % SPFile.MAX_MINORVERSION == 0)
				{
					flag3 = true;
				}
				else
				{
					flag2 = true;
				}
			}
			else
			{
				ArrayList fileVersionList = GetFileVersionList(infoHelper);
				foreach (SerializationInfo item in fileVersionList)
				{
					int versionFromVersionString2 = GetVersionFromVersionString(item.GetString("Version"));
					if (versionFromVersionString2 % SPFile.MAX_MINORVERSION == 0)
					{
						flag3 = true;
					}
					else
					{
						flag2 = true;
					}
				}
			}
			WebPartSerializer webPartSerializer = new WebPartSerializer();
			if (flag2 && !flag3)
			{
				webPartSerializer.DeleteMinorWebParts(((ImportStreamingContext)context.Context).ObjectManager, id);
			}
			else
			{
				webPartSerializer.DeleteAllWebParts(((ImportStreamingContext)context.Context).ObjectManager, id);
			}
		}
		if (infoHelper.Contains("Personalizations") && !settings.IgnoreWebParts && objectManager.ShouldImportAuthorEditorInfo())
		{
			UpdatePersonalizationData(file, info.GetString("Personalizations"), settings, context, selector);
		}
		if (infoHelper.Contains("Links") && !IsListItem(infoHelper))
		{
			UpdateLinks(file, loggerObject, info.GetString("Links"), context, selector);
		}
		if (file != null)
		{
			objectManager.MapObjectUrl(guid, (filePath == null) ? file.ServerRelativePath : filePath);
			objectManager.FixBrokenLinksForFile(guid, (filePath == null) ? file.ServerRelativeUrl : SPResourcePath.GetDecodedUrlOrDefault(filePath));
		}
		if (infoHelper.Contains("VersionEvents"))
		{
			FileVersionEventSerializer fileVersionEventSerializer = new FileVersionEventSerializer();
			if (infoHelper.Info.GetValue("VersionEvents", typeof(ArrayList)) is ArrayList arrayList)
			{
				foreach (object item2 in arrayList)
				{
					fileVersionEventSerializer.SetObjectData(file, (SerializationInfo)item2, context, selector);
				}
			}
		}
		if (!infoHelper.Contains("ComplianceTag") && !infoHelper.Contains("ComplianceFlags"))
		{
			return;
		}
		string text = infoHelper.Info.GetString("ComplianceTag");
		int result = 0;
		int result2 = 0;
		DateTime complianceTagWrittenTime = DateTime.MinValue;
		if (file == null || file.Item == null)
		{
			return;
		}
		if (!int.TryParse(infoHelper.Info.GetString("ComplianceFlags"), out result))
		{
			result = 0;
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (!int.TryParse(info.GetString("ComplianceTagUserId"), out result2))
			{
				result2 = 0;
			}
			if (infoHelper.Contains("ComplianceTagWrittenTime"))
			{
				complianceTagWrittenTime = info.GetDateTime("ComplianceTagWrittenTime");
			}
		}
		int complianceFlagsToClear = ~result;
		try
		{
			file.Item.SetListItemComplianceTagInternal(text, result, result2, complianceTagWrittenTime, complianceFlagsToClear);
		}
		catch (Exception exception)
		{
			settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, exception, throwNewException: false);
			if (settings.HaltOnNonfatalError)
			{
				throw;
			}
		}
	}

	private static void UpdateWebPartData(SPWeb web, SPFile file, SPLoggerObject loggerObject, string webPartXml, StreamingContext context, ISurrogateSelector selector, SPResourcePath fileServerRelativePath, Guid fileId, string linksXml, string originalParentWebUrl)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		if (webPartXml == null || file == null || importStreamingContext.Settings.IgnoreWebParts)
		{
			return;
		}
		XmlElement xmlElement = null;
		if (!string.IsNullOrEmpty(linksXml))
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(linksXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			xmlElement = (XmlElement)xmlDocument.FirstChild;
		}
		XmlDocument xmlDocument2 = new XmlDocument();
		using (XmlTextReader xmlTextReader2 = new XmlTextReader(new StringReader(webPartXml)))
		{
			xmlTextReader2.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument2.Load(xmlTextReader2);
		}
		WebPartSerializer webPartSerializer = new WebPartSerializer();
		importStreamingContext.Settings.Logger.Log(DeploymentLogSeverity.Progress, loggerObject, SPResource.GetString("ImportingWebParts"));
		foreach (XmlNode childNode in xmlDocument2.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("WebPart", value);
			serializationInfo.AddValue("FileUrl", SPResourcePath.GetDecodedUrlOrDefault(fileServerRelativePath));
			serializationInfo.AddValue("OriginalParentWebUrl", originalParentWebUrl);
			serializationInfo.AddValue("ParentWeb", web);
			serializationInfo.AddValue("SPLoggerObject", loggerObject);
			if (xmlElement != null)
			{
				serializationInfo.AddValue("Links", xmlElement);
			}
			webPartSerializer.SetObjectData(file, serializationInfo, context, selector);
		}
		loggerObject.Indention--;
		webPartSerializer.StopImport(importStreamingContext.ObjectManager, fileId);
	}

	private static void UpdatePersonalizationData(SPFile file, string personalizationXml, SPImportSettings settings, StreamingContext context, ISurrogateSelector selector)
	{
		if (personalizationXml == null || file == null || settings.IgnoreWebParts)
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(personalizationXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		PersonalizationSerializer personalizationSerializer = new PersonalizationSerializer();
		foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
		{
			XmlElement value = (XmlElement)childNode;
			SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
			serializationInfo.AddValue("Personalization", value);
			personalizationSerializer.SetObjectData(file, serializationInfo, context, selector);
		}
	}

	internal static SPFile CreateOrUpdateFileVersions(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, ref SPResourcePath fileUrl, bool fileExistsInDb, SerializationInfoHelper infoHelper, StreamingContext context)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		ArrayList fileVersionList = GetFileVersionList(infoHelper);
		SPFile sPFile = null;
		bool isFirstVersion = true;
		foreach (object item in fileVersionList)
		{
			SerializationInfo serializationInfo = (SerializationInfo)item;
			if (infoHelper.Contains("SetupPath") && !infoHelper.Contains("IsGhosted"))
			{
				string value = serializationInfo.GetString("SetupPath");
				if (!string.IsNullOrEmpty(value))
				{
					serializationInfo.AddValue("IsGhosted", value: true);
				}
			}
			string value2 = infoHelper.Info.GetString("Url");
			SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
			if (!serializationInfoHelper.Contains("WebRelativeFileUrl"))
			{
				serializationInfo.AddValue("WebRelativeFileUrl", value2);
				serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
			}
			if (serializationInfoHelper.Contains("FailureMessage"))
			{
				string message = SPResource.GetString("ImportedItemFailedOnExport", serializationInfo.GetString("FailureMessage"));
				objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, message);
				continue;
			}
			if (infoHelper.Contains("ParentId") && !serializationInfoHelper.Contains("ParentId"))
			{
				serializationInfo.AddValue("ParentId", infoHelper.Info.GetString("ParentId"));
			}
			sPFile = CreateOrUpdateFile(fileOrListItem, loggerObject, web, id, ref fileUrl, fileExistsInDb, isFirstVersion, infoHelper.Contains("WebParts"), serializationInfoHelper, serializationInfoHelper, context);
			if (sPFile != null)
			{
				isFirstVersion = false;
				fileExistsInDb = true;
				DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(objectManager.ImportSettings);
				continue;
			}
			break;
		}
		return sPFile;
	}

	internal static SPFile CreateOrUpdateFileVersion(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, ref SPResourcePath fileUrl, bool fileExistsInDb, string version, bool isFirstVersion, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, StreamingContext context, ISurrogateSelector selector)
	{
		ArrayList fileVersionList = GetFileVersionList(infoHelper);
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		ImportObjectManager objectManager = importStreamingContext.ObjectManager;
		SPImportSettings settings = importStreamingContext.Settings;
		string empty = string.Empty;
		string originalParentWebUrl = null;
		if (infoHelper.Contains("ParentWebUrl"))
		{
			originalParentWebUrl = infoHelper.Info.GetString("ParentWebUrl");
		}
		SerializationInfoHelper listItemVersionInfo = GetListItemVersionInfo(version, infoHelperListitem);
		SPFile sPFile = null;
		bool flag = false;
		foreach (object item in fileVersionList)
		{
			SerializationInfo serializationInfo = (SerializationInfo)item;
			string text = serializationInfo.GetString("Version");
			if (string.Compare(text, version, StringComparison.OrdinalIgnoreCase) != 0)
			{
				continue;
			}
			flag = true;
			if (infoHelper.Contains("SetupPath") && !infoHelper.Contains("IsGhosted"))
			{
				string value = serializationInfo.GetString("SetupPath");
				if (!string.IsNullOrEmpty(value))
				{
					serializationInfo.AddValue("IsGhosted", value: true);
				}
			}
			objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.None, loggerObject, SPResource.GetString("ExportingFileVersion", SPResource.GetString("Importing"), text));
			string value2 = infoHelper.Info.GetString("Url");
			SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
			if (!serializationInfoHelper.Contains("WebRelativeFileUrl"))
			{
				serializationInfo.AddValue("WebRelativeFileUrl", value2);
				serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
			}
			if (serializationInfoHelper.Contains("FailureMessage"))
			{
				string message = SPResource.GetString("ImportedItemFailedOnExport", serializationInfo.GetString("FailureMessage"));
				objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, message);
				continue;
			}
			if (infoHelper.Contains("ParentId") && !serializationInfoHelper.Contains("ParentId"))
			{
				serializationInfo.AddValue("ParentId", infoHelper.Info.GetString("ParentId"));
			}
			sPFile = CreateOrUpdateFile(fileOrListItem, loggerObject, web, id, ref fileUrl, fileExistsInDb, isFirstVersion, infoHelper.Contains("WebParts"), serializationInfoHelper, (listItemVersionInfo != null) ? listItemVersionInfo : serializationInfoHelper, context);
			if (sPFile == null)
			{
				break;
			}
			if (serializationInfoHelper.Contains("WebParts") && !settings.IgnoreWebParts)
			{
				string text2 = serializationInfo.GetString("WebParts");
				if (!string.IsNullOrEmpty(text2))
				{
					UpdateWebPartData(web, sPFile, loggerObject, text2, context, selector, (fileUrl == null) ? sPFile.ServerRelativePath : fileUrl, id, empty, originalParentWebUrl);
				}
			}
			fileExistsInDb = true;
			DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(objectManager.ImportSettings);
		}
		if (!flag)
		{
			string message2 = string.Format(CultureInfo.InvariantCulture, "Warning: Cannot import version {0} in the current package.", new object[1] { version });
			objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, message2);
			return null;
		}
		return sPFile;
	}

	private static SerializationInfoHelper GetListItemVersionInfo(string version, SerializationInfoHelper infoHelperListitem)
	{
		SerializationInfoHelper result = null;
		if (infoHelperListitem != null)
		{
			string s = infoHelperListitem.Info.GetString("Versions");
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(s)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlElement xmlElement = (XmlElement)childNode;
				SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
				foreach (XmlAttribute attribute2 in xmlElement.Attributes)
				{
					serializationInfo.AddValue(attribute2.Name, attribute2.Value);
				}
				string attribute = xmlElement.GetAttribute("Version");
				if (string.Compare(attribute, version, StringComparison.OrdinalIgnoreCase) == 0)
				{
					result = new SerializationInfoHelper(serializationInfo);
					break;
				}
			}
		}
		return result;
	}

	private static void UpdateLinks(SPFile file, SPLoggerObject loggerObject, string linksXml, StreamingContext context, ISurrogateSelector selector)
	{
		ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
		if (linksXml != null && file != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(linksXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			LinkSerializer linkSerializer = new LinkSerializer();
			SerializationInfo serializationInfo = new SerializationInfo(typeof(SPLinkCollection), new FormatterConverter());
			serializationInfo.AddValue("Links", xmlDocument);
			serializationInfo.AddValue("SPLoggerObject", loggerObject);
			importStreamingContext.Settings.Logger.Log(DeploymentLogSeverity.Progress, loggerObject, string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[2]
			{
				SPResource.GetString("Importing"),
				SPResource.GetString("ListItemTypeLinks")
			}));
			linkSerializer.SetObjectData(file, serializationInfo, context, selector);
			loggerObject.Indention--;
		}
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		ExportObject exportObject = obj as ExportObject;
		InitializeExport(info, context.Context as ExportStreamingContext);
		InitializeLoggerObject(SPDeploymentObjectType.File, exportObject);
		ExportDataFileManager exportFileManager = base.ExportContext.ExportFileManager;
		int index = 0;
		DataRow dataRow = exportObject.DataSet.Tables[index].Rows[exportObject.DataSetRow];
		SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		if (web == null || !SecurityCheck.OnFileExport(base.ExportContext, dataRow.ItemArray[25]))
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		if (26 < dataRow.ItemArray.Length && (int)dataRow.ItemArray[26] != 0)
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		int num = (int)dataRow.ItemArray[11];
		long num2 = 0L;
		if (!dataRow.IsNull(24))
		{
			num2 = Convert.ToInt64(dataRow.ItemArray[24]);
		}
		byte b = (byte)dataRow.ItemArray[22];
		object obj2 = dataRow.ItemArray[16];
		string text = string.Empty;
		string setupPathUser = string.Empty;
		byte setupPathVersion = 0;
		if (obj2 != null)
		{
			text = obj2.ToString();
		}
		bool flag = false;
		if (web.Site.ContentDatabase.SupportsNoExecuteFlag)
		{
			int num3 = (int)dataRow.ItemArray[27];
			flag = ((ulong)num3 & 0x1000000uL) == 16777216;
		}
		if (num == 1 && string.IsNullOrEmpty(text) && dataRow.ItemArray[7] != DBNull.Value)
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("FileImportExport", SPResource.GetString("Exporting"), exportObject.Url));
		if (IsAttachment(dataRow.ItemArray[14].ToString()))
		{
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.None, base.LoggerObject, SPResource.GetString("ListItemExportsAttachment"));
			exportObject.IgnoreForExport = true;
			return;
		}
		if (!dataRow.IsNull(17))
		{
			setupPathUser = dataRow.ItemArray[17].ToString();
		}
		if (!dataRow.IsNull(18))
		{
			setupPathVersion = (byte)dataRow.ItemArray[18];
		}
		string url = exportObject.Url;
		Guid empty = Guid.Empty;
		string text2 = SPUtility.ConvertToServiceRelUrl(url, web.ServerRelativeUrl);
		info.AddValue("Url", text2);
		info.AddValue("Id", exportObject.Id);
		info.AddValue("ParentWebId", web.ID);
		info.AddValue("ParentWebUrl", web.ServerRelativeUrl);
		info.AddValue("Name", dataRow.ItemArray[15]);
		info.AddValue("ListItemIntId", dataRow.ItemArray[7]);
		if (!(dataRow.ItemArray[4] is DBNull))
		{
			empty = new Guid(dataRow.ItemArray[4].ToString());
			info.AddValue("ListId", empty);
		}
		info.AddValue("ParentId", dataRow.ItemArray[5]);
		info.AddValue("TimeCreated", dataRow.ItemArray[12]);
		info.AddValue("TimeLastModified", dataRow.ItemArray[13]);
		string value = dataRow.ItemArray[10].ToString();
		info.AddValue("Version", value);
		info.AddValue("CheckinComment", dataRow.ItemArray[19]);
		if (flag)
		{
			info.AddValue("NoExecute", value: true);
		}
		if (!web.Site.ContentDatabase.SupportsFolderComplianceTag)
		{
			string empty2 = string.Empty;
			int num4 = 0;
			int num5 = 0;
			DateTime minValue = DateTime.MinValue;
			if (web.Site.ContentDatabase.SupportsPrimeForComplianceTag)
			{
				object obj3 = dataRow.ItemArray[28];
				object obj4 = dataRow.ItemArray[29];
				object obj5 = dataRow.ItemArray[30];
				object obj6 = dataRow.ItemArray[31];
				if (obj3 != null && obj3 != DBNull.Value)
				{
					empty2 = obj3.ToString();
					info.AddValue("ComplianceTag", empty2);
				}
				if (obj4 != null && obj4 != DBNull.Value)
				{
					num4 = (int)obj4;
					info.AddValue("ComplianceFlags", num4);
				}
				if (obj5 != null && obj5 != DBNull.Value)
				{
					num5 = (int)obj5;
					info.AddValue("ComplianceTagUserId", num5);
				}
				if (obj6 != null && obj6 != DBNull.Value)
				{
					minValue = (DateTime)obj6;
					info.AddValue("ComplianceTagWrittenTime", minValue);
				}
			}
		}
		if (num2 >= LargeFileThreshold && base.ExportSettings.MigrationType == SPMigrationType.Copy && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationLargeFileImport))
		{
			string strMessage = SPResource.GetString("FileTooLargeException");
			SPException ex = new SPException(strMessage, (int)SPWin32ErrorHelper.HresultFromWin32(24u));
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			info.AddValue("FailureMessage", ex.Message);
			return;
		}
		DataRow[] childRows = dataRow.GetChildRows("FileVersionRelation");
		DataRow[] childRows2 = dataRow.GetChildRows("FileDocsRelation");
		int num6 = childRows.Length + childRows2.Length;
		bool containsMinor = false;
		if ((base.ExportSettings.IncludeVersions == SPIncludeVersions.CurrentVersion && childRows2.Length == 1) || base.ExportSettings.IncludeVersions == SPIncludeVersions.LastMajor || num6 == 1)
		{
			int num7 = (int)dataRow.ItemArray[9];
			if (base.ExportSettings.IncludeVersions == SPIncludeVersions.LastMajorAndMinor && num7 % SPFile.MAX_MINORVERSION != 0 && num7 > SPFile.MAX_MINORVERSION)
			{
				base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("ExportMinorWitnNoMajor"));
			}
			SaveFile(info, exportFileManager, web, num == 1, text, setupPathUser, setupPathVersion, text2, num2, b);
			if (b == 2)
			{
				containsMinor = true;
			}
			HandleMetaInfo(base.ExportObjectManager, web, dataRow.ItemArray[8], info);
		}
		else
		{
			GetFileVersionsFromDataSet(dataRow, base.ExportSettings, info, out containsMinor);
		}
		GetWebPartDataFromDataSet(dataRow, base.ExportSettings, bUseWebPartVersion: false, info, containsMinor);
		GetPersonalizationsDataFromDataSet(dataRow, info);
		GetLinksFromDataSet(dataRow, base.ExportSettings, info, containsMinor);
		GetDocVersionEventsFromDataSet(web, dataRow, base.ExportSettings, info, containsMinor);
	}

	private static bool IsAttachment(string dirName)
	{
		if (string.IsNullOrEmpty(dirName) || dirName.Length < "Attachments".Length + 2 || dirName.IndexOf("Attachments", StringComparison.OrdinalIgnoreCase) <= 0)
		{
			return false;
		}
		int num = dirName.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
		if (num <= 0)
		{
			return false;
		}
		string s = dirName.Substring(num + 1);
		dirName = dirName.Substring(0, num);
		if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out var _))
		{
			return false;
		}
		num = dirName.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
		if (num <= 0)
		{
			return false;
		}
		string text = dirName.Substring(num + 1);
		dirName = dirName.Substring(0, num);
		return text.Equals("Attachments");
	}

	internal static void GetWebPartDataFromDataSet(DataRow fileMetaData, SPExportSettings settings, bool bUseWebPartVersion, SerializationInfo info, bool containsMinor)
	{
		ArrayList arrayList = null;
		DataRow[] array = ((!bUseWebPartVersion) ? fileMetaData.GetChildRows("WebPartRelation") : fileMetaData.GetChildRows("WebPartVersionRelation"));
		if (array.Length <= 0)
		{
			return;
		}
		arrayList = new ArrayList();
		DataRow[] array2 = array;
		foreach (DataRow dataRow in array2)
		{
			byte b = (byte)dataRow.ItemArray[18];
			if (b != 1 || !containsMinor || settings.IncludeVersions != SPIncludeVersions.CurrentVersion)
			{
				arrayList.Add(dataRow);
			}
		}
		if (arrayList.Count > 0)
		{
			info.AddValue("WebParts", arrayList, typeof(DeploymentWebPartCollection));
		}
	}

	private static void GetPersonalizationsDataFromDataSet(DataRow fileMetaData, SerializationInfo info)
	{
		DataRow[] childRows = fileMetaData.GetChildRows("PersonalizationsRelation");
		if (childRows.Length > 0)
		{
			ArrayList arrayList = new ArrayList();
			DataRow[] array = childRows;
			foreach (DataRow value in array)
			{
				arrayList.Add(value);
			}
			if (arrayList.Count > 0)
			{
				info.AddValue("Personalizations", arrayList, typeof(SPPersonalizationCollection));
			}
		}
	}

	private static void GetLinksFromDataSet(DataRow fileMetaData, SPExportSettings settings, SerializationInfo info, bool containsMinor)
	{
		DataRow[] childRows = fileMetaData.GetChildRows("FileLinksRelation");
		ArrayList arrayList = null;
		if (childRows.Length <= 0)
		{
			return;
		}
		arrayList = new ArrayList();
		DataRow[] array = childRows;
		foreach (DataRow dataRow in array)
		{
			if (containsMinor && settings.IncludeVersions == SPIncludeVersions.CurrentVersion && !dataRow.IsNull(9))
			{
				byte b = (byte)dataRow.ItemArray[9];
				if (b == 1)
				{
					continue;
				}
			}
			arrayList.Add(dataRow);
		}
		if (arrayList.Count > 0)
		{
			info.AddValue("Links", arrayList, typeof(SPLinkCollection));
		}
	}

	private static void GetDocVersionEventsFromDataSet(SPWeb parentWeb, DataRow fileData, SPExportSettings settings, SerializationInfo info, bool containsMinor)
	{
		if (parentWeb != null && !parentWeb.Site.ContentDatabase.SupportsDocVersionEventsImportExport)
		{
			ULS.SendTraceTag(6149975u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Current database has not yet been upgraded to a version supporting version events.");
			return;
		}
		DataRow[] childRows = fileData.GetChildRows("FileVersionEventsRelation");
		if (childRows == null || childRows.Length <= 0)
		{
			return;
		}
		ArrayList arrayList = new ArrayList();
		DataRow[] array = childRows;
		foreach (DataRow dataRow in array)
		{
			if (containsMinor && settings.IncludeVersions == SPIncludeVersions.CurrentVersion && !dataRow.IsNull(6))
			{
				byte b = (byte)dataRow.ItemArray[6];
				if (b == 1)
				{
					continue;
				}
			}
			arrayList.Add(dataRow);
		}
		if (arrayList.Count > 0)
		{
			info.AddValue("VersionEvents", arrayList, typeof(SPFileVersionEventCollection));
		}
	}

	private SPWeb GetParentWeb(SerializationInfoHelper infoHelper)
	{
		SerializationInfo info = infoHelper.Info;
		Guid parentWebId = new Guid(info.GetString("ParentWebId"));
		Guid fileId = new Guid(info.GetString("Id"));
		string fileUrl = info.GetString("Url");
		string parentWebUrl = null;
		if (infoHelper.Contains("ParentWebUrl"))
		{
			parentWebUrl = info.GetString("ParentWebUrl");
		}
		Guid parentId = new Guid(info.GetString("ParentId"));
		Guid listId = Guid.Empty;
		if (infoHelper.Contains("ListId"))
		{
			listId = new Guid(infoHelper.Info.GetString("ListId"));
		}
		return GetParentWeb(parentWebId, fileId, fileUrl, parentId, parentWebUrl, listId);
	}

	private SPWeb GetParentWeb(Guid parentWebId, Guid fileId, string fileUrl, Guid parentId, string parentWebUrl, Guid listId)
	{
		SPWeb sPWeb = null;
		string text = null;
		if (!base.ImportObjectManager.IsSystemObject(parentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
		{
			sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
		}
		else
		{
			text = GetParentUrl(fileId, parentId, listId, base.ImportObjectManager);
			if (text != null)
			{
				sPWeb = base.ImportObjectManager.GetParentWeb(text, typeof(SPFolder));
			}
			if (text == null || sPWeb == null)
			{
				sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
				if (sPWeb == null && parentWebUrl != null)
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
					sPWeb = base.ImportObjectManager.GetWeb(text);
				}
			}
		}
		if (sPWeb == null)
		{
			string text2 = SPResource.GetString("FileObject");
			if (text == null)
			{
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
			}
			SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", text2, fileUrl, text));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			throw ex;
		}
		return sPWeb;
	}

	internal static string GetParentUrl(Guid fileId, Guid parentId, Guid listId, ImportObjectManager importObjectManager)
	{
		return GetParentUrl(fileId, Guid.Empty, parentId, listId, importObjectManager);
	}

	internal static string GetParentUrl(Guid fileId, Guid listItemGuid, Guid parentId, Guid listId, ImportObjectManager importObjectManager)
	{
		string text = null;
		text = importObjectManager.GetTargetParentUrl(fileId, parentId);
		if (text == null)
		{
			text = importObjectManager.GetTargetParentUrl(listItemGuid, parentId);
		}
		if (text == null && listId != Guid.Empty)
		{
			text = importObjectManager.GetTargetParentUrl(listId, Guid.Empty);
			if (text == null)
			{
				foreach (KeyValuePair<Guid, SPImportObject> item in importObjectManager.RootObjectMap)
				{
					SPImportObject value = item.Value;
					if (value.Type == SPDeploymentObjectType.ListItem && value.ParentId == listId)
					{
						text = value.TargetParentUrl;
						if (!importObjectManager.SourceIdToDestUrlMap.ContainsKey(listId))
						{
							importObjectManager.MapObjectUrl(listId, SPResourcePath.FromDecodedUrl(text));
						}
						break;
					}
				}
			}
		}
		return text;
	}

	private SPFile GetFile(SPWeb parentWeb, out bool isDeleted, out bool fileExistsInDb, out SPResourcePath destFilePath)
	{
		SerializationInfo info = base.InfoHelper.Info;
		string fileUrl = info.GetString("Url");
		Guid fileId = new Guid(info.GetString("Id"));
		Guid parentId = new Guid(info.GetString("ParentId"));
		Guid listId = Guid.Empty;
		if (base.InfoHelper.Contains("ListId"))
		{
			listId = new Guid(base.InfoHelper.Info.GetString("ListId"));
		}
		return GetFile(parentWeb, fileId, fileUrl, parentId, listId, out isDeleted, out fileExistsInDb, out destFilePath);
	}

	private SPFile GetFile(SPWeb parentWeb, Guid fileId, string fileUrl, Guid parentId, Guid listId, out bool isDeleted, out bool fileExistsInDb, out SPResourcePath destFilePath)
	{
		SPFile sPFile = null;
		if (string.IsNullOrEmpty(fileUrl) && parentWeb.IsRootWeb)
		{
			throw new ArgumentNullException("fileUrl");
		}
		fileExistsInDb = false;
		isDeleted = false;
		Guid destFileId = Guid.Empty;
		string fileUrl2 = GetFileUrl(parentWeb, fileId, Guid.Empty, fileUrl, parentId, listId, base.ImportObjectManager);
		destFilePath = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FileSourcePathKillSwtich, "12/05/2016", "FileSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(fileUrl2) : SPResourcePath.FromLegacyUrl(fileUrl2));
		if (!IsSystemFile(fileId) && base.ImportSettings.RetainObjectIdentity)
		{
			fileExistsInDb = FindFileInDatabase(parentWeb, fileId, null, deleteRecycleBinItems: true, out isDeleted, out destFileId);
			if (fileExistsInDb)
			{
				sPFile = new SPFile(parentWeb, destFileId);
				destFilePath = sPFile.ServerRelativePath;
			}
			else
			{
				sPFile = new SPFile(parentWeb, fileId);
			}
		}
		else
		{
			sPFile = new SPFile(parentWeb, parentWeb.GetWebRelativeUrlFromUrl(destFilePath, includeQueryString: true, canonicalizeUrl: false));
			fileExistsInDb = FindFileInDatabase(parentWeb, Guid.Empty, destFilePath, deleteRecycleBinItems: false, out isDeleted, out destFileId);
		}
		if (fileExistsInDb)
		{
			if (destFileId != fileId)
			{
				base.ImportObjectManager.MapObjectId(fileId, destFileId);
			}
		}
		else if (!base.ImportSettings.RetainObjectIdentity)
		{
			base.ImportObjectManager.MapObjectId(fileId, Guid.NewGuid());
		}
		return sPFile;
	}

	private bool IsSystemFile(Guid fileId)
	{
		return IsSystemFile(base.ImportObjectManager, fileId);
	}

	internal static bool IsSystemFile(ImportObjectManager objectManager, Guid fileId)
	{
		if (!objectManager.IsSystemObject(fileId, SPObjectType.File))
		{
			return objectManager.IsSystemObject(fileId, SPObjectType.DocLibFile);
		}
		return true;
	}

	private bool FindFileInDatabase(SPWeb parentWeb, Guid fileId, SPResourcePath destFilePath, bool deleteRecycleBinItems, out bool isDeleted, out Guid destFileId)
	{
		SqlSession sqlSession = base.ImportObjectManager.SqlSession;
		if (!SPResourcePath.IsNullOrEmpty(destFilePath))
		{
			if (!destFilePath.DecodedUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				destFilePath = base.ImportObjectManager.CombineUrl(parentWeb.ServerRelativePath, destFilePath);
			}
			destFilePath = SPUtility.ConvertToServiceRelUrl(destFilePath, SPResourcePath.DirectorySeparator);
		}
		bool flag = false;
		using SqlCommand sqlCommand = GetCommandToSearchFile();
		sqlCommand.Parameters["@SiteId"].Value = parentWeb.Site.ID;
		sqlCommand.Parameters["@WebId"].Value = parentWeb.ID;
		sqlCommand.Parameters["@DocId"].Value = ((fileId == Guid.Empty) ? DBNull.Value : ((object)fileId));
		string text = SPResourcePath.ToDecodedUrl(destFilePath);
		sqlCommand.Parameters["@Url"].Value = ((text == null) ? ((IConvertible)DBNull.Value) : ((IConvertible)text));
		if (deleteRecycleBinItems)
		{
			sqlCommand.Parameters["@DeleteRecycleBinItems"].Value = 1;
		}
		sqlSession.ExecuteNonQuery(sqlCommand);
		object value = sqlCommand.Parameters["@ReturnValue"].Value;
		int num = ((value != null) ? ((int)value) : 0);
		if (num == 80)
		{
			SPException ex = new SPException(SPResource.GetString("ImportGuidAlreadyExists"));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			throw ex;
		}
		isDeleted = (bool)sqlCommand.Parameters["@IsDeleted"].Value;
		destFileId = Guid.Empty;
		if (sqlCommand.Parameters["@DestDocId"].Value != DBNull.Value)
		{
			destFileId = (Guid)sqlCommand.Parameters["@DestDocId"].Value;
		}
		return (bool)sqlCommand.Parameters["@DocExists"].Value;
	}

	private static SqlCommand GetCommandToSearchFile()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "proc_FileExists ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@WebId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@Url", SqlDbType.NVarChar, SPGlobal.MAX_FULL_URL_LENGTH));
		sqlCommand.Parameters.Add(new SqlParameter("@DeleteRecycleBinItems", SqlDbType.Bit));
		sqlCommand.Parameters.Add(new SqlParameter("@IsDeleted", SqlDbType.Bit));
		sqlCommand.Parameters["@IsDeleted"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(new SqlParameter("@DocExists", SqlDbType.Bit));
		sqlCommand.Parameters["@DocExists"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(new SqlParameter("@DestDocId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@DestDocId"].Direction = ParameterDirection.Output;
		sqlCommand.Parameters.Add(new SqlParameter("@ReturnValue", SqlDbType.Int));
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		return sqlCommand;
	}

	internal static string GetFileUrl(SerializationInfoHelper infoHelper, SPWeb parentWeb, ImportObjectManager importObjectManager)
	{
		return GetFileUrl(infoHelper, Guid.Empty, parentWeb, importObjectManager);
	}

	internal static SPResourcePath GetFilePath(SerializationInfoHelper infoHelper, Guid listItemGuid, SPWeb parentWeb, ImportObjectManager importObjectManager)
	{
		if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FileSourcePathKillSwtich, "12/05/2016", "FileSourcePathKillSwtich"))
		{
			return SPResourcePath.FromDecodedUrl(GetFileUrl(infoHelper, listItemGuid, parentWeb, importObjectManager));
		}
		return SPResourcePath.FromLegacyUrl(GetFileUrl(infoHelper, listItemGuid, parentWeb, importObjectManager));
	}

	internal static string GetFileUrl(SerializationInfoHelper infoHelper, Guid listItemGuid, SPWeb parentWeb, ImportObjectManager importObjectManager)
	{
		string fileUrl = infoHelper.Info.GetString("Url");
		Guid fileId = new Guid(infoHelper.Info.GetString("Id"));
		Guid parentId = new Guid(infoHelper.Info.GetString("ParentId"));
		Guid listId = Guid.Empty;
		if (infoHelper.Contains("ListId"))
		{
			listId = new Guid(infoHelper.Info.GetString("ListId"));
		}
		return GetFileUrl(parentWeb, fileId, listItemGuid, fileUrl, parentId, listId, importObjectManager);
	}

	internal static string GetFileUrl(SPWeb parentWeb, Guid fileId, Guid listItemGuid, string fileUrl, Guid parentId, Guid listId, ImportObjectManager importObjectManager)
	{
		string text = null;
		text = importObjectManager.GetTargetUrl(fileId);
		if (text == null)
		{
			string parentUrl = GetParentUrl(fileId, listItemGuid, parentId, listId, importObjectManager);
			text = ((parentUrl == null) ? importObjectManager.CombineUrl(parentWeb.ServerRelativeUrl, fileUrl) : (parentUrl + Path.GetFileName(fileUrl)));
			importObjectManager.MapObjectUrl(fileId, SPResourcePath.FromDecodedUrl(text));
		}
		return text;
	}

	private static void GetFileVersionsFromDataSet(DataRow fileMetaData, SPExportSettings settings, SerializationInfo info, out bool containsMinor)
	{
		containsMinor = false;
		DataRow[] childRows = fileMetaData.GetChildRows("FileVersionRelation");
		DataRow[] childRows2 = fileMetaData.GetChildRows("FileDocsRelation");
		int num = childRows.Length + childRows2.Length;
		if (num <= 1)
		{
			return;
		}
		ArrayList arrayList = new ArrayList(num);
		bool flag = false;
		int num2 = (int)fileMetaData.ItemArray[9];
		if (settings.IncludeVersions == SPIncludeVersions.All)
		{
			DataRow[] array = childRows;
			foreach (DataRow dataRow in array)
			{
				if (!flag && num2 < (int)dataRow.ItemArray[1])
				{
					arrayList.Add(childRows2[0]);
					flag = true;
				}
				arrayList.Add(dataRow);
			}
		}
		if (settings.IncludeVersions != SPIncludeVersions.CurrentVersion && !flag)
		{
			byte b = (byte)childRows2[0].ItemArray[7];
			if (b == 2)
			{
				containsMinor = true;
			}
			arrayList.Add(childRows2[0]);
		}
		if (childRows2.Length > 1)
		{
			byte b2 = (byte)childRows2[1].ItemArray[7];
			if (b2 == 2)
			{
				containsMinor = true;
			}
			arrayList.Add(childRows2[1]);
		}
		if (arrayList.Count > 0)
		{
			info.AddValue("Versions", arrayList, typeof(SPFileVersionCollection));
		}
	}

	internal static int GetVersionFromVersionString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		string[] array = value.Split('.');
		if (array.Length != 2)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "value not #.#"));
		}
		int num = int.Parse(array[0], CultureInfo.InvariantCulture) * SPFile.MAX_MINORVERSION;
		int num2 = int.Parse(array[1], CultureInfo.InvariantCulture);
		return num + num2;
	}

	internal static void SplitPathAuthor(ref string setupPath, out string author)
	{
		string[] array = setupPath.Split('|');
		if (array.Length > 0)
		{
			setupPath = array[0];
		}
		if (array.Length > 1)
		{
			author = array[1];
		}
		else
		{
			author = string.Empty;
		}
	}

	internal static void AddUser(string username, string attributeName, ExportObjectManager objectManager, SerializationInfo info)
	{
		if (string.IsNullOrEmpty(username))
		{
			return;
		}
		if (int.TryParse(username, out var result))
		{
			info.AddValue(attributeName, result);
			return;
		}
		try
		{
			SPUser userByLogin = objectManager.GetUserByLogin(username);
			if (userByLogin != null)
			{
				info.AddValue(attributeName, userByLogin.ID);
			}
		}
		catch (SPException)
		{
		}
	}

	internal static void HandleMetaInfo(ExportObjectManager objectManager, SPWeb parentWeb, object metaInfoObject, SerializationInfo info)
	{
		MetaInfoHandler metaInfoHandler = null;
		if (metaInfoObject is DBNull)
		{
			return;
		}
		object unCompressListMetaInfoForExport = parentWeb.Request.GetUnCompressListMetaInfoForExport(parentWeb.Url, (byte[])metaInfoObject);
		metaInfoHandler = new MetaInfoHandler(unCompressListMetaInfoForExport);
		if (metaInfoHandler.Contains("vti_author"))
		{
			MetaInfoProperty metaInfoProperty = metaInfoHandler["vti_author"];
			if (metaInfoProperty != null)
			{
				string text = (string)metaInfoProperty.Value;
				if (text.IndexOf("\\\\", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = text.Replace("\\\\", "\\");
				}
				AddUser(text, "Author", objectManager, info);
			}
		}
		if (metaInfoHandler.Contains("vti_modifiedby"))
		{
			MetaInfoProperty metaInfoProperty2 = metaInfoHandler["vti_modifiedby"];
			if (metaInfoProperty2 != null)
			{
				string text2 = (string)metaInfoProperty2.Value;
				if (text2.IndexOf("\\\\", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text2 = text2.Replace("\\\\", "\\");
				}
				AddUser(text2, "ModifiedBy", objectManager, info);
			}
		}
		metaInfoHandler.ScrubClean();
		Hashtable hashtable = metaInfoHandler.ToDictionary();
		if (hashtable != null && hashtable.Count > 0)
		{
			info.AddValue("Properties", hashtable, typeof(Hashtable));
		}
	}

	internal void SaveFile(SerializationInfo info, ExportDataFileManager fileManager, SPWeb parentWeb, bool isGhosted, string setupPath, string setupPathUser, byte setupPathVersion, string webRelativeFileUrl, long size, byte level)
	{
		Stream stream = null;
		try
		{
			if (isGhosted)
			{
				info.AddValue("IsGhosted", value: true);
			}
			if (!string.IsNullOrEmpty(setupPath))
			{
				SplitPathAuthor(ref setupPath, out var author);
				info.AddValue("SetupPath", setupPath);
				if (2 <= setupPathVersion && setupPathVersion <= 16)
				{
					info.AddValue("SetupPathVersion", setupPathVersion);
				}
				if (string.IsNullOrEmpty(setupPathUser))
				{
					setupPathUser = author;
				}
				AddUser(setupPathUser, "SetupPathUser", base.ExportObjectManager, info);
			}
			if (isGhosted && !base.ExportSettings.ExportFrontEndFileStreams)
			{
				return;
			}
			if (size > 0)
			{
				try
				{
					stream = SPFile.GetFileStream(parentWeb, SPResourcePath.FromDecodedUrlUnsafe(webRelativeFileUrl), (SPFileLevel)level, (OpenBinaryFlags)2, null, out var _, out var _);
				}
				catch (Exception ex)
				{
					base.ExportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
					info.AddValue("FailureMessage", ex.Message);
					if (base.ExportSettings.HaltOnNonfatalError)
					{
						throw;
					}
					return;
				}
			}
			else
			{
				stream = new MemoryStream();
			}
			string value = fileManager.AddFile(stream);
			if (!string.IsNullOrEmpty(value))
			{
				info.AddValue("FileValue", value);
			}
		}
		finally
		{
			stream?.Close();
		}
	}

	protected override void DeleteObject(DeploymentObject deployObject)
	{
		SPFile sPFile = null;
		bool fileExistsInDb = false;
		bool isDeleted = false;
		base.ImportObjectManager.EnsureParentWebId(deployObject);
		if (deployObject.ParentWebId != Guid.Empty)
		{
			SPWeb parentWeb = GetParentWeb(deployObject.ParentWebId, deployObject.Id, deployObject.Url, deployObject.ParentId, deployObject.ParentWebUrl, Guid.Empty);
			SPResourcePath destFilePath = null;
			string fileUrl = deployObject.Url;
			if (deployObject.ParentWebUrl != "/" && deployObject.Url.StartsWith(deployObject.ParentWebUrl, StringComparison.OrdinalIgnoreCase))
			{
				fileUrl = deployObject.Url.Substring(deployObject.ParentWebUrl.Length);
			}
			sPFile = GetFile(parentWeb, deployObject.Id, fileUrl, deployObject.ParentId, Guid.Empty, out isDeleted, out fileExistsInDb, out destFilePath);
		}
		if (sPFile != null && fileExistsInDb && !isDeleted)
		{
			try
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("DeletingItem"));
				sPFile.Delete();
				return;
			}
			catch (Exception ex)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex.Message);
				if (base.ImportSettings.HaltOnNonfatalError)
				{
					throw;
				}
				return;
			}
		}
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", SPResource.GetString("FileObject"), deployObject.Id.ToString()));
	}

	private static Guid GetListId(SerializationInfoHelper infoHelper, SPWeb parentWeb, ImportObjectManager objectManager)
	{
		Guid empty = Guid.Empty;
		Guid guid = Guid.Empty;
		if (infoHelper.Contains("ListId"))
		{
			guid = objectManager.GetTargetId(new Guid(infoHelper.Info.GetString("ListId")));
		}
		if (!objectManager.IsSystemObject(guid, SPObjectType.List) && objectManager.ImportSettings.RetainObjectIdentity)
		{
			return guid;
		}
		Guid objectId = new Guid(infoHelper.Info.GetString("Id"));
		string dirName = objectManager.GetTargetParentUrl(objectId, guid);
		if (dirName == null)
		{
			string fileUrl = GetFileUrl(infoHelper, parentWeb, objectManager);
			Utility.SplitUrl(fileUrl, out dirName, out var _);
		}
		if (dirName != null)
		{
			if (!dirName.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				dirName = "/" + dirName;
			}
			string strUrl = SPUtility.ConvertToServiceRelUrl(dirName, parentWeb.ServerRelativeUrl);
			SPFolder folder = parentWeb.GetFolder(strUrl);
			empty = folder.ContainingDocumentLibrary;
			if (empty == Guid.Empty)
			{
				empty = folder.ParentListId;
			}
		}
		else
		{
			empty = objectManager.GetTargetId(guid);
		}
		return empty;
	}

	private static SPResourcePath RenameFileIfNeeded(SPFile file, SPLoggerObject loggerObject, SPResourcePath filePath, SPWeb parentWeb, SerializationInfoHelper infoHelper, ImportObjectManager importObjectManager)
	{
		bool flag = false;
		string text = SPResourcePath.ToDecodedUrl(filePath);
		string text2 = text;
		string text3 = null;
		string text4 = null;
		if (file == null)
		{
			return SPResourcePath.FromDecodedUrl(text2);
		}
		text4 = ((!infoHelper.Contains("WebRelativeFileUrl")) ? infoHelper.Info.GetString("Url") : infoHelper.Info.GetString("WebRelativeFileUrl"));
		Utility.SplitUrl(text4, out var dirName, out var leafName);
		string fullOrRelativeUri = SPUtility.ConvertToServiceRelUrl(text2, parentWeb.ServerRelativeUrl);
		Utility.SplitUrl(fullOrRelativeUri, out var dirName2, out var leafName2);
		if (importObjectManager.ImportSettings.RetainObjectIdentity && string.Compare(dirName, dirName2, StringComparison.OrdinalIgnoreCase) != 0)
		{
			dirName2 = dirName;
			text3 = dirName2 + '/' + leafName2;
			flag = true;
		}
		if (string.Compare(leafName, leafName2, StringComparison.OrdinalIgnoreCase) != 0)
		{
			text3 = dirName2 + '/' + leafName;
			flag = true;
		}
		if (flag)
		{
			text2 = ((text3.StartsWith("/", StringComparison.OrdinalIgnoreCase) || !(parentWeb.ServerRelativeUrl != "/")) ? (parentWeb.ServerRelativeUrl + text3) : (parentWeb.ServerRelativeUrl + "/" + text3));
			bool disableAfterEvents = false;
			try
			{
				disableAfterEvents = parentWeb.Request.SetDisableAfterEvents(importObjectManager.ImportSettings.SuppressAfterEvents);
				importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, SPResource.GetString("MovingObject", file.ServerRelativeUrl, text2));
				if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FileSourcePathKillSwtich, "12/05/2016", "FileSourcePathKillSwtich"))
				{
					file.MoveTo(SPResourcePath.FromDecodedUrl(text2), SPMoveOperations.None);
				}
				else
				{
					file.MoveTo(text2);
				}
			}
			catch (UnauthorizedAccessException innerEx)
			{
				SPException ex = new SPException(SPResource.GetString("AccessDenied"), innerEx);
				importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex, throwNewException: false);
				if (importObjectManager.ImportSettings.HaltOnWarning)
				{
					throw ex;
				}
			}
			catch (Exception exception)
			{
				importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, exception, throwNewException: false);
				if (importObjectManager.ImportSettings.HaltOnNonfatalError)
				{
					throw;
				}
			}
			finally
			{
				parentWeb.Request.SetDisableAfterEvents(disableAfterEvents);
			}
		}
		return SPResourcePath.FromDecodedUrl(text2);
	}
}
