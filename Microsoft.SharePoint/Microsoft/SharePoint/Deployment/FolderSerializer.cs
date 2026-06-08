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

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x0200178A RID: 6026
	internal class FolderSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600F9F5 RID: 63989 RVA: 0x006202C8 File Offset: 0x0061E4C8
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			if (base.HandleDelete(obj as DeploymentObject))
			{
				return null;
			}
			new Guid(info.GetString("Id"));
			string @string = info.GetString("Url");
			base.InitializeLoggerObject(SPDeploymentObjectType.Folder, "Url");
			bool flag = false;
			bool flag2 = false;
			SPWeb spweb = null;
			SPFolder spfolder = null;
			spweb = this.GetParentWeb(base.InfoHelper);
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("ImportingFromUrl", new object[] { @string }));
			spfolder = this.GetFolder(spweb);
			if (!SecurityCheck.OnFolderImport(base.ImportContext, spweb, spfolder))
			{
				return null;
			}
			if (spfolder == null)
			{
				try
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, SPResource.GetString("ImportCreatingObject", new object[0]));
					spfolder = this.CreateFolder(spweb);
					flag = true;
				}
				catch (UnauthorizedAccessException ex)
				{
					SPException ex2 = new SPException(SPResource.GetString("AccessDenied", new object[0]), ex);
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex2, false);
					if (base.ImportSettings.HaltOnWarning || base.ImportSettings.IsMigrationJob)
					{
						throw ex2;
					}
					spfolder = null;
				}
				catch (Exception ex3)
				{
					SPException ex4 = ex3 as SPException;
					if (ex4 == null)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex3.Message);
						throw;
					}
					if (ex4.ErrorCode == -2130247139)
					{
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, SPResource.GetString("ParentFolderNotFound", new object[0]));
						if (base.ImportSettings.HaltOnNonfatalError || base.ImportSettings.IsMigrationJob)
						{
							throw;
						}
					}
					else
					{
						ImportStreamingContext importStreamingContext = context.Context as ImportStreamingContext;
						ImportObjectManager objectManager = importStreamingContext.ObjectManager;
						if (objectManager.SetRetryState(ex4.ErrorCode))
						{
							return null;
						}
						throw;
					}
				}
			}
			if (spfolder == null)
			{
				return null;
			}
			if (!flag && base.ImportSettings.RetainObjectIdentity)
			{
				Guid guid = Guid.Empty;
				string string2 = info.GetString("Url");
				Guid guid2 = new Guid(base.InfoHelper.Info.GetString("ParentFolderId"));
				if (base.InfoHelper.Contains("ContainingDocumentLibrary"))
				{
					guid = base.ImportObjectManager.GetTargetId(new Guid(base.InfoHelper.Info.GetString("ContainingDocumentLibrary")));
				}
				Guid guid3 = new Guid(info.GetString("Id"));
				SPResourcePath folderUrl = FolderSerializer.GetFolderUrl(guid3, string2, guid2, guid, spweb, base.ImportObjectManager, false);
				ULS.SendTraceTag(18098374U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Folder source url: {0}, target url: {1}.", new object[]
				{
					spfolder.Url,
					SPResourcePath.ToDecodedUrl(folderUrl)
				});
				if (!string.IsNullOrEmpty(spfolder.Url) && !SPResourcePath.IsNullOrEmpty(folderUrl) && folderUrl.DecodedUrl != spfolder.Url)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("MovingObject", new object[] { spfolder.Url, folderUrl }));
					spfolder.MoveTo(folderUrl);
					spweb.Request.ClearListCache();
					spfolder = spweb.GetFolder(folderUrl);
					base.ImportObjectManager.MapObjectUrl(guid3, spfolder.ServerRelativePath);
				}
			}
			if (base.InfoHelper.Contains("WelcomePageUrl"))
			{
				try
				{
					spfolder.WelcomePage = info.GetString("WelcomePageUrl");
					flag2 = true;
				}
				catch (Exception ex5)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, ex5, false);
					if (base.ImportSettings.HaltOnWarning)
					{
						throw;
					}
				}
			}
			bool useSecurityMappingDirectly = base.ImportObjectManager.ImportSettings.UseSecurityMappingDirectly;
			bool flag3 = base.ImportObjectManager.ShouldImportAuthorEditorInfo();
			ULS.SendTraceTag(18098375U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "shouldImportUserInfo: {0}", new object[] { flag3 });
			Hashtable properties = spfolder.Properties;
			if (properties != null)
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (object obj2 in properties.Keys)
				{
					string text = (string)obj2;
					stringBuilder.Append(text).Append(",");
				}
				ULS.SendTraceTag(24498209U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "{0} folder properties: [{1}]", new object[] { properties.Count, stringBuilder });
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
							ImportObjectManager.ImportUser importUser = base.ImportObjectManager.GetImportUser(base.InfoHelper, spweb, "Author");
							if (importUser != null)
							{
								properties["vti_author"] = importUser.Login;
								flag2 = true;
							}
						}
						else
						{
							SPUser user = base.ImportObjectManager.GetUser(base.InfoHelper, spweb, "Author");
							if (user != null)
							{
								properties["vti_author"] = user.LoginName;
								flag2 = true;
							}
						}
						ULS.SendTraceTag(18098376U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Done setting folder MKEY_Author property.");
						goto IL_05C9;
					}
					catch (Exception ex6)
					{
						ULS.SendTraceTag(2885657U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Author field for FolderSerializer. UseSecurityMappingDirectly = {0}. {1}", new object[]
						{
							useSecurityMappingDirectly.ToString(),
							ex6
						});
						if (!(ex6 is SPException) || !useSecurityMappingDirectly)
						{
							throw;
						}
						goto IL_05C9;
					}
				}
				ULS.SendTraceTag(24498210U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Skip setting Author in FolderSerializer.");
				IL_05C9:
				if (base.InfoHelper.Contains("ModifiedBy"))
				{
					try
					{
						if (preserveDeletedUserMetadataReferences)
						{
							ImportObjectManager.ImportUser importUser2 = base.ImportObjectManager.GetImportUser(base.InfoHelper, spweb, "ModifiedBy");
							if (importUser2 != null)
							{
								ULS.SendTraceTag(22288320U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Set editor as [{0}]. Folder properties is not null: {1}; Folder property editor exists: {2}", new object[]
								{
									importUser2.Login,
									properties != null,
									properties.ContainsKey("vti_modifiedby")
								});
								properties["vti_modifiedby"] = importUser2.Login;
								flag2 = true;
							}
						}
						else
						{
							SPUser user2 = base.ImportObjectManager.GetUser(base.InfoHelper, spweb, "ModifiedBy");
							if (user2 != null)
							{
								ULS.SendTraceTag(22288321U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Set editor as [{0}]. Folder properties is not null: {1}; Folder property editor exists: {2}", new object[]
								{
									user2.LoginName,
									properties != null,
									properties.ContainsKey("vti_modifiedby")
								});
								properties["vti_modifiedby"] = user2.LoginName;
								flag2 = true;
							}
						}
						ULS.SendTraceTag(18098377U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Done setting folder MKEY_ModifiedBy property.");
						goto IL_0768;
					}
					catch (Exception ex7)
					{
						ULS.SendTraceTag(2885658U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.High, "Exception getting user for Editor field for FolderSerializer. UseSecurityMappingDirectly = {0}. {1}", new object[]
						{
							useSecurityMappingDirectly.ToString(),
							ex7
						});
						if (!(ex7 is SPException) || !useSecurityMappingDirectly)
						{
							throw;
						}
						goto IL_0768;
					}
				}
				ULS.SendTraceTag(24498211U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Skip setting ModifiedBy in FolderSerializer.");
				try
				{
					IL_0768:
					if (base.InfoHelper.Contains("TimeLastModified") && base.InfoHelper.Info != null)
					{
						ULS.SendTraceTag(24498240U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Set timeLastModified to [{0}]", new object[] { base.InfoHelper.Info.GetDateTime("TimeLastModified") });
						properties["vti_timelastmodified"] = base.InfoHelper.Info.GetDateTime("TimeLastModified");
						flag2 = true;
					}
					if (base.InfoHelper.Contains("TimeCreated") && base.InfoHelper.Info != null)
					{
						ULS.SendTraceTag(24498241U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Set timeCreated to [{0}]", new object[] { base.InfoHelper.Info.GetDateTime("TimeCreated") });
						properties["vti_timecreated"] = base.InfoHelper.Info.GetDateTime("TimeCreated");
						flag2 = true;
					}
				}
				catch (Exception ex8)
				{
					ULS.SendTraceTag(24498242U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Unexpected, "Exception setting vti_timeLastModified or vti_timeCreated property for folder. {0}", new object[] { ex8 });
					throw;
				}
			}
			ULS.SendTraceTag(18098378U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Folder has property? {0}", new object[] { base.InfoHelper.Contains("Properties") });
			if (base.InfoHelper.Contains("Properties"))
			{
				ArrayList arrayList = (ArrayList)info.GetValue("Properties", typeof(ArrayList));
				if (arrayList != null)
				{
					ULS.SendTraceTag(18098379U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Updating {0} folder properties", new object[] { arrayList.Count });
					foreach (object obj3 in arrayList)
					{
						DictionarySerializer dictionarySerializer = new DictionarySerializer();
						DictionaryEntry dictionaryEntry = (DictionaryEntry)dictionarySerializer.SetObjectData(null, (SerializationInfo)obj3, context, selector);
						ULS.SendTraceTag(18098380U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Set folder property {0}", new object[] { dictionaryEntry.Key });
						if ((string)dictionaryEntry.Key == "SourceThemeUrl")
						{
							string text2 = dictionaryEntry.Value as string;
							if (!string.IsNullOrEmpty(text2))
							{
								dictionaryEntry.Value = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(text2);
							}
						}
						if (!((string)dictionaryEntry.Key == "vti_author") && !((string)dictionaryEntry.Key == "vti_modifiedby"))
						{
							if (properties.ContainsKey(dictionaryEntry.Key))
							{
								if (!(properties[dictionaryEntry.Key].GetType() == typeof(int)) || ((MetaInfoProperty)dictionaryEntry.Value).Type != MetaInfoValueType.String)
								{
									properties[dictionaryEntry.Key] = ((MetaInfoProperty)dictionaryEntry.Value).Value;
								}
								else
								{
									ULS.SendTraceTag(2115341U, ULSCat.msoulscat_WSS_Topology, ULSTraceLevel.High, "Skipped setting property {0} with value {1} as the type in source is {2} and the type in target is {3}", new object[]
									{
										dictionaryEntry.Key,
										((MetaInfoProperty)dictionaryEntry.Value).Value,
										((MetaInfoProperty)dictionaryEntry.Value).Type,
										properties[dictionaryEntry.Key].GetType()
									});
								}
							}
							else
							{
								properties.Add(dictionaryEntry.Key, ((MetaInfoProperty)dictionaryEntry.Value).Value);
							}
						}
					}
					flag2 = true;
				}
			}
			bool flag4 = base.ImportSettings != null && base.ImportSettings.MigrationType == SPMigrationType.Copy;
			if (!flag && flag4 && (SPKillSwitch.IsActivated(new Guid("386ba888-df4c-45d1-ba80-bf70cb70344b"), "03/15/2018", "HandleNamingConflitMigration") || base.ImportSettings.NameConflictBehavior != SPMigrationNameConflictBehavior.Replace))
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("IgnoringItem", new object[0]));
			}
			else if (flag2)
			{
				try
				{
					spfolder.UpdateOnImport(flag4);
				}
				catch (SqlException ex9)
				{
					base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex9.Message);
					ImportStreamingContext importStreamingContext2 = context.Context as ImportStreamingContext;
					ImportObjectManager objectManager2 = importStreamingContext2.ObjectManager;
					if (objectManager2.SetRetryState(ex9.ErrorCode))
					{
						return null;
					}
					throw;
				}
			}
			return spfolder;
		}

		// Token: 0x0600F9F6 RID: 63990 RVA: 0x00620FC8 File Offset: 0x0061F1C8
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			base.InitializeExport(info, context.Context as ExportStreamingContext);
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
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Progress, base.LoggerObject, SPResource.GetString("Exporting", new object[0]) + " " + exportObject.Url);
			SerializationInfoHelper infoHelper = base.InfoHelper;
			infoHelper.AddValue("Id", exportObject.Id);
			string url = exportObject.Url;
			string text = SPUtility.ConvertToServiceRelUrl(url, web.ServerRelativeUrl);
			infoHelper.AddValue("Url", text);
			infoHelper.AddValue("Name", 4, dataRow, false);
			infoHelper.AddValue("ParentFolderId", exportObject.ParentId.ToString());
			infoHelper.AddValue("ParentWebId", exportObject.ParentWebId.ToString());
			infoHelper.AddValue("ParentWebUrl", web.ServerRelativeUrl);
			infoHelper.AddValue("ContainingDocumentLibrary", 5, dataRow, true);
			if (!(dataRow.ItemArray[5] is DBNull))
			{
				infoHelper.AddValue("ListItemIntId", dataRow.ItemArray[6]);
			}
			infoHelper.AddValue("WelcomePageUrl", 7, dataRow, true);
			infoHelper.AddValue("WelcomePageParameters", 8, dataRow, true);
			infoHelper.AddValue("TimeCreated", 12, dataRow, true);
			infoHelper.AddValue("TimeLastModified", 13, dataRow, true);
			if (!(dataRow.ItemArray[15] is DBNull))
			{
				infoHelper.AddValue("SortBehavior", 15, dataRow, true);
			}
			Hashtable metaInfo = FolderSerializer.GetMetaInfo(dataRow[11], web, info, base.ExportObjectManager);
			if (metaInfo != null && metaInfo.Count > 0)
			{
				info.AddValue("Properties", metaInfo, typeof(Hashtable));
			}
		}

		// Token: 0x0600F9F7 RID: 63991 RVA: 0x00621224 File Offset: 0x0061F424
		internal static Hashtable GetMetaInfo(object metaInfoObject, SPWeb parentWeb, SerializationInfo info, ExportObjectManager objectManager)
		{
			Hashtable hashtable = null;
			if (!(metaInfoObject is DBNull))
			{
				object unCompressListMetaInfoForExport = parentWeb.Request.GetUnCompressListMetaInfoForExport(parentWeb.Url, (byte[])metaInfoObject);
				MetaInfoHandler metaInfoHandler = new MetaInfoHandler(unCompressListMetaInfoForExport);
				if (metaInfoHandler.Contains("vti_author"))
				{
					SPUser userFromMetaInfo = FolderSerializer.GetUserFromMetaInfo(metaInfoHandler["vti_author"], objectManager);
					if (userFromMetaInfo != null)
					{
						info.AddValue("Author", userFromMetaInfo.ID);
						objectManager.AddUserGroupLookup(userFromMetaInfo.ID, false);
					}
				}
				if (metaInfoHandler.Contains("vti_modifiedby"))
				{
					SPUser userFromMetaInfo2 = FolderSerializer.GetUserFromMetaInfo(metaInfoHandler["vti_modifiedby"], objectManager);
					if (userFromMetaInfo2 != null)
					{
						info.AddValue("ModifiedBy", userFromMetaInfo2.ID);
						objectManager.AddUserGroupLookup(userFromMetaInfo2.ID, false);
					}
				}
				metaInfoHandler.ScrubClean();
				hashtable = metaInfoHandler.ToDictionary();
			}
			return hashtable;
		}

		// Token: 0x0600F9F8 RID: 63992 RVA: 0x006212F4 File Offset: 0x0061F4F4
		private static SPUser GetUserFromMetaInfo(MetaInfoProperty mip, ExportObjectManager objectManager)
		{
			SPUser spuser = null;
			if (mip != null)
			{
				string text = (string)mip.Value;
				if (text.IndexOf("\\\\", StringComparison.OrdinalIgnoreCase) >= 0)
				{
					text = text.Replace("\\\\", "\\");
				}
				try
				{
					spuser = objectManager.GetUserByLogin(text);
				}
				catch (SPException)
				{
				}
			}
			return spuser;
		}

		// Token: 0x0600F9F9 RID: 63993 RVA: 0x00621350 File Offset: 0x0061F550
		private SPWeb GetParentWeb(SerializationInfoHelper infoHelper)
		{
			SPWeb spweb = null;
			Guid empty = Guid.Empty;
			SPResourcePath spresourcePath = null;
			SerializationInfo info = infoHelper.Info;
			Guid guid = new Guid(info.GetString("ParentWebId"));
			if (infoHelper.Contains("ContainingDocumentLibrary"))
			{
				empty = new Guid(infoHelper.Info.GetString("ContainingDocumentLibrary"));
			}
			string @string = info.GetString("Url");
			if (base.ImportObjectManager.RootWebOnlyList.ContainsKey(empty) && base.ImportObjectManager.RootWebOnlyList[empty])
			{
				spweb = base.ImportObjectManager.Site.RootWeb;
				if (!base.ImportObjectManager.SourceIdToDestUrlMap.ContainsKey(spweb.ID))
				{
					base.ImportObjectManager.MapObjectUrl(spweb.ID, spweb.ServerRelativePath);
				}
			}
			else if (!base.ImportObjectManager.IsSystemObject(guid, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
			{
				spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(guid));
			}
			else
			{
				Guid guid2 = new Guid(info.GetString("Id"));
				Guid guid3 = new Guid(infoHelper.Info.GetString("ParentFolderId"));
				spresourcePath = FolderSerializer.GetParentUrl(guid2, @string, guid3, empty, guid, base.ImportObjectManager);
				if (!SPResourcePath.IsNullOrEmpty(spresourcePath))
				{
					spweb = base.ImportObjectManager.GetParentWeb(spresourcePath, typeof(SPFolder));
				}
				if (SPResourcePath.IsNullOrEmpty(spresourcePath) || spweb == null)
				{
					spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(guid));
					if (spweb == null && infoHelper.Contains("ParentWebUrl"))
					{
						string string2 = info.GetString("ParentWebUrl");
						if (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSerializer.FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich"))
						{
							spresourcePath = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(SPResourcePath.FromDecodedUrl(string2));
						}
						else
						{
							spresourcePath = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(SPResourcePath.FromLegacyUrl(string2));
						}
						spweb = base.ImportObjectManager.GetWeb(spresourcePath);
					}
				}
				if (spweb != null)
				{
					base.ImportObjectManager.MapObjectId(guid, spweb.ID);
				}
			}
			if (spweb == null)
			{
				string string3 = SPResource.GetString("FileObject", new object[0]);
				if (SPResourcePath.IsNullOrEmpty(spresourcePath))
				{
					spresourcePath = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSerializer.FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(info.GetString("ParentWebUrl")) : SPResourcePath.FromLegacyUrl(info.GetString("ParentWebUrl")));
				}
				SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", new object[]
				{
					string3,
					@string,
					SPResourcePath.GetDecodedUrlOrDefault(spresourcePath)
				}));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				throw ex;
			}
			return spweb;
		}

		// Token: 0x0600F9FA RID: 63994 RVA: 0x00621611 File Offset: 0x0061F811
		private static bool IsSystemFolder(ImportObjectManager objectManager, Guid folderId)
		{
			return objectManager.IsSystemObject(folderId, SPObjectType.Folder) || objectManager.IsSystemObject(folderId, SPObjectType.DocLibFolder);
		}

		// Token: 0x0600F9FB RID: 63995 RVA: 0x00621628 File Offset: 0x0061F828
		private SPFolder GetFolder(SPWeb parentWeb)
		{
			SerializationInfo info = base.InfoHelper.Info;
			Guid guid = new Guid(info.GetString("Id"));
			string @string = info.GetString("Url");
			SPFolder spfolder;
			if (FolderSerializer.IsSystemFolder(base.ImportObjectManager, guid))
			{
				if (!SPKillSwitch.IsActivated(new Guid("1e2a96fb-f9e4-48f9-b49d-c243ec174456"), "12/1/2016", "GetFolderSPResourcePathErrorKillSwitch"))
				{
					spfolder = parentWeb.GetFolder(SPResourcePath.FromDecodedUrl(@string));
				}
				else
				{
					spfolder = parentWeb.GetFolder(@string);
				}
				spfolder = (spfolder.Exists ? spfolder : null);
			}
			else if (base.ImportSettings.RetainObjectIdentity)
			{
				spfolder = this.GetFolderFromDatabase(parentWeb, guid, @string, true);
			}
			else
			{
				Guid guid2 = new Guid(base.InfoHelper.Info.GetString("ParentFolderId"));
				Guid empty = Guid.Empty;
				if (base.InfoHelper.Contains("ContainingDocumentLibrary"))
				{
					empty = new Guid(base.InfoHelper.Info.GetString("ContainingDocumentLibrary"));
				}
				SPResourcePath folderUrl = FolderSerializer.GetFolderUrl(guid, @string, guid2, empty, parentWeb, base.ImportObjectManager);
				spfolder = parentWeb.GetFolder(folderUrl);
				spfolder = (spfolder.Exists ? spfolder : null);
			}
			this.AddFolderToImportMaps(guid, spfolder);
			return spfolder;
		}

		// Token: 0x0600F9FC RID: 63996 RVA: 0x00621751 File Offset: 0x0061F951
		private void AddFolderToImportMaps(Guid folderId, SPFolder folder)
		{
			if (folder != null)
			{
				base.ImportObjectManager.MapObjectId(folderId, folder.UniqueId);
				base.ImportObjectManager.MapObjectUrl(folderId, folder.ServerRelativePath);
			}
		}

		// Token: 0x0600F9FD RID: 63997 RVA: 0x0062177A File Offset: 0x0061F97A
		internal static SPResourcePath GetFolderUrl(Guid folderId, string folderUrl, Guid folderParentId, Guid listId, SPWeb parentWeb, ImportObjectManager objectManager)
		{
			return FolderSerializer.GetFolderUrl(folderId, folderUrl, folderParentId, listId, parentWeb, objectManager, true);
		}

		// Token: 0x0600F9FE RID: 63998 RVA: 0x0062178C File Offset: 0x0061F98C
		internal static SPResourcePath GetFolderUrl(Guid folderId, string folderUrl, Guid folderParentId, Guid listId, SPWeb parentWeb, ImportObjectManager objectManager, bool checkTargetUrl)
		{
			SPResourcePath spresourcePath = null;
			if (checkTargetUrl)
			{
				spresourcePath = objectManager.GetTargetPath(folderId);
			}
			if (spresourcePath == null)
			{
				SPResourcePath parentUrl = FolderSerializer.GetParentUrl(folderId, folderUrl, folderParentId, listId, parentWeb.ID, objectManager);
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
						if (num2 >= 0 && parentUrl.DecodedUrl.IndexOf("Lists/", StringComparison.OrdinalIgnoreCase) < 0)
						{
							text = folderUrl.Substring(num2);
						}
						else
						{
							text = Path.GetFileName(folderUrl);
						}
					}
					spresourcePath = SPResourcePath.Concat(parentUrl, SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSerializer.FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(text) : SPResourcePath.FromLegacyUrl(text));
				}
				else
				{
					spresourcePath = SPResourcePath.Concat(parentWeb.ServerRelativePath, SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSerializer.FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(folderUrl) : SPResourcePath.FromLegacyUrl(folderUrl));
				}
				SPResourcePath spresourcePath2 = null;
				spresourcePath2 = parentWeb.GetWebRelativeUrlFromUrl(spresourcePath, true, false);
				if (objectManager.RootWebOnlyList.ContainsKey(listId) && objectManager.RootWebOnlyList[listId])
				{
					try
					{
						spresourcePath = objectManager.CombineUrl(objectManager.Site.RootWeb.ServerRelativePath, SPResourcePath.FromDecodedUrl(folderUrl));
						spresourcePath2 = parentWeb.GetWebRelativeUrlFromUrl(spresourcePath, true, false);
					}
					catch
					{
					}
					return spresourcePath2;
				}
				if (checkTargetUrl)
				{
					objectManager.MapObjectUrl(folderId, spresourcePath);
				}
			}
			return parentWeb.GetWebRelativeUrlFromUrl(spresourcePath, true, false);
		}

		// Token: 0x0600F9FF RID: 63999 RVA: 0x00621920 File Offset: 0x0061FB20
		private static SPResourcePath GetParentUrl(Guid folderId, string folderUrl, Guid folderParentId, Guid listId, Guid parentWebId, ImportObjectManager objectManager)
		{
			SPResourcePath spresourcePath = null;
			Guid guid = ((folderUrl.Length == 0) ? parentWebId : folderParentId);
			spresourcePath = objectManager.GetTargetParentPath(folderId, guid);
			if (spresourcePath == null && objectManager.RootWebOnlyList.ContainsKey(listId))
			{
				spresourcePath = objectManager.GetTargetParentPath(folderId, parentWebId);
			}
			if (spresourcePath == null && objectManager.ImportSettings.MigrationType == SPMigrationType.Copy)
			{
				return null;
			}
			if (spresourcePath != null && objectManager.RootWebOnlyList.ContainsKey(listId) && spresourcePath.DecodedUrl.EndsWith("/Lists/", StringComparison.OrdinalIgnoreCase))
			{
				spresourcePath = objectManager.CombineUrl(objectManager.GetTargetParentPath(folderId, parentWebId), SPResourcePath.FromDecodedUrl("/Lists/"));
			}
			else if (spresourcePath != null && objectManager.RootWebOnlyList.ContainsKey(listId) && spresourcePath.DecodedUrl.EndsWith("/_catalogs/", StringComparison.OrdinalIgnoreCase))
			{
				spresourcePath = objectManager.CombineUrl(objectManager.GetTargetParentPath(folderId, parentWebId), SPResourcePath.FromDecodedUrl("/_catalogs/"));
			}
			if (spresourcePath == null && listId != Guid.Empty)
			{
				spresourcePath = objectManager.GetTargetParentPath(listId, Guid.Empty);
				if (spresourcePath == null)
				{
					foreach (KeyValuePair<Guid, SPImportObject> keyValuePair in objectManager.RootObjectMap)
					{
						SPImportObject value = keyValuePair.Value;
						if (value.Type == SPDeploymentObjectType.ListItem && value.ParentId == listId)
						{
							SPList listFromFolderUrl = objectManager.GetListFromFolderUrl(value.TargetParentUrl, null);
							if (listFromFolderUrl != null)
							{
								spresourcePath = SPResourcePath.Concat(listFromFolderUrl.RootFolderPath, SPResourcePath.DirectorySeparator);
								break;
							}
							break;
						}
					}
				}
			}
			return spresourcePath;
		}

		// Token: 0x0600FA00 RID: 64000 RVA: 0x00621AD0 File Offset: 0x0061FCD0
		private SPFolder GetFolderFromDatabase(SPWeb parentWeb, Guid folderId, string sourceFolderUrl, bool restoreRecycleBinItems)
		{
			SPFolder spfolder = null;
			SqlSession sqlSession = base.ImportObjectManager.SqlSession;
			using (SqlCommand commandToFindFolderInDatabase = FolderSerializer.GetCommandToFindFolderInDatabase())
			{
				commandToFindFolderInDatabase.Parameters["@SiteId"].Value = parentWeb.Site.ID;
				commandToFindFolderInDatabase.Parameters["@FolderId"].Value = folderId;
				if (restoreRecycleBinItems)
				{
					commandToFindFolderInDatabase.Parameters["@RestoreRecycleBinItems"].Value = 1;
				}
				using (SqlDataReader sqlDataReader = sqlSession.ExecuteReader(commandToFindFolderInDatabase))
				{
					object value = commandToFindFolderInDatabase.Parameters["@ReturnValue"].Value;
					int num = ((value == null) ? 0 : ((int)value));
					if (num == 80)
					{
						SPException ex = new SPException(SPResource.GetString("ImportGuidAlreadyExists", new object[]
						{
							sourceFolderUrl,
							folderId.ToString()
						}));
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
						throw ex;
					}
					if (num == 30001)
					{
						SPException ex2 = new SPException(SPResource.GetString("ImportGuidAlreadyExistsInRecycleBin", new object[] { sourceFolderUrl }));
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex2, false);
						throw ex2;
					}
					if (sqlDataReader.HasRows && sqlDataReader.FieldCount == 2)
					{
						sqlDataReader.Read();
						Guid guid = sqlDataReader.GetGuid(0);
						string @string = sqlDataReader.GetString(1);
						if (guid != parentWeb.ID)
						{
							string string2 = SPResource.GetString("FolderParentWebIdMismatch", new object[] { guid, parentWeb.ID });
							base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, new InvalidOperationException(string2), false);
							throw new InvalidOperationException(string2);
						}
						SPResourcePath spresourcePath = SPUtility.ConvertToServiceRelUrl(SPResourcePath.FromDecodedUrl(@string), parentWeb.ServerRelativePath);
						spfolder = parentWeb.GetFolder(spresourcePath);
					}
					else
					{
						string text = string.Format(CultureInfo.InvariantCulture, "No folder with id {0} was found in the site collection with id {1}", new object[]
						{
							folderId,
							parentWeb.Site.ID
						});
						ULS.SendTraceTag(16913482U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, text);
						base.ImportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, text);
					}
				}
			}
			return spfolder;
		}

		// Token: 0x0600FA01 RID: 64001 RVA: 0x00621D84 File Offset: 0x0061FF84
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

		// Token: 0x0600FA02 RID: 64002 RVA: 0x00621E20 File Offset: 0x00620020
		private SPFolder CreateFolder(SPWeb parentWeb)
		{
			SPFolder spfolder;
			using (SPReliabilityMonitor spreliabilityMonitor = ((base.ImportSettings != null && base.ImportSettings.IsMigrationJob) ? new SPReliabilityMonitor("FolderSerializer_Create", TaggingUtilities.ReserveTag(6865988U), TaggingUtilities.ReserveTag(6865989U), TaggingUtilities.ReserveTag(6865990U), base.ImportSettings.JobId.ToString(), base.ImportSettings.SubscriptionId, null, null, SPLogType.Diagnostic, null) : null))
			{
				SerializationInfoHelper infoHelper = base.InfoHelper;
				ImportObjectManager importObjectManager = base.ImportObjectManager;
				SerializationInfo info = infoHelper.Info;
				Guid guid = Guid.Empty;
				SPResourcePath spresourcePath = null;
				bool flag = false;
				string @string = info.GetString("Url");
				Guid guid2 = new Guid(info.GetString("Id"));
				if (infoHelper.Contains("ContainingDocumentLibrary"))
				{
					guid = importObjectManager.GetTargetId(new Guid(infoHelper.Info.GetString("ContainingDocumentLibrary")));
				}
				Guid guid3 = new Guid(infoHelper.Info.GetString("ParentFolderId"));
				if (!importObjectManager.ImportSettings.RetainObjectIdentity)
				{
					spresourcePath = FolderSerializer.GetFolderUrl(guid2, @string, guid3, guid, parentWeb, importObjectManager);
				}
				else
				{
					spresourcePath = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(FolderSerializer.FolderSourcePathKillSwtich, "12/05/2016", "FolderSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(@string) : SPResourcePath.FromLegacyUrl(@string));
				}
				string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(spresourcePath);
				ULS.SendTraceTag(18098381U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Creating folder id: {0}. Source folder url: {1}. Target folder url: {2}", new object[]
				{
					guid2.ToString(),
					@string,
					decodedUrlOrDefault
				});
				if (!this.ValidateFolderName(parentWeb, spresourcePath, guid))
				{
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6865991U), "Invalid folder name", null);
					}
					if (base.ImportSettings != null && base.ImportSettings.IsMigrationJob)
					{
						throw new ArgumentException("Invalid Folder Name.");
					}
					spfolder = null;
				}
				else
				{
					Guid guid4 = (importObjectManager.ImportSettings.RetainObjectIdentity ? guid2 : Guid.NewGuid());
					int num = decodedUrlOrDefault.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
					if (guid != Guid.Empty && num >= 0 && infoHelper.Contains("ListItemIntId"))
					{
						int @int = infoHelper.Info.GetInt32("ListItemIntId");
						SPList list = this.GetList(guid, guid2, @string, guid3, parentWeb, importObjectManager);
						if (list != null)
						{
							SPListItem splistItem = list.GetItems(SPQuery.TrivialQuery).Add(importObjectManager.CombineUrl(parentWeb.ServerRelativePath, SPResourcePath.FromDecodedUrl(decodedUrlOrDefault.Substring(0, num))), SPFileSystemObjectType.Folder, null);
							string text = decodedUrlOrDefault.Substring(num + 1);
							ULS.SendTraceTag(18098382U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Folder name is {0}", new object[] { text });
							if (!text.EndsWith("_.000", StringComparison.OrdinalIgnoreCase))
							{
								if (splistItem.Fields.GetField("Title", false) != null)
								{
									splistItem["Title"] = text;
								}
								splistItem.Name = text;
							}
							if (!FolderSerializer.IsDocLibRowIdTaken(importObjectManager, list, guid4, @int))
							{
								splistItem.SetIDForMigration(@int);
							}
							if (infoHelper.Contains("SortBehavior"))
							{
								string string2 = infoHelper.Info.GetString("SortBehavior");
								if (Convert.ToInt32(string2, CultureInfo.InvariantCulture) == 0)
								{
									splistItem.SortType = SPFileSystemObjectType.File;
								}
							}
							try
							{
								bool flag2 = !splistItem.ParentList.EnableModeration;
								ULS.SendTraceTag(18098383U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Calling MigrationAddOrUpdate");
								splistItem.MigrationAddOrUpdate(true, flag2, guid4, false, importObjectManager.ImportSettings.SuppressAfterEvents, importObjectManager.ImportSettings.MigrationType == SPMigrationType.Copy);
							}
							catch (Exception ex)
							{
								SPException ex2 = ex as SPException;
								bool flag3 = ex2 != null && ex2.ErrorCode == -2130245363;
								bool flag4 = false;
								if (flag3)
								{
									SPFolder folder = parentWeb.GetFolder(guid4);
									if ((folder.Exists ? folder : null) == null)
									{
										ex2.ErrorCode = -2147213289;
									}
									else
									{
										flag4 = true;
									}
								}
								bool flag5 = false;
								int errorCode = DeploymentLogger.GetErrorCode(ex, 0);
								if (errorCode == -2146232060 || flag4)
								{
									flag5 = importObjectManager.SetRetryState(errorCode);
								}
								bool flag6 = ex2 != null && ex2.ErrorCode == -2130247057;
								if (flag6)
								{
									string text2 = string.Format(CultureInfo.InvariantCulture, "Either: the parent to folder {0} with parent id {1} was not found; or a file stream is associated with a folder.", new object[] { decodedUrlOrDefault, guid3 });
									base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, text2);
								}
								else if (!flag5)
								{
									base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
								}
								if (spreliabilityMonitor != null)
								{
									if (flag6 || flag3 || flag5 || DeploymentLogger.IsExpectedFailure(ex))
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6865992U), ex, null);
									}
									else
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6865993U), ex, null);
									}
								}
								bool haltOnNonfatalError = base.ImportSettings.HaltOnNonfatalError;
								bool flag7 = flag3 || flag5 || !base.ImportSettings.IsMigrationJob;
								if (!haltOnNonfatalError && flag7)
								{
									ULS.SendTraceTag(17916108U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Ignoring exception {0} in folder creation with message {1} and passing back null.\nStack: {2}", new object[]
									{
										ex.GetType(),
										ex.Message,
										ex.StackTrace
									});
									return null;
								}
								ULS.SendTraceTag(17916109U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Throwing exception {0} in folder creation with message {1}\nStack: {2}", new object[]
								{
									ex.GetType(),
									ex.Message,
									ex.StackTrace
								});
								throw;
							}
							ULS.SendTraceTag(18098384U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Done adding or updating listitem for this folder.");
						}
						else
						{
							try
							{
								ULS.SendTraceTag(18098385U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "No list found. Call CreateFolderOnImport");
								parentWeb.Request.CreateFolderOnImport(parentWeb.Url, decodedUrlOrDefault, guid4, 0);
							}
							catch (SPException ex3)
							{
								if (ex3.ErrorCode != -2130245363)
								{
									if (spreliabilityMonitor != null)
									{
										if (DeploymentLogger.IsExpectedFailure(ex3))
										{
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868992U), ex3, null);
										}
										else
										{
											spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6865995U), ex3, null);
										}
									}
									throw;
								}
								if (spreliabilityMonitor != null)
								{
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6865994U), ex3, null);
								}
								flag = true;
							}
							ULS.SendTraceTag(18098386U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished CreateFolderOnImport");
						}
					}
					else
					{
						try
						{
							ULS.SendTraceTag(18098387U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Calling CreateFolderOnImport");
							parentWeb.Request.CreateFolderOnImport(parentWeb.Url, decodedUrlOrDefault, guid4, 0);
						}
						catch (SPException ex4)
						{
							if (ex4.ErrorCode != -2130245363)
							{
								if (spreliabilityMonitor != null)
								{
									if (DeploymentLogger.IsExpectedFailure(ex4))
									{
										spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(16868993U), ex4, null);
									}
									else
									{
										spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(6865997U), ex4, null);
									}
								}
								throw;
							}
							if (spreliabilityMonitor != null)
							{
								spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(6865996U), ex4, null);
							}
							flag = true;
						}
						ULS.SendTraceTag(18098388U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Finished CreateFolderOnImport");
					}
					SPFolder folder2 = parentWeb.GetFolder(spresourcePath);
					ULS.SendTraceTag(18098389U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Medium, "Got new folder based on url. Is folder null? {0}.", new object[] { folder2 == null });
					if (!importObjectManager.ImportSettings.RetainObjectIdentity || flag)
					{
						importObjectManager.MapObjectId(guid2, guid4);
					}
					importObjectManager.MapObjectUrl(guid2, folder2.ServerRelativePath);
					if (spreliabilityMonitor != null)
					{
						spreliabilityMonitor.Success(null);
					}
					spfolder = folder2;
				}
			}
			return spfolder;
		}

		// Token: 0x0600FA03 RID: 64003 RVA: 0x006225F8 File Offset: 0x006207F8
		private bool ValidateFolderName(SPWeb parentWeb, SPResourcePath folderPath, Guid listId)
		{
			string decodedUrlOrDefault = SPResourcePath.GetDecodedUrlOrDefault(folderPath);
			bool flag = true;
			int num = decodedUrlOrDefault.LastIndexOf("/", StringComparison.OrdinalIgnoreCase);
			string text = string.Empty;
			if (num > -1 && decodedUrlOrDefault.Length > num + 1)
			{
				text = decodedUrlOrDefault.Substring(num + 1);
			}
			if (text.StartsWith("_vti_", StringComparison.OrdinalIgnoreCase))
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("InvalidFileName", new object[] { text }));
				flag = false;
			}
			if (base.ImportObjectManager.RootWebOnlyList.ContainsKey(listId) && base.ImportObjectManager.RootWebOnlyList[listId] && !parentWeb.IsRootWeb)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("SkippingImport", new object[0]));
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600FA04 RID: 64004 RVA: 0x006226D4 File Offset: 0x006208D4
		private SPList GetList(Guid origListId, Guid origFolderId, string origFolderUrl, Guid folderParentId, SPWeb parentWeb, ImportObjectManager objectManager)
		{
			SPList splist = null;
			if (!objectManager.IsSystemObject(origListId, SPObjectType.List) && objectManager.ImportSettings.RetainObjectIdentity)
			{
				splist = objectManager.GetList(parentWeb, origListId);
			}
			else
			{
				SPResourcePath spresourcePath = FolderSerializer.GetParentUrl(origFolderId, origFolderUrl, folderParentId, origListId, parentWeb.ID, objectManager);
				Guid guid;
				if (spresourcePath != null)
				{
					if (!spresourcePath.DecodedUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
					{
						spresourcePath = SPResourcePath.Concat(SPResourcePath.DirectorySeparator, spresourcePath);
					}
					SPResourcePath spresourcePath2 = SPUtility.ConvertToServiceRelUrl(spresourcePath, parentWeb.ServerRelativePath);
					SPFolder folder = parentWeb.GetFolder(spresourcePath2);
					guid = folder.ParentListId;
				}
				else
				{
					guid = objectManager.GetTargetId(origListId);
				}
				if (guid != Guid.Empty)
				{
					try
					{
						splist = objectManager.GetListAndCacheIfMissing(parentWeb, objectManager.GetTargetId(guid));
					}
					catch (Exception)
					{
					}
				}
			}
			if (splist != null)
			{
				splist.Items.AvoidUserLookupForSelect = true;
			}
			return splist;
		}

		// Token: 0x0600FA05 RID: 64005 RVA: 0x006227BC File Offset: 0x006209BC
		private static bool IsDocLibRowIdTaken(ImportObjectManager objManager, SPList list, Guid folderId, int originalListItemId)
		{
			string text = null;
			bool flag = !objManager.IsSystemObject(folderId, SPObjectType.DocLibFolder) && !objManager.IsSystemObject(folderId, SPObjectType.Folder) && objManager.ImportSettings.RetainObjectIdentity;
			Guid guid;
			bool flag2;
			int num;
			bool flag3;
			objManager.FindListItemAndReserveId(list.ID, folderId, list.ParentWeb.ID, originalListItemId, false, flag, ref text, out guid, out flag2, out num, out flag3);
			return flag3;
		}

		// Token: 0x0600FA06 RID: 64006 RVA: 0x00622818 File Offset: 0x00620A18
		protected override void DeleteObject(DeploymentObject deployObject)
		{
			SPFolder spfolder = null;
			base.ImportObjectManager.EnsureParentWebId(deployObject);
			if (deployObject.ParentWebId != Guid.Empty)
			{
				SPWeb parentWeb = this.GetParentWeb(deployObject);
				if (!FolderSerializer.IsSystemFolder(base.ImportObjectManager, deployObject.Id) && base.ImportSettings.RetainObjectIdentity)
				{
					spfolder = parentWeb.GetFolder(deployObject.Id);
				}
				else
				{
					SPResourcePath folderUrl = FolderSerializer.GetFolderUrl(deployObject.Id, deployObject.Url, deployObject.ParentId, Guid.Empty, parentWeb, base.ImportObjectManager);
					spfolder = parentWeb.GetFolder(folderUrl);
				}
			}
			if (spfolder != null)
			{
				try
				{
					spfolder = (spfolder.Exists ? spfolder : null);
				}
				catch (FileNotFoundException)
				{
					spfolder = null;
				}
				if (spfolder != null && !FolderSerializer.IsAttachmentFolder(spfolder))
				{
					spfolder.Delete();
					return;
				}
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, SPResource.GetString("CannotDeleteObject", new object[]
				{
					SPResource.GetString("FolderObject", new object[0]),
					deployObject.Id.ToString()
				}));
			}
		}

		// Token: 0x0600FA07 RID: 64007 RVA: 0x00622938 File Offset: 0x00620B38
		private static bool IsAttachmentFolder(SPFolder folder)
		{
			bool flag = false;
			folder.ParentWeb.Request.IsAttachment(folder.ServerRelativeUrl, out flag);
			return flag;
		}

		// Token: 0x0600FA08 RID: 64008 RVA: 0x00622960 File Offset: 0x00620B60
		private SPWeb GetParentWeb(DeploymentObject deployObject)
		{
			string text = null;
			SPWeb spweb;
			if (!base.ImportObjectManager.IsSystemObject(deployObject.ParentWebId, SPObjectType.Web) && base.ImportSettings.RetainObjectIdentity)
			{
				spweb = base.ImportObjectManager.GetWeb(base.ImportObjectManager.GetTargetId(deployObject.ParentWebId));
			}
			else
			{
				SPResourcePath parentUrl = FolderSerializer.GetParentUrl(deployObject.Id, deployObject.Url, deployObject.ParentId, Guid.Empty, deployObject.ParentWebId, base.ImportObjectManager);
				if (parentUrl != null)
				{
					spweb = base.ImportObjectManager.GetParentWeb(parentUrl, typeof(SPFolder));
				}
				else
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.ParentWebUrl);
					spweb = base.ImportObjectManager.GetWeb(text);
				}
			}
			if (spweb == null)
			{
				string @string = SPResource.GetString("FolderObject", new object[0]);
				if (text == null && base.ImportSettings.RetainObjectIdentity)
				{
					text = base.ImportObjectManager.ConvertToDestinationServerRelativeUrl(deployObject.ParentWebUrl);
				}
				SPException ex = new SPException(SPResource.GetString("ParentWebNotFound", new object[]
				{
					@string,
					deployObject.Url,
					(text == null) ? string.Empty : text
				}));
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Error, base.LoggerObject, ex, false);
				throw ex;
			}
			return spweb;
		}

		// Token: 0x04009AA8 RID: 39592
		private static Guid FolderSourcePathKillSwtich = new Guid("f30eb769-0e72-4ddc-9bfe-1c30951bfe56");
	}
}
