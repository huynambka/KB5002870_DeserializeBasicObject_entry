using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Deployment;

internal class FolderSerializer : DeploymentSerializationSurrogate
{
	private static Guid FolderSourcePathKillSwtich = new Guid("f30eb769-0e72-4ddc-9bfe-1c30951bfe56");

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		InitializeImport(info, context.Context as ImportStreamingContext);
		if (HandleDelete(obj as DeploymentObject))
		{
			return null;
		}
		new Guid(info.GetString("Id"));
		string text = info.GetString("Url");
		InitializeLoggerObject(SPDeploymentObjectType.Folder, "Url");
		bool flag = false;
		bool flag2 = false;
		SPWeb sPWeb = null;
		SPFolder sPFolder = null;
		sPWeb = GetParentWeb(base.InfoHelper);
		base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingFromUrl", text));
		sPFolder = GetFolder(sPWeb);
		if (!SecurityCheck.OnFolderImport(base.ImportContext, sPWeb, sPFolder))
		{
			return null;
		}
		if (sPFolder == null)
		{
			try
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, SPResource.GetString("ImportCreatingObject"));
				sPFolder = CreateFolder(sPWeb);
				flag = true;
			}
			catch (UnauthorizedAccessException innerEx)
			{
				SPException ex = new SPException(SPResource.GetString("AccessDenied"), innerEx);
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex, throwNewException: false);
				if (base.ImportSettings.HaltOnWarning || base.ImportSettings.IsMigrationJob)
				{
					throw ex;
				}
				sPFolder = null;
			}
			catch (Exception ex2)
			{
				if (!(ex2 is SPException ex3))
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2.Message);
					throw;
				}
				if (ex3.ErrorCode != -2130247139)
				{
					ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
					ImportObjectManager objectManager = importStreamingContext.ObjectManager;
					if (objectManager.SetRetryState(ex3.ErrorCode))
					{
						return null;
					}
					throw;
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, SPResource.GetString("ParentFolderNotFound"));
				if (base.ImportSettings.HaltOnNonfatalError || base.ImportSettings.IsMigrationJob)
				{
					throw;
				}
			}
		}
		if (sPFolder == null)
		{
			return null;
		}
		if (!flag && base.ImportSettings.RetainObjectIdentity)
		{
			Guid listId = Guid.Empty;
			string folderUrl = info.GetString("Url");
			Guid folderParentId = new Guid(base.InfoHelper.Info.GetString("ParentFolderId"));
			if (base.InfoHelper.Contains("ContainingDocumentLibrary"))
			{
				listId = base.ImportObjectManager.GetTargetId(new Guid(base.InfoHelper.Info.GetString("ContainingDocumentLibrary")));
			}
			Guid guid = new Guid(info.GetString("Id"));
			SPResourcePath folderUrl2 = GetFolderUrl(guid, folderUrl, folderParentId, listId, sPWeb, base.ImportObjectManager, checkTargetUrl: false);
			ULS.SendTraceTag(18098374u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Folder source url: {0}, target url: {1}.", sPFolder.Url, SPResourcePath.ToDecodedUrl(folderUrl2));
			if (!string.IsNullOrEmpty(sPFolder.Url) && !SPResourcePath.IsNullOrEmpty(folderUrl2) && folderUrl2.DecodedUrl != sPFolder.Url)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("MovingObject", sPFolder.Url, folderUrl2));
				sPFolder.MoveTo(folderUrl2);
				sPWeb.Request.ClearListCache();
				sPFolder = sPWeb.GetFolder(folderUrl2);
				base.ImportObjectManager.MapObjectUrl(guid, sPFolder.ServerRelativePath);
			}
		}
		if (base.InfoHelper.Contains("WelcomePageUrl"))
		{
			try
			{
				sPFolder.WelcomePage = info.GetString("WelcomePageUrl");
				flag2 = true;
			}
			catch (Exception exception)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, exception, throwNewException: false);
				if (base.ImportSettings.HaltOnWarning)
				{
					throw;
				}
			}
		}
		bool useSecurityMappingDirectly = base.ImportObjectManager.ImportSettings.UseSecurityMappingDirectly;
		bool flag3 = base.ImportObjectManager.ShouldImportAuthorEditorInfo();
		ULS.SendTraceTag(18098375u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "shouldImportUserInfo: {0}", flag3);
		Hashtable properties = sPFolder.Properties;
		if (properties != null)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string key in properties.Keys)
			{
				stringBuilder.Append(key).Append(",");
			}
			ULS.SendTraceTag(24498209u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "{0} folder properties: [{1}]", properties.Count, stringBuilder);
		}
		if (flag3)
		{
			bool preserveDeletedUserMetadataReferences = base.ImportObjectManager.ImportSettings.PreserveDeletedUserMetadataReferences;
			if (base.InfoHelper.Contains("Author"))
			{
				try
				{
					if (preserveDeletedUserMetadataReferences)
					{
						ImportObjectManager.ImportUser importUser = null;
						importUser = base.ImportObjectManager.GetImportUser(base.InfoHelper, sPWeb, "Author");
						if (importUser != null)
						{
							properties["vti_author"] = importUser.Login;
							flag2 = true;
						}
					}
					else
					{
						SPUser user = base.ImportObjectManager.GetUser(base.InfoHelper, sPWeb, "Author");
						if (user != null)
						{
							properties["vti_author"] = user.LoginName;
							flag2 = true;
						}
					}
					ULS.SendTraceTag(18098376u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Done setting folder MKEY_Author property.");
				}
				catch (Exception ex4)
				{
					ULS.SendTraceTag(2885657u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Author field for FolderSerializer. UseSecurityMappingDirectly = {0}. {1}", useSecurityMappingDirectly.ToString(), ex4);
					if (!(ex4 is SPException) || !useSecurityMappingDirectly)
					{
						throw;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(24498210u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Skip setting Author in FolderSerializer.");
			}
			if (base.InfoHelper.Contains("ModifiedBy"))
			{
				try
				{
					if (preserveDeletedUserMetadataReferences)
					{
						ImportObjectManager.ImportUser importUser2 = null;
						importUser2 = base.ImportObjectManager.GetImportUser(base.InfoHelper, sPWeb, "ModifiedBy");
						if (importUser2 != null)
						{
							ULS.SendTraceTag(22288320u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Set editor as [{0}]. Folder properties is not null: {1}; Folder property editor exists: {2}", importUser2.Login, properties != null, properties.ContainsKey("vti_modifiedby"));
							properties["vti_modifiedby"] = importUser2.Login;
							flag2 = true;
						}
					}
					else
					{
						SPUser user2 = base.ImportObjectManager.GetUser(base.InfoHelper, sPWeb, "ModifiedBy");
						if (user2 != null)
						{
							ULS.SendTraceTag(22288321u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Set editor as [{0}]. Folder properties is not null: {1}; Folder property editor exists: {2}", user2.LoginName, properties != null, properties.ContainsKey("vti_modifiedby"));
							properties["vti_modifiedby"] = user2.LoginName;
							flag2 = true;
						}
					}
					ULS.SendTraceTag(18098377u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Done setting folder MKEY_ModifiedBy property.");
				}
				catch (Exception ex5)
				{
					ULS.SendTraceTag(2885658u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Editor field for FolderSerializer. UseSecurityMappingDirectly = {0}. {1}", useSecurityMappingDirectly.ToString(), ex5);
					if (!(ex5 is SPException) || !useSecurityMappingDirectly)
					{
						throw;
					}
				}
			}
			else
			{
				ULS.SendTraceTag(24498211u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Skip setting ModifiedBy in FolderSerializer.");
			}
			try
			{
				if (base.InfoHelper.Contains("TimeLastModified") && base.InfoHelper.Info != null)
				{
					ULS.SendTraceTag(24498240u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Set timeLastModified to [{0}]", base.InfoHelper.Info.GetDateTime("TimeLastModified"));
					properties["vti_timelastmodified"] = base.InfoHelper.Info.GetDateTime("TimeLastModified");
					flag2 = true;
				}
				if (base.InfoHelper.Contains("TimeCreated") && base.InfoHelper.Info != null)
				{
					ULS.SendTraceTag(24498241u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Set timeCreated to [{0}]", base.InfoHelper.Info.GetDateTime("TimeCreated"));
					properties["vti_timecreated"] = base.InfoHelper.Info.GetDateTime("TimeCreated");
					flag2 = true;
				}
			}
			catch (Exception ex6)
			{
				ULS.SendTraceTag(24498242u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Exception setting vti_timeLastModified or vti_timeCreated property for folder. {0}", ex6);
				throw;
			}
		}
		ULS.SendTraceTag(18098378u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Folder has property? {0}", base.InfoHelper.Contains("Properties"));
		if (base.InfoHelper.Contains("Properties"))
		{
			ArrayList arrayList = (ArrayList)info.GetValue("Properties", typeof(ArrayList));
			if (arrayList != null)
			{
				ULS.SendTraceTag(18098379u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Updating {0} folder properties", arrayList.Count);
				foreach (object item in arrayList)
				{
					DictionarySerializer dictionarySerializer = new DictionarySerializer();
					DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionarySerializer.SetObjectData(null, (SerializationInfo)item, context, selector);
					ULS.SendTraceTag(18098380u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Set folder property {0}", dictionaryEntry.Key);
					if ((string)dictionaryEntry.Key == "SourceThemeUrl")
					{
						string text2 = dictionaryEntry.Value as string;
						if (!string.IsNullOrEmpty(text2))
						{
							dictionaryEntry.Value = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(text2);
						}
					}
					if ((string)dictionaryEntry.Key == "vti_author" || (string)dictionaryEntry.Key == "vti_modifiedby")
					{
						continue;
					}
					if (properties.ContainsKey(dictionaryEntry.Key))
					{
						if (!(properties[dictionaryEntry.Key].GetType() == typeof(int)) || ((MetaInfoProperty)dictionaryEntry.Value).Type != MetaInfoValueType.String)
						{
							properties[dictionaryEntry.Key] = ((MetaInfoProperty)dictionaryEntry.Value).Value;
							continue;
						}
						ULS.SendTraceTag(2115341u, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipped setting property {0} with value {1} as the type in source is {2} and the type in target is {3}", dictionaryEntry.Key, ((MetaInfoProperty)dictionaryEntry.Value).Value, ((MetaInfoProperty)dictionaryEntry.Value).Type, properties[dictionaryEntry.Key].GetType());
					}
					else
					{
						properties.Add(dictionaryEntry.Key, ((MetaInfoProperty)dictionaryEntry.Value).Value);
					}
				}
				flag2 = true;
			}
		}
		bool flag4 = base.ImportSettings != null && base.ImportSettings.MigrationType == SPMigrationType.Copy;
		if (!flag && flag4 && (SPKillSwitch.IsActivated(new Guid("386ba888-df4c-45d1-ba80-bf70cb70344b"), "03/15/2018", "HandleNamingConflitMigration") || base.ImportSettings.NameConflictBehavior != SPMigrationNameConflictBehavior.Replace))
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("IgnoringItem"));
		}
		else if (flag2)
		{
			try
			{
				sPFolder.UpdateOnImport(flag4);
			}
			catch (SqlException ex7)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex7.Message);
				ImportStreamingContext importStreamingContext2 = context.Context as ImportStreamingContext;
				ImportObjectManager objectManager2 = importStreamingContext2.ObjectManager;
				if (objectManager2.SetRetryState(ex7.ErrorCode))
				{
					return null;
				}
				throw;
			}
		}
		return sPFolder;
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		InitializeExport(info, context.Context as ExportStreamingContext);
		ExportObject exportObject = obj as ExportObject;
		DataRow dataRow = exportObject.DataSet.Tables[0].Rows[exportObject.DataSetRow];
		if (!SecurityCheck.OnFolderExport(base.ExportContext, dataRow.ItemArray[10]))
		{
			exportObject.IgnoreForExport = true;
			return;
		}
		SPWeb web = base.ExportObjectManager.GetWeb(exportObject.ParentWebId);
		if (web == null)
		{
			base.ExportObjectManager.IgnoredWebsMap[exportObject.ParentWebId] = true;
			exportObject.IgnoreForExport = true;
			return;
		}
		base.LoggerObject = new SPLoggerObject(SPDeploymentObjectType.Folder.ToString(), SPUtility.GetUrlFileName(exportObject.Url));
		base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("Exporting") + " " + exportObject.Url);
		SerializationInfoHelper infoHelper = base.InfoHelper;
		infoHelper.AddValue("Id", exportObject.Id);
		string url = exportObject.Url;
		string entryValue = SPUtility.ConvertToServiceRelUrl(url, web.ServerRelativeUrl);
		infoHelper.AddValue("Url", entryValue);
		infoHelper.AddValue("Name", 4, dataRow, nullable: false);
		infoHelper.AddValue("ParentFolderId", exportObject.ParentId.ToString());
		infoHelper.AddValue("ParentWebId", exportObject.ParentWebId.ToString());
		infoHelper.AddValue("ParentWebUrl", web.ServerRelativeUrl);
		infoHelper.AddValue("ContainingDocumentLibrary", 5, dataRow, nullable: true);
		if (!(dataRow.ItemArray[5] is DBNull))
		{
			infoHelper.AddValue("ListItemIntId", dataRow.ItemArray[6]);
		}
		infoHelper.AddValue("WelcomePageUrl", 7, dataRow, nullable: true);
		infoHelper.AddValue("WelcomePageParameters", 8, dataRow, nullable: true);
		infoHelper.AddValue("TimeCreated", 12, dataRow, nullable: true);
		infoHelper.AddValue("TimeLastModified", 13, dataRow, nullable: true);
		if (!(dataRow.ItemArray[15] is DBNull))
		{
			infoHelper.AddValue("SortBehavior", 15, dataRow, nullable: true);
		}
		Hashtable metaInfo = GetMetaInfo(dataRow[11], web, info, base.ExportObjectManager);
		if (metaInfo != null && metaInfo.Count > 0)
		{
			info.AddValue("Properties", metaInfo, typeof(Hashtable));
		}
	}

	internal static Hashtable GetMetaInfo(object metaInfoObject, SPWeb parentWeb, SerializationInfo info, ExportObjectManager objectManager)
	{
		MetaInfoHandler metaInfoHandler = null;
		Hashtable result = null;
		if (!(metaInfoObject is DBNull))
		{
			object unCompressListMetaInfoForExport = parentWeb.Request.GetUnCompressListMetaInfoForExport(parentWeb.Url, (byte[])metaInfoObject);
			metaInfoHandler = new MetaInfoHandler(unCompressListMetaInfoForExport);
			if (metaInfoHandler.Contains("vti_author"))
			{
				SPUser userFromMetaInfo = GetUserFromMetaInfo(metaInfoHandler["vti_author"], objectManager);
				if (userFromMetaInfo != null)
				{
					info.AddValue("Author", userFromMetaInfo.ID);
					objectManager.AddUserGroupLookup(userFromMetaInfo.ID, bIsGroup: false);
				}
			}
			if (metaInfoHandler.Contains("vti_modifiedby"))
			{
				SPUser userFromMetaInfo2 = GetUserFromMetaInfo(metaInfoHandler["vti_modifiedby"], objectManager);
				if (userFromMetaInfo2 != null)
				{
					info.AddValue("ModifiedBy", userFromMetaInfo2.ID);
					objectManager.AddUserGroupLookup(userFromMetaInfo2.ID, bIsGroup: false);
				}
			}
			metaInfoHandler.ScrubClean();
			result = metaInfoHandler.ToDictionary();
		}
		return result;
	}

	private static SPUser GetUserFromMetaInfo(MetaInfoProperty mip, ExportObjectManager objectManager)
	{
		SPUser result = null;
		if (mip != null)
		{
			string text = (string)mip.Value;
			if (text.IndexOf("\\\\", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				text = text.Replace("\\\\", "\\");
			}
			try
			{
				result = objectManager.GetUserByLogin(text);
			}
			catch (SPException)
			{
			}
		}
		return result;
	}

	private SPWeb GetParentWeb(SerializationInfoHelper infoHelper)
	{
		SPWeb sPWeb = null;
		Guid guid = Guid.Empty;
		SPResourcePath sPResourcePath = null;
		SerializationInfo info = infoHelper.Info;
		Guid guid2 = new Guid(info.GetString("ParentWebId"));
		if (infoHelper.Contains("ContainingDocumentLibrary"))
		{
			guid = new Guid(infoHelper.Info.GetString("ContainingDocumentLibrary"));
		}
		string text = info.GetString("Url");
		if (base.ImportObjectManager.RootWebOnlyList.ContainsKey(guid) && base.ImportObjectManager.RootWebOnlyList[guid])
		{
			sPWeb = base.ImportObjectManager.Site.RootWeb;
			if (!base.ImportObjectManager.SourceIdToDestUrlMap.ContainsKey(sPWeb.ID))
			{
				base.ImportObjectManager.MapObjectUrl(sPWeb.ID, sPWeb.ServerRelativePath);
			}
		}
		else if (!base.ImportObjectManager.IsSystemObject(guid2, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
		{
			sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(guid2));
		}
		else
		{
			Guid folderId = new Guid(info.GetString("Id"));
			Guid folderParentId = new Guid(infoHelper.Info.GetString("ParentFolderId"));
			sPResourcePath = GetParentUrl(folderId, text, folderParentId, guid, guid2, base.ImportObjectManager);
			if (!SPResourcePath.IsNullOrEmpty(sPResourcePath))
			{
				sPWeb = base.ImportObjectManager.GetParentWeb(sPResourcePath, typeof(SPFolder));
			}
			if (SPResourcePath.IsNullOrEmpty(sPResourcePath) || sPWeb == null)
			{
				sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(guid2));
				if (sPWeb == null && infoHelper.Contains("ParentWebUrl"))
				{
					string text2 = info.GetString("ParentWebUrl");
					sPResourcePath = ((!SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich")) ? base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(SPResourcePath.FromLegacyUrl(text2)) : base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(SPResourcePath.FromDecodedUrl(text2)));
					sPWeb = base.ImportObjectManager.GetWeb(sPResourcePath);
				}
			}
			if (sPWeb != null)
			{
				base.ImportObjectManager.MapObjectId(guid2, sPWeb.ID);
			}
		}
		if (sPWeb == null)
		{
			string text3 = SPResource.GetString("FileObject");
			if (SPResourcePath.IsNullOrEmpty(sPResourcePath))
			{
				sPResourcePath = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(info.GetString("ParentWebUrl")) : SPResourcePath.FromLegacyUrl(info.GetString("ParentWebUrl")));
			}
			SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", text3, text, SPResourcePath.GetDecodedUrlOrDefault(sPResourcePath)));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			throw ex;
		}
		return sPWeb;
	}

	private static bool IsSystemFolder(ImportObjectManager objectManager, Guid folderId)
	{
		if (!objectManager.IsSystemObject(folderId, SPObjectType.Folder))
		{
			return objectManager.IsSystemObject(folderId, SPObjectType.DocLibFolder);
		}
		return true;
	}

	private SPFolder GetFolder(SPWeb parentWeb)
	{
		SPFolder sPFolder = null;
		SerializationInfo info = base.InfoHelper.Info;
		Guid folderId = new Guid(info.GetString("Id"));
		string text = info.GetString("Url");
		if (IsSystemFolder(base.ImportObjectManager, folderId))
		{
			sPFolder = (SPKillSwitch.IsActivated(new Guid("1e2a96fb-f9e4-48f9-b49d-c243ec174456"), "12/1/2016", "GetFolderSPResourcePathErrorKillSwitch") ? parentWeb.GetFolder(text) : parentWeb.GetFolder(SPResourcePath.FromDecodedUrl(text)));
			sPFolder = (sPFolder.Exists ? sPFolder : null);
		}
		else if (base.ImportSettings.RetainObjectIdentity)
		{
			sPFolder = GetFolderFromDatabase(parentWeb, folderId, text, restoreRecycleBinItems: true);
		}
		else
		{
			Guid folderParentId = new Guid(base.InfoHelper.Info.GetString("ParentFolderId"));
			Guid listId = Guid.Empty;
			if (base.InfoHelper.Contains("ContainingDocumentLibrary"))
			{
				listId = new Guid(base.InfoHelper.Info.GetString("ContainingDocumentLibrary"));
			}
			SPResourcePath folderUrl = GetFolderUrl(folderId, text, folderParentId, listId, parentWeb, base.ImportObjectManager);
			sPFolder = parentWeb.GetFolder(folderUrl);
			sPFolder = (sPFolder.Exists ? sPFolder : null);
		}
		AddFolderToImportMaps(folderId, sPFolder);
		return sPFolder;
	}

	private void AddFolderToImportMaps(Guid folderId, SPFolder folder)
	{
		if (folder != null)
		{
			base.ImportObjectManager.MapObjectId(folderId, folder.UniqueId);
			base.ImportObjectManager.MapObjectUrl(folderId, folder.ServerRelativePath);
		}
	}

	internal static SPResourcePath GetFolderUrl(Guid folderId, string folderUrl, Guid folderParentId, Guid listId, SPWeb parentWeb, ImportObjectManager objectManager)
	{
		return GetFolderUrl(folderId, folderUrl, folderParentId, listId, parentWeb, objectManager, checkTargetUrl: true);
	}

	internal static SPResourcePath GetFolderUrl(Guid folderId, string folderUrl, Guid folderParentId, Guid listId, SPWeb parentWeb, ImportObjectManager objectManager, bool checkTargetUrl)
	{
		SPResourcePath sPResourcePath = null;
		if (checkTargetUrl)
		{
			sPResourcePath = objectManager.GetTargetPath(folderId);
		}
		if (sPResourcePath == null)
		{
			SPResourcePath parentUrl = GetParentUrl(folderId, folderUrl, folderParentId, listId, parentWeb.ID, objectManager);
			if (parentUrl != null)
			{
				int num = folderUrl.IndexOf("Forms/", StringComparison.OrdinalIgnoreCase);
				string text;
				if (num >= 0 && parentUrl.DecodedUrl.IndexOf("Forms/", StringComparison.OrdinalIgnoreCase) < 0)
				{
					text = folderUrl.Substring(num);
				}
				else
				{
					int num2 = folderUrl.IndexOf("Lists/", StringComparison.OrdinalIgnoreCase);
					text = ((num2 < 0 || parentUrl.DecodedUrl.IndexOf("Lists/", StringComparison.OrdinalIgnoreCase) >= 0) ? Path.GetFileName(folderUrl) : folderUrl.Substring(num2));
				}
				sPResourcePath = SPResourcePath.Concat(parentUrl, SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(text) : SPResourcePath.FromLegacyUrl(text));
			}
			else
			{
				sPResourcePath = SPResourcePath.Concat(parentWeb.ServerRelativePath, SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(folderUrl) : SPResourcePath.FromLegacyUrl(folderUrl));
			}
			SPResourcePath sPResourcePath2 = null;
			sPResourcePath2 = parentWeb.GetWebRelativeUrlFromUrl(sPResourcePath, includeQueryString: true, canonicalizeUrl: false);
			if (objectManager.RootWebOnlyList.ContainsKey(listId) && objectManager.RootWebOnlyList[listId])
			{
				try
				{
					sPResourcePath = objectManager.CombineUrl(objectManager.Site.RootWeb.ServerRelativePath, SPResourcePath.FromDecodedUrl(folderUrl));
					sPResourcePath2 = parentWeb.GetWebRelativeUrlFromUrl(sPResourcePath, includeQueryString: true, canonicalizeUrl: false);
				}
				catch
				{
				}
				return sPResourcePath2;
			}
			if (checkTargetUrl)
			{
				objectManager.MapObjectUrl(folderId, sPResourcePath);
			}
		}
		return parentWeb.GetWebRelativeUrlFromUrl(sPResourcePath, includeQueryString: true, canonicalizeUrl: false);
	}

	private static SPResourcePath GetParentUrl(Guid folderId, string folderUrl, Guid folderParentId, Guid listId, Guid parentWebId, ImportObjectManager objectManager)
	{
		SPResourcePath sPResourcePath = null;
		Guid parentId = ((folderUrl.Length == 0) ? parentWebId : folderParentId);
		sPResourcePath = objectManager.GetTargetParentPath(folderId, parentId);
		if (sPResourcePath == null && objectManager.RootWebOnlyList.ContainsKey(listId))
		{
			sPResourcePath = objectManager.GetTargetParentPath(folderId, parentWebId);
		}
		if (sPResourcePath == null && objectManager.ImportSettings.MigrationType == SPMigrationType.Copy)
		{
			return null;
		}
		if (sPResourcePath != null && objectManager.RootWebOnlyList.ContainsKey(listId) && sPResourcePath.DecodedUrl.EndsWith("/Lists/", StringComparison.OrdinalIgnoreCase))
		{
			sPResourcePath = objectManager.CombineUrl(objectManager.GetTargetParentPath(folderId, parentWebId), SPResourcePath.FromDecodedUrl("/Lists/"));
		}
		else if (sPResourcePath != null && objectManager.RootWebOnlyList.ContainsKey(listId) && sPResourcePath.DecodedUrl.EndsWith("/_catalogs/", StringComparison.OrdinalIgnoreCase))
		{
			sPResourcePath = objectManager.CombineUrl(objectManager.GetTargetParentPath(folderId, parentWebId), SPResourcePath.FromDecodedUrl("/_catalogs/"));
		}
		if (sPResourcePath == null && listId != Guid.Empty)
		{
			sPResourcePath = objectManager.GetTargetParentPath(listId, Guid.Empty);
			if (sPResourcePath == null)
			{
				foreach (KeyValuePair<Guid, SPImportObject> item in objectManager.RootObjectMap)
				{
					SPImportObject value = item.Value;
					if (value.Type == SPDeploymentObjectType.ListItem && value.ParentId == listId)
					{
						SPList listFromFolderUrl = objectManager.GetListFromFolderUrl(value.TargetParentUrl, null);
						if (listFromFolderUrl != null)
						{
							sPResourcePath = SPResourcePath.Concat(listFromFolderUrl.RootFolderPath, SPResourcePath.DirectorySeparator);
						}
						break;
					}
				}
			}
		}
		return sPResourcePath;
	}

	private SPFolder GetFolderFromDatabase(SPWeb parentWeb, Guid folderId, string sourceFolderUrl, bool restoreRecycleBinItems)
	{
		SPFolder result = null;
		SqlSession sqlSession = base.ImportObjectManager.SqlSession;
		using (SqlCommand sqlCommand = GetCommandToFindFolderInDatabase())
		{
			sqlCommand.Parameters["@SiteId"].Value = parentWeb.Site.ID;
			sqlCommand.Parameters["@FolderId"].Value = folderId;
			if (restoreRecycleBinItems)
			{
				sqlCommand.Parameters["@RestoreRecycleBinItems"].Value = 1;
			}
			using SqlDataReader sqlDataReader = sqlSession.ExecuteReader(sqlCommand);
			object value = sqlCommand.Parameters["@ReturnValue"].Value;
			switch ((value != null) ? ((int)value) : 0)
			{
			case 80:
			{
				SPException ex = new SPException(SPResource.GetString("ImportGuidAlreadyExists", sourceFolderUrl, folderId.ToString()));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
				throw ex;
			}
			case 30001:
			{
				SPException ex2 = new SPException(SPResource.GetString("ImportGuidAlreadyExistsInRecycleBin", sourceFolderUrl));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, throwNewException: false);
				throw ex2;
			}
			default:
				if (sqlDataReader.HasRows && sqlDataReader.FieldCount == 2)
				{
					sqlDataReader.Read();
					Guid guid = sqlDataReader.GetGuid(0);
					string path = sqlDataReader.GetString(1);
					if (guid != parentWeb.ID)
					{
						string message = SPResource.GetString("FolderParentWebIdMismatch", guid, parentWeb.ID);
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, new InvalidOperationException(message), throwNewException: false);
						throw new InvalidOperationException(message);
					}
					SPResourcePath sPResourcePath = null;
					sPResourcePath = SPUtility.ConvertToServiceRelUrl(SPResourcePath.FromDecodedUrl(path), parentWeb.ServerRelativePath);
					result = parentWeb.GetFolder(sPResourcePath);
				}
				else
				{
					string text = string.Format(CultureInfo.InvariantCulture, "No folder with id {0} was found in the site collection with id {1}", new object[2]
					{
						folderId,
						parentWeb.Site.ID
					});
					ULS.SendTraceTag(16913482u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, text);
				}
				break;
			}
		}
		return result;
	}

	private static SqlCommand GetCommandToFindFolderInDatabase()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "proc_DeplGetFolderById ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@FolderId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@RestoreRecycleBinItems", SqlDbType.Bit));
		sqlCommand.Parameters.Add(new SqlParameter("@ReturnValue", SqlDbType.Int));
		sqlCommand.Parameters["@ReturnValue"].Direction = ParameterDirection.ReturnValue;
		return sqlCommand;
	}

	private SPFolder CreateFolder(SPWeb parentWeb)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = ((base.ImportSettings != null && base.ImportSettings.IsMigrationJob) ? new SPReliabilityMonitor("FolderSerializer_Create", TaggingUtilities.ReserveTag(6865988u), TaggingUtilities.ReserveTag(6865989u), TaggingUtilities.ReserveTag(6865990u), base.ImportSettings.JobId.ToString(), base.ImportSettings.SubscriptionId, null, null, SPLogType.Diagnostic) : null);
		SerializationInfoHelper infoHelper = base.InfoHelper;
		ImportObjectManager importObjectManager = base.ImportObjectManager;
		SPFolder sPFolder = null;
		SerializationInfo info = infoHelper.Info;
		Guid guid = Guid.Empty;
		SPResourcePath sPResourcePath = null;
		bool flag = false;
		string text = info.GetString("Url");
		Guid guid2 = new Guid(info.GetString("Id"));
		if (infoHelper.Contains("ContainingDocumentLibrary"))
		{
			guid = importObjectManager.GetTargetId(new Guid(infoHelper.Info.GetString("ContainingDocumentLibrary")));
		}
		Guid guid3 = new Guid(infoHelper.Info.GetString("ParentFolderId"));
		sPResourcePath = (importObjectManager.ImportSettings.RetainObjectIdentity ? (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(text) : SPResourcePath.FromLegacyUrl(text)) : GetFolderUrl(guid2, text, guid3, guid, parentWeb, importObjectManager));
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(sPResourcePath);
		ULS.SendTraceTag(18098381u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Creating folder id: {0}. Source folder url: {1}. Target folder url: {2}", guid2.ToString(), text, decodedUrlOrDefault);
		if (!ValidateFolderName(parentWeb, sPResourcePath, guid))
		{
			sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6865991u), "Invalid folder name");
			if (base.ImportSettings != null && base.ImportSettings.IsMigrationJob)
			{
				throw new ArgumentException("Invalid Folder Name.");
			}
			return null;
		}
		Guid guid4 = (importObjectManager.ImportSettings.RetainObjectIdentity ? guid2 : Guid.NewGuid());
		int num = decodedUrlOrDefault.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
		if (guid != Guid.Empty && num >= 0 && infoHelper.Contains("ListItemIntId"))
		{
			int @int = infoHelper.Info.GetInt32("ListItemIntId");
			SPList list = GetList(guid, guid2, text, guid3, parentWeb, importObjectManager);
			if (list != null)
			{
				SPListItem sPListItem = list.GetItems(SPQuery.TrivialQuery).Add(importObjectManager.CombineUrl(parentWeb.ServerRelativePath, SPResourcePath.FromDecodedUrl(decodedUrlOrDefault.Substring(0, num))), SPFileSystemObjectType.Folder, null);
				string text2 = decodedUrlOrDefault.Substring(num + 1);
				ULS.SendTraceTag(18098382u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Folder name is {0}", text2);
				if (!text2.EndsWith("_.000", StringComparison.OrdinalIgnoreCase))
				{
					if (sPListItem.Fields.GetField("Title", bThrowException: false) != null)
					{
						sPListItem["Title"] = text2;
					}
					sPListItem.Name = text2;
				}
				if (!IsDocLibRowIdTaken(importObjectManager, list, guid4, @int))
				{
					sPListItem.SetIDForMigration(@int);
				}
				if (infoHelper.Contains("SortBehavior"))
				{
					string value = infoHelper.Info.GetString("SortBehavior");
					if (Convert.ToInt32(value, CultureInfo.InvariantCulture) == 0)
					{
						sPListItem.SortType = SPFileSystemObjectType.File;
					}
				}
				try
				{
					bool bIsPublish = !sPListItem.ParentList.EnableModeration;
					ULS.SendTraceTag(18098383u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Calling MigrationAddOrUpdate");
					sPListItem.MigrationAddOrUpdate(bAddNew: true, bIsPublish, guid4, bNoVersion: false, importObjectManager.ImportSettings.SuppressAfterEvents, importObjectManager.ImportSettings.MigrationType == SPMigrationType.Copy);
				}
				catch (Exception ex)
				{
					SPException ex2 = ex as SPException;
					bool flag2 = ex2 != null && ex2.ErrorCode == -2130245363;
					bool flag3 = false;
					if (flag2)
					{
						SPFolder folder = parentWeb.GetFolder(guid4);
						folder = (folder.Exists ? folder : null);
						if (folder == null)
						{
							ex2.ErrorCode = -2147213289;
						}
						else
						{
							flag3 = true;
						}
					}
					bool flag4 = false;
					int errorCode = DeploymentLogger.GetErrorCode(ex, 0);
					if (errorCode == -2146232060 || flag3)
					{
						flag4 = importObjectManager.SetRetryState(errorCode);
					}
					bool flag5 = ex2 != null && ex2.ErrorCode == -2130247057;
					if (flag5)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "Either: the parent to folder {0} with parent id {1} was not found; or a file stream is associated with a folder.", new object[2] { decodedUrlOrDefault, guid3 });
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, message);
					}
					else if (!flag4)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
					}
					if (sPReliabilityMonitor != null)
					{
						if (flag5 || flag2 || flag4 || DeploymentLogger.IsExpectedFailure(ex))
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6865992u), ex);
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6865993u), ex);
						}
					}
					bool haltOnNonfatalError = base.ImportSettings.HaltOnNonfatalError;
					bool flag6 = flag2 || flag4 || !base.ImportSettings.IsMigrationJob;
					if (!haltOnNonfatalError && flag6)
					{
						ULS.SendTraceTag(17916108u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Ignoring exception {0} in folder creation with message {1} and passing back null.\nStack: {2}", ex.GetType(), ex.Message, ex.StackTrace);
						return null;
					}
					ULS.SendTraceTag(17916109u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Throwing exception {0} in folder creation with message {1}\nStack: {2}", ex.GetType(), ex.Message, ex.StackTrace);
					throw;
				}
				ULS.SendTraceTag(18098384u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Done adding or updating listitem for this folder.");
			}
			else
			{
				try
				{
					ULS.SendTraceTag(18098385u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "No list found. Call CreateFolderOnImport");
					parentWeb.Request.CreateFolderOnImport(parentWeb.Url, decodedUrlOrDefault, guid4, 0);
				}
				catch (SPException ex3)
				{
					if (ex3.ErrorCode != -2130245363)
					{
						if (sPReliabilityMonitor != null)
						{
							if (DeploymentLogger.IsExpectedFailure(ex3))
							{
								sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868992u), ex3);
							}
							else
							{
								sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6865995u), ex3);
							}
						}
						throw;
					}
					sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6865994u), ex3);
					flag = true;
				}
				ULS.SendTraceTag(18098386u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished CreateFolderOnImport");
			}
		}
		else
		{
			try
			{
				ULS.SendTraceTag(18098387u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Calling CreateFolderOnImport");
				parentWeb.Request.CreateFolderOnImport(parentWeb.Url, decodedUrlOrDefault, guid4, 0);
			}
			catch (SPException ex4)
			{
				if (ex4.ErrorCode != -2130245363)
				{
					if (sPReliabilityMonitor != null)
					{
						if (DeploymentLogger.IsExpectedFailure(ex4))
						{
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868993u), ex4);
						}
						else
						{
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6865997u), ex4);
						}
					}
					throw;
				}
				sPReliabilityMonitor?.ExpectedFailure(TaggingUtilities.ReserveTag(6865996u), ex4);
				flag = true;
			}
			ULS.SendTraceTag(18098388u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished CreateFolderOnImport");
		}
		sPFolder = parentWeb.GetFolder(sPResourcePath);
		ULS.SendTraceTag(18098389u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Got new folder based on url. Is folder null? {0}.", sPFolder == null);
		if (!importObjectManager.ImportSettings.RetainObjectIdentity || flag)
		{
			importObjectManager.MapObjectId(guid2, guid4);
		}
		importObjectManager.MapObjectUrl(guid2, sPFolder.ServerRelativePath);
		sPReliabilityMonitor?.Success();
		return sPFolder;
	}

	private bool ValidateFolderName(SPWeb parentWeb, SPResourcePath folderPath, Guid listId)
	{
		string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(folderPath);
		bool result = true;
		int num = decodedUrlOrDefault.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
		string text = string.Empty;
		if (num > -1 && decodedUrlOrDefault.Length > num + 1)
		{
			text = decodedUrlOrDefault.Substring(num + 1);
		}
		if (text.StartsWith("_vti_", StringComparison.OrdinalIgnoreCase))
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("InvalidFileName", text));
			result = false;
		}
		if (base.ImportObjectManager.RootWebOnlyList.ContainsKey(listId) && base.ImportObjectManager.RootWebOnlyList[listId] && !parentWeb.IsRootWeb)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("SkippingImport"));
			result = false;
		}
		return result;
	}

	private SPList GetList(Guid origListId, Guid origFolderId, string origFolderUrl, Guid folderParentId, SPWeb parentWeb, ImportObjectManager objectManager)
	{
		SPList sPList = null;
		if (!objectManager.IsSystemObject(origListId, SPObjectType.List) && objectManager.ImportSettings.RetainObjectIdentity)
		{
			sPList = objectManager.GetList(parentWeb, origListId);
		}
		else
		{
			SPResourcePath sPResourcePath = GetParentUrl(origFolderId, origFolderUrl, folderParentId, origListId, parentWeb.ID, objectManager);
			SPFolder sPFolder = null;
			Guid guid;
			if (sPResourcePath != null)
			{
				if (!sPResourcePath.DecodedUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					sPResourcePath = SPResourcePath.Concat(SPResourcePath.DirectorySeparator, sPResourcePath);
				}
				SPResourcePath sPResourcePath2 = null;
				sPResourcePath2 = SPUtility.ConvertToServiceRelUrl(sPResourcePath, parentWeb.ServerRelativePath);
				sPFolder = parentWeb.GetFolder(sPResourcePath2);
				guid = sPFolder.ParentListId;
			}
			else
			{
				guid = objectManager.GetTargetId(origListId);
			}
			if (guid != Guid.Empty)
			{
				try
				{
					sPList = objectManager.GetListAndCacheIfMissing(parentWeb, objectManager.GetTargetId(guid));
				}
				catch (Exception)
				{
				}
			}
		}
		if (sPList != null)
		{
			sPList.Items.AvoidUserLookupForSelect = true;
		}
		return sPList;
	}

	private static bool IsDocLibRowIdTaken(ImportObjectManager objManager, SPList list, Guid folderId, int originalListItemId)
	{
		string listItemUrl = null;
		bool deleteRecycleBinItems = !objManager.IsSystemObject(folderId, SPObjectType.DocLibFolder) && !objManager.IsSystemObject(folderId, SPObjectType.Folder) && objManager.ImportSettings.RetainObjectIdentity;
		objManager.FindListItemAndReserveId(list.ID, folderId, list.ParentWeb.ID, originalListItemId, isListItem: false, deleteRecycleBinItems, ref listItemUrl, out var _, out var _, out var _, out var isIdTaken);
		return isIdTaken;
	}

	protected override void DeleteObject(DeploymentObject deployObject)
	{
		SPFolder sPFolder = null;
		base.ImportObjectManager.EnsureParentWebId(deployObject);
		if (deployObject.ParentWebId != Guid.Empty)
		{
			SPWeb parentWeb = GetParentWeb(deployObject);
			if (!IsSystemFolder(base.ImportObjectManager, deployObject.Id) && base.ImportSettings.RetainObjectIdentity)
			{
				sPFolder = parentWeb.GetFolder(deployObject.Id);
			}
			else
			{
				SPResourcePath folderUrl = GetFolderUrl(deployObject.Id, deployObject.Url, deployObject.ParentId, Guid.Empty, parentWeb, base.ImportObjectManager);
				sPFolder = parentWeb.GetFolder(folderUrl);
			}
		}
		if (sPFolder != null)
		{
			try
			{
				sPFolder = (sPFolder.Exists ? sPFolder : null);
			}
			catch (FileNotFoundException)
			{
				sPFolder = null;
			}
			if (sPFolder != null && !IsAttachmentFolder(sPFolder))
			{
				sPFolder.Delete();
				return;
			}
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", SPResource.GetString("FolderObject"), deployObject.Id.ToString()));
		}
	}

	private static bool IsAttachmentFolder(SPFolder folder)
	{
		bool pbIsAttachment = false;
		folder.ParentWeb.Request.IsAttachment(folder.ServerRelativeUrl, out pbIsAttachment);
		return pbIsAttachment;
	}

	private SPWeb GetParentWeb(DeploymentObject deployObject)
	{
		SPWeb sPWeb = null;
		string text = null;
		if (!base.ImportObjectManager.IsSystemObject(deployObject.ParentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
		{
			sPWeb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(deployObject.ParentWebId));
		}
		else
		{
			SPResourcePath parentUrl = GetParentUrl(deployObject.Id, deployObject.Url, deployObject.ParentId, Guid.Empty, deployObject.ParentWebId, base.ImportObjectManager);
			if (parentUrl != null)
			{
				sPWeb = base.ImportObjectManager.GetParentWeb(parentUrl, typeof(SPFolder));
			}
			else
			{
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.ParentWebUrl);
				sPWeb = base.ImportObjectManager.GetWeb(text);
			}
		}
		if (sPWeb == null)
		{
			string text2 = SPResource.GetString("FolderObject");
			if (text == null && base.ImportSettings.RetainObjectIdentity)
			{
				text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.ParentWebUrl);
			}
			SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", text2, deployObject.Url, (text == null) ? string.Empty : text));
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, throwNewException: false);
			throw ex;
		}
		return sPWeb;
	}
}
