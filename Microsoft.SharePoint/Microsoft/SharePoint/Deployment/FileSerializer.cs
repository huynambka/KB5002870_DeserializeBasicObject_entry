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

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x02001786 RID: 6022
	internal sealed class FileSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F9AB RID: 63915 RVA: 0x0061AC20 File Offset: 0x00618E20
		internal static FileInfo GetFileInfo(ImportStreamingContext importContext, string fileName)
		{
			ImportDataFileManager importFileManager = importContext.ImportFileManager;
			string dataFilePath = importFileManager.DataFilePath;
			string text = Path.Combine(dataFilePath, fileName);
			string fullPath = Path.GetFullPath(text);
			if (!fullPath.StartsWith(dataFilePath, StringComparison.OrdinalIgnoreCase))
			{
				throw new UnauthorizedAccessException(string.Format(CultureInfo.InvariantCulture, "The filename [{0}] is invalid.", new object[] { fileName }));
			}
			string text2 = Path.Combine(importFileManager.DataFilePath, fileName);
			return new FileInfo(text2);
		}

		// Token: 0x0600F9AC RID: 63916 RVA: 0x0061AC94 File Offset: 0x00618E94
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

		// Token: 0x0600F9AD RID: 63917 RVA: 0x0061ACE4 File Offset: 0x00618EE4
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			if (base.HandleDelete(obj as DeploymentObject))
			{
				return null;
			}
			Guid guid = new Guid(info.GetString("Id"));
			if (FileSerializer.IsListItem(base.InfoHelper))
			{
				base.ImportObjectManager.FileInfoCache.Add(guid, base.InfoHelper);
				return null;
			}
			string @string = info.GetString("Url");
			base.InitializeLoggerObject(SPDeploymentObjectType.File, "Url");
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingFromUrl", new object[] { @string }));
			if (base.InfoHelper.Contains("FailureMessage"))
			{
				string string2 = SPResource.GetString("ImportedItemFailedOnExport", new object[] { info.GetString("FailureMessage") });
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, string2);
				return null;
			}
			bool flag = false;
			bool flag2 = false;
			SPResourcePath spresourcePath = null;
			SPWeb parentWeb = this.GetParentWeb(base.InfoHelper);
			SPFile file = this.GetFile(parentWeb, out flag2, out flag, out spresourcePath);
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingToUrl", new object[] { SPResourcePath.GetDecodedUrlOrDefault(spresourcePath) }));
			Guid targetId = base.ImportObjectManager.GetTargetId(guid);
			if (this.ShouldImportFile(flag, flag2, parentWeb))
			{
				return FileSerializer.CreateOrUpdateFileAndAssocData(file, base.LoggerObject, parentWeb, targetId, ref spresourcePath, flag, base.InfoHelper, base.InfoHelper, context, selector);
			}
			if (!flag2)
			{
				return null;
			}
			return file;
		}

		// Token: 0x0600F9AE RID: 63918 RVA: 0x0061AE8C File Offset: 0x0061908C
		private static bool IsListItem(SerializationInfoHelper infoHelper)
		{
			bool flag = false;
			if (infoHelper.Contains("ListId") && infoHelper.Contains("ListItemIntId"))
			{
				int @int = infoHelper.Info.GetInt32("ListItemIntId");
				if (@int > 0)
				{
					flag = true;
				}
			}
			else if (infoHelper.Contains("ListId") && infoHelper.Contains("InDocumentLibrary"))
			{
				flag = true;
			}
			return flag;
		}

		// Token: 0x0600F9AF RID: 63919 RVA: 0x0061AEF0 File Offset: 0x006190F0
		private bool ShouldImportFile(bool fileExistsInDb, bool isDeleted, SPWeb web)
		{
			bool flag = true;
			SerializationInfo info = base.InfoHelper.Info;
			if (fileExistsInDb)
			{
				if (isDeleted)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, SPResource.GetString("ItemAlreadyExistsInRecycleBin", new object[0]));
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("ImportIgnoringItem", new object[0]));
					flag = false;
				}
				else if (base.ImportSettings.UpdateVersions == SPUpdateVersions.Ignore)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("IgnoringItem", new object[0]));
					flag = false;
				}
			}
			bool flag2 = false;
			string text = string.Empty;
			string text2 = null;
			bool flag3 = base.InfoHelper.Contains("Versions");
			if (base.InfoHelper.Contains("IsGhosted"))
			{
				flag2 = info.GetBoolean("IsGhosted");
			}
			if (base.InfoHelper.Contains("SetupPath"))
			{
				text = info.GetString("SetupPath");
			}
			if (base.InfoHelper.Contains("FileValue"))
			{
				text2 = info.GetString("FileValue");
			}
			if (!flag3 && string.IsNullOrEmpty(text2))
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("IgnoringItem", new object[0]));
				flag = false;
			}
			if (!SecurityCheck.OnFileImport(base.ImportContext, flag2 && !string.IsNullOrEmpty(text), fileExistsInDb, web, null))
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("AccessDenied", new object[0]));
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600F9B0 RID: 63920 RVA: 0x0061B094 File Offset: 0x00619294
		internal static SPFile CreateOrUpdateFileAndAssocData(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, ref SPResourcePath filePath, bool fileExistsInDb, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, StreamingContext context, ISurrogateSelector selector)
		{
			SPFile spfile;
			if (!infoHelper.Contains("Versions"))
			{
				spfile = FileSerializer.CreateOrUpdateFile(fileOrListItem, loggerObject, web, id, ref filePath, fileExistsInDb, true, false, infoHelper, infoHelperListitem, context);
			}
			else
			{
				spfile = FileSerializer.CreateOrUpdateFileVersions(fileOrListItem, loggerObject, web, id, ref filePath, fileExistsInDb, infoHelper, context);
			}
			if (spfile != null)
			{
				FileSerializer.UpdateFileAssocData(spfile, loggerObject, web, id, filePath, infoHelper, context, selector);
			}
			return spfile;
		}

		// Token: 0x0600F9B1 RID: 63921 RVA: 0x0061B0F4 File Offset: 0x006192F4
		internal static SPFile CreateOrUpdateFile(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, ref SPResourcePath filePath, bool fileExistsInDb, bool isFirstVersion, bool hasWebParts, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, StreamingContext context)
		{
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			SPImportSettings settings = importStreamingContext.Settings;
			SerializationInfo info = infoHelper.Info;
			new Guid(infoHelper.Info.GetString("Id"));
			bool flag = false;
			string text = string.Empty;
			SPFile spfile = fileOrListItem as SPFile;
			if (infoHelper.Contains("IsGhosted"))
			{
				flag = info.GetBoolean("IsGhosted");
			}
			if (infoHelper.Contains("SetupPath"))
			{
				text = info.GetString("SetupPath");
			}
			bool flag2 = FileSerializer.IsSystemFile(objectManager, id);
			if (FileSerializer.IsListItem(infoHelper) || fileOrListItem is SPListItem)
			{
				bool flag3;
				FileSerializer.CheckUpdateVersion(settings, flag2, ref fileExistsInDb, ref isFirstVersion, out flag3);
				if (flag3 && !FileSerializer.DeleteFileForOverride(loggerObject, web, filePath, settings))
				{
					fileExistsInDb = true;
					isFirstVersion = false;
					flag3 = false;
				}
				if (fileExistsInDb && hasWebParts)
				{
					string @string = info.GetString("Version");
					int versionFromVersionString = FileSerializer.GetVersionFromVersionString(@string);
					if (versionFromVersionString % SPFile.MAX_MINORVERSION == 0)
					{
						WebPartSerializer webPartSerializer = new WebPartSerializer();
						webPartSerializer.DeleteMinorWebParts(objectManager, id);
					}
				}
			}
			if (flag && !string.IsNullOrEmpty(text))
			{
				spfile = FileSerializer.SetGhostedFile(fileOrListItem, loggerObject, web, id, filePath, infoHelper, infoHelperListitem, fileExistsInDb, context);
				if (fileExistsInDb && settings.RetainObjectIdentity && spfile != null)
				{
					filePath = spfile.ServerRelativePath;
				}
			}
			else
			{
				spfile = FileSerializer.UploadFileData(fileOrListItem, loggerObject, web, id, filePath, fileExistsInDb, infoHelper, infoHelperListitem, FileSerializer.GetMetaInfo(infoHelper), context);
			}
			if (!filePath.DecodedUrl.Contains("/_w/") && !filePath.DecodedUrl.Contains("/_t/"))
			{
				filePath = FileSerializer.RenameFileIfNeeded(spfile, loggerObject, filePath, web, infoHelper, objectManager);
			}
			return spfile;
		}

		// Token: 0x0600F9B2 RID: 63922 RVA: 0x0061B298 File Offset: 0x00619498
		private static SPFile SetGhostedFile(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid existId, SPResourcePath fileUrl, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, bool fileExistsInDb, StreamingContext context)
		{
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			SPImportSettings settings = importStreamingContext.Settings;
			string @string = infoHelper.Info.GetString("SetupPath");
			SPListItem splistItem = fileOrListItem as SPListItem;
			byte b = (byte)web.Site.CompatibilityLevel;
			bool flag = false;
			Guid guid = Guid.Empty;
			if (!fileExistsInDb)
			{
				bool flag2 = false;
				bool useSecurityMappingDirectly = objectManager.ImportSettings.UseSecurityMappingDirectly;
				bool preserveDeletedUserMetadataReferences = objectManager.ImportSettings.PreserveDeletedUserMetadataReferences;
				try
				{
					try
					{
						int num = 0;
						string text = null;
						try
						{
							if (preserveDeletedUserMetadataReferences)
							{
								string string2 = infoHelper.Info.GetString("SetupPathUser");
								int num2 = Convert.ToInt32(string2, CultureInfo.InvariantCulture);
								ImportObjectManager.ImportUser importUser = objectManager.GetImportUser(num2);
								if (importUser != null)
								{
									num = importUser.DestId;
									text = importUser.Login;
								}
							}
							else
							{
								SPUser user = objectManager.GetUser(infoHelper, web, "SetupPathUser");
								if (user != null)
								{
									num = user.ID;
									text = user.LoginName;
								}
							}
						}
						catch (SPException ex)
						{
							ULS.SendTraceTag(2885656U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Author field for FileSerializer. UseSecurityMappingDirectly = {0}. {1}", new object[]
							{
								useSecurityMappingDirectly.ToString(),
								ex.ToString()
							});
							if (!useSecurityMappingDirectly)
							{
								throw;
							}
						}
						int num3 = 0;
						if (infoHelper.Contains("Version"))
						{
							string string3 = infoHelper.Info.GetString("Version");
							num3 = FileSerializer.GetVersionFromVersionString(string3);
						}
						MetaInfoHandler metaInfo = FileSerializer.GetMetaInfo(infoHelper);
						metaInfo.ScrubClean();
						string text2 = metaInfo.ToString();
						object obj = null;
						if (!string.IsNullOrEmpty(text2))
						{
							obj = web.Request.ParseMetaInfo(text2);
						}
						Guid guid2 = Guid.Empty;
						bool flag3 = false;
						SPResourcePath spresourcePath = web.Path;
						int num4 = 0;
						if (splistItem != null)
						{
							guid2 = splistItem.ParentList.ID;
							spresourcePath = web.GetWebRelativeUrlFromUrl(fileUrl, true, false);
							num4 = splistItem.ID;
							flag3 = true;
							web.Request.SetVar(web.Url, "IgnoreDeletedFields", "TRUE");
						}
						else
						{
							guid2 = FileSerializer.GetListId(infoHelper, web, objectManager);
						}
						if (!flag3 && guid2 != Guid.Empty)
						{
							string text3 = null;
							if (!objectManager.ListIdToRootFolderUrlMap.TryGetValue(guid2, out text3))
							{
								SqlSession sqlSession = objectManager.SqlSession;
								SqlParameter sqlParameter;
								using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_DeplGetDocLibRootFolderUrl(new Guid?(web.Site.ID), new Guid?(guid2), out sqlParameter))
								{
									sqlSession.ExecuteNonQuery(spsqlCommand);
									object value = sqlParameter.Value;
									text3 = value.ToString();
									objectManager.ListIdToRootFolderUrlMap[guid2] = text3;
								}
							}
							if (!string.IsNullOrEmpty(text3) && !fileUrl.DecodedUrl.StartsWith("/" + text3 + "/Forms/", StringComparison.OrdinalIgnoreCase))
							{
								flag3 = true;
								spresourcePath = web.GetWebRelativeUrlFromUrl(fileUrl, true, false);
							}
						}
						Guid guid3 = new Guid(infoHelper.Info.GetString("Id"));
						guid = objectManager.GetTargetId(guid3);
						flag2 = web.Request.SetDisableAfterEvents(objectManager.ImportSettings.SuppressAfterEvents);
						web.Request.SetGhostedFile(@string, b, num3, ref guid2, ref guid, num4, num, text, fileUrl.DecodedUrl, spresourcePath.DecodedUrl, flag3, true, false, obj, 0L);
					}
					catch (Exception ex2)
					{
						settings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, string.Format(CultureInfo.InvariantCulture, "Setup path: '{0}'; Setup Version:  '{1}'", new object[] { @string, b }));
						COMException ex3 = ex2 as COMException;
						if (ex3 != null && ex3.ErrorCode == -2147024816)
						{
							string text4 = "File already exists";
							settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, text4);
							ULS.SendTraceTag(18675273U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text4);
						}
						else
						{
							settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex2, false);
						}
						if (settings.HaltOnNonfatalError)
						{
							throw;
						}
						return null;
					}
					goto IL_04F9;
				}
				finally
				{
					web.Request.SetDisableAfterEvents(flag2);
				}
			}
			if (splistItem != null)
			{
				bool flag4 = false;
				if (infoHelper.Contains("Version"))
				{
					string string4 = infoHelper.Info.GetString("Version");
					int versionFromVersionString = FileSerializer.GetVersionFromVersionString(string4);
					if (versionFromVersionString % SPFile.MAX_MINORVERSION == 0)
					{
						flag4 = true;
					}
				}
				int id = splistItem.ID;
				object obj2 = null;
				object obj3 = null;
				if (@string != splistItem.File.SetupPath)
				{
					flag = true;
				}
				try
				{
					bool enableVersioning = splistItem.ParentList.EnableVersioning;
					splistItem.AddOrUpdateItem(false, false, false, !enableVersioning, true, flag4, false, false, Guid.Empty, ref id, ref obj2, ref obj3, settings.SuppressAfterEvents);
				}
				catch (Exception ex4)
				{
					settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex4, false);
					if (settings.HaltOnWarning)
					{
						throw;
					}
				}
			}
			try
			{
				SPFile spfile = fileOrListItem as SPFile;
				if (spfile == null)
				{
					SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(fileUrl, true, false);
					spfile = new SPFile(web, webRelativeUrlFromUrl);
				}
				if (@string != spfile.SetupPath)
				{
					flag = true;
				}
				spfile.RevertContentStream();
			}
			catch (Exception ex5)
			{
				settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex5, false);
				if (settings.HaltOnWarning)
				{
					throw;
				}
				return null;
			}
			IL_04F9:
			if (flag)
			{
				if (guid == Guid.Empty)
				{
					guid = existId;
				}
				FileSerializer.UploadFileData(fileOrListItem, loggerObject, web, guid, fileUrl, true, infoHelper, infoHelperListitem, FileSerializer.GetMetaInfo(infoHelper), context);
			}
			if (fileExistsInDb && settings.RetainObjectIdentity)
			{
				return new SPFile(web, existId);
			}
			return new SPFile(web, web.GetWebRelativeUrlFromUrl(fileUrl, true, false));
		}

		// Token: 0x0600F9B3 RID: 63923 RVA: 0x0061B88C File Offset: 0x00619A8C
		internal static SPUser GetUserFromXml(XmlElement element, SPImportSettings settings, SPWeb web, string attributeName, ImportObjectManager objectManager)
		{
			SPUser spuser = null;
			if (objectManager.ShouldImportAuthorEditorInfo() && element.HasAttribute(attributeName))
			{
				string attribute = element.GetAttribute(attributeName);
				int num = Convert.ToInt32(attribute, CultureInfo.InvariantCulture);
				int num2 = objectManager.ConvertToDestUserId(num);
				if (num2 != -1)
				{
					try
					{
						spuser = web.SiteUsers.GetByID(num2);
					}
					catch (SPException ex)
					{
						spuser = null;
						settings.Logger.Log(DeploymentLogSeverity.Warning, ex, false);
						if (settings.HaltOnWarning)
						{
							throw;
						}
					}
				}
			}
			return spuser;
		}

		// Token: 0x0600F9B4 RID: 63924 RVA: 0x0061B910 File Offset: 0x00619B10
		internal static int GetUserIdFromXml(XmlElement element, string attributeName)
		{
			int num = 0;
			if (element.HasAttribute(attributeName))
			{
				string attribute = element.GetAttribute(attributeName);
				num = Convert.ToInt32(attribute, CultureInfo.InvariantCulture);
			}
			return num;
		}

		// Token: 0x0600F9B5 RID: 63925 RVA: 0x0061B940 File Offset: 0x00619B40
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
			foreach (object obj in arrayList)
			{
				SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper((SerializationInfo)obj);
				MetaInfoProperty metaInfoProperty = new MetaInfoProperty(serializationInfoHelper);
				metaInfoHandler.Add(metaInfoProperty);
			}
			metaInfoHandler.ScrubClean();
			return metaInfoHandler;
		}

		// Token: 0x0600F9B6 RID: 63926 RVA: 0x0061B9F0 File Offset: 0x00619BF0
		internal static bool CheckInFile(SPFile file, SPLoggerObject loggerObject, int editorId, SPImportSettings settings)
		{
			if (file != null && file.Level == SPFileLevel.Checkout)
			{
				try
				{
					settings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, SPResource.GetString("PageStateWaitScreenCheckingIn", new object[0]));
					file.CheckIn(SPResource.GetString("DeploymentForcingCheckin", new object[0]), SPCheckinType.MinorCheckIn, true, editorId);
				}
				catch (Exception ex)
				{
					SPException ex2 = new SPException(SPResource.GetString("CannotForceCheckinFile", new object[0]), ex);
					settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex2, false);
					if (settings.HaltOnNonfatalError)
					{
						throw ex2;
					}
					return false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x0600F9B7 RID: 63927 RVA: 0x0061BA90 File Offset: 0x00619C90
		internal static SPFileStream GetTargetFileStream(SPImportSettings settings, FileInfo fileInfo, string fileValue, SPWeb web, SPLoggerObject loggerObject)
		{
			return FileSerializer.GetTargetFileStream(settings, fileInfo, fileValue, web, loggerObject, null);
		}

		// Token: 0x0600F9B8 RID: 63928 RVA: 0x0061BAA0 File Offset: 0x00619CA0
		internal static SPFileStream GetTargetFileStream(SPImportSettings settings, FileInfo fileInfo, string fileValue, SPWeb web, SPLoggerObject loggerObject, SerializationInfoHelper infoHelper)
		{
			SPFileStream spfileStream;
			using (Stream targetStream = FileSerializer.GetTargetStream(settings, fileInfo, fileValue, web, loggerObject, infoHelper))
			{
				spfileStream = SPFile.CloneStreamToSPFileStream(web, targetStream, targetStream.Length);
			}
			return spfileStream;
		}

		// Token: 0x0600F9B9 RID: 63929 RVA: 0x0061BAE8 File Offset: 0x00619CE8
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
			Stream stream = null;
			if (settings.UseBlob == BlobType.Blob)
			{
				if (string.IsNullOrEmpty(fileValue))
				{
					return new SPFileStream(web, 0);
				}
				try
				{
					string text = null;
					string text2 = null;
					if (infoHelper != null)
					{
						if (infoHelper.Contains("MD5Hash"))
						{
							text = infoHelper.Info.GetString("MD5Hash");
						}
						if (infoHelper.Contains("InitializationVector"))
						{
							text2 = infoHelper.Info.GetString("InitializationVector");
						}
					}
					DateTimeOffset? dateTimeOffset;
					string text3;
					long num;
					settings.AzureHelper.DownloadToStreamRequireSnapshot(web, settings.AzureContainerSourceUri, fileValue, text, text2, out stream, out dateTimeOffset, out text3, out num);
					settings.Logger.Log(DeploymentLogSeverity.Important, loggerObject, string.Format(CultureInfo.InvariantCulture, "{0}: SnapShotTime == {1}; MD5 == {2}; Size == {3} bytes", new object[] { fileValue, dateTimeOffset, text3, num }));
					return stream;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(6553802U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, fileValue + " : Streaming from blob failed unexpectedly with error {0}", new object[] { ex.ToString() });
					settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex, false);
					if (stream != null)
					{
						stream.Dispose();
					}
					return null;
				}
			}
			stream = fileInfo.OpenRead();
			if (!SPKillSwitch.IsActivated(new Guid("a6424897-0651-420a-a786-3f38d2177d1b"), "02/15/2018", "EncryptCopyLocalData") && settings.EncryptionMethod == SPMigrationJobEncryptionMethod.AES256CBC)
			{
				using (stream)
				{
					byte[] array = new byte[16];
					stream.Read(array, 0, array.Length);
					using (Aes aes = new AesCryptoServiceProvider())
					{
						aes.Key = settings.Key;
						aes.IV = array;
						using (CryptoStream cryptoStream = new CryptoStream(stream, aes.CreateDecryptor(), CryptoStreamMode.Read))
						{
							Stream stream3 = new MemoryStream();
							cryptoStream.CopyTo(stream3);
							stream3.Seek(0L, SeekOrigin.Begin);
							return stream3;
						}
					}
				}
			}
			return stream;
		}

		// Token: 0x0600F9BA RID: 63930 RVA: 0x0061BD30 File Offset: 0x00619F30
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
			SPFile spfile = fileOrListItem as SPFile;
			Stopwatch stopwatch = new Stopwatch();
			stopwatch.Start();
			using (Stream targetStream = FileSerializer.GetTargetStream(importSettings, fileInfo, fileValue, web, loggerObject, infoHelper))
			{
				stopwatch.Stop();
				long num = (long)stopwatch.Elapsed.TotalMilliseconds;
				if (importSettings.UseBlob == BlobType.File)
				{
					throw new NotImplementedException();
				}
				if (!isFirstVersion && !FileSerializer.CheckInFile(spfile, loggerObject, editorId, importSettings))
				{
					return null;
				}
				stopwatch.Restart();
				spfile = FileSerializer.CreateOrUpdateFileWithGuid(targetStream, loggerObject, web, fileId, filePath, authorId, authorLoginName, editorId, editorLoginName, checkinComment, timeCreated, timeLastModified, metaInfo, (int)targetStream.Length, iVersion, isFirstVersion, importSettings, listItemId, listInternalName, hasNoExecuteFlag, objectManager);
				stopwatch.Stop();
				if (spfile != null)
				{
					long num2 = (long)stopwatch.Elapsed.TotalMilliseconds;
					importSettings.Logger.Statistics.IncrementFileStats(targetStream.Length, num, num2);
					importSettings.Logger.RealTimeLogger.LogJobProgress(importSettings.Logger.Statistics);
				}
			}
			return spfile;
		}

		// Token: 0x0600F9BB RID: 63931 RVA: 0x0061BE68 File Offset: 0x0061A068
		private static SPFile CreateOrUpdateFileWithGuid(Stream spstm, SPLoggerObject loggerObject, SPWeb web, Guid fileId, SPResourcePath filePath, int authorId, string authorLoginName, int editorId, string editorLoginName, string checkinComment, DateTime timeCreated, DateTime timeLastModified, MetaInfoHandler metaInfo, int length, int iVersion, bool isFirstVersion, SPImportSettings settings, int listItemId, string listInternalName, bool hasNoExecuteFlag, ImportObjectManager objectManager)
		{
			SPFile spfile2;
			using (SPReliabilityMonitor spreliabilityMonitor = (settings.IsMigrationJob ? new SPReliabilityMonitor("FileSerializer_Create", TaggingUtilities.ReserveTag(6865954U), TaggingUtilities.ReserveTag(6865955U), TaggingUtilities.ReserveTag(6865984U), settings.JobId.ToString(), settings.SubscriptionId, null, null, SPLogType.Diagnostic, null) : null))
			{
				SPFile spfile = null;
				string text = metaInfo.ToString();
				object obj = null;
				if (!string.IsNullOrEmpty(text))
				{
					obj = web.Request.ParseMetaInfo(text);
				}
				SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(filePath, true, false);
				bool flag = false;
				try
				{
					if (settings.UserToken != null && settings.MigrationType == SPMigrationType.Copy && objectManager.ExportSettings.IncludeVersions != SPIncludeVersions.All && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
					{
						SPFileCollectionAddParameters spfileCollectionAddParameters = new SPFileCollectionAddParameters
						{
							LastModifiedTime = timeLastModified,
							PropertiesArray = obj,
							CheckInComment = checkinComment,
							Overwrite = false
						};
						spfile = web.Files.Add(webRelativeUrlFromUrl, spstm, spfileCollectionAddParameters);
						if (spfile.Item != null)
						{
							try
							{
								SPUser spuser = ((settings.MigrationType == SPMigrationType.Copy) ? web.CurrentUser : web.SiteUsers.GetByID(authorId));
								SPUser byID = web.SiteUsers.GetByID(editorId);
								spfile.Item[SPBuiltInFieldId.Author] = new SPFieldUserValue(web, spuser.ID, spuser.Name);
								spfile.Item[SPBuiltInFieldId.Editor] = new SPFieldUserValue(web, byID.ID, byID.Name);
								spfile.Item.SystemUpdate();
							}
							catch (Exception ex)
							{
								ULS.SendTraceTag(24654489U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, string.Format("Failed to set the author/editor for the file: {0}. Exception: {1}", spfile.Name, ex));
							}
						}
						if (spfileCollectionAddParameters.OutVirusCheckStatus != SPVirusCheckStatus.Clean && spfileCollectionAddParameters.OutVirusCheckStatus != SPVirusCheckStatus.Cleaned)
						{
							settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, spfileCollectionAddParameters.OutVirusCheckMessage);
							throw new SPException(spfileCollectionAddParameters.OutVirusCheckMessage);
						}
					}
					else
					{
						flag = web.Request.SetDisableAfterEvents(settings.SuppressAfterEvents);
						Stream stream = spstm;
						long num = spstm.Length;
						int num2 = length;
						int num3 = (settings.PreserveVersionHistory ? iVersion : 0);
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
									ULS.SendTraceTag(33854688U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Monitorable, string.Format("Unable to get user by login {0}. Use original file creator instead.", claimsUserLoginName));
								}
							}
						}
						bool flag2 = num3 % SPFile.MAX_MINORVERSION == 0;
						string text2 = Path.GetExtension(SPResourcePath.GetDecodedUrlOrDefault(filePath)).ToLowerInvariant();
						bool flag3 = FileSerializer.OneNoteExtensions.Contains(text2);
						bool flag4 = false;
						bool flag5 = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationLargeFileImport) && (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationEnableLargeFileImportForAll) || spstm.Length >= FileSerializer.LargeFileThreshold || (flag3 && !SPKillSwitch.IsActivated(new Guid("470f07b4-4071-4092-bb3f-ef5a44b417b8"), "11/30/2017", "UseSetStreamForOneNoteFiles"))) && (settings.UpdateVersions == SPUpdateVersions.Overwrite || settings.MigrationType == SPMigrationType.Copy);
						if (flag5)
						{
							stream = new MemoryStream(0);
							num = 0L;
							num2 = 0;
							num3 = (flag2 ? (num3 - 1) : num3);
							if (flag3)
							{
								flag4 = PackagingFormat.IsPackage(spstm);
								if (flag4)
								{
									stream = new MemoryStream(FileSerializer.ShreddedOneNoteSeedFileByteArray);
									num = stream.Length;
									num2 = (int)stream.Length;
								}
							}
						}
						uint num4;
						string text3;
						using (SPFileStream spfileStream = SPFile.CloneStreamToSPFileStream(web, stream, num))
						{
							Microsoft.SharePoint.CoordinatedStreamBuffer.ILockBytes lockBytes = spfileStream.LockBytes;
							web.Request.CreateOrUpdateFileAndItem(web.Url, SPResourcePath.GetDecodedUrlOrDefault(webRelativeUrlFromUrl), ref fileId, lockBytes, num2, isFirstVersion ? 0 : 1, authorLoginName, editorLoginName, authorId, editorId, num3, (timeCreated == DateTime.MinValue) ? null : ((ulong)timeCreated.Ticks), (timeLastModified == DateTime.MinValue) ? null : ((ulong)timeLastModified.Ticks), obj, checkinComment, listItemId, listInternalName, hasNoExecuteFlag ? 1 : 0, out num4, out text3);
						}
						if ((byte)num4 != 0 && (byte)num4 != 3)
						{
							settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, text3);
							throw new SPException(text3);
						}
						spfile = new SPFile(web, webRelativeUrlFromUrl);
						byte[] array = null;
						if (spfile != null && flag4)
						{
							array = spfile.OpenBinary();
						}
						if (flag5)
						{
							try
							{
								SPFileSaveBinaryParameters spfileSaveBinaryParameters = new SPFileSaveBinaryParameters
								{
									TimeCreated = timeCreated,
									UseTimeCreated = true,
									TimeLastModified = timeLastModified,
									UseTimeLastModified = true,
									CheckInComment = checkinComment,
									Properties = obj,
									CreateVersion = flag2,
									IsPublish = flag2,
									IsBackgroundSave = true,
									IsMigrate = true
								};
								long length2 = spstm.Length;
								long largeFileThreshold = FileSerializer.LargeFileThreshold;
								ULS.SendTraceTag(23725125U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Setting content stream.");
								if (spstm.CanSeek)
								{
									spstm.Seek(0L, SeekOrigin.Begin);
								}
								spfile.SetStream(null, spstm, spfileSaveBinaryParameters);
								if (spfileSaveBinaryParameters.OutVirusCheckStatus != SPVirusCheckStatus.Clean && spfileSaveBinaryParameters.OutVirusCheckStatus != SPVirusCheckStatus.Cleaned)
								{
									settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, spfileSaveBinaryParameters.OutVirusCheckMessage);
									throw new SPException(spfileSaveBinaryParameters.OutVirusCheckMessage);
								}
							}
							catch (Exception ex2)
							{
								if (spfile != null && spfile.Length == 0L)
								{
									ULS.SendTraceTag(23725126U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format("Failed to set stream for the new file. Delete the empty file. Exception: {0}", ex2));
									spfile.Delete();
								}
								else if (spfile != null && flag4)
								{
									try
									{
										byte[] array2 = spfile.OpenBinary();
										if (array2 != null && array != null && array2.Length == array.Length && PackagingFormat.IsPackage(spfile.OpenBinaryStream()) && array2.SequenceEqual<byte>(array))
										{
											spfile.Delete();
										}
									}
									catch (Exception ex3)
									{
										ULS.SendTraceTag(25003162U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format("Failed to delete the OneNote seed file. Exception: {0}", ex3));
									}
								}
								throw;
							}
							finally
							{
								if (flag5)
								{
									long length3 = spstm.Length;
									long largeFileThreshold2 = FileSerializer.LargeFileThreshold;
								}
							}
						}
					}
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.Success(new Dictionary<string, object>
						{
							{ "FileSize", length },
							{
								"FileExt",
								Path.GetExtension(spfile.Name)
							}
						});
					}
				}
				catch (UnauthorizedAccessException)
				{
					SPException ex4 = new SPException(SPResource.GetString("AccessDenied", new object[0]), -2147213285);
					DeploymentLogSeverity deploymentLogSeverity = DeploymentLogSeverity.Error;
					settings.Logger.Log(deploymentLogSeverity, loggerObject, ex4, false);
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6865985U), ex4, null);
					}
					if (settings.HaltOnWarning)
					{
						throw ex4;
					}
					spfile = null;
				}
				catch (Exception ex5)
				{
					if (spreliabilityMonitor != null)
					{
						if (DeploymentLogger.IsExpectedFailure(ex5))
						{
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6865986U), ex5, null);
						}
						else
						{
							spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6865987U), ex5, null);
						}
					}
					SPException ex6 = ex5 as SPException;
					if (ex6 != null)
					{
						int errorCode = ex6.ErrorCode;
						if (errorCode <= -2147024893)
						{
							if (errorCode != -2147352567 && errorCode != -2147286782)
							{
								if (errorCode != -2147024893)
								{
									goto IL_0856;
								}
								string text4 = string.Format(CultureInfo.InvariantCulture, "Check that both the path to the file at URL {0} and the parent folder exist", new object[] { webRelativeUrlFromUrl });
								settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, text4);
								ULS.SendTraceTag(23116002U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}\r\n{1}", new object[] { text4, ex5.StackTrace }));
								goto IL_08FF;
							}
						}
						else
						{
							if (errorCode != -2130575257)
							{
								if (errorCode == -2130246326)
								{
									goto IL_07D1;
								}
								if (errorCode != -2130245363)
								{
									goto IL_0856;
								}
							}
							if (webRelativeUrlFromUrl.DecodedUrl.Contains("/_w/") || webRelativeUrlFromUrl.DecodedUrl.Contains("/_t/"))
							{
								settings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, ex5, false);
								goto IL_08FF;
							}
							ULS.SendTraceTag(18675274U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, string.Format(CultureInfo.InvariantCulture, "File or folder already exists! Message: {0}", new object[] { ex5.Message }));
							throw;
						}
						IL_07D1:
						objectManager.SetRetryState(ex6.ErrorCode);
						goto IL_08FF;
						IL_0856:
						settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex5, false);
					}
					else if (ex5 is DirectoryNotFoundException)
					{
						string text5 = string.Format(CultureInfo.InvariantCulture, "The directory was not found; {0}; check that both the file at {1} and the parent folder exists", new object[] { ex5.Message, webRelativeUrlFromUrl });
						settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, text5);
						ULS.SendTraceTag(23116003U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, string.Format(CultureInfo.InvariantCulture, "{0}\r\n{1}", new object[] { text5, ex5.StackTrace }));
					}
					else
					{
						settings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex5, false);
					}
					IL_08FF:
					if (settings.HaltOnNonfatalError || DeploymentLogger.IsQuotaError(ex5))
					{
						throw;
					}
					spfile = null;
				}
				finally
				{
					if (settings.UserToken == null || settings.MigrationType != SPMigrationType.Copy || settings.IsMove || VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.CopyJobWithAdminAcct))
					{
						web.Request.SetDisableAfterEvents(flag);
					}
				}
				spfile2 = spfile;
			}
			return spfile2;
		}

		// Token: 0x0600F9BC RID: 63932 RVA: 0x0061C8B4 File Offset: 0x0061AAB4
		private static bool DeleteFileForOverride(SPLoggerObject loggerObject, SPWeb web, SPResourcePath fileUrl, SPImportSettings settings)
		{
			bool flag = false;
			bool flag2 = false;
			try
			{
				SPResourcePath webRelativeUrlFromUrl = web.GetWebRelativeUrlFromUrl(fileUrl, true, false);
				settings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, SPResource.GetString("DeletingItem", new object[0]));
				Guid empty = Guid.Empty;
				flag2 = web.Request.SetDisableAfterEvents(settings.SuppressAfterEvents);
				Guid guid;
				web.Request.DeleteUrl(web.Url, SPResourcePath.ToStorePath(webRelativeUrlFromUrl), DeleteFlags.DelFlag_None, null, 3U, ref empty, out guid);
				flag = true;
			}
			catch (Exception ex)
			{
				SPException ex2 = new SPException(SPResource.GetString("CannotDeleteFile", new object[0]), ex);
				settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex2, false);
				if (settings.HaltOnWarning)
				{
					throw ex2;
				}
				flag = false;
			}
			finally
			{
				web.Request.SetDisableAfterEvents(flag2);
			}
			return flag;
		}

		// Token: 0x0600F9BD RID: 63933 RVA: 0x0061C990 File Offset: 0x0061AB90
		internal static SPFile UploadFileData(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, SPResourcePath filePath, bool fileExistsInDb, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, MetaInfoHandler metaInfo, StreamingContext context)
		{
			SerializationInfo info = infoHelper.Info;
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			string @string = info.GetString("FileValue");
			FileInfo fileInfo = FileSerializer.GetFileInfo(importStreamingContext, @string);
			int num = 0;
			int num2 = 0;
			string text = null;
			string text2 = null;
			if (objectManager.ImportSettings.PreserveDeletedUserMetadataReferences)
			{
				ImportObjectManager.ImportUser importUser = objectManager.GetImportUser(infoHelperListitem, web, "Author");
				if (importUser != null)
				{
					num = importUser.DestId;
					text = importUser.Login;
				}
				ImportObjectManager.ImportUser importUser2 = objectManager.GetImportUser(infoHelperListitem, web, "ModifiedBy");
				if (importUser2 != null)
				{
					num2 = importUser2.DestId;
					text2 = importUser2.Login;
				}
			}
			else
			{
				SPUser user = objectManager.GetUser(infoHelperListitem, web, "Author");
				if (user != null)
				{
					num = user.ID;
					text = user.LoginName;
				}
				SPUser user2 = objectManager.GetUser(infoHelperListitem, web, "ModifiedBy");
				if (user2 != null)
				{
					num2 = user2.ID;
					text2 = user2.LoginName;
				}
			}
			DateTime dateTime = DateTime.MinValue;
			DateTime dateTime2 = DateTime.MinValue;
			string text3 = null;
			string string2 = info.GetString("Version");
			int versionFromVersionString = FileSerializer.GetVersionFromVersionString(string2);
			int num3 = 0;
			string text4 = null;
			SPListItem splistItem = fileOrListItem as SPListItem;
			bool flag = false;
			if (objectManager.ShouldImportAuthorEditorInfo())
			{
				if (splistItem != null)
				{
					dateTime2 = (DateTime)splistItem["Modified"];
				}
				else if (infoHelper.Contains("TimeLastModified"))
				{
					dateTime2 = info.GetDateTime("TimeLastModified");
				}
				if (splistItem != null)
				{
					dateTime = (DateTime)splistItem["Created"];
				}
				else if (infoHelper.Contains("TimeCreated"))
				{
					dateTime = info.GetDateTime("TimeCreated");
				}
			}
			if (infoHelper.Contains("CheckinComment"))
			{
				text3 = info.GetString("CheckinComment");
			}
			if (infoHelper.Contains("NoExecute") && !bool.TryParse(info.GetString("NoExecute"), out flag))
			{
				flag = false;
			}
			if (splistItem != null)
			{
				num3 = splistItem.ID;
				text4 = splistItem.ParentList.InternalName;
				string string3 = infoHelperListitem.Info.GetString("Version");
				if (!string2.Equals(string3))
				{
					SPException ex = new SPException(string.Format(CultureInfo.InvariantCulture, "Cannot import version {0} because only version {1} was exported.", new object[] { string3, string2 }));
					objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex, false);
					if (objectManager.ImportSettings.HaltOnNonfatalError)
					{
						throw ex;
					}
					return null;
				}
			}
			else
			{
				Guid listId = FileSerializer.GetListId(infoHelper, web, objectManager);
				if (!listId.Equals(Guid.Empty) && FileSerializer.IsListItem(infoHelper))
				{
					text4 = listId.ToString("B").ToUpper(CultureInfo.InvariantCulture);
				}
			}
			return FileSerializer.UploadFileData(fileOrListItem, loggerObject, web, id, filePath, fileInfo, @string, num, text, num2, text2, text3, dateTime, dateTime2, metaInfo, versionFromVersionString, !fileExistsInDb, num3, text4, flag, objectManager, infoHelper);
		}

		// Token: 0x0600F9BE RID: 63934 RVA: 0x0061CC64 File Offset: 0x0061AE64
		private static ArrayList GetFileVersionList(SerializationInfoHelper fileInfoHelper)
		{
			ArrayList arrayList;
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

		// Token: 0x0600F9BF RID: 63935 RVA: 0x0061CCB8 File Offset: 0x0061AEB8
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
				string text = string.Empty;
				if (infoHelper.Contains("Links"))
				{
					text = info.GetString("Links");
				}
				string text2 = null;
				if (infoHelper.Contains("ParentWebUrl"))
				{
					text2 = info.GetString("ParentWebUrl");
				}
				FileSerializer.UpdateWebPartData(web, file, loggerObject, info.GetString("WebParts"), context, selector, (filePath == null) ? file.ServerRelativePath : filePath, id, text, text2);
			}
			else if (!settings.IgnoreWebParts && file != null && file.ServerRelativeUrl.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
			{
				bool flag = infoHelper.Contains("Versions");
				bool flag2 = false;
				bool flag3 = false;
				if (!flag)
				{
					int versionFromVersionString = FileSerializer.GetVersionFromVersionString(info.GetString("Version"));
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
					ArrayList fileVersionList = FileSerializer.GetFileVersionList(infoHelper);
					foreach (object obj in fileVersionList)
					{
						SerializationInfo serializationInfo = (SerializationInfo)obj;
						int versionFromVersionString2 = FileSerializer.GetVersionFromVersionString(serializationInfo.GetString("Version"));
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
				FileSerializer.UpdatePersonalizationData(file, info.GetString("Personalizations"), settings, context, selector);
			}
			if (infoHelper.Contains("Links") && !FileSerializer.IsListItem(infoHelper))
			{
				FileSerializer.UpdateLinks(file, loggerObject, info.GetString("Links"), context, selector);
			}
			if (file != null)
			{
				objectManager.MapObjectUrl(guid, (filePath == null) ? file.ServerRelativePath : filePath);
				objectManager.FixBrokenLinksForFile(guid, (filePath == null) ? file.ServerRelativeUrl : SPResourcePath.GetDecodedUrlOrDefault(filePath));
			}
			if (infoHelper.Contains("VersionEvents"))
			{
				FileVersionEventSerializer fileVersionEventSerializer = new FileVersionEventSerializer();
				ArrayList arrayList = infoHelper.Info.GetValue("VersionEvents", typeof(ArrayList)) as ArrayList;
				if (arrayList != null)
				{
					foreach (object obj2 in arrayList)
					{
						fileVersionEventSerializer.SetObjectData(file, (SerializationInfo)obj2, context, selector);
					}
				}
			}
			if (infoHelper.Contains("ComplianceTag") || infoHelper.Contains("ComplianceFlags"))
			{
				string @string = infoHelper.Info.GetString("ComplianceTag");
				int num = 0;
				int num2 = 0;
				DateTime dateTime = DateTime.MinValue;
				if (file != null && file.Item != null)
				{
					if (!int.TryParse(infoHelper.Info.GetString("ComplianceFlags"), out num))
					{
						num = 0;
					}
					if (!string.IsNullOrEmpty(@string))
					{
						if (!int.TryParse(info.GetString("ComplianceTagUserId"), out num2))
						{
							num2 = 0;
						}
						if (infoHelper.Contains("ComplianceTagWrittenTime"))
						{
							dateTime = info.GetDateTime("ComplianceTagWrittenTime");
						}
					}
					int num3 = ~num;
					try
					{
						file.Item.SetListItemComplianceTagInternal(@string, num, num2, dateTime, num3, false, false);
					}
					catch (Exception ex)
					{
						settings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex, false);
						if (settings.HaltOnNonfatalError)
						{
							throw;
						}
					}
				}
			}
		}

		// Token: 0x0600F9C0 RID: 63936 RVA: 0x0061D0D4 File Offset: 0x0061B2D4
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
			importStreamingContext.Settings.Logger.Log(DeploymentLogSeverity.Progress, loggerObject, SPResource.GetString("ImportingWebParts", new object[0]));
			foreach (object obj in xmlDocument2.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement2 = (XmlElement)xmlNode;
				SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
				serializationInfo.AddValue("WebPart", xmlElement2);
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
			loggerObject.Indention -= 1;
			webPartSerializer.StopImport(importStreamingContext.ObjectManager, fileId);
		}

		// Token: 0x0600F9C1 RID: 63937 RVA: 0x0061D2BC File Offset: 0x0061B4BC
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
			foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = (XmlElement)xmlNode;
				SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
				serializationInfo.AddValue("Personalization", xmlElement);
				personalizationSerializer.SetObjectData(file, serializationInfo, context, selector);
			}
		}

		// Token: 0x0600F9C2 RID: 63938 RVA: 0x0061D3A0 File Offset: 0x0061B5A0
		internal static SPFile CreateOrUpdateFileVersions(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, ref SPResourcePath fileUrl, bool fileExistsInDb, SerializationInfoHelper infoHelper, StreamingContext context)
		{
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			ArrayList fileVersionList = FileSerializer.GetFileVersionList(infoHelper);
			SPFile spfile = null;
			bool flag = true;
			foreach (object obj in fileVersionList)
			{
				SerializationInfo serializationInfo = (SerializationInfo)obj;
				if (infoHelper.Contains("SetupPath") && !infoHelper.Contains("IsGhosted"))
				{
					string @string = serializationInfo.GetString("SetupPath");
					if (!string.IsNullOrEmpty(@string))
					{
						serializationInfo.AddValue("IsGhosted", true);
					}
				}
				string string2 = infoHelper.Info.GetString("Url");
				SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
				if (!serializationInfoHelper.Contains("WebRelativeFileUrl"))
				{
					serializationInfo.AddValue("WebRelativeFileUrl", string2);
					serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
				}
				if (serializationInfoHelper.Contains("FailureMessage"))
				{
					string string3 = SPResource.GetString("ImportedItemFailedOnExport", new object[] { serializationInfo.GetString("FailureMessage") });
					objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, string3);
				}
				else
				{
					if (infoHelper.Contains("ParentId") && !serializationInfoHelper.Contains("ParentId"))
					{
						serializationInfo.AddValue("ParentId", infoHelper.Info.GetString("ParentId"));
					}
					spfile = FileSerializer.CreateOrUpdateFile(fileOrListItem, loggerObject, web, id, ref fileUrl, fileExistsInDb, flag, infoHelper.Contains("WebParts"), serializationInfoHelper, serializationInfoHelper, context);
					if (spfile == null)
					{
						break;
					}
					flag = false;
					fileExistsInDb = true;
					DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(objectManager.ImportSettings);
				}
			}
			return spfile;
		}

		// Token: 0x0600F9C3 RID: 63939 RVA: 0x0061D568 File Offset: 0x0061B768
		internal static SPFile CreateOrUpdateFileVersion(object fileOrListItem, SPLoggerObject loggerObject, SPWeb web, Guid id, ref SPResourcePath fileUrl, bool fileExistsInDb, string version, bool isFirstVersion, SerializationInfoHelper infoHelper, SerializationInfoHelper infoHelperListitem, StreamingContext context, ISurrogateSelector selector)
		{
			ArrayList fileVersionList = FileSerializer.GetFileVersionList(infoHelper);
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			ImportObjectManager objectManager = importStreamingContext.ObjectManager;
			SPImportSettings settings = importStreamingContext.Settings;
			string empty = string.Empty;
			string text = null;
			if (infoHelper.Contains("ParentWebUrl"))
			{
				text = infoHelper.Info.GetString("ParentWebUrl");
			}
			SerializationInfoHelper listItemVersionInfo = FileSerializer.GetListItemVersionInfo(version, infoHelperListitem);
			SPFile spfile = null;
			bool flag = false;
			foreach (object obj in fileVersionList)
			{
				SerializationInfo serializationInfo = (SerializationInfo)obj;
				string @string = serializationInfo.GetString("Version");
				if (string.Compare(@string, version, StringComparison.OrdinalIgnoreCase) == 0)
				{
					flag = true;
					if (infoHelper.Contains("SetupPath") && !infoHelper.Contains("IsGhosted"))
					{
						string string2 = serializationInfo.GetString("SetupPath");
						if (!string.IsNullOrEmpty(string2))
						{
							serializationInfo.AddValue("IsGhosted", true);
						}
					}
					objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.None, loggerObject, SPResource.GetString("ExportingFileVersion", new object[]
					{
						SPResource.GetString("Importing", new object[0]),
						@string
					}));
					string string3 = infoHelper.Info.GetString("Url");
					SerializationInfoHelper serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
					if (!serializationInfoHelper.Contains("WebRelativeFileUrl"))
					{
						serializationInfo.AddValue("WebRelativeFileUrl", string3);
						serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
					}
					if (serializationInfoHelper.Contains("FailureMessage"))
					{
						string string4 = SPResource.GetString("ImportedItemFailedOnExport", new object[] { serializationInfo.GetString("FailureMessage") });
						objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, string4);
					}
					else
					{
						if (infoHelper.Contains("ParentId") && !serializationInfoHelper.Contains("ParentId"))
						{
							serializationInfo.AddValue("ParentId", infoHelper.Info.GetString("ParentId"));
						}
						spfile = FileSerializer.CreateOrUpdateFile(fileOrListItem, loggerObject, web, id, ref fileUrl, fileExistsInDb, isFirstVersion, infoHelper.Contains("WebParts"), serializationInfoHelper, (listItemVersionInfo != null) ? listItemVersionInfo : serializationInfoHelper, context);
						if (spfile == null)
						{
							break;
						}
						if (serializationInfoHelper.Contains("WebParts") && !settings.IgnoreWebParts)
						{
							string string5 = serializationInfo.GetString("WebParts");
							if (!string.IsNullOrEmpty(string5))
							{
								FileSerializer.UpdateWebPartData(web, spfile, loggerObject, string5, context, selector, (fileUrl == null) ? spfile.ServerRelativePath : fileUrl, id, empty, text);
							}
						}
						fileExistsInDb = true;
						DeploymentSerializationSurrogate.UpdateWorkItemHeartbeat(objectManager.ImportSettings);
					}
				}
			}
			if (!flag)
			{
				string text2 = string.Format(CultureInfo.InvariantCulture, "Warning: Cannot import version {0} in the current package.", new object[] { version });
				objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, text2);
				return null;
			}
			return spfile;
		}

		// Token: 0x0600F9C4 RID: 63940 RVA: 0x0061D86C File Offset: 0x0061BA6C
		private static SerializationInfoHelper GetListItemVersionInfo(string version, SerializationInfoHelper infoHelperListitem)
		{
			SerializationInfoHelper serializationInfoHelper = null;
			if (infoHelperListitem != null)
			{
				string @string = infoHelperListitem.Info.GetString("Versions");
				XmlDocument xmlDocument = new XmlDocument();
				using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(@string)))
				{
					xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
					xmlDocument.Load(xmlTextReader);
				}
				foreach (object obj in xmlDocument.DocumentElement.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					XmlElement xmlElement = (XmlElement)xmlNode;
					SerializationInfo serializationInfo = new SerializationInfo(typeof(XmlElement), new FormatterConverter());
					foreach (object obj2 in xmlElement.Attributes)
					{
						XmlAttribute xmlAttribute = (XmlAttribute)obj2;
						serializationInfo.AddValue(xmlAttribute.Name, xmlAttribute.Value);
					}
					string attribute = xmlElement.GetAttribute("Version");
					if (string.Compare(attribute, version, StringComparison.OrdinalIgnoreCase) == 0)
					{
						serializationInfoHelper = new SerializationInfoHelper(serializationInfo);
						break;
					}
				}
			}
			return serializationInfoHelper;
		}

		// Token: 0x0600F9C5 RID: 63941 RVA: 0x0061D9C4 File Offset: 0x0061BBC4
		private static void UpdateLinks(SPFile file, SPLoggerObject loggerObject, string linksXml, StreamingContext context, ISurrogateSelector selector)
		{
			ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
			if (linksXml == null || file == null)
			{
				return;
			}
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
			importStreamingContext.Settings.Logger.Log(DeploymentLogSeverity.Progress, loggerObject, string.Format(CultureInfo.InvariantCulture, "{0} {1}", new object[]
			{
				SPResource.GetString("Importing", new object[0]),
				SPResource.GetString("ListItemTypeLinks", new object[0])
			}));
			linkSerializer.SetObjectData(file, serializationInfo, context, selector);
			loggerObject.Indention -= 1;
		}

		// Token: 0x0600F9C6 RID: 63942 RVA: 0x0061DAC8 File Offset: 0x0061BCC8
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			ExportObject exportObject = obj as ExportObject;
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			base.InitializeLoggerObject(SPDeploymentObjectType.File, exportObject);
			ExportDataFileManager exportFileManager = base.ExportContext.ExportFileManager;
			int num = 0;
			DataRow dataRow = exportObject.DataSet.Tables[num].Rows[exportObject.DataSetRow];
			SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
			if (web == null || !SecurityCheck.OnFileExport(base.ExportContext, dataRow.ItemArray[25]))
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			if (26 < dataRow.ItemArray.Length)
			{
				bool flag = (int)dataRow.ItemArray[26] != 0;
				if (flag)
				{
					exportObject.IgnoreForExport = true;
					return;
				}
			}
			int num2 = (int)dataRow.ItemArray[11];
			long num3 = 0L;
			if (!dataRow.IsNull(24))
			{
				num3 = Convert.ToInt64(dataRow.ItemArray[24]);
			}
			byte b = (byte)dataRow.ItemArray[22];
			object obj2 = dataRow.ItemArray[16];
			string text = string.Empty;
			string text2 = string.Empty;
			byte b2 = 0;
			if (obj2 != null)
			{
				text = obj2.ToString();
			}
			bool flag2 = false;
			if (web.Site.ContentDatabase.SupportsNoExecuteFlag)
			{
				int num4 = (int)dataRow.ItemArray[27];
				flag2 = ((long)num4 & 16777216L) == 16777216L;
			}
			if (num2 == 1 && string.IsNullOrEmpty(text) && dataRow.ItemArray[7] != DBNull.Value)
			{
				exportObject.IgnoreForExport = true;
				return;
			}
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("FileImportExport", new object[]
			{
				SPResource.GetString("Exporting", new object[0]),
				exportObject.Url
			}));
			if (FileSerializer.IsAttachment(dataRow.ItemArray[14].ToString()))
			{
				base.ExportSettings.Logger.Log(DeploymentLogSeverity.None, base.LoggerObject, SPResource.GetString("ListItemExportsAttachment", new object[0]));
				exportObject.IgnoreForExport = true;
				return;
			}
			if (!dataRow.IsNull(17))
			{
				text2 = dataRow.ItemArray[17].ToString();
			}
			if (!dataRow.IsNull(18))
			{
				b2 = (byte)dataRow.ItemArray[18];
			}
			string url = exportObject.Url;
			Guid empty = Guid.Empty;
			string text3 = SPUtility.ConvertToServiceRelUrl(url, web.ServerRelativeUrl);
			info.AddValue("Url", text3);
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
			string text4 = dataRow.ItemArray[10].ToString();
			info.AddValue("Version", text4);
			info.AddValue("CheckinComment", dataRow.ItemArray[19]);
			if (flag2)
			{
				info.AddValue("NoExecute", true);
			}
			if (!web.Site.ContentDatabase.SupportsFolderComplianceTag)
			{
				string text5 = string.Empty;
				DateTime dateTime = DateTime.MinValue;
				if (web.Site.ContentDatabase.SupportsPrimeForComplianceTag)
				{
					object obj3 = dataRow.ItemArray[28];
					object obj4 = dataRow.ItemArray[29];
					object obj5 = dataRow.ItemArray[30];
					object obj6 = dataRow.ItemArray[31];
					if (obj3 != null && obj3 != DBNull.Value)
					{
						text5 = obj3.ToString();
						info.AddValue("ComplianceTag", text5);
					}
					if (obj4 != null && obj4 != DBNull.Value)
					{
						int num5 = (int)obj4;
						info.AddValue("ComplianceFlags", num5);
					}
					if (obj5 != null && obj5 != DBNull.Value)
					{
						int num6 = (int)obj5;
						info.AddValue("ComplianceTagUserId", num6);
					}
					if (obj6 != null && obj6 != DBNull.Value)
					{
						dateTime = (DateTime)obj6;
						info.AddValue("ComplianceTagWrittenTime", dateTime);
					}
				}
			}
			if (num3 >= FileSerializer.LargeFileThreshold && base.ExportSettings.MigrationType == SPMigrationType.Copy && !VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SPOMigrationLargeFileImport))
			{
				string @string = SPResource.GetString("FileTooLargeException", new object[0]);
				SPException ex = new SPException(@string, (int)SPWin32ErrorHelper.HresultFromWin32(24U));
				base.ExportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				info.AddValue("FailureMessage", ex.Message);
				return;
			}
			DataRow[] childRows = dataRow.GetChildRows("FileVersionRelation");
			DataRow[] childRows2 = dataRow.GetChildRows("FileDocsRelation");
			int num7 = childRows.Length + childRows2.Length;
			bool flag3 = false;
			if ((base.ExportSettings.IncludeVersions == SPIncludeVersions.CurrentVersion && childRows2.Length == 1) || base.ExportSettings.IncludeVersions == SPIncludeVersions.LastMajor || num7 == 1)
			{
				int num8 = (int)dataRow.ItemArray[9];
				if (base.ExportSettings.IncludeVersions == SPIncludeVersions.LastMajorAndMinor && num8 % SPFile.MAX_MINORVERSION != 0 && num8 > SPFile.MAX_MINORVERSION)
				{
					base.ExportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("ExportMinorWitnNoMajor", new object[0]));
				}
				this.SaveFile(info, exportFileManager, web, num2 == 1, text, text2, b2, text3, num3, b);
				if (b == 2)
				{
					flag3 = true;
				}
				FileSerializer.HandleMetaInfo(base.ExportObjectManager, web, dataRow.ItemArray[8], info);
			}
			else
			{
				FileSerializer.GetFileVersionsFromDataSet(dataRow, base.ExportSettings, info, out flag3);
			}
			FileSerializer.GetWebPartDataFromDataSet(dataRow, base.ExportSettings, false, info, flag3);
			FileSerializer.GetPersonalizationsDataFromDataSet(dataRow, info);
			FileSerializer.GetLinksFromDataSet(dataRow, base.ExportSettings, info, flag3);
			FileSerializer.GetDocVersionEventsFromDataSet(web, dataRow, base.ExportSettings, info, flag3);
		}

		// Token: 0x0600F9C7 RID: 63943 RVA: 0x0061E0EC File Offset: 0x0061C2EC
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
			string text = dirName.Substring(num + 1);
			dirName = dirName.Substring(0, num);
			int num2;
			if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out num2))
			{
				return false;
			}
			num = dirName.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
			if (num <= 0)
			{
				return false;
			}
			string text2 = dirName.Substring(num + 1);
			dirName = dirName.Substring(0, num);
			return text2.Equals("Attachments");
		}

		// Token: 0x0600F9C8 RID: 63944 RVA: 0x0061E194 File Offset: 0x0061C394
		internal static void GetWebPartDataFromDataSet(DataRow fileMetaData, SPExportSettings settings, bool bUseWebPartVersion, SerializationInfo info, bool containsMinor)
		{
			DataRow[] array;
			if (bUseWebPartVersion)
			{
				array = fileMetaData.GetChildRows("WebPartVersionRelation");
			}
			else
			{
				array = fileMetaData.GetChildRows("WebPartRelation");
			}
			if (array.Length > 0)
			{
				ArrayList arrayList = new ArrayList();
				foreach (DataRow dataRow in array)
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
		}

		// Token: 0x0600F9C9 RID: 63945 RVA: 0x0061E230 File Offset: 0x0061C430
		private static void GetPersonalizationsDataFromDataSet(DataRow fileMetaData, SerializationInfo info)
		{
			DataRow[] childRows = fileMetaData.GetChildRows("PersonalizationsRelation");
			if (childRows.Length > 0)
			{
				ArrayList arrayList = new ArrayList();
				foreach (DataRow dataRow in childRows)
				{
					arrayList.Add(dataRow);
				}
				if (arrayList.Count > 0)
				{
					info.AddValue("Personalizations", arrayList, typeof(SPPersonalizationCollection));
				}
			}
		}

		// Token: 0x0600F9CA RID: 63946 RVA: 0x0061E298 File Offset: 0x0061C498
		private static void GetLinksFromDataSet(DataRow fileMetaData, SPExportSettings settings, SerializationInfo info, bool containsMinor)
		{
			DataRow[] childRows = fileMetaData.GetChildRows("FileLinksRelation");
			if (childRows.Length > 0)
			{
				ArrayList arrayList = new ArrayList();
				DataRow[] array = childRows;
				int i = 0;
				while (i < array.Length)
				{
					DataRow dataRow = array[i];
					if (!containsMinor || settings.IncludeVersions != SPIncludeVersions.CurrentVersion || dataRow.IsNull(9))
					{
						goto IL_0051;
					}
					byte b = (byte)dataRow.ItemArray[9];
					if (b != 1)
					{
						goto IL_0051;
					}
					IL_0059:
					i++;
					continue;
					IL_0051:
					arrayList.Add(dataRow);
					goto IL_0059;
				}
				if (arrayList.Count > 0)
				{
					info.AddValue("Links", arrayList, typeof(SPLinkCollection));
				}
			}
		}

		// Token: 0x0600F9CB RID: 63947 RVA: 0x0061E32C File Offset: 0x0061C52C
		private static void GetDocVersionEventsFromDataSet(SPWeb parentWeb, DataRow fileData, SPExportSettings settings, SerializationInfo info, bool containsMinor)
		{
			if (parentWeb != null && !parentWeb.Site.ContentDatabase.SupportsDocVersionEventsImportExport)
			{
				ULS.SendTraceTag(6149975U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Current database has not yet been upgraded to a version supporting version events.");
				return;
			}
			DataRow[] childRows = fileData.GetChildRows("FileVersionEventsRelation");
			if (childRows != null && childRows.Length > 0)
			{
				ArrayList arrayList = new ArrayList();
				DataRow[] array = childRows;
				int i = 0;
				while (i < array.Length)
				{
					DataRow dataRow = array[i];
					if (!containsMinor || settings.IncludeVersions != SPIncludeVersions.CurrentVersion || dataRow.IsNull(6))
					{
						goto IL_007D;
					}
					byte b = (byte)dataRow.ItemArray[6];
					if (b != 1)
					{
						goto IL_007D;
					}
					IL_0085:
					i++;
					continue;
					IL_007D:
					arrayList.Add(dataRow);
					goto IL_0085;
				}
				if (arrayList.Count > 0)
				{
					info.AddValue("VersionEvents", arrayList, typeof(SPFileVersionEventCollection));
				}
			}
		}

		// Token: 0x0600F9CC RID: 63948 RVA: 0x0061E3EC File Offset: 0x0061C5EC
		private SPWeb GetParentWeb(SerializationInfoHelper infoHelper)
		{
			SerializationInfo info = infoHelper.Info;
			Guid guid = new Guid(info.GetString("ParentWebId"));
			Guid guid2 = new Guid(info.GetString("Id"));
			string @string = info.GetString("Url");
			string text = null;
			if (infoHelper.Contains("ParentWebUrl"))
			{
				text = info.GetString("ParentWebUrl");
			}
			Guid guid3 = new Guid(info.GetString("ParentId"));
			Guid empty = Guid.Empty;
			if (infoHelper.Contains("ListId"))
			{
				empty = new Guid(infoHelper.Info.GetString("ListId"));
			}
			return this.GetParentWeb(guid, guid2, @string, guid3, text, empty);
		}

		// Token: 0x0600F9CD RID: 63949 RVA: 0x0061E49C File Offset: 0x0061C69C
		private SPWeb GetParentWeb(Guid parentWebId, Guid fileId, string fileUrl, Guid parentId, string parentWebUrl, Guid listId)
		{
			SPWeb spweb = null;
			string text = null;
			if (!base.ImportObjectManager.IsSystemObject(parentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
			{
				spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
			}
			else
			{
				text = FileSerializer.GetParentUrl(fileId, parentId, listId, base.ImportObjectManager);
				if (text != null)
				{
					spweb = base.ImportObjectManager.GetParentWeb(text, typeof(SPFolder));
				}
				if (text == null || spweb == null)
				{
					spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(parentWebId));
					if (spweb == null && parentWebUrl != null)
					{
						text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
						spweb = base.ImportObjectManager.GetWeb(text);
					}
				}
			}
			if (spweb == null)
			{
				string @string = SPResource.GetString("FileObject", new object[0]);
				if (text == null)
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(parentWebUrl);
				}
				SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", new object[] { @string, fileUrl, text }));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				throw ex;
			}
			return spweb;
		}

		// Token: 0x0600F9CE RID: 63950 RVA: 0x0061E5B8 File Offset: 0x0061C7B8
		internal static string GetParentUrl(Guid fileId, Guid parentId, Guid listId, ImportObjectManager importObjectManager)
		{
			return FileSerializer.GetParentUrl(fileId, Guid.Empty, parentId, listId, importObjectManager);
		}

		// Token: 0x0600F9CF RID: 63951 RVA: 0x0061E5C8 File Offset: 0x0061C7C8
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
					foreach (KeyValuePair<Guid, SPImportObject> keyValuePair in importObjectManager.RootObjectMap)
					{
						SPImportObject value = keyValuePair.Value;
						if (value.Type == SPDeploymentObjectType.ListItem && value.ParentId == listId)
						{
							text = value.TargetParentUrl;
							if (!importObjectManager.SourceIdToDestUrlMap.ContainsKey(listId))
							{
								importObjectManager.MapObjectUrl(listId, SPResourcePath.FromDecodedUrl(text));
								break;
							}
							break;
						}
					}
				}
			}
			return text;
		}

		// Token: 0x0600F9D0 RID: 63952 RVA: 0x0061E69C File Offset: 0x0061C89C
		private SPFile GetFile(SPWeb parentWeb, out bool isDeleted, out bool fileExistsInDb, out SPResourcePath destFilePath)
		{
			SerializationInfo info = base.InfoHelper.Info;
			string @string = info.GetString("Url");
			Guid guid = new Guid(info.GetString("Id"));
			Guid guid2 = new Guid(info.GetString("ParentId"));
			Guid empty = Guid.Empty;
			if (base.InfoHelper.Contains("ListId"))
			{
				empty = new Guid(base.InfoHelper.Info.GetString("ListId"));
			}
			return this.GetFile(parentWeb, guid, @string, guid2, empty, out isDeleted, out fileExistsInDb, out destFilePath);
		}

		// Token: 0x0600F9D1 RID: 63953 RVA: 0x0061E72C File Offset: 0x0061C92C
		private SPFile GetFile(SPWeb parentWeb, Guid fileId, string fileUrl, Guid parentId, Guid listId, out bool isDeleted, out bool fileExistsInDb, out SPResourcePath destFilePath)
		{
			if (string.IsNullOrEmpty(fileUrl) && parentWeb.IsRootWeb)
			{
				throw new ArgumentNullException("fileUrl");
			}
			fileExistsInDb = false;
			isDeleted = false;
			Guid empty = Guid.Empty;
			string fileUrl2 = FileSerializer.GetFileUrl(parentWeb, fileId, Guid.Empty, fileUrl, parentId, listId, base.ImportObjectManager);
			destFilePath = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FileSerializer.FileSourcePathKillSwtich, "12/05/2016", "FileSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(fileUrl2) : SPResourcePath.FromLegacyUrl(fileUrl2));
			SPFile spfile;
			if (!this.IsSystemFile(fileId) && base.ImportSettings.RetainObjectIdentity)
			{
				fileExistsInDb = this.FindFileInDatabase(parentWeb, fileId, null, true, out isDeleted, out empty);
				if (fileExistsInDb)
				{
					spfile = new SPFile(parentWeb, empty);
					destFilePath = spfile.ServerRelativePath;
				}
				else
				{
					spfile = new SPFile(parentWeb, fileId);
				}
			}
			else
			{
				spfile = new SPFile(parentWeb, parentWeb.GetWebRelativeUrlFromUrl(destFilePath, true, false));
				fileExistsInDb = this.FindFileInDatabase(parentWeb, Guid.Empty, destFilePath, false, out isDeleted, out empty);
			}
			if (fileExistsInDb)
			{
				if (empty != fileId)
				{
					base.ImportObjectManager.MapObjectId(fileId, empty);
				}
			}
			else if (!base.ImportSettings.RetainObjectIdentity)
			{
				base.ImportObjectManager.MapObjectId(fileId, Guid.NewGuid());
			}
			return spfile;
		}

		// Token: 0x0600F9D2 RID: 63954 RVA: 0x0061E851 File Offset: 0x0061CA51
		private bool IsSystemFile(Guid fileId)
		{
			return FileSerializer.IsSystemFile(base.ImportObjectManager, fileId);
		}

		// Token: 0x0600F9D3 RID: 63955 RVA: 0x0061E85F File Offset: 0x0061CA5F
		internal static bool IsSystemFile(ImportObjectManager objectManager, Guid fileId)
		{
			return objectManager.IsSystemObject(fileId, SPObjectType.File) || objectManager.IsSystemObject(fileId, SPObjectType.DocLibFile);
		}

		// Token: 0x0600F9D4 RID: 63956 RVA: 0x0061E878 File Offset: 0x0061CA78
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
			using (SqlCommand commandToSearchFile = FileSerializer.GetCommandToSearchFile())
			{
				commandToSearchFile.Parameters["@SiteId"].Value = parentWeb.Site.ID;
				commandToSearchFile.Parameters["@WebId"].Value = parentWeb.ID;
				commandToSearchFile.Parameters["@DocId"].Value = ((fileId == Guid.Empty) ? DBNull.Value : fileId);
				string text = SPResourcePath.ToDecodedUrl(destFilePath);
				commandToSearchFile.Parameters["@Url"].Value = ((text == null) ? DBNull.Value : text);
				if (deleteRecycleBinItems)
				{
					commandToSearchFile.Parameters["@DeleteRecycleBinItems"].Value = 1;
				}
				sqlSession.ExecuteNonQuery(commandToSearchFile);
				object value = commandToSearchFile.Parameters["@ReturnValue"].Value;
				int num = ((value == null) ? 0 : ((int)value));
				if (num == 80)
				{
					SPException ex = new SPException(SPResource.GetString("ImportGuidAlreadyExists", new object[0]));
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
					throw ex;
				}
				isDeleted = (bool)commandToSearchFile.Parameters["@IsDeleted"].Value;
				destFileId = Guid.Empty;
				if (commandToSearchFile.Parameters["@DestDocId"].Value != DBNull.Value)
				{
					destFileId = (Guid)commandToSearchFile.Parameters["@DestDocId"].Value;
				}
				flag = (bool)commandToSearchFile.Parameters["@DocExists"].Value;
			}
			return flag;
		}

		// Token: 0x0600F9D5 RID: 63957 RVA: 0x0061EAA4 File Offset: 0x0061CCA4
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

		// Token: 0x0600F9D6 RID: 63958 RVA: 0x0061EBFB File Offset: 0x0061CDFB
		internal static string GetFileUrl(SerializationInfoHelper infoHelper, SPWeb parentWeb, ImportObjectManager importObjectManager)
		{
			return FileSerializer.GetFileUrl(infoHelper, Guid.Empty, parentWeb, importObjectManager);
		}

		// Token: 0x0600F9D7 RID: 63959 RVA: 0x0061EC0A File Offset: 0x0061CE0A
		internal static SPResourcePath GetFilePath(SerializationInfoHelper infoHelper, Guid listItemGuid, SPWeb parentWeb, ImportObjectManager importObjectManager)
		{
			if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FileSerializer.FileSourcePathKillSwtich, "12/05/2016", "FileSourcePathKillSwtich"))
			{
				return SPResourcePath.FromDecodedUrl(FileSerializer.GetFileUrl(infoHelper, listItemGuid, parentWeb, importObjectManager));
			}
			return SPResourcePath.FromLegacyUrl(FileSerializer.GetFileUrl(infoHelper, listItemGuid, parentWeb, importObjectManager));
		}

		// Token: 0x0600F9D8 RID: 63960 RVA: 0x0061EC40 File Offset: 0x0061CE40
		internal static string GetFileUrl(SerializationInfoHelper infoHelper, Guid listItemGuid, SPWeb parentWeb, ImportObjectManager importObjectManager)
		{
			string @string = infoHelper.Info.GetString("Url");
			Guid guid = new Guid(infoHelper.Info.GetString("Id"));
			Guid guid2 = new Guid(infoHelper.Info.GetString("ParentId"));
			Guid empty = Guid.Empty;
			if (infoHelper.Contains("ListId"))
			{
				empty = new Guid(infoHelper.Info.GetString("ListId"));
			}
			return FileSerializer.GetFileUrl(parentWeb, guid, listItemGuid, @string, guid2, empty, importObjectManager);
		}

		// Token: 0x0600F9D9 RID: 63961 RVA: 0x0061ECC4 File Offset: 0x0061CEC4
		internal static string GetFileUrl(SPWeb parentWeb, Guid fileId, Guid listItemGuid, string fileUrl, Guid parentId, Guid listId, ImportObjectManager importObjectManager)
		{
			string text = importObjectManager.GetTargetUrl(fileId);
			if (text == null)
			{
				string parentUrl = FileSerializer.GetParentUrl(fileId, listItemGuid, parentId, listId, importObjectManager);
				if (parentUrl != null)
				{
					text = parentUrl + Path.GetFileName(fileUrl);
				}
				else
				{
					text = importObjectManager.CombineUrl(parentWeb.ServerRelativeUrl, fileUrl);
				}
				importObjectManager.MapObjectUrl(fileId, SPResourcePath.FromDecodedUrl(text));
			}
			return text;
		}

		// Token: 0x0600F9DA RID: 63962 RVA: 0x0061ED20 File Offset: 0x0061CF20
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
				foreach (DataRow dataRow in childRows)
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

		// Token: 0x0600F9DB RID: 63963 RVA: 0x0061EE3C File Offset: 0x0061D03C
		internal static int GetVersionFromVersionString(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				return 0;
			}
			string[] array = value.Split(new char[] { '.' });
			if (array.Length != 2)
			{
				throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, "value not #.#", new object[0]));
			}
			int num = int.Parse(array[0], CultureInfo.InvariantCulture) * SPFile.MAX_MINORVERSION;
			int num2 = int.Parse(array[1], CultureInfo.InvariantCulture);
			return num + num2;
		}

		// Token: 0x0600F9DC RID: 63964 RVA: 0x0061EEB0 File Offset: 0x0061D0B0
		internal static void SplitPathAuthor(ref string setupPath, out string author)
		{
			string[] array = setupPath.Split(new char[] { '|' });
			if (array.Length > 0)
			{
				setupPath = array[0];
			}
			if (array.Length > 1)
			{
				author = array[1];
				return;
			}
			author = string.Empty;
		}

		// Token: 0x0600F9DD RID: 63965 RVA: 0x0061EEF0 File Offset: 0x0061D0F0
		internal static void AddUser(string username, string attributeName, ExportObjectManager objectManager, SerializationInfo info)
		{
			if (string.IsNullOrEmpty(username))
			{
				return;
			}
			int num;
			if (int.TryParse(username, out num))
			{
				info.AddValue(attributeName, num);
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

		// Token: 0x0600F9DE RID: 63966 RVA: 0x0061EF48 File Offset: 0x0061D148
		internal static void HandleMetaInfo(ExportObjectManager objectManager, SPWeb parentWeb, object metaInfoObject, SerializationInfo info)
		{
			if (!(metaInfoObject is DBNull))
			{
				object unCompressListMetaInfoForExport = parentWeb.Request.GetUnCompressListMetaInfoForExport(parentWeb.Url, (byte[])metaInfoObject);
				MetaInfoHandler metaInfoHandler = new MetaInfoHandler(unCompressListMetaInfoForExport);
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
						FileSerializer.AddUser(text, "Author", objectManager, info);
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
						FileSerializer.AddUser(text2, "ModifiedBy", objectManager, info);
					}
				}
				metaInfoHandler.ScrubClean();
				Hashtable hashtable = metaInfoHandler.ToDictionary();
				if (hashtable != null && hashtable.Count > 0)
				{
					info.AddValue("Properties", hashtable, typeof(Hashtable));
				}
			}
		}

		// Token: 0x0600F9DF RID: 63967 RVA: 0x0061F068 File Offset: 0x0061D268
		internal void SaveFile(SerializationInfo info, ExportDataFileManager fileManager, SPWeb parentWeb, bool isGhosted, string setupPath, string setupPathUser, byte setupPathVersion, string webRelativeFileUrl, long size, byte level)
		{
			Stream stream = null;
			try
			{
				if (isGhosted)
				{
					info.AddValue("IsGhosted", true);
				}
				if (!string.IsNullOrEmpty(setupPath))
				{
					string text;
					FileSerializer.SplitPathAuthor(ref setupPath, out text);
					info.AddValue("SetupPath", setupPath);
					if (2 <= setupPathVersion && setupPathVersion <= 16)
					{
						info.AddValue("SetupPathVersion", setupPathVersion);
					}
					if (string.IsNullOrEmpty(setupPathUser))
					{
						setupPathUser = text;
					}
					FileSerializer.AddUser(setupPathUser, "SetupPathUser", base.ExportObjectManager, info);
				}
				if (!isGhosted || base.ExportSettings.ExportFrontEndFileStreams)
				{
					if (size > 0L)
					{
						try
						{
							string text2;
							string text3;
							stream = SPFile.GetFileStream(parentWeb, SPResourcePath.FromDecodedUrlUnsafe(webRelativeFileUrl, false), (SPFileLevel)level, OpenBinaryFlags.OpenBinaryFlags_Unprotected, null, out text2, out text3);
							goto IL_00E2;
						}
						catch (Exception ex)
						{
							base.ExportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
							info.AddValue("FailureMessage", ex.Message);
							if (base.ExportSettings.HaltOnNonfatalError)
							{
								throw;
							}
							return;
						}
					}
					stream = new MemoryStream();
					IL_00E2:
					string text4 = fileManager.AddFile(stream);
					if (!string.IsNullOrEmpty(text4))
					{
						info.AddValue("FileValue", text4);
					}
				}
			}
			finally
			{
				if (stream != null)
				{
					stream.Close();
				}
			}
		}

		// Token: 0x0600F9E0 RID: 63968 RVA: 0x0061F1B8 File Offset: 0x0061D3B8
		protected override void DeleteObject(DeploymentObject deployObject)
		{
			SPFile spfile = null;
			bool flag = false;
			bool flag2 = false;
			base.ImportObjectManager.EnsureParentWebId(deployObject);
			if (deployObject.ParentWebId != Guid.Empty)
			{
				SPWeb parentWeb = this.GetParentWeb(deployObject.ParentWebId, deployObject.Id, deployObject.Url, deployObject.ParentId, deployObject.ParentWebUrl, Guid.Empty);
				SPResourcePath spresourcePath = null;
				string text = deployObject.Url;
				if (deployObject.ParentWebUrl != "/" && deployObject.Url.StartsWith(deployObject.ParentWebUrl, StringComparison.OrdinalIgnoreCase))
				{
					text = deployObject.Url.Substring(deployObject.ParentWebUrl.Length);
				}
				spfile = this.GetFile(parentWeb, deployObject.Id, text, deployObject.ParentId, Guid.Empty, out flag2, out flag, out spresourcePath);
			}
			if (spfile != null && flag && !flag2)
			{
				try
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("DeletingItem", new object[0]));
					spfile.Delete();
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
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", new object[]
			{
				SPResource.GetString("FileObject", new object[0]),
				deployObject.Id.ToString()
			}));
		}

		// Token: 0x0600F9E1 RID: 63969 RVA: 0x0061F354 File Offset: 0x0061D554
		private static Guid GetListId(SerializationInfoHelper infoHelper, SPWeb parentWeb, ImportObjectManager objectManager)
		{
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			if (infoHelper.Contains("ListId"))
			{
				guid2 = objectManager.GetTargetId(new Guid(infoHelper.Info.GetString("ListId")));
			}
			if (!objectManager.IsSystemObject(guid2, SPObjectType.List) && objectManager.ImportSettings.RetainObjectIdentity)
			{
				return guid2;
			}
			Guid guid3 = new Guid(infoHelper.Info.GetString("Id"));
			string text = objectManager.GetTargetParentUrl(guid3, guid2);
			if (text == null)
			{
				string fileUrl = FileSerializer.GetFileUrl(infoHelper, parentWeb, objectManager);
				string text2;
				Utility.SplitUrl(fileUrl, out text, out text2);
			}
			if (text != null)
			{
				if (!text.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					text = "/" + text;
				}
				string text3 = SPUtility.ConvertToServiceRelUrl(text, parentWeb.ServerRelativeUrl);
				SPFolder folder = parentWeb.GetFolder(text3);
				guid = folder.ContainingDocumentLibrary;
				if (guid == Guid.Empty)
				{
					guid = folder.ParentListId;
				}
			}
			else
			{
				guid = objectManager.GetTargetId(guid2);
			}
			return guid;
		}

		// Token: 0x0600F9E2 RID: 63970 RVA: 0x0061F444 File Offset: 0x0061D644
		private static SPResourcePath RenameFileIfNeeded(SPFile file, SPLoggerObject loggerObject, SPResourcePath filePath, SPWeb parentWeb, SerializationInfoHelper infoHelper, ImportObjectManager importObjectManager)
		{
			bool flag = false;
			string text = SPResourcePath.ToDecodedUrl(filePath);
			string text2 = text;
			string text3 = null;
			if (file == null)
			{
				return SPResourcePath.FromDecodedUrl(text2);
			}
			string text4;
			if (infoHelper.Contains("WebRelativeFileUrl"))
			{
				text4 = infoHelper.Info.GetString("WebRelativeFileUrl");
			}
			else
			{
				text4 = infoHelper.Info.GetString("Url");
			}
			string text5;
			string text6;
			Utility.SplitUrl(text4, out text5, out text6);
			string text7 = SPUtility.ConvertToServiceRelUrl(text2, parentWeb.ServerRelativeUrl);
			string text8;
			string text9;
			Utility.SplitUrl(text7, out text8, out text9);
			if (importObjectManager.ImportSettings.RetainObjectIdentity && string.Compare(text5, text8, StringComparison.OrdinalIgnoreCase) != 0)
			{
				text8 = text5;
				text3 = text8 + '/' + text9;
				flag = true;
			}
			if (string.Compare(text6, text9, StringComparison.OrdinalIgnoreCase) != 0)
			{
				text3 = text8 + '/' + text6;
				flag = true;
			}
			if (flag)
			{
				if (!text3.StartsWith("/", StringComparison.OrdinalIgnoreCase) && parentWeb.ServerRelativeUrl != "/")
				{
					text2 = parentWeb.ServerRelativeUrl + "/" + text3;
				}
				else
				{
					text2 = parentWeb.ServerRelativeUrl + text3;
				}
				bool flag2 = false;
				try
				{
					flag2 = parentWeb.Request.SetDisableAfterEvents(importObjectManager.ImportSettings.SuppressAfterEvents);
					importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, loggerObject, SPResource.GetString("MovingObject", new object[] { file.ServerRelativeUrl, text2 }));
					if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FileSerializer.FileSourcePathKillSwtich, "12/05/2016", "FileSourcePathKillSwtich"))
					{
						file.MoveTo(SPResourcePath.FromDecodedUrl(text2), SPMoveOperations.None);
					}
					else
					{
						file.MoveTo(text2);
					}
				}
				catch (UnauthorizedAccessException ex)
				{
					SPException ex2 = new SPException(SPResource.GetString("AccessDenied", new object[0]), ex);
					importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, ex2, false);
					if (importObjectManager.ImportSettings.HaltOnWarning)
					{
						throw ex2;
					}
				}
				catch (Exception ex3)
				{
					importObjectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, loggerObject, ex3, false);
					if (importObjectManager.ImportSettings.HaltOnNonfatalError)
					{
						throw;
					}
				}
				finally
				{
					parentWeb.Request.SetDisableAfterEvents(flag2);
				}
			}
			return SPResourcePath.FromDecodedUrl(text2);
		}

		// Token: 0x04009AA2 RID: 39586
		private static readonly long LargeFileThreshold = (long)((ulong)int.MinValue);

		// Token: 0x04009AA3 RID: 39587
		private static byte[] ShreddedOneNoteSeedFileByteArray = new byte[]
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

		// Token: 0x04009AA4 RID: 39588
		private static List<string> OneNoteExtensions = new List<string> { ".one", ".onetmp", ".onetoc2" };

		// Token: 0x04009AA5 RID: 39589
		private static Guid FileSourcePathKillSwtich = new Guid("a3252133-aad7-4427-8944-8d5d77af936f");
	}
}
