using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.SharePoint.Publishing.Internal.Upgrade;

[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
public abstract class BaseUpgradeAction
{
	private const string FieldSourceId = "http://schemas.microsoft.com/sharepoint/v3";

	internal const string XmlAttrSourceId = "SourceID";

	internal const string XmlAttrCanToggleHidden = "CanToggleHidden";

	private SPLog log;

	private SPSite site;

	protected SPLog Log => log;

	protected SPSite Site
	{
		get
		{
			return site;
		}
		set
		{
			site = value;
		}
	}

	public BaseUpgradeAction(SPSite site, SPLog log)
	{
		this.site = site;
		this.log = log;
	}

	protected virtual bool ShouldUpgrade()
	{
		bool result = true;
		if (!PublishingSite.IsPublishingSite(Site))
		{
			Log.InfoTag(2467235u, "DEBUG: BaseUpgradeAction: Skip updating non-Publishing site");
			result = false;
		}
		if (Site.WebApplication is SPAdministrationWebApplication)
		{
			Log.InfoTag(2467264u, "DEBUG: BaseUpgradeAction: Skip updating central admin site");
			result = false;
		}
		return result;
	}

	public void Upgrade()
	{
		Upgrade(siteCollectionOnly: false);
	}

	public void Upgrade(bool siteCollectionOnly)
	{
		Log.DebugTag(2467265u, "ENTER -- BaseUpgradeAction::Upgrade(), site = {0}", new object[1] { Site.Url });
		if (ShouldUpgrade())
		{
			Log.InfoTag(2467266u, "This site is a PublishingSite, upgrade will be performed.");
			UpgradePublishingSite(Site);
			if (!siteCollectionOnly)
			{
				ContentIterator contentIterator = new ContentIterator();
				contentIterator.ProcessSite(Site, delegate(SPWeb upgradeWeb)
				{
					if (PublishingWeb.IsPublishingWeb(upgradeWeb))
					{
						UpgradePublishingWeb(upgradeWeb);
					}
					else
					{
						Log.InfoTag(2467267u, "BaseUpgradeAction: This web is not a PublishingWeb, skip upgrade: {0}", new object[1] { upgradeWeb.Url });
					}
				}, delegate(SPWeb upgradeWeb, Exception ex)
				{
					Log.WarningTag(2467268u, "BaseUpgradeAction: UpgradePublishingWeb failed for web: '{0}'", ex, new object[1] { upgradeWeb.Url });
					return false;
				});
			}
			if (Site.WebApplication is SPAdministrationWebApplication)
			{
				Log.InfoTag(2467269u, "BaseUpgradeAction: This site is a Central Admin site, upgrade will be performed.");
				UpgradeCentralAdminSite(Site);
			}
		}
		else
		{
			Log.InfoTag(2467270u, "BaseUpgradeAction: ShouldUpgrade() returned false, skip upgrade.");
		}
		Log.DebugTag(2467271u, "EXIT -- BaseUpgradeAction::Upgrade");
	}

	protected static SPList TryGetListFromWebProperty(SPLog log, SPWeb web, string listIdPropertyName)
	{
		return TryGetListFromWebProperty(log, web, listIdPropertyName, "GetListFromWebProperty");
	}

	protected static SPList TryGetListFromWebProperty(SPLog log, SPWeb web, string listIdPropertyName, string logTag)
	{
		//IL_005d: Expected O, but got Unknown
		//IL_0158: Expected O, but got Unknown
		string text = "Get List From Web Property [" + listIdPropertyName + "]";
		log.Info(logTag + " -- START -- " + text);
		if (web == null || string.IsNullOrEmpty(listIdPropertyName))
		{
			log.Warning(string.Format("{0} -- Empty argument encountered - web[{1}] listIdPropertyName[{2}]", logTag, (web == null) ? "{null}" : "{not null}", listIdPropertyName));
			return null;
		}
		Hashtable hashtable = null;
		try
		{
			hashtable = web.AllProperties;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			string text2 = $"{logTag} -- Could not retrieve SPWeb.AllProperties for web {web.Url}[{web.ID}]";
			log.Warning(text2, (Exception)(object)ex2);
			return null;
		}
		Guid guidProperty = CommonUtilities.GetGuidProperty(hashtable, listIdPropertyName, Guid.Empty);
		if (Guid.Empty == guidProperty)
		{
			log.Warning($"{logTag} -- Could not retrieve listIdPropertyName[{listIdPropertyName}] for web {web.Url}[{web.ID}]");
			return null;
		}
		SPList val = null;
		try
		{
			val = web.Lists[guidProperty];
		}
		catch (ArgumentException ex3)
		{
			string text3 = string.Format("{0} -- Could not retrieve list with ID [{1}] for web {2}[{3}].  ArgumentException was thrown.", logTag, guidProperty.ToString("B", CultureInfo.InvariantCulture), web.Url, web.ID);
			log.Warning(text3, (Exception)ex3);
		}
		catch (SPException ex4)
		{
			SPException ex5 = ex4;
			string text4 = ex5.ErrorCode.ToString(CultureInfo.InvariantCulture);
			text4 = ((-2130575322 != ex5.ErrorCode) ? ("[" + text4 + "]") : ("[ListDoesNotExist:" + text4 + "]"));
			string text5 = string.Format("{0} -- Could not retrieve list with ID [{1}] for web {2}[{3}].  SPException was thrown {4}.", logTag, guidProperty.ToString("B", CultureInfo.InvariantCulture), web.Url, web.ID, text4);
			log.Warning(text5, (Exception)(object)ex5);
		}
		if (val != null)
		{
			log.Info(string.Format("{0} -- Successfully retrieved list {1}[{2}] in web {3}[{4}].", logTag, val.Title, guidProperty.ToString("B", CultureInfo.InvariantCulture), web.Url, web.ID));
		}
		log.Info(logTag + " -- END -- " + text);
		return val;
	}

	protected void UninstallFeatures(Guid[] featureGuids)
	{
		SPFarm local = SPFarm.Local;
		foreach (Guid guid in featureGuids)
		{
			Log.InfoTag(2467272u, "Uninstalling Feature Definition {0}", new object[1] { guid });
			SPFeatureDefinition val = local.FeatureDefinitions[guid];
			if ((SPPersistedObject)(object)val != (SPPersistedObject)null)
			{
				local.FeatureDefinitions.Remove(guid, true);
				Log.InfoTag(2467273u, "Uninstalled Feature Definition {0}", new object[1] { guid });
			}
			else
			{
				Log.InfoTag(2467274u, "Uninstall not needed for Feature Definition {0} (since it is not installed)", new object[1] { guid });
			}
		}
	}

	protected void InstallFeatures(Guid[] featureGuids, string[] featurePaths)
	{
		SPFarm local = SPFarm.Local;
		for (int i = 0; i < featureGuids.Length; i = checked(i + 1))
		{
			Guid guid = featureGuids[i];
			string text = featurePaths[i];
			Log.InfoTag(2467275u, "Installing Feature Definition {0} from {1}", new object[2] { guid, text });
			SPFeatureDefinition val = local.FeatureDefinitions[guid];
			if ((SPPersistedObject)(object)val == (SPPersistedObject)null)
			{
				local.FeatureDefinitions.Add(text, guid);
				Log.InfoTag(2467276u, "Installed Feature Definition {0}", new object[1] { guid });
			}
			else
			{
				Log.InfoTag(2467277u, "Install not needed for Feature Definition {0} (since it is already installed from {1})", new object[2] { guid, val.RootDirectory });
			}
		}
	}

	protected void DeactivateFeatures(SPFeatureCollection features, Guid[] featureGuids)
	{
		foreach (Guid featureGuid in featureGuids)
		{
			DeactivateFeature(features, featureGuid);
		}
	}

	protected void DeactivateFeature(SPFeatureCollection features, Guid featureGuid)
	{
		SPFeature val = features[featureGuid];
		if (val != null)
		{
			Log.InfoTag(2467278u, "Deactive publishing-feature {0} on global portal {1}", new object[2] { featureGuid, Site.ServerRelativeUrl });
			bool flag = true;
			features.Remove(featureGuid, flag);
		}
		else
		{
			Log.InfoTag(2467279u, "Skipping Deactive web-feature {0} on global portal {1} since it isn't active", new object[2] { featureGuid, Site.ServerRelativeUrl });
		}
	}

	protected void ActivateFeatures(SPFeatureCollection features, Guid[] featureGuids)
	{
		foreach (Guid featureGuid in featureGuids)
		{
			ActivateFeature(features, featureGuid);
		}
	}

	protected void ActivateFeature(SPFeatureCollection features, Guid featureGuid)
	{
		SPFeature val = features[featureGuid];
		if (val == null)
		{
			Log.InfoTag(2467280u, "Activate site collection feature {0} on site {1}", new object[2] { featureGuid, Site.Url });
			val = features.Add(featureGuid);
			if (val == null)
			{
				Log.ErrorTag(2467281u, "Feature activation failed for {0}.  Null was returned.", new object[1] { featureGuid });
			}
		}
		else
		{
			Log.InfoTag(2467282u, "Skipping activate of site-feature {0} on site {1} since it is already active", new object[2] { featureGuid, Site.Url });
		}
	}

	protected virtual void UpgradePublishingSite(SPSite site)
	{
	}

	protected virtual void UpgradePublishingWeb(SPWeb web)
	{
	}

	protected virtual void UpgradeCentralAdminSite(SPSite site)
	{
	}

	protected static void TryDeleteFile(SPLog log, SPFolder folder, string fileName)
	{
		TryDeleteFile(log, folder, fileName, "DeleteFile");
	}

	protected internal static void TryDeleteFile(SPLog log, SPFile file)
	{
		TryDeleteFile(log, file, "DeleteFile");
	}

	protected internal static void TryDeleteFile(SPLog log, SPFile file, string logTag)
	{
		//IL_002b: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(file, "file");
		log.Info(logTag + " -- START -- Delete File " + file.Name);
		try
		{
			CommonUtilities.DeleteFile(file);
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			string text = logTag + "DeleteFile -- " + file.Name + " file could not be deleted. SPException occured.";
			log.Warning(text, (Exception)(object)ex2);
		}
		log.Info(logTag + " -- END -- Delete File " + file.Name);
	}

	protected static void TryDeleteFile(SPLog log, SPFolder folder, string fileName, string logTag)
	{
		CommonUtilities.ConfirmNotNullOrEmpty(fileName, "fileName");
		CommonUtilities.ConfirmNotNull(folder, "folder");
		try
		{
			SPFile fileInFolder = ContentIterator.GetFileInFolder(folder, fileName);
			TryDeleteFile(log, fileInFolder, logTag);
		}
		catch (ArgumentException ex)
		{
			string text = logTag + " -- " + fileName + " file could not be deleted. ArgumentException occured.";
			log.Warning(text, (Exception)ex);
		}
	}

	protected static void TryDeleteFolder(SPLog log, SPFolder folder)
	{
		//IL_0054: Expected O, but got Unknown
		log.Info("Begin Delete Folder " + folder.ServerRelativeUrl);
		try
		{
			CommonUtilities.DeleteFolder(folder);
			log.Info("End Delete Folder " + folder.ServerRelativeUrl);
		}
		catch (ArgumentException ex)
		{
			log.Warning($"Delete Folder FAILED. Url: '{folder.ServerRelativeUrl}'  Exception: {ex.ToString()}");
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			log.Warning($"Delete Folder FAILED. Url: '{folder.ServerRelativeUrl}'  Exception: {((object)ex3).ToString()}");
		}
	}

	protected static void TryDeleteList(SPLog log, SPList list)
	{
		//IL_0066: Expected O, but got Unknown
		log.Info($"Begin Delete List named '{list.Title}' at '{list.ParentWebUrl}'");
		try
		{
			CommonUtilities.DeleteList(list);
			log.Info($"End Delete List named '{list.Title}' at '{list.ParentWebUrl}'");
		}
		catch (ArgumentException ex)
		{
			log.Warning($"Delete List FAILED for list named '{list.Title}' at '{list.ParentWebUrl}'. Exception: '{ex.ToString()}'");
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			log.Warning($"Delete List FAILED for list named '{list.Title}' at '{list.ParentWebUrl}'. Exception: '{((object)ex3).ToString()}'");
		}
	}

	protected static void TryDeleteList(SPLog log, SPWeb web, string listName)
	{
		//IL_0062: Expected O, but got Unknown
		log.Info($"Begin Delete list \"{listName}\"");
		SPList val;
		try
		{
			val = Store.GetListByUrl(web, listName);
		}
		catch (Exception ex)
		{
			val = null;
			log.Info($"list not found, exception = {ex.ToString()}");
		}
		if (val != null)
		{
			try
			{
				if (!val.AllowDeletion)
				{
					log.Info("Change AllowDeletion property on the list from false to true");
					val.AllowDeletion = true;
					val.Update();
				}
				val.Delete();
			}
			catch (SPException ex2)
			{
				SPException ex3 = ex2;
				log.Error($"Delete list FAILED. listId: '{val.ID}'  Exception: {((object)ex3).ToString()}");
			}
		}
		log.Info("End deleting list ");
	}

	protected static SPFile TryGetFile(SPLog log, SPFolder folder, string fileName)
	{
		return TryGetFile(log, folder, fileName, "GetFile");
	}

	protected static SPFile TryGetFile(SPLog log, SPFolder folder, string fileName, string logTag)
	{
		//IL_0049: Expected O, but got Unknown
		string text = "Get File " + fileName;
		log.Info(logTag + " -- START -- " + text);
		SPFile result = null;
		try
		{
			result = ContentIterator.GetFileInFolder(folder, fileName);
		}
		catch (ArgumentException ex)
		{
			string text2 = logTag + " -- " + fileName + " file could not be retrieved. ArgumentException occured.";
			log.Warning(text2, (Exception)ex);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			string text3 = logTag + " -- " + fileName + " file could not be retrieved. SPException occured.";
			log.Warning(text3, (Exception)(object)ex3);
		}
		log.Info(logTag + " -- END -- " + text);
		return result;
	}

	protected static SPFile TryGetCheckedOutFileFromRootWeb(SPLog log, SPSite site, SPFolder folder, string fileName)
	{
		return TryGetCheckedOutFileFromRootWeb(log, site, folder, fileName, "GetFileAndCheckout");
	}

	protected static SPFile TryGetCheckedOutFileFromRootWeb(SPLog log, SPSite site, SPFolder folder, string fileName, string logTag)
	{
		//IL_0138: Expected O, but got Unknown
		//IL_010f: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Invalid comparison between Unknown and I4
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		if (!folder.ParentWeb.IsRootWeb)
		{
			string text = $"TryGetCheckedOutFileFromRootWeb called with a folder that is not in a root web.  folder.Url: {folder.Url}";
			log.Error(text);
			throw new SPException(text);
		}
		string text2 = "Get File And Checkout " + fileName + " in folder " + folder.Url;
		log.Info(logTag + " -- START -- " + text2);
		SPFile val = TryGetFile(log, folder, fileName, logTag);
		if (val != null && val.Exists)
		{
			if ((int)val.CheckOutType != 2)
			{
				log.Info($"Force-checking-in the checked-out file {fileName} in folder {folder.Url}");
				try
				{
					SPSite val2 = new SPSite(folder.ParentWeb.Site.ID, val.CheckedOutBy.UserToken);
					try
					{
						SPWeb val3 = val2.OpenWeb(folder.ParentWeb.ServerRelativeUrl);
						try
						{
							SPFile file = val3.GetFile(val.ServerRelativeUrl);
							file.CheckIn(Resources.GetString("UpgradeForceCheckinComment"), (SPCheckinType)0);
							file.Update();
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					log.Warning($"failed to checkin checked-out file {fileName} in folder {folder.Url}, trying to undo checkout", (Exception)(object)ex2);
					try
					{
						val.UndoCheckOut();
						val.Update();
					}
					catch (SPException ex3)
					{
						SPException ex4 = ex3;
						log.Error($"failed to undo checkout of file {fileName} in folder {folder.Url}", (Exception)(object)ex4);
					}
				}
				string serverRelativeUrl = val.ServerRelativeUrl;
				site.RootWeb.Close();
				val = site.RootWeb.GetFile(serverRelativeUrl);
			}
			val.CheckOut();
		}
		log.Info(logTag + " -- END -- " + text2);
		return val;
	}

	protected static void TryMoveFolder(SPLog log, SPFolder folder, string newUrl)
	{
		TryMoveFolder(log, folder, newUrl, "MoveFolder");
	}

	protected static void TryMoveFolder(SPLog log, SPFolder folder, string newUrl, string logTag)
	{
		//IL_0075: Expected O, but got Unknown
		string text = "Move Folder " + newUrl;
		log.Info(logTag + " -- START -- " + text);
		try
		{
			folder.MoveTo(newUrl);
		}
		catch (ArgumentException ex)
		{
			string text2 = logTag + " -- " + folder.Url + " folder could not be moved to " + newUrl + ". ArgumentException occured.";
			log.Warning(text2, (Exception)ex);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			string text3 = logTag + " -- " + folder.Url + " folder could not be moved to " + newUrl + ". SPException occured.";
			log.Warning(text3, (Exception)(object)ex3);
		}
		log.Info(logTag + " -- END -- " + text);
	}

	protected static void TryMoveFile(SPLog log, SPFile file, string newUrl)
	{
		TryMoveFile(log, file, newUrl, "MoveFile");
	}

	protected static void TryMoveFile(SPLog log, SPFile file, string newUrl, string logTag)
	{
		//IL_0080: Expected O, but got Unknown
		string text = "Move File from " + file.Url + " to " + newUrl;
		log.Info(logTag + " -- START -- " + text);
		try
		{
			file.MoveTo(newUrl);
		}
		catch (ArgumentException ex)
		{
			string text2 = logTag + " -- " + file.Url + " folder could not be moved to " + newUrl + ". ArgumentException occured.";
			log.Warning(text2, (Exception)ex);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			string text3 = logTag + " -- " + file.Url + " folder could not be moved to " + newUrl + ". SPException occured.";
			log.Warning(text3, (Exception)(object)ex3);
		}
		log.Info(logTag + " -- END -- " + text);
	}

	protected static void TryAddOrReplaceFileInFolder(SPLog log, SPFolder folder, string fileName, string content)
	{
		TryAddOrReplaceFileInFolder(log, folder, fileName, content, "AddOrReplaceFileInFolder");
	}

	protected static void TryAddOrReplaceFileInFolder(SPLog log, SPFolder folder, string fileName, string content, string logTag)
	{
		//IL_0076: Expected O, but got Unknown
		string text = "Add or Replace File (" + fileName + ") In Folder (" + folder.Name + ")";
		log.Info(logTag + " -- START -- " + text);
		try
		{
			ProvisioningHelper.AddOrReplaceFileInFolder(folder, fileName, content);
		}
		catch (ArgumentException ex)
		{
			string text2 = logTag + " -- " + fileName + " file could not be updated. ArgumentException occured.";
			log.Warning(text2, (Exception)ex);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			string text3 = logTag + " -- " + fileName + " file could not be updated. SPException occured.";
			log.Warning(text3, (Exception)(object)ex3);
		}
		log.Info(logTag + " -- END -- " + text);
	}

	protected static SPFolder TryGetFolder(SPLog log, SPFolder folder, string folderName)
	{
		return TryGetFolder(log, folder, folderName, "GetFolder");
	}

	protected static SPFolder TryGetFolder(SPLog log, SPFolder folder, string folderName, string logTag)
	{
		string text = "Get Folder " + folderName;
		log.Info(logTag + " -- START -- " + text);
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(folder, folderName, fEnsure: false);
		if (subFolder == null)
		{
			string text2 = logTag + " -- " + folderName + " folder could not be retrieved.";
			log.Info(text2);
		}
		log.Info(logTag + " -- END -- " + text);
		return subFolder;
	}

	protected internal static SPField TryGetField(SPLog log, SPFieldCollection fields, string internalFieldName)
	{
		SPField val = null;
		try
		{
			val = fields.GetFieldByInternalName(internalFieldName);
		}
		catch (ArgumentException)
		{
			val = null;
			log.Info($"Couldn't get field named '{internalFieldName}'");
		}
		catch (Exception ex2)
		{
			val = null;
			log.Warning($"Couldn't get field named '{internalFieldName}'", ex2);
		}
		return val;
	}

	protected static SPField TryGetField(SPLog log, SPFieldCollection fields, Guid fieldId)
	{
		SPField val = null;
		try
		{
			val = fields[fieldId];
		}
		catch (ArgumentException ex)
		{
			val = null;
			log.Info($"Couldn't get field with Id '{fieldId}'", (Exception)ex);
		}
		catch (Exception ex2)
		{
			val = null;
			log.Warning($"Couldn't get field with Id '{fieldId}'", ex2);
		}
		return val;
	}

	internal static SPContentType TryGetContentType(SPLog log, SPContentTypeCollection contentTypes, SPContentTypeId contentTypeId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		SPContentType val = null;
		try
		{
			val = contentTypes[contentTypeId];
		}
		catch (Exception ex)
		{
			val = null;
			log.Warning(string.Format(CultureInfo.InvariantCulture, "Couldn't get contentType with Id '{0}'", new object[1] { contentTypeId }), ex);
		}
		return val;
	}

	protected SPList TryGetListByUrl(SPWeb web, string listUrlName)
	{
		return TryGetListByUrl(Log, web, listUrlName);
	}

	internal static SPList TryGetListByUrl(SPLog log, SPWeb web, string listUrlName)
	{
		//IL_0062: Expected O, but got Unknown
		log.Info("Start: TryGetListByUrl('" + listUrlName + "')");
		SPList result = null;
		if (web == null || string.IsNullOrEmpty(listUrlName))
		{
			log.Info("TryGetListByUrl: Null input encountered");
			return result;
		}
		try
		{
			result = Store.GetListByUrl(web, listUrlName);
			log.Info("TryGetListByUrl: Got List '" + listUrlName + "'");
		}
		catch (ArgumentException ex)
		{
			log.Info("ArgumentException in TryGetListByUrl", (Exception)ex);
			result = null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (-2130575322 == ex3.ErrorCode)
			{
				log.Info("Couldn't find list in TryGetListByUrl('" + listUrlName + "') because it has been deleted");
			}
			else
			{
				log.Warning("SPException in TryGetListByUrl('" + listUrlName + "')", (Exception)(object)ex3);
			}
			result = null;
		}
		catch (FileNotFoundException ex4)
		{
			log.Info("FileNotFoundException in TryGetListByUrl('" + listUrlName + "')", (Exception)ex4);
			result = null;
		}
		log.Info("End: TryGetListByUrl('" + listUrlName + "')");
		return result;
	}

	protected SPList TryGetListByDisplayName(SPWeb web, string localizedListTitle)
	{
		//IL_0092: Expected O, but got Unknown
		Log.InfoTag(2467283u, "Start: TryGetListByDisplayName('" + localizedListTitle + "')");
		SPList result = null;
		if (web == null || string.IsNullOrEmpty(localizedListTitle))
		{
			Log.InfoTag(2467284u, "TryGetListByDisplayName: Null input encountered");
			return result;
		}
		try
		{
			result = web.Lists[localizedListTitle];
			Log.InfoTag(2467285u, "TryGetListByDisplayName: Got List '" + localizedListTitle + "'");
		}
		catch (ArgumentException ex)
		{
			Log.InfoTag(2467286u, "ArgumentException in TryGetListByDisplayName", (Exception)ex);
			result = null;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			if (-2130575322 == ex3.ErrorCode)
			{
				Log.InfoTag(2467287u, "Couldn't find list in TryGetListByDisplayName('" + localizedListTitle + "') because it has been deleted");
			}
			else
			{
				Log.WarningTag(2467288u, "SPException in TryGetListByDisplayName('" + localizedListTitle + "')", (Exception)(object)ex3);
			}
			result = null;
		}
		catch (FileNotFoundException ex4)
		{
			Log.InfoTag(2467289u, "FileNotFoundException in TryGetListByDisplayName('" + localizedListTitle + "')", (Exception)ex4);
			result = null;
		}
		Log.InfoTag(2467290u, "End: TryGetListByDisplayName('" + localizedListTitle + "')");
		return result;
	}

	protected void UpgradeFields(SPSite site, OOTBFieldUpgradeInfo[] fieldsToUpgrade)
	{
		for (int i = 0; i < fieldsToUpgrade.Length; i++)
		{
			OOTBFieldUpgradeInfo oOTBFieldUpgradeInfo = fieldsToUpgrade[i];
			Log.InfoTag(2467291u, "Begin - UpdateField id {0} ", new object[1] { oOTBFieldUpgradeInfo.fieldId });
			SPField val = TryGetField(Log, site.RootWeb.Fields, oOTBFieldUpgradeInfo.fieldId);
			if (val != null)
			{
				if (!string.IsNullOrEmpty(oOTBFieldUpgradeInfo.sourceId))
				{
					FieldHelper.SetSourceId(val, "http://schemas.microsoft.com/sharepoint/v3", Log);
				}
				bool? canToggleHidden = oOTBFieldUpgradeInfo.canToggleHidden;
				if (canToggleHidden.HasValue)
				{
					bool? canToggleHidden2 = oOTBFieldUpgradeInfo.canToggleHidden;
					FieldHelper.SetCanToggleHidden(val, canToggleHidden2.Value, Log);
				}
				Log.InfoTag(2467292u, "End -- UpdateField id {0} ", new object[1] { oOTBFieldUpgradeInfo.fieldId });
			}
			else
			{
				Log.WarningTag(2467293u, "Fail - UpdateField id {0}. Was not found", new object[1] { oOTBFieldUpgradeInfo.fieldId });
			}
		}
	}

	protected void TryAddFieldToContentType(SPWeb rootWeb, SPContentTypeId contentTypeId, SPField addField)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Log.InfoTag(2467294u, string.Format(CultureInfo.InvariantCulture, "Begin: Upgrade Content Type {0}.", new object[1] { contentTypeId }));
		SPContentType val = TryGetContentType(Log, rootWeb.AvailableContentTypes, contentTypeId);
		if (val != null)
		{
			Log.InfoTag(2467295u, string.Format(CultureInfo.InvariantCulture, "Found Content Type {0}.", new object[1] { contentTypeId }));
			SPField val2 = TryGetField(Log, val.Fields, addField.Id);
			if (val2 == null)
			{
				Log.InfoTag(2467296u, string.Format(CultureInfo.InvariantCulture, "Begin: Add Field {1} to Content Type {0}.", new object[2] { contentTypeId, addField.InternalName }));
				val.Fields.Add(addField);
				val.Update(true);
				Log.InfoTag(2467297u, string.Format(CultureInfo.InvariantCulture, "End: Add Field {1} to Content Type {0}.", new object[2] { contentTypeId, addField.InternalName }));
			}
		}
		else
		{
			Log.WarningTag(2467298u, string.Format(CultureInfo.InvariantCulture, "Could not find Content Type {0}.", new object[1] { contentTypeId }));
		}
		Log.InfoTag(2467299u, string.Format(CultureInfo.InvariantCulture, "End: Upgrade Content Type {0}.", new object[1] { contentTypeId }));
	}

	protected void RenameRoleDefinition(SPRoleDefinitionCollection roles, string oldName, string newName)
	{
		Log.InfoTag(2467328u, "Start: Rename role definition from " + oldName + " to " + newName);
		CommonUtilities.ConfirmNotNull(roles, "roles");
		try
		{
			SPRoleDefinition val = roles[oldName];
			val.Name = newName;
			val.Update();
			Log.InfoTag(2467329u, "End - Renamed role definition to " + newName);
		}
		catch (SPException)
		{
			Log.InfoTag(2467330u, "Skip role definition upgrade. Cannot find a role definition with name " + oldName);
		}
	}

	protected void DeleteGroup(SPGroupCollection groups, string oldGroupName)
	{
		Log.InfoTag(2467331u, "Start: DeleteGroup named " + oldGroupName);
		CommonUtilities.ConfirmNotNull(groups, "groups");
		try
		{
			SPGroup val = groups[oldGroupName];
			if (((SPBaseCollection)val.Users).Count <= 1)
			{
				Log.InfoTag(2467332u, "Start: Delete group named " + oldGroupName);
				groups.Remove(oldGroupName);
				Log.InfoTag(2467333u, "End; Deleted group named " + oldGroupName);
			}
			else
			{
				Log.InfoTag(2467334u, "Skip: DeleteGroup since it has >1 members. GroupName: " + oldGroupName);
			}
		}
		catch (SPException)
		{
			Log.InfoTag(2467335u, "Skip: DeleteGroup. Cannot find a group with name " + oldGroupName);
		}
	}
}
