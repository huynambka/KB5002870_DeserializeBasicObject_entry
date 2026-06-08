using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Xml;
using Microsoft.SharePoint.ApplicationRuntime;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebPartPages;

namespace Microsoft.SharePoint.Deployment
{
	// Token: 0x020018B0 RID: 6320
	internal sealed class WebPartSerializer : DeploymentSerializationSurrogate
	{
		// Token: 0x0600FFE8 RID: 65512 RVA: 0x0064B693 File Offset: 0x00649893
		public WebPartSerializer()
		{
			this.m_UserList = new Dictionary<int, bool>();
			this.m_ImportWebParts = new List<Guid>();
			this.m_Uploaded = new Dictionary<string, bool>();
		}

		// Token: 0x0600FFE9 RID: 65513 RVA: 0x0064B6BC File Offset: 0x006498BC
		internal void DeleteMinorWebParts(ImportObjectManager objectManager, Guid fileId)
		{
			this.m_DeleteMinor = true;
			this.StopImport(objectManager, fileId);
		}

		// Token: 0x0600FFEA RID: 65514 RVA: 0x0064B6CD File Offset: 0x006498CD
		internal void DeleteAllWebParts(ImportObjectManager objectManager, Guid fileId)
		{
			this.m_DeleteMinor = true;
			this.m_DeleteMajor = true;
			this.StopImport(objectManager, fileId);
		}

		// Token: 0x0600FFEB RID: 65515 RVA: 0x0064B6E8 File Offset: 0x006498E8
		[MethodImpl(MethodImplOptions.Synchronized)]
		public void StopImport(ImportObjectManager objectManager, Guid fileId)
		{
			if (this.m_HasViewOrFormWebPart)
			{
				return;
			}
			SqlSession sqlSession = objectManager.SqlSession;
			using (SqlCommand sqlCommand = this.DeleteWebParts(objectManager.Site.ID, fileId))
			{
				sqlSession.ExecuteNonQuery(sqlCommand);
			}
		}

		// Token: 0x0600FFEC RID: 65516 RVA: 0x0064B73C File Offset: 0x0064993C
		public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
		{
			SPFile spfile = obj as SPFile;
			base.InitializeImport(info, context.Context as ImportStreamingContext);
			SerializationInfoHelper infoHelper = base.InfoHelper;
			XmlElement xmlElement = (XmlElement)info.GetValue("WebPart", typeof(XmlElement));
			XmlElement xmlElement2 = null;
			if (infoHelper.Contains("Links"))
			{
				xmlElement2 = (XmlElement)info.GetValue("Links", typeof(XmlElement));
			}
			base.LoggerObject = (SPLoggerObject)info.GetValue("SPLoggerObject", typeof(SPLoggerObject));
			SPResourcePath spresourcePath = null;
			if (infoHelper.Contains("OriginalParentWebUrl"))
			{
				spresourcePath = SPResourcePath.FromDecodedUrl(info.GetString("OriginalParentWebUrl"));
			}
			SPWeb spweb = null;
			if (infoHelper.Contains("ParentWeb"))
			{
				spweb = (SPWeb)info.GetValue("ParentWeb", typeof(SPWeb));
			}
			SPResourcePath spresourcePath2 = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(WebPartSerializer.WebPartSourcePathKillSwtich, "03/21/2016", "WebPartSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(info.GetString("FileUrl")) : SPResourcePath.FromLegacyUrl(info.GetString("FileUrl")));
			Guid guid = new Guid(xmlElement.GetAttribute("Name"));
			if (base.ImportContext.ViewForms.IsForms(guid) && xmlElement.HasAttribute("ListId") && base.LoggerObject.Type != "ListItem")
			{
				bool flag = false;
				Guid listId = WebPartSerializer.GetListId(base.ImportObjectManager, xmlElement, spweb, spresourcePath);
				SPList splist = null;
				if (listId != Guid.Empty)
				{
					splist = base.ImportObjectManager.GetListAndCacheIfMissing(spweb, listId);
				}
				if (splist != null)
				{
					flag = true;
				}
				if (!flag)
				{
					this.m_HasViewOrFormWebPart = true;
					return spfile;
				}
			}
			else if (base.ImportContext.ViewForms.IsViewOrForms(guid) && base.LoggerObject.Type != "ListItem")
			{
				this.m_HasViewOrFormWebPart = true;
				return spfile;
			}
			if (!base.ImportObjectManager.ShouldImportAuthorEditorInfo() && xmlElement.HasAttribute("UserId"))
			{
				return spfile;
			}
			int num = -1;
			if (xmlElement.HasAttribute("UserId"))
			{
				bool flag2 = false;
				if (!int.TryParse(xmlElement.GetAttribute("UserId"), NumberStyles.None, CultureInfo.InvariantCulture, out num))
				{
					return spfile;
				}
				num = base.ImportObjectManager.ConvertToDestUserId(num, false, ref flag2);
				if (num == -1 || flag2)
				{
					return spfile;
				}
			}
			this.CreateWebPart(xmlElement, num, spresourcePath2, xmlElement2, spweb, spresourcePath);
			return spfile;
		}

		// Token: 0x0600FFED RID: 65517 RVA: 0x0064B99C File Offset: 0x00649B9C
		private static byte GetLevel(XmlElement webPartData)
		{
			byte b = 1;
			if (webPartData.HasAttribute("Level"))
			{
				string attribute = webPartData.GetAttribute("Level");
				if (attribute == "2" || attribute == "minor")
				{
					b = 2;
				}
			}
			return b;
		}

		// Token: 0x0600FFEE RID: 65518 RVA: 0x0064B9E4 File Offset: 0x00649BE4
		internal static SqlCommand CreateTempTable()
		{
			return new SqlCommand
			{
				CommandText = "\r\n    CREATE TABLE #WebParts (\r\n        WebPartId uniqueidentifier NOT NULL PRIMARY KEY)"
			};
		}

		// Token: 0x0600FFEF RID: 65519 RVA: 0x0064BA04 File Offset: 0x00649C04
		private SqlCommand DeleteWebParts(Guid siteId, Guid fileId)
		{
			if (!this.m_DeleteMinor && !this.m_DeleteMajor)
			{
				return null;
			}
			string text = string.Empty;
			if (this.m_DeleteMinor)
			{
				text = "WebParts.tp_Level = 2";
			}
			if (this.m_DeleteMinor && this.m_DeleteMajor)
			{
				text += " OR ";
			}
			if (this.m_DeleteMajor)
			{
				text += "WebParts.tp_Level = 1";
			}
			SqlCommand sqlCommand = new SqlCommand();
			ULS.SendTraceTag(25446597U, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Importing {0} web parts in a single query", new object[] { this.m_ImportWebParts.Count });
			if (this.m_ImportWebParts.Count > 100)
			{
				base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("ManyWebPartsForImport", new object[0]));
			}
			sqlCommand.CommandText = "\r\nCREATE TABLE #WebParts (WebPartId uniqueidentifier NOT NULL PRIMARY KEY)\r\n\r\n";
			for (int i = 0; i < this.m_ImportWebParts.Count; i++)
			{
				string text2 = "@WebPartId" + i;
				SqlCommand sqlCommand2 = sqlCommand;
				sqlCommand2.CommandText += string.Format("INSERT INTO #WebParts VALUES({0}){1}", text2, Environment.NewLine);
				sqlCommand.Parameters.Add(new SqlParameter(text2, SqlDbType.UniqueIdentifier));
				sqlCommand.Parameters[text2].Value = this.m_ImportWebParts[i];
			}
			SqlCommand sqlCommand3 = sqlCommand;
			string commandText = sqlCommand3.CommandText;
			sqlCommand3.CommandText = string.Concat(new string[]
			{
				commandText,
				"\r\nDELETE Links FROM\r\n    (SELECT L2.WebPartId FROM TVF_Links_Site(@SiteId) AS L2 WHERE\r\n         L2.DocId = @DocId AND\r\n         L2.WebPartId IS NOT NULL AND\r\n         (NOT EXISTS (SELECT 1 FROM #WebParts AS TempWP WHERE TempWP.WebPartId = L2.WebPartId))\r\n    ) AS L1\r\n    CROSS APPLY\r\n        TVF_Links_Site(@SiteId) AS Links\r\n     WHERE\r\n        Links.DocId = @DocId AND\r\n        Links.WebPartId IS NOT NULL AND\r\n        Links.WebPartId = L1.WebPartId AND (",
				text.Replace("WebParts.tp_", "Links."),
				" )\r\n\r\nDELETE WebPartLists FROM\r\n    (SELECT WP2.tp_ID FROM TVF_WebParts_SitePageId(@SiteId, @DocId) AS WP2 WHERE\r\n         WP2.tp_UserID IS NULL AND\r\n         (NOT EXISTS (SELECT 1 FROM #WebParts AS TempWP WHERE TempWP.WebPartId = WP2.tp_ID))\r\n     ) AS WP1\r\n     WHERE\r\n        WebPartLists.tp_SiteId = @SiteId AND\r\n        WebPartLists.tp_PageUrlID = @DocId AND\r\n        WebPartLists.tp_WebPartID = WP1.tp_ID AND (",
				text.Replace("WebParts", "WebPartLists"),
				" )\r\n\r\nDELETE WebParts FROM\r\n    (SELECT WP2.tp_ID FROM TVF_WebParts_SitePageId(@SiteId, @DocId) AS WP2 WHERE\r\n         WP2.tp_UserID IS NULL AND\r\n         (NOT EXISTS (SELECT 1 FROM #WebParts AS TempWP WHERE TempWP.WebPartId = WP2.tp_ID))\r\n     ) AS WP1\r\n     CROSS APPLY\r\n        TVF_WebParts_SitePageId(@SiteId, @DocId) AS WebParts\r\n     WHERE\r\n        WebParts.tp_ID = WP1.tp_ID AND (",
				text,
				" )\r\n\r\nTRUNCATE TABLE #WebParts "
			});
			sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@SiteId"].Value = siteId;
			sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters["@DocId"].Value = fileId;
			return sqlCommand;
		}

		// Token: 0x0600FFF0 RID: 65520 RVA: 0x0064BC3C File Offset: 0x00649E3C
		private void CreateWebPart(XmlElement webPartData, int userId, SPResourcePath fileServerRelativePath, XmlElement linksData, SPWeb parentWeb, SPResourcePath originalParentWebUrl)
		{
			TransactionalSqlSession transactionalSqlSession = base.ImportObjectManager.Site.CreateTransactionalSession();
			using (SqlCommand commandToCreateWebPart = this.GetCommandToCreateWebPart())
			{
				commandToCreateWebPart.Parameters["@SiteId"].Value = base.ImportObjectManager.Site.ID;
				SPResourcePath spresourcePath;
				SPResourcePath spresourcePath2;
				Utility.SplitUrl(fileServerRelativePath, out spresourcePath, out spresourcePath2);
				commandToCreateWebPart.Parameters["@DocDirName"].Value = SPResourcePath.ToDecodedUrl(spresourcePath);
				commandToCreateWebPart.Parameters["@DocLeafName"].Value = SPResourcePath.ToDecodedUrl(spresourcePath2);
				Guid guid = new Guid(webPartData.GetAttribute("Name"));
				Guid guid2 = Guid.NewGuid();
				if (!base.ImportSettings.RetainObjectIdentity)
				{
					base.ImportObjectManager.MapObjectId(guid, guid2);
				}
				else
				{
					guid2 = guid;
				}
				commandToCreateWebPart.Parameters["@WebPartId"].Value = guid2;
				commandToCreateWebPart.Parameters["@UpdateQuota"].Value = true;
				if (webPartData.HasAttribute("ListId"))
				{
					Guid listId = WebPartSerializer.GetListId(base.ImportObjectManager, webPartData, parentWeb, originalParentWebUrl);
					commandToCreateWebPart.Parameters["@ListId"].Value = listId;
					if (!base.ImportObjectManager.FileWebPartMap.ContainsKey(listId))
					{
						base.ImportObjectManager.FileWebPartMap.Add(listId, new ArrayList());
					}
					base.ImportObjectManager.FileWebPartMap[listId].Add(guid2);
				}
				else
				{
					commandToCreateWebPart.Parameters["@ListId"].Value = DBNull.Value;
				}
				if (webPartData.HasAttribute("Type"))
				{
					commandToCreateWebPart.Parameters["@Type"].Value = byte.Parse(webPartData.GetAttribute("Type"), CultureInfo.InvariantCulture);
				}
				else
				{
					commandToCreateWebPart.Parameters["@Type"].Value = DBNull.Value;
				}
				if (userId != -1)
				{
					commandToCreateWebPart.Parameters["@UserId"].Value = userId;
					if (this.m_UserList.ContainsKey(userId))
					{
						commandToCreateWebPart.Parameters["@bDeleteUsersOtherWebParts"].Value = 0;
					}
					else
					{
						this.m_UserList.Add(userId, true);
						commandToCreateWebPart.Parameters["@bDeleteUsersOtherWebParts"].Value = 1;
					}
				}
				else
				{
					commandToCreateWebPart.Parameters["@UserId"].Value = DBNull.Value;
					if (!this.m_ImportWebParts.Contains(guid2))
					{
						this.m_ImportWebParts.Add(guid2);
					}
				}
				if (base.ImportSettings.RetainObjectIdentity)
				{
					commandToCreateWebPart.Parameters["@bRetainObjectIdentity"].Value = 1;
				}
				else
				{
					commandToCreateWebPart.Parameters["@bRetainObjectIdentity"].Value = 0;
				}
				if (webPartData.HasAttribute("Flags"))
				{
					commandToCreateWebPart.Parameters["@Flags"].Value = int.Parse(webPartData.GetAttribute("Flags"), CultureInfo.InvariantCulture);
				}
				else
				{
					commandToCreateWebPart.Parameters["@Flags"].Value = DBNull.Value;
				}
				if (webPartData.HasAttribute("DisplayName"))
				{
					commandToCreateWebPart.Parameters["@DisplayName"].Value = webPartData.GetAttribute("DisplayName");
				}
				else
				{
					commandToCreateWebPart.Parameters["@DisplayName"].Value = DBNull.Value;
				}
				if (webPartData.HasAttribute("ContentTypeId"))
				{
					string attribute = webPartData.GetAttribute("ContentTypeId");
					SPContentTypeId system = SPBuiltInContentTypeId.System;
					if (!string.IsNullOrEmpty(attribute))
					{
						system = new SPContentTypeId(attribute);
					}
					commandToCreateWebPart.Parameters["@ContentTypeId"].Value = system.ToByteArray();
				}
				else
				{
					commandToCreateWebPart.Parameters["@ContentTypeId"].Value = SPBuiltInContentTypeId.System.ToByteArray();
				}
				if (webPartData.HasAttribute("Version"))
				{
					commandToCreateWebPart.Parameters["@Version"].Value = int.Parse(webPartData.GetAttribute("Version"), CultureInfo.InvariantCulture);
				}
				else
				{
					commandToCreateWebPart.Parameters["@Version"].Value = DBNull.Value;
				}
				if (webPartData.HasAttribute("WebPartOrder"))
				{
					commandToCreateWebPart.Parameters["@PartOrder"].Value = int.Parse(webPartData.GetAttribute("WebPartOrder"), CultureInfo.InvariantCulture);
				}
				else
				{
					commandToCreateWebPart.Parameters["@PartOrder"].Value = DBNull.Value;
				}
				if (webPartData.HasAttribute("WebPartZoneID"))
				{
					commandToCreateWebPart.Parameters["@ZoneId"].Value = webPartData.GetAttribute("WebPartZoneID");
				}
				else
				{
					commandToCreateWebPart.Parameters["@ZoneId"].Value = DBNull.Value;
				}
				commandToCreateWebPart.Parameters["@IsIncluded"].Value = bool.Parse(webPartData.GetAttribute("IsIncluded"));
				commandToCreateWebPart.Parameters["@FrameState"].Value = byte.Parse(webPartData.GetAttribute("FrameState"), CultureInfo.InvariantCulture);
				if (webPartData.HasAttribute("WebPartTypeId"))
				{
					commandToCreateWebPart.Parameters["@WebPartTypeId"].Value = new Guid(webPartData.GetAttribute("WebPartTypeId"));
				}
				else
				{
					commandToCreateWebPart.Parameters["@WebPartTypeId"].Value = DBNull.Value;
				}
				if (webPartData.HasAttribute("Assembly"))
				{
					commandToCreateWebPart.Parameters["@Assembly"].Value = webPartData.GetAttribute("Assembly");
				}
				else
				{
					commandToCreateWebPart.Parameters["@Assembly"].Value = DBNull.Value;
				}
				if (webPartData.HasAttribute("Class"))
				{
					commandToCreateWebPart.Parameters["@Class"].Value = webPartData.GetAttribute("Class");
				}
				else
				{
					commandToCreateWebPart.Parameters["@Class"].Value = DBNull.Value;
				}
				if (webPartData.HasAttribute("SolutionId"))
				{
					commandToCreateWebPart.Parameters["@SolutionId"].Value = new Guid(webPartData.GetAttribute("SolutionId"));
				}
				else
				{
					commandToCreateWebPart.Parameters["@SolutionId"].Value = DBNull.Value;
				}
				commandToCreateWebPart.Parameters["@SolutionWebId"].Value = DBNull.Value;
				commandToCreateWebPart.Parameters["@AllUsersProperties"].Value = DBNull.Value;
				if (webPartData.HasAttribute("AllUsersProperties"))
				{
					commandToCreateWebPart.Parameters["@AllUsersProperties"].Value = Convert.FromBase64String(webPartData.GetAttribute("AllUsersProperties"));
				}
				commandToCreateWebPart.Parameters["@PerUserProperties"].Value = DBNull.Value;
				if (webPartData.HasAttribute("PerUserProperties"))
				{
					commandToCreateWebPart.Parameters["@PerUserProperties"].Value = Convert.FromBase64String(webPartData.GetAttribute("PerUserProperties"));
				}
				commandToCreateWebPart.Parameters["@WebPartIdProperty"].Value = DBNull.Value;
				if (webPartData.HasAttribute("WebPartIdProperty"))
				{
					commandToCreateWebPart.Parameters["@WebPartIdProperty"].Value = webPartData.GetAttribute("WebPartIdProperty");
				}
				commandToCreateWebPart.Parameters["@Cache"].Value = DBNull.Value;
				if (webPartData.HasAttribute("Source"))
				{
					commandToCreateWebPart.Parameters["@Source"].Value = webPartData.GetAttribute("Source");
				}
				else
				{
					commandToCreateWebPart.Parameters["@Source"].Value = DBNull.Value;
				}
				string viewFields = WebPartSerializer.GetViewFields(webPartData);
				if (!string.IsNullOrEmpty(viewFields))
				{
					object compressedViewBodyForExport = parentWeb.Request.GetCompressedViewBodyForExport(parentWeb.Url, viewFields);
					commandToCreateWebPart.Parameters["@View"].Value = (byte[])compressedViewBodyForExport;
				}
				else
				{
					commandToCreateWebPart.Parameters["@View"].Value = DBNull.Value;
				}
				byte level = WebPartSerializer.GetLevel(webPartData);
				if (level == 1)
				{
					this.m_DeleteMajor = true;
				}
				else
				{
					this.m_DeleteMinor = true;
				}
				commandToCreateWebPart.Parameters["@Level"].Value = level;
				string text = guid + "#" + level;
				if (this.m_Uploaded.ContainsKey(text))
				{
					transactionalSqlSession.Dispose();
				}
				else
				{
					this.m_Uploaded.Add(text, true);
					if (webPartData.HasAttribute("BaseViewID"))
					{
						commandToCreateWebPart.Parameters["@BaseViewId"].Value = byte.Parse(webPartData.GetAttribute("BaseViewID"), CultureInfo.InvariantCulture);
					}
					else
					{
						commandToCreateWebPart.Parameters["@BaseViewId"].Value = DBNull.Value;
					}
					try
					{
						transactionalSqlSession.ExecuteNonQuery(commandToCreateWebPart);
						if (linksData != null)
						{
							WebPartSerializer.AddWebPartLinks(transactionalSqlSession, linksData, base.ImportObjectManager, base.LoggerObject, guid, guid2, SPResourcePath.ToDecodedUrl(spresourcePath), SPResourcePath.ToDecodedUrl(spresourcePath2));
						}
						transactionalSqlSession.Commit();
					}
					finally
					{
						transactionalSqlSession.Dispose();
					}
				}
			}
		}

		// Token: 0x0600FFF1 RID: 65521 RVA: 0x0064C5D4 File Offset: 0x0064A7D4
		private static string GetViewFields(XmlElement webPartData)
		{
			string text = null;
			if (!string.IsNullOrEmpty(webPartData.InnerXml))
			{
				text = webPartData.InnerXml;
			}
			return text;
		}

		// Token: 0x0600FFF2 RID: 65522 RVA: 0x0064C5F8 File Offset: 0x0064A7F8
		private static Guid GetListId(ImportObjectManager objectManager, XmlElement webPartData, SPWeb parentWeb, SPResourcePath originalParentWebUrl)
		{
			Guid guid = Guid.Empty;
			Guid guid2 = Guid.Empty;
			if (webPartData.HasAttribute("ListId"))
			{
				guid2 = objectManager.GetTargetId(new Guid(webPartData.GetAttribute("ListId")));
			}
			if (!objectManager.IsSystemObject(guid2, SPObjectType.List) && objectManager.ImportSettings.RetainObjectIdentity)
			{
				return guid2;
			}
			guid = objectManager.GetTargetId(guid2);
			if (guid != guid2)
			{
				return guid;
			}
			SPResourcePath spresourcePath = objectManager.GetTargetParentPath(guid2, Guid.Empty);
			if (spresourcePath == null && webPartData.HasAttribute("ListRootFolderUrl"))
			{
				SPResourcePath spresourcePath2 = SPResourcePath.FromDecodedUrl(webPartData.GetAttribute("ListRootFolderUrl"));
				if (!string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(originalParentWebUrl)) && parentWeb != null && SPUtility.StsStartsWith(SPResourcePath.ToDecodedUrl(spresourcePath2), SPResourcePath.GetDecodedUrlOrDefault(originalParentWebUrl)))
				{
					SPResourcePath spresourcePath3 = SPUtility.ConvertToServiceRelUrl(spresourcePath2, originalParentWebUrl);
					try
					{
						SPFolder folder = parentWeb.GetFolder(spresourcePath3);
						if (folder.Exists)
						{
							guid = folder.ParentListId;
						}
						if (guid != Guid.Empty)
						{
							return guid;
						}
					}
					catch (Exception)
					{
					}
				}
				spresourcePath = objectManager.ConvertToDestinationServerRelativeUrl(spresourcePath2);
			}
			if (spresourcePath != null)
			{
				if (!spresourcePath.DecodedUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
				{
					spresourcePath = SPResourcePath.Concat(SPResourcePath.DirectorySeparator, spresourcePath);
				}
				Guid empty = Guid.Empty;
				objectManager.GetParentWebIdAndListId(spresourcePath, typeof(SPFolder), ref empty, ref guid);
				if (guid == Guid.Empty)
				{
					guid = guid2;
				}
			}
			else
			{
				guid = objectManager.GetTargetId(guid2);
			}
			return guid;
		}

		// Token: 0x0600FFF3 RID: 65523 RVA: 0x0064C770 File Offset: 0x0064A970
		private static void AddWebPartLinks(TransactionalSqlSession sqlSession, XmlElement linksData, ImportObjectManager objectManager, SPLoggerObject loggerObject, Guid oldId, Guid newId, string dirName, string leafName)
		{
			foreach (object obj in linksData.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				XmlElement xmlElement = (XmlElement)xmlNode;
				if (xmlElement.HasAttribute("WebPartId"))
				{
					Guid guid = new Guid(xmlElement.GetAttribute("WebPartId"));
					if (guid == oldId && !WebPartSerializer.FAddWebPartLink(sqlSession, xmlElement, newId, objectManager.Site.ID, dirName, leafName))
					{
						objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, SPResource.GetString("WebPartLinkBroken", new object[0]));
					}
				}
			}
		}

		// Token: 0x0600FFF4 RID: 65524 RVA: 0x0064C834 File Offset: 0x0064AA34
		private static bool FAddWebPartLink(TransactionalSqlSession sqlSession, XmlElement eleLink, Guid newId, Guid siteId, string dirName, string leafName)
		{
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				if (!eleLink.HasAttribute("Level"))
				{
					return false;
				}
				if (!eleLink.HasAttribute("LinkNumber"))
				{
					return false;
				}
				if (!eleLink.HasAttribute("TargetUrl"))
				{
					return false;
				}
				if (!eleLink.HasAttribute("Type"))
				{
					return false;
				}
				if (!eleLink.HasAttribute("Security"))
				{
					return false;
				}
				if (!eleLink.HasAttribute("Dynamic"))
				{
					return false;
				}
				if (!eleLink.HasAttribute("ServerRel"))
				{
					return false;
				}
				if (!eleLink.HasAttribute("Search"))
				{
					return false;
				}
				bool flag = bool.Parse(eleLink.GetAttribute("ServerRel"));
				string attribute;
				string empty;
				if (flag)
				{
					Utility.SplitUrl(eleLink.GetAttribute("TargetUrl"), out attribute, out empty);
				}
				else
				{
					attribute = eleLink.GetAttribute("TargetUrl");
					empty = string.Empty;
				}
				sqlCommand.CommandText = "proc_AL";
				sqlCommand.Parameters.AddWithValue("@SiteId", siteId);
				sqlCommand.Parameters.AddWithValue("@DirName", dirName);
				sqlCommand.Parameters.AddWithValue("@LeafName", leafName);
				sqlCommand.Parameters.AddWithValue("@Level", byte.Parse(eleLink.GetAttribute("Level"), CultureInfo.InvariantCulture));
				sqlCommand.Parameters.AddWithValue("@LinkNumber", int.Parse(eleLink.GetAttribute("LinkNumber"), CultureInfo.InvariantCulture));
				sqlCommand.Parameters.AddWithValue("@TargetDirName", attribute);
				sqlCommand.Parameters.AddWithValue("@TargetLeafName", empty);
				sqlCommand.Parameters.AddWithValue("@Type", byte.Parse(eleLink.GetAttribute("Type"), CultureInfo.InvariantCulture));
				sqlCommand.Parameters.AddWithValue("@Security", byte.Parse(eleLink.GetAttribute("Security"), CultureInfo.InvariantCulture));
				sqlCommand.Parameters.AddWithValue("@Dynamic", byte.Parse(eleLink.GetAttribute("Dynamic"), CultureInfo.InvariantCulture));
				sqlCommand.Parameters.AddWithValue("@ServerRel", flag);
				sqlCommand.Parameters.AddWithValue("@Search", eleLink.GetAttribute("Search"));
				sqlCommand.Parameters.AddWithValue("@WP", newId);
				try
				{
					sqlSession.ExecuteNonQuery(sqlCommand);
				}
				catch (SqlException ex)
				{
					if (ex.ErrorCode == -2146232060)
					{
						return true;
					}
					throw;
				}
			}
			return true;
		}

		// Token: 0x0600FFF5 RID: 65525 RVA: 0x0064CB24 File Offset: 0x0064AD24
		public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
		{
			if (obj == null)
			{
				throw new ArgumentNullException("obj");
			}
			if (obj is DataRow)
			{
				this.GetDataFromDataSet(obj, info, context);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x0600FFF6 RID: 65526 RVA: 0x0064CB4C File Offset: 0x0064AD4C
		protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
		{
			base.InitializeExport(info, context.Context as ExportStreamingContext);
			ExportRequirementsManager requirementsManager = base.ExportContext.RequirementsManager;
			SPSite site = base.ExportContext.Site;
			DataRow dataRow = (DataRow)obj;
			Guid guid = (Guid)dataRow.ItemArray[0];
			string text = dataRow.ItemArray[15].ToString();
			base.InitializeLoggerObject(SPDeploymentObjectType.File, guid, text);
			base.LoggerObject.Indention = 1;
			info.AddValue("Name", guid);
			if (!dataRow.IsNull(32))
			{
				int num = (int)dataRow.ItemArray[32];
				base.ExportObjectManager.AddUserGroupLookup(num, false);
				info.AddValue("UserId", num);
			}
			string text2 = string.Empty;
			if (!(dataRow.ItemArray[13] is DBNull))
			{
				text2 = dataRow.ItemArray[13].ToString();
				info.AddValue("DisplayName", text2);
			}
			base.ExportSettings.Logger.Log(DeploymentLogSeverity.Verbose, base.LoggerObject, "Exporting Web Part " + text2);
			if (!(dataRow.ItemArray[3] is DBNull))
			{
				int num2 = Convert.ToInt32(dataRow.ItemArray[3], CultureInfo.InvariantCulture);
				info.AddValue("Flags", num2);
				if (!(dataRow.ItemArray[4] is DBNull))
				{
					info.AddValue("Hidden", (int)dataRow.ItemArray[4] != 0);
				}
				if (!(dataRow.ItemArray[5] is DBNull))
				{
					info.AddValue("Threaded", (int)dataRow.ItemArray[5] != 0);
				}
				if (!(dataRow.ItemArray[7] is DBNull))
				{
					info.AddValue("ReadOnly", (int)dataRow.ItemArray[7] != 0);
				}
				if (!(dataRow.ItemArray[9] is DBNull))
				{
					info.AddValue("RecurrenceRowset", (int)dataRow.ItemArray[9] != 0);
				}
				if (!(dataRow.ItemArray[6] is DBNull))
				{
					info.AddValue("FPModified", (int)dataRow.ItemArray[6] != 0);
				}
				base.InfoHelper.AddValue("ModerationType", 10, dataRow, true);
				if (!(dataRow.ItemArray[11] is DBNull))
				{
					info.AddValue("Personal", (int)dataRow.ItemArray[11] != 0);
				}
				if (!(dataRow.ItemArray[12] is DBNull))
				{
					info.AddValue("OrderedView", (int)dataRow.ItemArray[12] != 0);
				}
			}
			base.InfoHelper.AddValue("ListId", 1, dataRow, true);
			base.InfoHelper.AddValue("ListRootFolderUrl", 36, dataRow, true);
			base.InfoHelper.AddValue("Version", 24, dataRow, true);
			base.InfoHelper.AddValue("AllUsersProperties", 29, dataRow, true);
			base.InfoHelper.AddValue("PerUserProperties", 30, dataRow, true);
			base.InfoHelper.AddValue("WebPartIdProperty", 31, dataRow, true);
			base.InfoHelper.AddValue("Source", 33, dataRow, true);
			if (!(dataRow.ItemArray[8] is DBNull))
			{
				string text3 = (string)dataRow.ItemArray[8];
				if (!string.IsNullOrEmpty(text3))
				{
					SPViewScope spviewScope = (SPViewScope)Enum.Parse(typeof(SPViewScope), text3);
					info.AddValue("Scope", spviewScope.ToString());
				}
			}
			if (!(dataRow.ItemArray[14] is DBNull))
			{
				SPContentTypeId spcontentTypeId = new SPContentTypeId(dataRow.ItemArray[14] as byte[]);
				if (!spcontentTypeId.Equals(SPBuiltInContentTypeId.System))
				{
					info.AddValue("ContentTypeId", spcontentTypeId.ToString());
				}
			}
			base.InfoHelper.AddValue("BaseViewID", 16, dataRow, true);
			byte b = (byte)dataRow.ItemArray[18];
			info.AddValue("Level", (b == 1) ? "major" : "minor");
			base.InfoHelper.AddValue("WebPartZoneID", 20, dataRow, true);
			string text4 = null;
			if (!(dataRow.ItemArray[26] is DBNull))
			{
				text4 = (string)dataRow.ItemArray[26];
				info.AddValue("Assembly", text4);
			}
			string text5 = null;
			if (!(dataRow.ItemArray[27] is DBNull))
			{
				text5 = (string)dataRow.ItemArray[27];
				info.AddValue("Class", text5);
			}
			Guid guid2 = Guid.Empty;
			if (!(dataRow.ItemArray[28] is DBNull))
			{
				guid2 = (Guid)dataRow.ItemArray[28];
				info.AddValue("SolutionId", guid2);
			}
			if (!(dataRow.ItemArray[25] is DBNull))
			{
				info.AddValue("WebPartTypeId", dataRow.ItemArray[25]);
				Guid guid3 = new Guid(dataRow.ItemArray[25].ToString());
				string text6 = "[Unknown: " + guid3 + "]";
				SafeControls webPartSafeControlList = base.ExportObjectManager.GetWebPartSafeControlList(site);
				if (webPartSafeControlList != null)
				{
					Type type = null;
					try
					{
						type = webPartSafeControlList.GetTypeFromGuid(false, guid3, guid2, null, text4, text5, true);
						if (type != null)
						{
							text6 = type.Assembly.ManifestModule.Name + " " + type.Assembly.ImageRuntimeVersion;
						}
						if (!base.ExportObjectManager.VerifiedWebParts.ContainsKey(guid3))
						{
							base.ExportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, "Web Part type information: " + text6);
						}
					}
					catch
					{
						base.ExportSettings.Logger.Log(base.ExportObjectManager.VerifiedWebParts.ContainsKey(guid3) ? DeploymentLogSeverity.Verbose : DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("CannotFindInstalledWebPart", new object[] { text }));
					}
					if (!base.ExportObjectManager.VerifiedWebParts.ContainsKey(guid3))
					{
						base.ExportObjectManager.VerifiedWebParts.Add(guid3, type != null);
					}
				}
				requirementsManager.AddWebPart(guid3, text6, text4, text5, guid2, text);
			}
			base.InfoHelper.AddValue("IsIncluded", 21, dataRow, true);
			base.InfoHelper.AddValue("WebPartOrder", 22, dataRow, true);
			base.InfoHelper.AddValue("Type", 2, dataRow, true);
			base.InfoHelper.AddValue("FrameState", 23, dataRow, true);
			if (!(dataRow.ItemArray[17] is DBNull))
			{
				byte[] array = (byte[])dataRow.ItemArray[17];
				string text7 = null;
				SPWeb currentWeb = base.ExportObjectManager.CurrentWeb;
				currentWeb.Request.UnCompressListSchemaForExport(currentWeb.Url, array, out text7);
				info.AddValue("SchemaXml", new XmlString(text7, XmlStringType.Element), typeof(XmlString));
			}
		}

		// Token: 0x0600FFF7 RID: 65527 RVA: 0x0064D250 File Offset: 0x0064B450
		internal static void FixWebParts(ImportObjectManager objectManager, Guid oldListId, Guid newListId)
		{
			if (oldListId != Guid.Empty && newListId != Guid.Empty && oldListId == newListId)
			{
				return;
			}
			if (!objectManager.FileWebPartMap.ContainsKey(oldListId))
			{
				return;
			}
			ArrayList arrayList = objectManager.FileWebPartMap[oldListId];
			for (int i = 0; i < arrayList.Count; i++)
			{
				TransactionalSqlSession transactionalSqlSession = objectManager.Site.CreateTransactionalSession();
				using (SqlCommand sqlCommand = new SqlCommand())
				{
					sqlCommand.CommandType = CommandType.StoredProcedure;
					sqlCommand.CommandText = "proc_DeplFixWebPartsOnListCreation";
					sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
					sqlCommand.Parameters["@SiteId"].Value = objectManager.Site.ID;
					sqlCommand.Parameters.Add(new SqlParameter("@WebPartId", SqlDbType.UniqueIdentifier));
					sqlCommand.Parameters["@WebPartId"].Value = (Guid)arrayList[i];
					sqlCommand.Parameters.Add(new SqlParameter("@OldListId", SqlDbType.UniqueIdentifier));
					sqlCommand.Parameters["@OldListId"].Value = oldListId;
					sqlCommand.Parameters.Add(new SqlParameter("@NewListId", SqlDbType.UniqueIdentifier));
					sqlCommand.Parameters["@NewListId"].Value = newListId;
					try
					{
						transactionalSqlSession.ExecuteNonQuery(sqlCommand);
						transactionalSqlSession.Commit();
					}
					finally
					{
						transactionalSqlSession.Dispose();
					}
				}
			}
		}

		// Token: 0x0600FFF8 RID: 65528 RVA: 0x0064D410 File Offset: 0x0064B610
		private SqlCommand GetCommandToCreateWebPart()
		{
			return new SqlCommand
			{
				CommandType = CommandType.StoredProcedure,
				CommandText = "proc_AddNonListViewFormWebPartForUrl ",
				Parameters = 
				{
					new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@DocDirName", SqlDbType.NVarChar, SPGlobal.MAX_DIRNAME_LENGTH),
					new SqlParameter("@DocLeafName", SqlDbType.NVarChar, SPGlobal.MAX_LEAFNAME_LENGTH),
					new SqlParameter("@WebPartId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@UpdateQuota", SqlDbType.Bit),
					new SqlParameter("@ListId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@Type", SqlDbType.TinyInt),
					new SqlParameter("@Flags", SqlDbType.Int),
					new SqlParameter("@DisplayName", SqlDbType.NVarChar, 255),
					new SqlParameter("@ContentTypeId", SqlDbType.VarBinary, 255),
					new SqlParameter("@Version", SqlDbType.Int),
					new SqlParameter("@PartOrder", SqlDbType.Int),
					new SqlParameter("@ZoneId", SqlDbType.NVarChar, 64),
					new SqlParameter("@UserId", SqlDbType.Int),
					new SqlParameter("@IsIncluded", SqlDbType.Bit),
					new SqlParameter("@FrameState", SqlDbType.TinyInt),
					new SqlParameter("@WebPartTypeId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@Assembly", SqlDbType.NVarChar, -1),
					new SqlParameter("@Class", SqlDbType.NVarChar, -1),
					new SqlParameter("@SolutionId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@SolutionWebId", SqlDbType.UniqueIdentifier),
					new SqlParameter("@AllUsersProperties", SqlDbType.VarBinary, -1),
					new SqlParameter("@PerUserProperties", SqlDbType.VarBinary, -1),
					new SqlParameter("@WebPartIdProperty", SqlDbType.NVarChar, -1),
					new SqlParameter("@Cache", SqlDbType.VarBinary, -1),
					new SqlParameter("@Source", SqlDbType.NVarChar, -1),
					new SqlParameter("@Level", SqlDbType.TinyInt),
					new SqlParameter("@BaseViewId", SqlDbType.TinyInt),
					new SqlParameter("@bDeleteUsersOtherWebParts", SqlDbType.Bit),
					new SqlParameter("@bRetainObjectIdentity", SqlDbType.Bit),
					new SqlParameter("@View", SqlDbType.VarBinary, -1)
				}
			};
		}

		// Token: 0x0400A0D8 RID: 41176
		private static Guid WebPartSourcePathKillSwtich = new Guid("d8a735a4-a597-4cd8-bd8c-3163a6c8586c");

		// Token: 0x0400A0D9 RID: 41177
		private Dictionary<int, bool> m_UserList;

		// Token: 0x0400A0DA RID: 41178
		private List<Guid> m_ImportWebParts;

		// Token: 0x0400A0DB RID: 41179
		private bool m_DeleteMajor;

		// Token: 0x0400A0DC RID: 41180
		private bool m_DeleteMinor;

		// Token: 0x0400A0DD RID: 41181
		private bool m_HasViewOrFormWebPart;

		// Token: 0x0400A0DE RID: 41182
		private Dictionary<string, bool> m_Uploaded;
	}
}
