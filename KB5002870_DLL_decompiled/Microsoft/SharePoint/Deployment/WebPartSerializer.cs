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

namespace Microsoft.SharePoint.Deployment;

internal sealed class WebPartSerializer : DeploymentSerializationSurrogate
{
	private static Guid WebPartSourcePathKillSwtich = new Guid("d8a735a4-a597-4cd8-bd8c-3163a6c8586c");

	private Dictionary<int, bool> m_UserList;

	private List<Guid> m_ImportWebParts;

	private bool m_DeleteMajor;

	private bool m_DeleteMinor;

	private bool m_HasViewOrFormWebPart;

	private Dictionary<string, bool> m_Uploaded;

	public WebPartSerializer()
	{
		m_UserList = new Dictionary<int, bool>();
		m_ImportWebParts = new List<Guid>();
		m_Uploaded = new Dictionary<string, bool>();
	}

	internal void DeleteMinorWebParts(ImportObjectManager objectManager, Guid fileId)
	{
		m_DeleteMinor = true;
		StopImport(objectManager, fileId);
	}

	internal void DeleteAllWebParts(ImportObjectManager objectManager, Guid fileId)
	{
		m_DeleteMinor = true;
		m_DeleteMajor = true;
		StopImport(objectManager, fileId);
	}

	[MethodImpl(MethodImplOptions.Synchronized)]
	public void StopImport(ImportObjectManager objectManager, Guid fileId)
	{
		if (m_HasViewOrFormWebPart)
		{
			return;
		}
		SqlSession sqlSession = objectManager.SqlSession;
		using SqlCommand command = DeleteWebParts(objectManager.Site.ID, fileId);
		sqlSession.ExecuteNonQuery(command);
	}

	public override object SetObjectData(object obj, SerializationInfo info, StreamingContext context, ISurrogateSelector selector)
	{
		SPFile result = obj as SPFile;
		InitializeImport(info, context.Context as ImportStreamingContext);
		SerializationInfoHelper infoHelper = base.InfoHelper;
		XmlElement xmlElement = (XmlElement)info.GetValue("WebPart", typeof(XmlElement));
		XmlElement linksData = null;
		if (infoHelper.Contains("Links"))
		{
			linksData = (XmlElement)info.GetValue("Links", typeof(XmlElement));
		}
		base.LoggerObject = (SPLoggerObject)info.GetValue("SPLoggerObject", typeof(SPLoggerObject));
		SPResourcePath originalParentWebUrl = null;
		if (infoHelper.Contains("OriginalParentWebUrl"))
		{
			originalParentWebUrl = SPResourcePath.FromDecodedUrl(info.GetString("OriginalParentWebUrl"));
		}
		SPWeb parentWeb = null;
		if (infoHelper.Contains("ParentWeb"))
		{
			parentWeb = (SPWeb)info.GetValue("ParentWeb", typeof(SPWeb));
		}
		SPResourcePath fileServerRelativePath = (SPResourcePathFlight.UsePathAPIWithInactiveKillSwitch(WebPartSourcePathKillSwtich, "03/21/2016", "WebPartSourcePathKillSwtich") ? SPResourcePath.FromDecodedUrl(info.GetString("FileUrl")) : SPResourcePath.FromLegacyUrl(info.GetString("FileUrl")));
		Guid id = new Guid(xmlElement.GetAttribute("Name"));
		if (base.ImportContext.ViewForms.IsForms(id) && xmlElement.HasAttribute("ListId") && base.LoggerObject.Type != "ListItem")
		{
			bool flag = false;
			Guid listId = GetListId(base.ImportObjectManager, xmlElement, parentWeb, originalParentWebUrl);
			SPList sPList = null;
			if (listId != Guid.Empty)
			{
				sPList = base.ImportObjectManager.GetListAndCacheIfMissing(parentWeb, listId);
			}
			if (sPList != null)
			{
				flag = true;
			}
			if (!flag)
			{
				m_HasViewOrFormWebPart = true;
				return result;
			}
		}
		else if (base.ImportContext.ViewForms.IsViewOrForms(id) && base.LoggerObject.Type != "ListItem")
		{
			m_HasViewOrFormWebPart = true;
			return result;
		}
		if (!base.ImportObjectManager.ShouldImportAuthorEditorInfo() && xmlElement.HasAttribute("UserId"))
		{
			return result;
		}
		int result2 = -1;
		if (xmlElement.HasAttribute("UserId"))
		{
			bool bIsGroup = false;
			if (!int.TryParse(xmlElement.GetAttribute("UserId"), NumberStyles.None, CultureInfo.InvariantCulture, out result2))
			{
				return result;
			}
			result2 = base.ImportObjectManager.ConvertToDestUserId(result2, bAllowFallback: false, ref bIsGroup);
			if (result2 == -1 || bIsGroup)
			{
				return result;
			}
		}
		CreateWebPart(xmlElement, result2, fileServerRelativePath, linksData, parentWeb, originalParentWebUrl);
		return result;
	}

	private static byte GetLevel(XmlElement webPartData)
	{
		byte result = 1;
		if (webPartData.HasAttribute("Level"))
		{
			string attribute = webPartData.GetAttribute("Level");
			if (attribute == "2" || attribute == "minor")
			{
				result = 2;
			}
		}
		return result;
	}

	internal static SqlCommand CreateTempTable()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandText = "\r\n    CREATE TABLE #WebParts (\r\n        WebPartId uniqueidentifier NOT NULL PRIMARY KEY)";
		return sqlCommand;
	}

	private SqlCommand DeleteWebParts(Guid siteId, Guid fileId)
	{
		if (!m_DeleteMinor && !m_DeleteMajor)
		{
			return null;
		}
		string text = string.Empty;
		if (m_DeleteMinor)
		{
			text = "WebParts.tp_Level = 2";
		}
		if (m_DeleteMinor && m_DeleteMajor)
		{
			text += " OR ";
		}
		if (m_DeleteMajor)
		{
			text += "WebParts.tp_Level = 1";
		}
		SqlCommand sqlCommand = new SqlCommand();
		ULS.SendTraceTag(25446597u, ULSCat.msoulscat_WSS_Migration, ULSTraceLevel.Verbose, "Importing {0} web parts in a single query", m_ImportWebParts.Count);
		if (m_ImportWebParts.Count > 100)
		{
			base.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("ManyWebPartsForImport"));
		}
		sqlCommand.CommandText = "\r\nCREATE TABLE #WebParts (WebPartId uniqueidentifier NOT NULL PRIMARY KEY)\r\n\r\n";
		for (int i = 0; i < m_ImportWebParts.Count; i++)
		{
			string text2 = "@WebPartId" + i;
			sqlCommand.CommandText += $"INSERT INTO #WebParts VALUES({text2}){Environment.NewLine}";
			sqlCommand.Parameters.Add(new SqlParameter(text2, SqlDbType.UniqueIdentifier));
			sqlCommand.Parameters[text2].Value = m_ImportWebParts[i];
		}
		string commandText = sqlCommand.CommandText;
		sqlCommand.CommandText = commandText + "\r\nDELETE Links FROM\r\n    (SELECT L2.WebPartId FROM TVF_Links_Site(@SiteId) AS L2 WHERE\r\n         L2.DocId = @DocId AND\r\n         L2.WebPartId IS NOT NULL AND\r\n         (NOT EXISTS (SELECT 1 FROM #WebParts AS TempWP WHERE TempWP.WebPartId = L2.WebPartId))\r\n    ) AS L1\r\n    CROSS APPLY\r\n        TVF_Links_Site(@SiteId) AS Links\r\n     WHERE\r\n        Links.DocId = @DocId AND\r\n        Links.WebPartId IS NOT NULL AND\r\n        Links.WebPartId = L1.WebPartId AND (" + text.Replace("WebParts.tp_", "Links.") + " )\r\n\r\nDELETE WebPartLists FROM\r\n    (SELECT WP2.tp_ID FROM TVF_WebParts_SitePageId(@SiteId, @DocId) AS WP2 WHERE\r\n         WP2.tp_UserID IS NULL AND\r\n         (NOT EXISTS (SELECT 1 FROM #WebParts AS TempWP WHERE TempWP.WebPartId = WP2.tp_ID))\r\n     ) AS WP1\r\n     WHERE\r\n        WebPartLists.tp_SiteId = @SiteId AND\r\n        WebPartLists.tp_PageUrlID = @DocId AND\r\n        WebPartLists.tp_WebPartID = WP1.tp_ID AND (" + text.Replace("WebParts", "WebPartLists") + " )\r\n\r\nDELETE WebParts FROM\r\n    (SELECT WP2.tp_ID FROM TVF_WebParts_SitePageId(@SiteId, @DocId) AS WP2 WHERE\r\n         WP2.tp_UserID IS NULL AND\r\n         (NOT EXISTS (SELECT 1 FROM #WebParts AS TempWP WHERE TempWP.WebPartId = WP2.tp_ID))\r\n     ) AS WP1\r\n     CROSS APPLY\r\n        TVF_WebParts_SitePageId(@SiteId, @DocId) AS WebParts\r\n     WHERE\r\n        WebParts.tp_ID = WP1.tp_ID AND (" + text + " )\r\n\r\nTRUNCATE TABLE #WebParts ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@SiteId"].Value = siteId;
		sqlCommand.Parameters.Add(new SqlParameter("@DocId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters["@DocId"].Value = fileId;
		return sqlCommand;
	}

	private void CreateWebPart(XmlElement webPartData, int userId, SPResourcePath fileServerRelativePath, XmlElement linksData, SPWeb parentWeb, SPResourcePath originalParentWebUrl)
	{
		TransactionalSqlSession transactionalSqlSession = base.ImportObjectManager.Site.CreateTransactionalSession();
		using SqlCommand sqlCommand = GetCommandToCreateWebPart();
		sqlCommand.Parameters["@SiteId"].Value = base.ImportObjectManager.Site.ID;
		Utility.SplitUrl(fileServerRelativePath, out var dirName, out var leafName);
		sqlCommand.Parameters["@DocDirName"].Value = SPResourcePath.ToDecodedUrl(dirName);
		sqlCommand.Parameters["@DocLeafName"].Value = SPResourcePath.ToDecodedUrl(leafName);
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
		sqlCommand.Parameters["@WebPartId"].Value = guid2;
		sqlCommand.Parameters["@UpdateQuota"].Value = true;
		if (webPartData.HasAttribute("ListId"))
		{
			Guid listId = GetListId(base.ImportObjectManager, webPartData, parentWeb, originalParentWebUrl);
			sqlCommand.Parameters["@ListId"].Value = listId;
			if (!base.ImportObjectManager.FileWebPartMap.ContainsKey(listId))
			{
				base.ImportObjectManager.FileWebPartMap.Add(listId, new ArrayList());
			}
			base.ImportObjectManager.FileWebPartMap[listId].Add(guid2);
		}
		else
		{
			sqlCommand.Parameters["@ListId"].Value = DBNull.Value;
		}
		if (webPartData.HasAttribute("Type"))
		{
			sqlCommand.Parameters["@Type"].Value = byte.Parse(webPartData.GetAttribute("Type"), CultureInfo.InvariantCulture);
		}
		else
		{
			sqlCommand.Parameters["@Type"].Value = DBNull.Value;
		}
		if (userId != -1)
		{
			sqlCommand.Parameters["@UserId"].Value = userId;
			if (m_UserList.ContainsKey(userId))
			{
				sqlCommand.Parameters["@bDeleteUsersOtherWebParts"].Value = 0;
			}
			else
			{
				m_UserList.Add(userId, value: true);
				sqlCommand.Parameters["@bDeleteUsersOtherWebParts"].Value = 1;
			}
		}
		else
		{
			sqlCommand.Parameters["@UserId"].Value = DBNull.Value;
			if (!m_ImportWebParts.Contains(guid2))
			{
				m_ImportWebParts.Add(guid2);
			}
		}
		if (base.ImportSettings.RetainObjectIdentity)
		{
			sqlCommand.Parameters["@bRetainObjectIdentity"].Value = 1;
		}
		else
		{
			sqlCommand.Parameters["@bRetainObjectIdentity"].Value = 0;
		}
		if (webPartData.HasAttribute("Flags"))
		{
			sqlCommand.Parameters["@Flags"].Value = int.Parse(webPartData.GetAttribute("Flags"), CultureInfo.InvariantCulture);
		}
		else
		{
			sqlCommand.Parameters["@Flags"].Value = DBNull.Value;
		}
		if (webPartData.HasAttribute("DisplayName"))
		{
			sqlCommand.Parameters["@DisplayName"].Value = webPartData.GetAttribute("DisplayName");
		}
		else
		{
			sqlCommand.Parameters["@DisplayName"].Value = DBNull.Value;
		}
		if (webPartData.HasAttribute("ContentTypeId"))
		{
			string attribute = webPartData.GetAttribute("ContentTypeId");
			SPContentTypeId sPContentTypeId = SPBuiltInContentTypeId.System;
			if (!string.IsNullOrEmpty(attribute))
			{
				sPContentTypeId = new SPContentTypeId(attribute);
			}
			sqlCommand.Parameters["@ContentTypeId"].Value = sPContentTypeId.ToByteArray();
		}
		else
		{
			sqlCommand.Parameters["@ContentTypeId"].Value = SPBuiltInContentTypeId.System.ToByteArray();
		}
		if (webPartData.HasAttribute("Version"))
		{
			sqlCommand.Parameters["@Version"].Value = int.Parse(webPartData.GetAttribute("Version"), CultureInfo.InvariantCulture);
		}
		else
		{
			sqlCommand.Parameters["@Version"].Value = DBNull.Value;
		}
		if (webPartData.HasAttribute("WebPartOrder"))
		{
			sqlCommand.Parameters["@PartOrder"].Value = int.Parse(webPartData.GetAttribute("WebPartOrder"), CultureInfo.InvariantCulture);
		}
		else
		{
			sqlCommand.Parameters["@PartOrder"].Value = DBNull.Value;
		}
		if (webPartData.HasAttribute("WebPartZoneID"))
		{
			sqlCommand.Parameters["@ZoneId"].Value = webPartData.GetAttribute("WebPartZoneID");
		}
		else
		{
			sqlCommand.Parameters["@ZoneId"].Value = DBNull.Value;
		}
		sqlCommand.Parameters["@IsIncluded"].Value = bool.Parse(webPartData.GetAttribute("IsIncluded"));
		sqlCommand.Parameters["@FrameState"].Value = byte.Parse(webPartData.GetAttribute("FrameState"), CultureInfo.InvariantCulture);
		if (webPartData.HasAttribute("WebPartTypeId"))
		{
			sqlCommand.Parameters["@WebPartTypeId"].Value = new Guid(webPartData.GetAttribute("WebPartTypeId"));
		}
		else
		{
			sqlCommand.Parameters["@WebPartTypeId"].Value = DBNull.Value;
		}
		if (webPartData.HasAttribute("Assembly"))
		{
			sqlCommand.Parameters["@Assembly"].Value = webPartData.GetAttribute("Assembly");
		}
		else
		{
			sqlCommand.Parameters["@Assembly"].Value = DBNull.Value;
		}
		if (webPartData.HasAttribute("Class"))
		{
			sqlCommand.Parameters["@Class"].Value = webPartData.GetAttribute("Class");
		}
		else
		{
			sqlCommand.Parameters["@Class"].Value = DBNull.Value;
		}
		if (webPartData.HasAttribute("SolutionId"))
		{
			sqlCommand.Parameters["@SolutionId"].Value = new Guid(webPartData.GetAttribute("SolutionId"));
		}
		else
		{
			sqlCommand.Parameters["@SolutionId"].Value = DBNull.Value;
		}
		sqlCommand.Parameters["@SolutionWebId"].Value = DBNull.Value;
		sqlCommand.Parameters["@AllUsersProperties"].Value = DBNull.Value;
		if (webPartData.HasAttribute("AllUsersProperties"))
		{
			sqlCommand.Parameters["@AllUsersProperties"].Value = Convert.FromBase64String(webPartData.GetAttribute("AllUsersProperties"));
		}
		sqlCommand.Parameters["@PerUserProperties"].Value = DBNull.Value;
		if (webPartData.HasAttribute("PerUserProperties"))
		{
			sqlCommand.Parameters["@PerUserProperties"].Value = Convert.FromBase64String(webPartData.GetAttribute("PerUserProperties"));
		}
		sqlCommand.Parameters["@WebPartIdProperty"].Value = DBNull.Value;
		if (webPartData.HasAttribute("WebPartIdProperty"))
		{
			sqlCommand.Parameters["@WebPartIdProperty"].Value = webPartData.GetAttribute("WebPartIdProperty");
		}
		sqlCommand.Parameters["@Cache"].Value = DBNull.Value;
		if (webPartData.HasAttribute("Source"))
		{
			sqlCommand.Parameters["@Source"].Value = webPartData.GetAttribute("Source");
		}
		else
		{
			sqlCommand.Parameters["@Source"].Value = DBNull.Value;
		}
		string viewFields = GetViewFields(webPartData);
		if (!string.IsNullOrEmpty(viewFields))
		{
			object compressedViewBodyForExport = parentWeb.Request.GetCompressedViewBodyForExport(parentWeb.Url, viewFields);
			sqlCommand.Parameters["@View"].Value = (byte[])compressedViewBodyForExport;
		}
		else
		{
			sqlCommand.Parameters["@View"].Value = DBNull.Value;
		}
		byte level = GetLevel(webPartData);
		if (level == 1)
		{
			m_DeleteMajor = true;
		}
		else
		{
			m_DeleteMinor = true;
		}
		sqlCommand.Parameters["@Level"].Value = level;
		string key = string.Concat(guid, "#", level);
		if (m_Uploaded.ContainsKey(key))
		{
			transactionalSqlSession.Dispose();
			return;
		}
		m_Uploaded.Add(key, value: true);
		if (webPartData.HasAttribute("BaseViewID"))
		{
			sqlCommand.Parameters["@BaseViewId"].Value = byte.Parse(webPartData.GetAttribute("BaseViewID"), CultureInfo.InvariantCulture);
		}
		else
		{
			sqlCommand.Parameters["@BaseViewId"].Value = DBNull.Value;
		}
		try
		{
			transactionalSqlSession.ExecuteNonQuery(sqlCommand);
			if (linksData != null)
			{
				AddWebPartLinks(transactionalSqlSession, linksData, base.ImportObjectManager, base.LoggerObject, guid, guid2, SPResourcePath.ToDecodedUrl(dirName), SPResourcePath.ToDecodedUrl(leafName));
			}
			transactionalSqlSession.Commit();
		}
		finally
		{
			transactionalSqlSession.Dispose();
		}
	}

	private static string GetViewFields(XmlElement webPartData)
	{
		string result = null;
		if (!string.IsNullOrEmpty(webPartData.InnerXml))
		{
			result = webPartData.InnerXml;
		}
		return result;
	}

	private static Guid GetListId(ImportObjectManager objectManager, XmlElement webPartData, SPWeb parentWeb, SPResourcePath originalParentWebUrl)
	{
		Guid empty = Guid.Empty;
		Guid guid = Guid.Empty;
		if (webPartData.HasAttribute("ListId"))
		{
			guid = objectManager.GetTargetId(new Guid(webPartData.GetAttribute("ListId")));
		}
		if (!objectManager.IsSystemObject(guid, SPObjectType.List) && objectManager.ImportSettings.RetainObjectIdentity)
		{
			return guid;
		}
		empty = objectManager.GetTargetId(guid);
		if (empty != guid)
		{
			return empty;
		}
		SPResourcePath sPResourcePath = objectManager.GetTargetParentPath(guid, Guid.Empty);
		if (sPResourcePath == null && webPartData.HasAttribute("ListRootFolderUrl"))
		{
			SPResourcePath sPResourcePath2 = SPResourcePath.FromDecodedUrl(webPartData.GetAttribute("ListRootFolderUrl"));
			if (!string.IsNullOrEmpty(SPResourcePath.GetDecodedUrlOrDefault(originalParentWebUrl)) && parentWeb != null && SPUtility.StsStartsWith(SPResourcePath.ToDecodedUrl(sPResourcePath2), SPResourcePath.GetDecodedUrlOrDefault(originalParentWebUrl)))
			{
				SPResourcePath path = SPUtility.ConvertToServiceRelUrl(sPResourcePath2, originalParentWebUrl);
				try
				{
					SPFolder folder = parentWeb.GetFolder(path);
					if (folder.Exists)
					{
						empty = folder.ParentListId;
					}
					if (empty != Guid.Empty)
					{
						return empty;
					}
				}
				catch (Exception)
				{
				}
			}
			sPResourcePath = objectManager.ConvertToDestinationServerRelativeUrl(sPResourcePath2);
		}
		if (sPResourcePath != null)
		{
			if (!sPResourcePath.DecodedUrl.StartsWith("/", StringComparison.OrdinalIgnoreCase))
			{
				sPResourcePath = SPResourcePath.Concat(SPResourcePath.DirectorySeparator, sPResourcePath);
			}
			Guid guidWeb = Guid.Empty;
			objectManager.GetParentWebIdAndListId(sPResourcePath, typeof(SPFolder), ref guidWeb, ref empty);
			if (empty == Guid.Empty)
			{
				empty = guid;
			}
		}
		else
		{
			empty = objectManager.GetTargetId(guid);
		}
		return empty;
	}

	private static void AddWebPartLinks(TransactionalSqlSession sqlSession, XmlElement linksData, ImportObjectManager objectManager, SPLoggerObject loggerObject, Guid oldId, Guid newId, string dirName, string leafName)
	{
		foreach (XmlNode childNode in linksData.ChildNodes)
		{
			XmlElement xmlElement = (XmlElement)childNode;
			if (xmlElement.HasAttribute("WebPartId"))
			{
				Guid guid = new Guid(xmlElement.GetAttribute("WebPartId"));
				if (guid == oldId && !FAddWebPartLink(sqlSession, xmlElement, newId, objectManager.Site.ID, dirName, leafName))
				{
					objectManager.ImportSettings.Logger.Log(DeploymentLogSeverity.Warning, loggerObject, SPResource.GetString("WebPartLinkBroken"));
				}
			}
		}
	}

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
			string dirName2;
			string leafName2;
			if (flag)
			{
				Utility.SplitUrl(eleLink.GetAttribute("TargetUrl"), out dirName2, out leafName2);
			}
			else
			{
				dirName2 = eleLink.GetAttribute("TargetUrl");
				leafName2 = string.Empty;
			}
			sqlCommand.CommandText = "proc_AL";
			sqlCommand.Parameters.AddWithValue("@SiteId", siteId);
			sqlCommand.Parameters.AddWithValue("@DirName", dirName);
			sqlCommand.Parameters.AddWithValue("@LeafName", leafName);
			sqlCommand.Parameters.AddWithValue("@Level", byte.Parse(eleLink.GetAttribute("Level"), CultureInfo.InvariantCulture));
			sqlCommand.Parameters.AddWithValue("@LinkNumber", int.Parse(eleLink.GetAttribute("LinkNumber"), CultureInfo.InvariantCulture));
			sqlCommand.Parameters.AddWithValue("@TargetDirName", dirName2);
			sqlCommand.Parameters.AddWithValue("@TargetLeafName", leafName2);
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

	public override void GetObjectData(object obj, SerializationInfo info, StreamingContext context)
	{
		if (obj == null)
		{
			throw new ArgumentNullException("obj");
		}
		if (obj is DataRow)
		{
			GetDataFromDataSet(obj, info, context);
			return;
		}
		throw new InvalidOperationException();
	}

	protected override void GetDataFromDataSet(object obj, SerializationInfo info, StreamingContext context)
	{
		InitializeExport(info, context.Context as ExportStreamingContext);
		ExportRequirementsManager requirementsManager = base.ExportContext.RequirementsManager;
		SPSite site = base.ExportContext.Site;
		DataRow dataRow = (DataRow)obj;
		Guid guid = (Guid)dataRow.ItemArray[0];
		string text = dataRow.ItemArray[15].ToString();
		InitializeLoggerObject(SPDeploymentObjectType.File, guid, text);
		base.LoggerObject.Indention = 1;
		info.AddValue("Name", guid);
		if (!dataRow.IsNull(32))
		{
			int num = (int)dataRow.ItemArray[32];
			base.ExportObjectManager.AddUserGroupLookup(num, bIsGroup: false);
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
			int value = Convert.ToInt32(dataRow.ItemArray[3], CultureInfo.InvariantCulture);
			info.AddValue("Flags", value);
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
			base.InfoHelper.AddValue("ModerationType", 10, dataRow, nullable: true);
			if (!(dataRow.ItemArray[11] is DBNull))
			{
				info.AddValue("Personal", (int)dataRow.ItemArray[11] != 0);
			}
			if (!(dataRow.ItemArray[12] is DBNull))
			{
				info.AddValue("OrderedView", (int)dataRow.ItemArray[12] != 0);
			}
		}
		base.InfoHelper.AddValue("ListId", 1, dataRow, nullable: true);
		base.InfoHelper.AddValue("ListRootFolderUrl", 36, dataRow, nullable: true);
		base.InfoHelper.AddValue("Version", 24, dataRow, nullable: true);
		base.InfoHelper.AddValue("AllUsersProperties", 29, dataRow, nullable: true);
		base.InfoHelper.AddValue("PerUserProperties", 30, dataRow, nullable: true);
		base.InfoHelper.AddValue("WebPartIdProperty", 31, dataRow, nullable: true);
		base.InfoHelper.AddValue("Source", 33, dataRow, nullable: true);
		if (!(dataRow.ItemArray[8] is DBNull))
		{
			string value2 = (string)dataRow.ItemArray[8];
			SPViewScope sPViewScope = SPViewScope.Default;
			if (!string.IsNullOrEmpty(value2))
			{
				sPViewScope = (SPViewScope)Enum.Parse(typeof(SPViewScope), value2);
				info.AddValue("Scope", sPViewScope.ToString());
			}
		}
		if (!(dataRow.ItemArray[14] is DBNull))
		{
			SPContentTypeId sPContentTypeId = new SPContentTypeId(dataRow.ItemArray[14] as byte[]);
			if (!sPContentTypeId.Equals(SPBuiltInContentTypeId.System))
			{
				info.AddValue("ContentTypeId", sPContentTypeId.ToString());
			}
		}
		base.InfoHelper.AddValue("BaseViewID", 16, dataRow, nullable: true);
		byte b = (byte)dataRow.ItemArray[18];
		info.AddValue("Level", (b == 1) ? "major" : "minor");
		base.InfoHelper.AddValue("WebPartZoneID", 20, dataRow, nullable: true);
		string text3 = null;
		if (!(dataRow.ItemArray[26] is DBNull))
		{
			text3 = (string)dataRow.ItemArray[26];
			info.AddValue("Assembly", text3);
		}
		string text4 = null;
		if (!(dataRow.ItemArray[27] is DBNull))
		{
			text4 = (string)dataRow.ItemArray[27];
			info.AddValue("Class", text4);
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
			string text5 = string.Concat("[Unknown: ", guid3, "]");
			SafeControls webPartSafeControlList = base.ExportObjectManager.GetWebPartSafeControlList(site);
			if (webPartSafeControlList != null)
			{
				Type type = null;
				try
				{
					type = webPartSafeControlList.GetTypeFromGuid(isAppWeb: false, guid3, guid2, null, text3, text4, throwIfNotSafe: true);
					if (type != null)
					{
						text5 = type.Assembly.ManifestModule.Name + " " + type.Assembly.ImageRuntimeVersion;
					}
					if (!base.ExportObjectManager.VerifiedWebParts.ContainsKey(guid3))
					{
						base.ExportSettings.Logger.Log(DeploymentLogSeverity.ExtendedVerbose, base.LoggerObject, "Web Part type information: " + text5);
					}
				}
				catch
				{
					base.ExportSettings.Logger.Log(base.ExportObjectManager.VerifiedWebParts.ContainsKey(guid3) ? DeploymentLogSeverity.Verbose : DeploymentLogSeverity.Warning, base.LoggerObject, SPResource.GetString("CannotFindInstalledWebPart", text));
				}
				if (!base.ExportObjectManager.VerifiedWebParts.ContainsKey(guid3))
				{
					base.ExportObjectManager.VerifiedWebParts.Add(guid3, type != null);
				}
			}
			requirementsManager.AddWebPart(guid3, text5, text3, text4, guid2, text);
		}
		base.InfoHelper.AddValue("IsIncluded", 21, dataRow, nullable: true);
		base.InfoHelper.AddValue("WebPartOrder", 22, dataRow, nullable: true);
		base.InfoHelper.AddValue("Type", 2, dataRow, nullable: true);
		base.InfoHelper.AddValue("FrameState", 23, dataRow, nullable: true);
		if (!(dataRow.ItemArray[17] is DBNull))
		{
			byte[] varCompressedBytes = (byte[])dataRow.ItemArray[17];
			string pbstrFullSchema = null;
			SPWeb currentWeb = base.ExportObjectManager.CurrentWeb;
			currentWeb.Request.UnCompressListSchemaForExport(currentWeb.Url, varCompressedBytes, out pbstrFullSchema);
			info.AddValue("SchemaXml", new XmlString(pbstrFullSchema, XmlStringType.Element), typeof(XmlString));
		}
	}

	internal static void FixWebParts(ImportObjectManager objectManager, Guid oldListId, Guid newListId)
	{
		if ((oldListId != Guid.Empty && newListId != Guid.Empty && oldListId == newListId) || !objectManager.FileWebPartMap.ContainsKey(oldListId))
		{
			return;
		}
		ArrayList arrayList = objectManager.FileWebPartMap[oldListId];
		for (int i = 0; i < arrayList.Count; i++)
		{
			TransactionalSqlSession transactionalSqlSession = objectManager.Site.CreateTransactionalSession();
			using SqlCommand sqlCommand = new SqlCommand();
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

	private SqlCommand GetCommandToCreateWebPart()
	{
		SqlCommand sqlCommand = new SqlCommand();
		sqlCommand.CommandType = CommandType.StoredProcedure;
		sqlCommand.CommandText = "proc_AddNonListViewFormWebPartForUrl ";
		sqlCommand.Parameters.Add(new SqlParameter("@SiteId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@DocDirName", SqlDbType.NVarChar, SPGlobal.MAX_DIRNAME_LENGTH));
		sqlCommand.Parameters.Add(new SqlParameter("@DocLeafName", SqlDbType.NVarChar, SPGlobal.MAX_LEAFNAME_LENGTH));
		sqlCommand.Parameters.Add(new SqlParameter("@WebPartId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@UpdateQuota", SqlDbType.Bit));
		sqlCommand.Parameters.Add(new SqlParameter("@ListId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@Type", SqlDbType.TinyInt));
		sqlCommand.Parameters.Add(new SqlParameter("@Flags", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@DisplayName", SqlDbType.NVarChar, 255));
		sqlCommand.Parameters.Add(new SqlParameter("@ContentTypeId", SqlDbType.VarBinary, 255));
		sqlCommand.Parameters.Add(new SqlParameter("@Version", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@PartOrder", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@ZoneId", SqlDbType.NVarChar, 64));
		sqlCommand.Parameters.Add(new SqlParameter("@UserId", SqlDbType.Int));
		sqlCommand.Parameters.Add(new SqlParameter("@IsIncluded", SqlDbType.Bit));
		sqlCommand.Parameters.Add(new SqlParameter("@FrameState", SqlDbType.TinyInt));
		sqlCommand.Parameters.Add(new SqlParameter("@WebPartTypeId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@Assembly", SqlDbType.NVarChar, -1));
		sqlCommand.Parameters.Add(new SqlParameter("@Class", SqlDbType.NVarChar, -1));
		sqlCommand.Parameters.Add(new SqlParameter("@SolutionId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@SolutionWebId", SqlDbType.UniqueIdentifier));
		sqlCommand.Parameters.Add(new SqlParameter("@AllUsersProperties", SqlDbType.VarBinary, -1));
		sqlCommand.Parameters.Add(new SqlParameter("@PerUserProperties", SqlDbType.VarBinary, -1));
		sqlCommand.Parameters.Add(new SqlParameter("@WebPartIdProperty", SqlDbType.NVarChar, -1));
		sqlCommand.Parameters.Add(new SqlParameter("@Cache", SqlDbType.VarBinary, -1));
		sqlCommand.Parameters.Add(new SqlParameter("@Source", SqlDbType.NVarChar, -1));
		sqlCommand.Parameters.Add(new SqlParameter("@Level", SqlDbType.TinyInt));
		sqlCommand.Parameters.Add(new SqlParameter("@BaseViewId", SqlDbType.TinyInt));
		sqlCommand.Parameters.Add(new SqlParameter("@bDeleteUsersOtherWebParts", SqlDbType.Bit));
		sqlCommand.Parameters.Add(new SqlParameter("@bRetainObjectIdentity", SqlDbType.Bit));
		sqlCommand.Parameters.Add(new SqlParameter("@View", SqlDbType.VarBinary, -1));
		return sqlCommand;
	}
}
