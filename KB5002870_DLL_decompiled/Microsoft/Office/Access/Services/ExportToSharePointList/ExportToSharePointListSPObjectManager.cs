using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.Access.Services.Data;
using Microsoft.Office.Access.Services.Host;
using Microsoft.Office.Access.Services.MossHost;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Access.Services.ExportToSharePointList;

internal class ExportToSharePointListSPObjectManager
{
	internal const string ColumnNameSharePointListID = "ID";

	private const string FormatListFieldName = "{0}_";

	private const string FormatListName = "{0}_";

	private const string FormatListLookupFieldName = "{0}__";

	private const string FormatListLookupSPItemIdFieldName = "{0}_{1}";

	private SafeSPSite m_site;

	private SPWeb m_webForExportApp;

	private ExportToSharePointListSPProgressLogManager m_progressLogManager;

	private string m_appTitle;

	internal ExportToSharePointListWorkItemManager WorkItemManager { get; private set; }

	internal bool SPObjectsLoaded { get; private set; }

	internal ExportToSharePointListSPProgressLogManager ProgressLogManager
	{
		get
		{
			if (m_progressLogManager == null && m_webForExportApp != null)
			{
				m_progressLogManager = new ExportToSharePointListSPProgressLogManager(m_webForExportApp, m_appTitle, WorkItemManager.ExportPayload.Email);
			}
			return m_progressLogManager;
		}
	}

	internal ExportToSharePointListSPObjectManager(ExportToSharePointListWorkItemManager workItemManager, string appTitle)
	{
		WorkItemManager = workItemManager;
		m_appTitle = appTitle;
		ULS.SendTraceTag(20984850u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager ctor: Loading SharePoint Objects.");
		WorkItemManager.ExportPayload.LogPayload("ExportToSharePointListSPObjectManager ctor");
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("ExportToSharePointList-SharePointObjectManager-LoadSPObjects", TaggingUtilities.ReserveTag(21549381u), TaggingUtilities.ReserveTag(21549382u), TaggingUtilities.ReserveTag(21549383u), (SPLogType)0);
		SPObjectsLoaded = LoadSPObjects();
		if (SPObjectsLoaded)
		{
			ULS.SendTraceTag(20984851u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager ctor: SharePoint Objects are loaded.");
			sPReliabilityMonitor.Success(WorkItemManager.MonitorProperties);
		}
		else
		{
			ULS.SendTraceTag(20984852u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListSPObjectManager ctor: Failed to load SharePoint Objects.");
			sPReliabilityMonitor.UnexpectedFailure("Unable to load SharePoint Objects", WorkItemManager.MonitorProperties);
		}
	}

	public void Dispose()
	{
		if (m_webForExportApp != null)
		{
			m_webForExportApp.Dispose();
		}
		if (m_site != null)
		{
			m_site.Dispose();
		}
	}

	internal bool LoadSPObjects()
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadSharePointSite, "LoadSPObjects");
		monitoredScopeToLogResponseData.UsageData.DatabaseName = WorkItemManager.ExportPayload.DatabaseName;
		SPWorkItem workItem = WorkItemManager.WorkItem;
		Guid siteId = workItem.SiteId;
		Guid itemGuid = workItem.ItemGuid;
		Guid id = workItem.Id;
		ULS.SendTraceTag(20984853u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.LoadSPObjects: SiteId='{0}'; AppInstanceId='{1}'; WorkItemId='{2}'. Start", siteId, itemGuid, id);
		WorkItemManager.ExportPayload.LogPayload("ExportToSharePointListSPObjectManager.LoadSPObjects");
		string subsiteName = WorkItemManager.ExportPayload.SubsiteName;
		Guid webId = WorkItemManager.ExportPayload.WebId;
		monitoredScopeToLogResponseData.AppendNote("SiteId", siteId.ToString());
		monitoredScopeToLogResponseData.AppendNote("AppInstanceId", itemGuid.ToString());
		monitoredScopeToLogResponseData.AppendNote("AppWebId", webId.ToString());
		monitoredScopeToLogResponseData.AppendNote("SubsiteName", subsiteName);
		try
		{
			SharePointHelperMethods.TryGetSite(siteId, out var site);
			if (site == null)
			{
				ULS.SendTraceTag(20984854u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.LoadSPObjects: Site Doesn't exist for SiteId='{0}'; AppInstanceId='{1}'; WorkItemId='{2}'.", siteId, itemGuid, id);
				monitoredScopeToLogResponseData.AppendNote("FailedLoadSiteId", siteId.ToString());
				return false;
			}
			SPWeb sPWebFromWebCollection = GetSPWebFromWebCollection(site.AllWebs, webId);
			if (sPWebFromWebCollection == null)
			{
				ULS.SendTraceTag(21285026u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.LoadSPObjects: Web for App, ID '{0}' Doesn't exist for SiteId='{1}'; AppInstanceId='{2}'; WorkItemId='{3}'.", webId, siteId, itemGuid, id);
				monitoredScopeToLogResponseData.AppendNote("FailedLoadAppWebId", webId.ToString());
				return false;
			}
			SPWeb parentWeb = sPWebFromWebCollection.ParentWeb;
			if (parentWeb == null)
			{
				ULS.SendTraceTag(21285027u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.LoadSPObjects: Parent Web for App, ID '{0}' Doesn't exist for SiteId='{1}'; AppInstanceId='{2}'; WorkItemId='{3}'.", webId, siteId, itemGuid, id);
				monitoredScopeToLogResponseData.AppendNote("FailedLoadAppWebParentId", webId.ToString());
				return false;
			}
			monitoredScopeToLogResponseData.AppendNote("AppParentWebId", parentWeb.ID.ToString());
			SPWeb val = EnsureSPSubsite(parentWeb, subsiteName);
			if (val == null)
			{
				ULS.SendTraceTag(20984855u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.LoadSPObjects: Subsite '{0}' Doesn't exist for SiteId='{1}'; AppInstanceId='{2}'; WorkItemId='{3}'.", subsiteName, siteId, itemGuid, id);
				monitoredScopeToLogResponseData.AppendNote("FailedCreateWebForExportAppInstanceId", itemGuid.ToString());
				return false;
			}
			monitoredScopeToLogResponseData.AppendNote("AppExportWebId", val.ID.ToString());
			m_site = site;
			m_webForExportApp = val;
			return true;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20984856u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.LoadSPObjects: Failed with Exception. AppInstanceId='{0}'; SiteId='{1}'; WorkItemId='{2}'.", itemGuid, siteId, id);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
		return false;
	}

	public static SPWeb GetSPWebFromWebCollection(SPWebCollection webs, string siteName)
	{
		return GetSPWebFromWebCollectionByNameOrId(webs, Guid.Empty, siteName);
	}

	public static SPWeb GetSPWebFromWebCollection(SPWebCollection webs, Guid siteId)
	{
		return GetSPWebFromWebCollectionByNameOrId(webs, siteId, string.Empty);
	}

	private static SPWeb GetSPWebFromWebCollectionByNameOrId(SPWebCollection webs, Guid siteId, string siteName)
	{
		try
		{
			IEnumerable<SPWeb> enumerable = ((!(siteId != Guid.Empty)) ? ((IEnumerable<SPWeb>)webs).Where((SPWeb spWeb) => spWeb.Name == siteName) : ((IEnumerable<SPWeb>)webs).Where((SPWeb spWeb) => spWeb.ID == siteId));
			if (enumerable == null || enumerable.Count() == 0)
			{
				ULS.SendTraceTag(20984857u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "Unable to find subsite '{0}' or '{1}' from web collection", siteName, siteId);
				return null;
			}
			if (enumerable.Count() > 1)
			{
				ULS.SendTraceTag(20984858u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "Found multiple subsite '{0}' or '{1}' from web collection. Count:'{2}'", siteName, siteId, enumerable.Count());
			}
			SPWeb val = enumerable.Last();
			ULS.SendTraceTag(20984859u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "Found subsite '{0}' or '{1}' with Web Id:'{2}', Url:'{3}' from web collection", siteName, siteId, val.ID, val.Url);
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20984860u, ULSCat.msoulscat_ACCSRV_Administration, ex, "Failed to search for subsite '{0}' or '{1}' from web collection with exception.", siteName, siteId);
			return null;
		}
	}

	internal static SPWeb CreateSPSubsite(SPWeb spParentWeb, string subsiteName)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadSharePointSite, "CreateAppExportWeb");
		try
		{
			monitoredScopeToLogResponseData.AppendNote("ParentWebId", spParentWeb.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("ParentWebLanguage", spParentWeb.Language);
			monitoredScopeToLogResponseData.AppendNote("ParentWebChildWebsCount", ((SPBaseCollection)spParentWeb.Webs).Count);
			monitoredScopeToLogResponseData.AppendNote("NewWebName", subsiteName);
			spParentWeb.Site.AllowUnsafeUpdates = true;
			spParentWeb.AllowUnsafeUpdates = true;
			ULS.SendTraceTag(20984861u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.CreateSPSubsite: Trying to create site for Site Name='{0}'.", subsiteName);
			SPWeb val = spParentWeb.Webs.Add(subsiteName, subsiteName, string.Empty, spParentWeb.Language, "STS#0", false, false);
			if (val != null)
			{
				ULS.SendTraceTag(20984862u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.CreateSPSubsite: Site created for Site Name='{0}', SiteId='{1}'.", subsiteName, val.ID);
				monitoredScopeToLogResponseData.AppendNote("CreatedNewWebId", val.ID.ToString());
				monitoredScopeToLogResponseData.AppendNote("CreatedNewWebName", val.Name);
				monitoredScopeToLogResponseData.AppendNote("CreatedNewWebTitle", val.Title);
			}
			else
			{
				ULS.SendTraceTag(20984863u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.CreateSPSubsite: Failed to create Site for Site Name='{0}'.", subsiteName);
				monitoredScopeToLogResponseData.AppendNote("FailedCreateNewWebParentWebId", spParentWeb.ID.ToString());
			}
			return val;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20984864u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.CreateSPSubsite: Failed to create new subsite for Site Name='{0}' with exception.", subsiteName);
			monitoredScopeToLogResponseData.AppendNote("FailedAddNewWebParentWebId", spParentWeb.ID.ToString());
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
			return null;
		}
		finally
		{
			spParentWeb.Site.AllowUnsafeUpdates = false;
			spParentWeb.AllowUnsafeUpdates = false;
		}
	}

	internal static SPWeb EnsureSPSubsite(SPWeb spParentWeb, string subsiteName)
	{
		SPWeb val = GetSPWebFromWebCollection(spParentWeb.Webs, subsiteName);
		if (val == null)
		{
			ULS.SendTraceTag(20984865u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListSPObjectManager.EnsureSPSubsite: Site Doesn't exist for Site Name='{0}'.", subsiteName);
			val = CreateSPSubsite(spParentWeb, subsiteName);
		}
		if (val != null)
		{
			ULS.SendTraceTag(20984866u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPSubsite: Site '{0}' found with Web Id='{1}'.", subsiteName, val.ID);
		}
		else
		{
			ULS.SendTraceTag(20984867u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureSPSubsite: Unable to make sure of the existence of Site '{0}'.", subsiteName);
		}
		return val;
	}

	internal static SPList TryGetSPList(SPWeb spWeb, string listTitleOrName)
	{
		SPList val = GetSPListByUrlName(spWeb, listTitleOrName);
		if (val == null)
		{
			ULS.SendTraceTag(22062108u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.TryGetSPList: Trying List Internal Name after failing to find List with UrlName or Title '{0}'.", listTitleOrName);
			val = GetSPList(spWeb, listTitleOrName);
			if (val == null)
			{
				ULS.SendTraceTag(22062109u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.TryGetSPList: Failed to find List with Url Name, List Title, List InternalName with '{0}'.", listTitleOrName);
			}
			else
			{
				ULS.SendTraceTag(22062110u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.TryGetSPList: Found List List '{0}'; ID='{1}' with '{2}' as List Title.", val.Title, val.ID, listTitleOrName);
			}
		}
		else
		{
			ULS.SendTraceTag(22062111u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.TryGetSPList: Found List '{0}'; ID='{1}' with '{2}' as List UrlName.", val.Title, val.ID, listTitleOrName);
		}
		return val;
	}

	internal static SPList GetSPList(SPWeb spWeb, string listTitle)
	{
		SPList val = null;
		try
		{
			return spWeb.Lists.TryGetList(listTitle);
		}
		catch
		{
			return null;
		}
	}

	internal static SPList GetSPListByUrlName(SPWeb spWeb, string listUrlName)
	{
		SPList val = null;
		string text = (spWeb.ServerRelativeUrl.Equals("/") ? string.Empty : spWeb.ServerRelativeUrl);
		try
		{
			val = spWeb.GetList(text + "/Lists/" + listUrlName);
			ULS.SendTraceTag(21804248u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.GetSPListByUrlName: Found List {0} with UrlName {1}.", val.Title, listUrlName);
		}
		catch
		{
			val = null;
		}
		if (val == null)
		{
			try
			{
				val = spWeb.GetList(text + "/" + listUrlName);
				ULS.SendTraceTag(21804249u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.GetSPListByUrlName: Tried alternative Url and Found List {0} with UrlName {1}.", val.Title, listUrlName);
			}
			catch
			{
				val = null;
			}
		}
		return val;
	}

	internal static SPList CreateSPList(SPWeb spWeb, string listTitle, SPListTemplateType templateType)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		SPList val = null;
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadSharePointSite, "CreateSPList");
		try
		{
			monitoredScopeToLogResponseData.AppendNote("ParentWebNameForNewList", spWeb.Name.ToString());
			monitoredScopeToLogResponseData.AppendNote("ParentWebIdForNewList", spWeb.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("RequestedListTitle", listTitle);
			monitoredScopeToLogResponseData.AppendNote("RequestedListTemplate", ((object)templateType).ToString());
			ULS.SendTraceTag(20984896u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.CreateSPList: Adding List '{0}'.", listTitle);
			Guid guid = spWeb.Lists.Add(listTitle, string.Empty, templateType);
			if (guid != Guid.Empty)
			{
				val = spWeb.Lists.GetList(guid, true);
				ULS.SendTraceTag(20984897u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.CreateSPList: returning the new List '{0}'; ListId='{1}'.", listTitle, guid);
				monitoredScopeToLogResponseData.AppendNote("CreatedListId", val.ID.ToString());
			}
			else
			{
				ULS.SendTraceTag(20984898u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.CreateSPList: Unable to confirm the creation of new List '{0}'.", listTitle);
				monitoredScopeToLogResponseData.AppendNote("FailedCreateListTitle", listTitle);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20984899u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.CreateSPList: Failed to create new List '{0}' with exception.", listTitle);
			monitoredScopeToLogResponseData.AppendNote("FailedAddListTitle", listTitle);
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
		return val;
	}

	internal SPList EnsureSPList(DataTableIdentifier tableIdentifier)
	{
		string sPListUrlNameFromTableName = GetSPListUrlNameFromTableName(tableIdentifier.TableName);
		return EnsureSPList(sPListUrlNameFromTableName, tableIdentifier.TableName);
	}

	internal SPList EnsureSPList(string listUrlName, string listTitle)
	{
		return EnsureSPList(m_webForExportApp, listUrlName, listTitle, (SPListTemplateType)100, hideAllFields: true, showQuickLaunch: true);
	}

	internal static SPList EnsureSPList(SPWeb spWeb, string listUrlName, string listTitle, SPListTemplateType templateType, bool hideAllFields, bool showQuickLaunch)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(20984900u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPList: Loading List '{0}'.", listUrlName);
		SPList val = TryGetSPList(spWeb, listUrlName);
		if (val == null)
		{
			ULS.SendTraceTag(20984901u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPList: Create List '{0}', which doesn't exist yet.", listUrlName);
			SPList val2 = CreateSPList(spWeb, listUrlName, templateType);
			val = TryGetSPList(spWeb, listUrlName);
			if (val != null)
			{
				if (val.ID != val2.ID)
				{
					ULS.SendTraceTag(22062112u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureSPList: List '{0}'; ID='{1}' has been created but List '{2}'; ID='{3}' is picked up with given name '{2}'.", val2.Title, val2.ID, val.Title, val.ID, listUrlName);
				}
				ULS.SendTraceTag(20984902u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPList: new List '{0}'; ListId='{1}' has been created.", listUrlName, val.ID);
				if (hideAllFields)
				{
					HideAllSPFields(val);
					ClearAllFieldsFromViews(val);
				}
			}
			else if (val2 == null)
			{
				ULS.SendTraceTag(20984903u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureSPList: Failed to make sure of the List '{0}'.", listUrlName);
			}
			else
			{
				ULS.SendTraceTag(22062113u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureSPList: List '{0}'; ID='{1}' has been created but cannot be found with given listUrlName '{2}'.", val2.Title, val2.ID, listUrlName);
			}
		}
		else
		{
			ULS.SendTraceTag(20984904u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPList: Loaded the existing List '{0}'; ListId='{1}'.", listUrlName, val.ID);
		}
		if (val != null)
		{
			ShowSPListOnQuickLaunch(val, showQuickLaunch);
			SPList sPListByUrlName = GetSPListByUrlName(spWeb, listUrlName);
			if (sPListByUrlName != null)
			{
				SetSPListTitle(val, listTitle);
			}
			else
			{
				ULS.SendTraceTag(22062114u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPList: Skip setting title to List '{0}'; ID='{1}' which is found with the title '{2}' only, not with the url name guessed '{3}'.", val.Title, val.ID, listTitle, listUrlName);
			}
		}
		return val;
	}

	internal static string GetSPListUrlNameFromTableName(string tableName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_", new object[1] { tableName }).Replace(' ', '_');
	}

	internal static void HideAllSPFields(SPList spList)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadSharePointSite, "HideAllSPField");
		ULS.SendTraceTag(20984905u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.HideAllSPFields: Start to hide fields from the List '{0}'; ListId='{1}'.", spList.Title, spList.ID);
		List<string> list = new List<string>();
		foreach (SPField item in (SPBaseCollection)spList.Fields)
		{
			SPField val = item;
			list.Add(val.InternalName);
		}
		monitoredScopeToLogResponseData.AppendNote("FieldsCount", list.Count);
		foreach (string item2 in list)
		{
			try
			{
				ULS.SendTraceTag(20984906u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.HideAllSPFields: Start to hide field '{0}' from the List '{1}'; ListId='{2}'.", item2, spList.Title, spList.ID);
				SPField fieldByInternalName = spList.Fields.GetFieldByInternalName(item2);
				HideSPFieldFromForms(fieldByInternalName);
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(20984907u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.HideAllSPFields: Failed to hide field '{0}' from the List '{1}'.", item2, spList.Title);
				monitoredScopeToLogResponseData.AppendNote("FailedHideFieldName", item2);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
			}
		}
		ULS.SendTraceTag(20984908u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.HideAllSPFields: Finish hiding fields from the List '{0}'; ListId='{1}'.", spList.Title, spList.ID);
	}

	internal static void ClearAllFieldsFromViews(SPList spList)
	{
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadSharePointSite, "ClearAllFieldsFromViews");
		IEnumerable<SPView> enumerable = from SPView spView in (IEnumerable)spList.Views
			select (spView);
		foreach (SPView item in enumerable)
		{
			try
			{
				ULS.SendTraceTag(21285056u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.ClearAllFieldsFromViews: Start to clean all fields from View '{0}' of the List '{1}'; ListId='{2}'.", item.Title, spList.Title, spList.ID);
				item.ViewFields.DeleteAll();
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21285057u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.ClearAllFieldsFromViews: Failed to clean all fields from View '{0}' oif the List '{1}'.", item.Title, spList.Title);
				monitoredScopeToLogResponseData.AppendNote("FailedClearView", item.Title);
				monitoredScopeToLogResponseData.AppendNote("FailedClearList", spList.Title);
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
			}
		}
	}

	internal static void SetSPFieldHidden(SPField spField, bool hidden)
	{
		try
		{
			if (spField.CanToggleHidden && spField.Hidden != hidden)
			{
				ULS.SendTraceTag(20984909u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.SetSPFieldHidden: Setting field '{0}', Current State '{1}',  Requested Hidden '{2}'.", spField.Title, spField.Hidden, hidden);
				spField.Hidden = hidden;
				spField.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21285058u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.SetSPFieldHidden: Unable to set hidden field '{0}' from the List '{1}'.", spField.Title, spField.ParentList.Title);
		}
	}

	internal static void SetSPFieldTitle(SPField spField, string fieldTitle, string internalNameAssumed)
	{
		try
		{
			if (string.Compare(spField.InternalName, internalNameAssumed, StringComparison.Ordinal) != 0)
			{
				ULS.SendTraceTag(22062115u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.SetSPFieldTitle: Skip setting field title. Field '{0}' has internal name '{1}' different to the internal fieldName assumed (populared) '{2}' for the List '{3}'; ListId='{4}'.", spField.Title, spField.InternalName, internalNameAssumed, spField.ParentList.Title, spField.ParentList.ID);
			}
			else if (!string.IsNullOrWhiteSpace(fieldTitle) && string.Compare(spField.Title, fieldTitle, StringComparison.OrdinalIgnoreCase) != 0)
			{
				ULS.SendTraceTag(22062144u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.SetSPFieldTitle: Setting field '{0}', New Title '{1}' InternalName '{2}'.", spField.Title, fieldTitle, spField.InternalName);
				spField.Title = fieldTitle;
				spField.Update();
				ULS.SendTraceTag(22062145u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.SetSPFieldTitle: Confirming field updated '{0}', InternalName '{1}'.", spField.Title, spField.InternalName);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21804250u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.SetSPFieldTitle: Failed to set Title of field '{0}' to new Field Title '{1}'.", spField.Title, fieldTitle);
		}
	}

	private static void SetSPFieldType(SPField spField, SPFieldType fieldType, bool required)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if ((int)spField.Type != 7)
			{
				bool flag = false;
				if (spField.Type != fieldType)
				{
					spField.Type = fieldType;
					flag = true;
				}
				if (spField.Required != required)
				{
					spField.Required = required;
					flag = true;
				}
				if (flag)
				{
					spField.Update();
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21001696u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.SetSPFieldType: Failed to set properties of field '{0}' to FieldType '{1}'; Required '{2}'.", spField.Title, fieldType, required);
		}
	}

	internal static void HideSPFieldFromForms(SPField spField)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		try
		{
			bool flag = false;
			if ((int)spField.Type != 7)
			{
				if (spField.CanBeDisplayedInEditForm && spField.ShowInEditForm != false)
				{
					spField.ShowInEditForm = false;
					flag = true;
				}
				spField.ShowInDisplayForm = false;
				spField.ShowInNewForm = false;
			}
			if (spField.Required)
			{
				spField.Required = false;
				flag = true;
			}
			if (spField.CanToggleHidden && !spField.Hidden)
			{
				spField.Hidden = true;
				flag = true;
			}
			if (flag)
			{
				spField.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21285059u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.HideSPFieldFromForms: Failed to set properties of field '{0}' to remove it from Forms on List.", spField.Title);
		}
	}

	private static void ShowSPField(SPField spField)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		try
		{
			bool flag = false;
			if ((int)spField.Type != 7 && spField.CanBeDisplayedInEditForm && spField.ShowInEditForm != true)
			{
				spField.ShowInEditForm = true;
				flag = true;
			}
			if (spField.ShowInDisplayForm != true)
			{
				spField.ShowInDisplayForm = true;
				flag = true;
			}
			if (spField.ShowInListSettings != true)
			{
				spField.ShowInListSettings = true;
				flag = true;
			}
			if (spField.ShowInNewForm != true)
			{
				spField.ShowInNewForm = true;
				flag = true;
			}
			if (spField.ShowInViewForms != true)
			{
				spField.ShowInViewForms = true;
				flag = true;
			}
			if (spField.CanToggleHidden && spField.Hidden)
			{
				spField.Hidden = false;
				flag = true;
			}
			if (flag)
			{
				spField.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20984914u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.ShowSPField: Failed to set properties of field '{0}' to show it on List.", spField.Title);
		}
	}

	internal static void ShowSPListOnQuickLaunch(SPList spList, bool showOnQuickLauch)
	{
		try
		{
			if (showOnQuickLauch != spList.OnQuickLaunch)
			{
				ULS.SendTraceTag(21095380u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.ShowListOnQuickLaunch: QuickLaunch property needs update. Requested '{0}' Current State '{1}' for the List '{2}'; ListId='{3}'.", showOnQuickLauch, spList.OnQuickLaunch, spList.Title, spList.ID);
				spList.OnQuickLaunch = showOnQuickLauch;
				spList.Update();
				ULS.SendTraceTag(21095381u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.ShowListOnQuickLaunch: Finish Updating QuickLaunch property for the List '{0}'; ListId='{1}'.", spList.Title, spList.ID);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21095382u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.ShowListOnQuickLaunch: Failed to set QuickLaunch property for the List '{0}'; ListId='{1}'.", spList.Title, spList.ID);
		}
	}

	private static void SetSPListTitle(SPList spList, string listTitle)
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(listTitle) && string.Compare(spList.Title, listTitle, StringComparison.OrdinalIgnoreCase) != 0)
			{
				spList.Title = listTitle;
				spList.Update();
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21804251u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.SetSPListTitle: Failed to set Title of List '{0}' to new List Title '{1}'.", spList.Title, listTitle);
		}
	}

	internal SPPictureLibrary EnsureSPPictureLibrary(DataTableIdentifier tableIdentifier)
	{
		return EnsureSPPictureLibrary(m_webForExportApp, tableIdentifier);
	}

	internal static SPPictureLibrary EnsureSPPictureLibrary(SPWeb spWeb, DataTableIdentifier tableIdentifier)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		string pictureLibraryName = GetPictureLibraryName(tableIdentifier);
		string listUrlName = pictureLibraryName.Replace(' ', '_');
		SPList val = EnsureSPList(spWeb, listUrlName, pictureLibraryName, (SPListTemplateType)109, hideAllFields: false, showQuickLaunch: false);
		if (val == null)
		{
			ULS.SendTraceTag(21095383u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureSPPictureLibrary: Failed to create Picture Library '{0}'.", pictureLibraryName);
			return null;
		}
		SPPictureLibrary val2 = (SPPictureLibrary)val;
		EnableThumbnails(val2);
		return val2;
	}

	internal static void EnableThumbnails(SPPictureLibrary spPictureLibrary)
	{
		try
		{
			bool flag = true;
			if (((SPDocumentLibrary)spPictureLibrary).ThumbnailsEnabled != flag)
			{
				ULS.SendTraceTag(21095384u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnableThumbnails: ThumbnailsEnabled property needs update. Requested '{0}' Current State '{1}' for the List '{2}'; ListId='{3}'.", flag, ((SPDocumentLibrary)spPictureLibrary).ThumbnailsEnabled, ((SPList)spPictureLibrary).Title, ((SPList)spPictureLibrary).ID);
				((SPDocumentLibrary)spPictureLibrary).ThumbnailsEnabled = flag;
				((SPList)spPictureLibrary).Update();
				ULS.SendTraceTag(21095385u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnableThumbnails: Finish Updating ThumbnailsEnabled property for the List '{0}'; ListId='{1}'.", ((SPList)spPictureLibrary).Title, ((SPList)spPictureLibrary).ID);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21095386u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.EnableThumbnails: Failed to set ThumbnailsEnabled property for the List '{0}'; ListId='{1}'.", ((SPList)spPictureLibrary).Title, ((SPList)spPictureLibrary).ID);
		}
	}

	internal static string GetPictureLibraryName(DataTableIdentifier tableIdentifier)
	{
		string imageTableName = ImageDataProvider.GetImageTableName(tableIdentifier.TableName);
		return imageTableName.Replace('?', '_');
	}

	internal static SPField TryGetSPField(SPListItem spListItem, string fieldName)
	{
		return TryGetSPField(spListItem.ParentList, fieldName);
	}

	internal static SPField TryGetSPField(SPList spList, string fieldName)
	{
		SPField val = GetSPFieldByInternalName(spList, fieldName);
		if (val == null)
		{
			ULS.SendTraceTag(22062146u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.TryGetSPField: Trying Field Title after failing to find Field with internal name with given fieldName '{0}' from List '{1}'.", fieldName, spList.Title);
			val = GetSPField(spList, fieldName);
			if (val != null)
			{
				ULS.SendTraceTag(22062147u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.TryGetSPField: Found Field '{0}' with Field Name '{1}' as Field Title from List '{2}'.", val.Title, fieldName, spList.Title);
			}
			else
			{
				ULS.SendTraceTag(22062148u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.TryGetSPField: Failed to find Field with internal name as well as field title with given fieldName '{0}' from List '{1}'.", fieldName, spList.Title);
			}
		}
		else
		{
			ULS.SendTraceTag(22062149u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.TryGetSPField: Found Field '{0}' with internal name '{1}' with given fieldName '{2}' from List '{3}'.", val.Title, val.InternalName, fieldName, spList.Title);
		}
		return val;
	}

	internal static SPField GetSPFieldByInternalName(SPList spList, string fieldName)
	{
		SPField val = null;
		try
		{
			val = spList.Fields.GetFieldByInternalName(fieldName);
			if (val != null)
			{
				ULS.SendTraceTag(22062150u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.GetSPFieldByInternalName: Found Field '{0}' with internal name '{1}' from List '{2}'.", val.Title, val.InternalName, spList.Title);
			}
			else
			{
				ULS.SendTraceTag(22062151u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.GetSPFieldByInternalName: Failed to load Field with internal name '{0}' from List '{1}'.", fieldName, spList.Title);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(22062152u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.GetSPFieldByInternalName: Failed to find field with internal name '{0}' from the List '{1}'.", fieldName, spList.Title);
		}
		return val;
	}

	internal static SPField GetSPField(SPList spList, string fieldName)
	{
		SPField val = null;
		try
		{
			if (spList.Fields.ContainsField(fieldName))
			{
				val = spList.Fields.GetField(fieldName);
				if (val != null)
				{
					ULS.SendTraceTag(20984910u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.GetSPField: Found Field '{0}' from List '{1}'.", val.Title, spList.Title);
				}
				else
				{
					ULS.SendTraceTag(20984911u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.GetSPField: Failed to load Field existing '{0}' from List '{1}'.", fieldName, spList.Title);
				}
			}
			else
			{
				ULS.SendTraceTag(20984912u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListSPObjectManager.GetSPField: Unable to find Field '{0}' from List '{1}'.", fieldName, spList.Title);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20984913u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.GetSPField: Failed to load field '{0}' from the List '{1}'.", fieldName, spList.Title);
		}
		return val;
	}

	internal static void AddSPFieldToDefaultView(SPField spField)
	{
		if (spField.ParentList.DefaultView == null)
		{
			ULS.SendTraceTag(20984915u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.AddSPFieldToDefaultView: Unable to find DefaultView from List '{0}'.", spField.ParentList.Title);
		}
		else
		{
			AddSPFieldToView(spField, spField.ParentList.DefaultView);
		}
	}

	internal static void AddSPFieldToView(SPField spField, SPView spView)
	{
		try
		{
			if (!spView.ViewFields.Exists(spField.InternalName))
			{
				spView.ViewFields.Add(spField);
				spView.Update();
				ULS.SendTraceTag(20984916u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.AddSPFieldToView: Field '{0}' is added to DefaultView of the List '{1}'.", spField.Title, spField.ParentList.Title);
			}
			else
			{
				ULS.SendTraceTag(20984917u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.AddSPFieldToView: Field '{0}' is already on the DefaultView of the List '{1}'.", spField.Title, spField.ParentList.Title);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20984918u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.AddSPFieldToView: Failed to set properties of field '{0}' to show it on List '{1}'.", spField.Title, spField.ParentList.Title);
		}
	}

	internal static void MoveSPFieldToDefaultViewFirstColumn(SPField spField)
	{
		SPList parentList = spField.ParentList;
		if (parentList.DefaultView == null)
		{
			ULS.SendTraceTag(21285060u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.MoveSPFieldToDefaultViewFirstColumn: Unable to find DefaultView from List '{0}'.", parentList.Title);
		}
		else
		{
			MoveSPFieldToViewFirstColumn(spField, spField.ParentList.DefaultView);
		}
	}

	internal static void MoveSPFieldToViewFirstColumn(SPField spField, SPView spView)
	{
		try
		{
			if (!spView.ViewFields.Exists(spField.InternalName))
			{
				ULS.SendTraceTag(21285061u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.MoveSPFieldToDefaultViewFirstColumn: Field '{0}' doesn't exist on DefaultView of the List '{1}'.", spField.Title, spField.ParentList.Title);
			}
			else
			{
				spView.ViewFields.MoveFieldTo(spField.InternalName, 0);
				spView.Update();
				ULS.SendTraceTag(21285062u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.MoveSPFieldToDefaultViewFirstColumn: Field '{0}' is set as the first field on the DefaultView of the List '{1}'.", spField.Title, spField.ParentList.Title);
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21285063u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.MoveSPFieldToDefaultViewFirstColumn: Failed to set Field '{0}' as the first field on List '{1}'.", spField.Title, spField.ParentList.Title);
		}
	}

	internal static void SetAndRegisterSPField(SPField spField, bool addFieldToDefaultView)
	{
		ULS.SendTraceTag(21285064u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.SetAndRegisterSPField: Set Properties to show the Field '{0}' on the List '{1}'; ListId='{2}'.", spField.Title, spField.ParentList.Title, spField.ParentList.ID);
		ShowSPField(spField);
		if (addFieldToDefaultView)
		{
			ULS.SendTraceTag(21285065u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.SetAndRegisterSPField: Add the Field '{0}' to the default view of the List '{1}'; ListId='{2}'.", spField.Title, spField.ParentList.Title, spField.ParentList.ID);
			AddSPFieldToDefaultView(spField);
		}
	}

	internal static SPField AddSPField(SPList spList, string fieldName, SPFieldType fieldType, bool required)
	{
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadSharePointSite, "AddSPField");
		SPField val = null;
		try
		{
			monitoredScopeToLogResponseData.AppendNote("ListIdForNewField", spList.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("ListTitleForNewField", spList.Title);
			monitoredScopeToLogResponseData.AppendNote("RequestedFieldName", fieldName);
			monitoredScopeToLogResponseData.AppendNote("RequestedFieldType", ((object)fieldType).ToString());
			ULS.SendTraceTag(20984919u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.AddSPField: Adding Field '{0}' to the List '{1}'; ListId='{2}'.", fieldName, spList.Title, spList.ID);
			string text = spList.Fields.Add(fieldName, fieldType, required);
			monitoredScopeToLogResponseData.AppendNote("CreatedFieldInternalName", text);
			val = spList.Fields.GetFieldByInternalName(text);
			ULS.SendTraceTag(20984920u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.AddSPField: Field '{0}' with internal name '{1}' is added to the List '{2}'; ListId='{3}'.", val.Title, val.InternalName, spList.Title, spList.ID);
			monitoredScopeToLogResponseData.AppendNote("CreatedFieldInternalName", text);
			monitoredScopeToLogResponseData.AppendNote("CreatedFieldID", val.Id.ToString());
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(20984921u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.AddSPField: Failed to add field '{0}' to the List '{1}'.", fieldName, spList.Title);
			monitoredScopeToLogResponseData.AppendNote("FailedListIdForNewField", spList.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("FailedCreateFieldName", fieldName);
			monitoredScopeToLogResponseData.AppendNote("FailedCreateFieldType", ((object)fieldType).ToString());
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
		return val;
	}

	internal static void RemoveSPField(SPList spList, string fieldName)
	{
		try
		{
			ULS.SendTraceTag(21001697u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.RemoveSPField: Removing Field '{0}' from the List '{1}'; ListId='{2}'.", fieldName, spList.Title, spList.ID);
			spList.Fields.Delete(fieldName);
			ULS.SendTraceTag(21001698u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.RemoveSPField: Field '{0}' has been removed from the List '{1}'; ListId='{2}'.", fieldName, spList.Title, spList.ID);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21001699u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.RemoveSPField: Failed to remove field '{0}' from the List '{1}'.", fieldName, spList.Title);
		}
	}

	internal static SPField EnsureSPField(SPList spList, string fieldName, string fieldTitle, SPFieldType fieldType, bool required, bool addFieldToDefaultView)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(20984922u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPField: Making sure of Field '{0}' on the List '{1}'; ListId='{2}'.", fieldName, spList.Title, spList.ID);
		SPField val = TryGetSPField(spList, fieldName);
		if (val == null)
		{
			val = AddSPField(spList, fieldName, fieldType, required);
		}
		if (val != null)
		{
			ULS.SendTraceTag(20984923u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPField: Loaded Field '{0}' on the List '{1}'; ListId='{2}'. Continue to ensure their properties", val.Title, spList.Title, spList.ID);
			ULS.SendTraceTag(21001728u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPField: Set Field Type of Field '{0}' on the List '{1}'; ListId='{2}'. FieldType='{3}'; Required='{4}'", val.Title, spList.Title, spList.ID, fieldType, required);
			SetSPFieldTitle(val, fieldTitle, fieldName);
			SetSPFieldType(val, fieldType, required);
			SetAndRegisterSPField(val, addFieldToDefaultView);
			ULS.SendTraceTag(20984924u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPField: Finish setting Field '{0}' on the List '{1}'; ListId='{2}' for data export.", val.Title, spList.Title, spList.ID);
		}
		else
		{
			ULS.SendTraceTag(20984925u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.High, "ExportToSharePointListSPObjectManager.EnsureSPField: Unable to load Field '{0}' on the List '{1}'; ListId='{2}'.", fieldName, spList.Title, spList.ID);
		}
		return val;
	}

	internal static SPField EnsureBuiltinSPField(SPList spList, Guid builtInFieldId)
	{
		SPField val = null;
		if (spList.Fields.Contains(builtInFieldId))
		{
			return spList.Fields[builtInFieldId];
		}
		if (!spList.ParentWeb.AvailableFields.Contains(builtInFieldId))
		{
			ULS.SendTraceTag(21337218u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureBuiltinSPField: There's no builtin field '{0}' available from the SharePoint Web '{1}'; WebId='{2}'.", builtInFieldId, spList.ParentWeb.Title, spList.ParentWeb.ID);
			return null;
		}
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadSharePointSite, "AddBuiltinSPField");
		try
		{
			monitoredScopeToLogResponseData.AppendNote("ListIdForBuiltinField", spList.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("ListTitleForBuiltinField", spList.Title);
			monitoredScopeToLogResponseData.AppendNote("RequestedBuiltinFieldId", builtInFieldId.ToString());
			ULS.SendTraceTag(21337219u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureBuiltinSPField: Adding builtin field '{0}' to the SharePoint List '{1}'; ListId='{2}'.", builtInFieldId, spList.Title, spList.ID);
			string text = spList.Fields.Add(spList.ParentWeb.AvailableFields[builtInFieldId]);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(21337220u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureBuiltinSPField: Failed to add builtin field '{0}' to the SharePoint List '{1}'; ListId='{2}'.", builtInFieldId, spList.Title, spList.ID);
				monitoredScopeToLogResponseData.AppendNote("FailedAddBuiltinFieldId", builtInFieldId.ToString());
			}
			else
			{
				monitoredScopeToLogResponseData.AppendNote("AddedBuiltinFieldInternalName", text);
				val = spList.Fields.GetFieldByInternalName(text);
				if (val == null)
				{
					ULS.SendTraceTag(21337221u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureBuiltinSPField: Failed to find builtin field '{0}' added to the SharePoint List '{1}'; ListId='{2}'.", builtInFieldId, spList.Title, spList.ID);
					monitoredScopeToLogResponseData.AppendNote("AddedBuiltinFieldId", val.Id.ToString());
				}
				else
				{
					ULS.SendTraceTag(21337222u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureBuiltinSPField: Found builtin field '{0}' added to the SharePoint List '{1}'; ListId='{2}'.", val.Title, spList.Title, spList.ID);
					monitoredScopeToLogResponseData.AppendNote("FailedLoadBuiltinFieldInternalName", text);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21337223u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.EnsureBuiltinSPField: Failed to Add builtin field '{0}' to the SharePoint List '{1}'; ListId='{2}' with exception.", builtInFieldId, spList.Title, spList.ID);
			monitoredScopeToLogResponseData.AppendNote("FailedListIdForBuiltinField", spList.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("FailedListTitleForBuiltinField", spList.Title);
			monitoredScopeToLogResponseData.AppendNote("FailedBuiltinFieldId", builtInFieldId.ToString());
			monitoredScopeToLogResponseData.SetErrorDetails(ex);
		}
		return val;
	}

	internal static string GetSPFieldNameFromColumnName(string columnName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_", new object[1] { columnName }).Replace(' ', '_');
	}

	internal static string GetSPLookupReferenceFieldNameFromColumnName(string columnName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}__", new object[1] { columnName }).Replace(' ', '_');
	}

	internal static string GetSPLookupSPItemFieldNameFromColumnName(string columnName, string referencedListName)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}_{1}", new object[2] { columnName, referencedListName }).Replace(' ', '_');
	}

	internal static SPListItem GetSPPictureLibraryItem(SPPictureLibrary spPictureLibrary, DataTableIdentifier tableIdentifier, int imageId)
	{
		try
		{
			string imagefileName = ExportToSharePointListImageUtility.GetImageFileName(tableIdentifier, imageId);
			IEnumerable<SPListItem> source = from SPListItem spListItem in (IEnumerable)((SPList)spPictureLibrary).Items
				where string.Compare(Path.GetFileNameWithoutExtension(spListItem.File.Name), imagefileName, StringComparison.OrdinalIgnoreCase) == 0
				select spListItem;
			if (source.Count() == 0)
			{
				ULS.SendTraceTag(21095387u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.GetSPPictureLibraryItem: Not Exist: Picture File '{0}' for Table '{1}' from the Picture Library '{2}'; ListId='{3}'", imagefileName, tableIdentifier.TableName, ((SPList)spPictureLibrary).Title, ((SPList)spPictureLibrary).ID);
				return null;
			}
			if (source.Count() > 1)
			{
				ULS.SendTraceTag(21095388u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.GetSPPictureLibraryItem: Found multiple Picture Files with name '{0}' for Table '{1}' from the Picture Library '{2}'; ListId='{3}'", imagefileName, tableIdentifier.TableName, ((SPList)spPictureLibrary).Title, ((SPList)spPictureLibrary).ID);
			}
			ULS.SendTraceTag(21095389u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.GetSPPictureLibraryItem: Found Picture File '{0}' for Table '{1}' from the Picture Library '{2}'; ListId='{3}'", imagefileName, tableIdentifier.TableName, ((SPList)spPictureLibrary).Title, ((SPList)spPictureLibrary).ID);
			return source.First();
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21095390u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.GetSPPictureLibraryItem: Failed to find Image item Image Id '{0}' for Table '{1}' whose Picture Library '{2}'; ListId='{3}'", imageId, tableIdentifier.TableName, ((SPList)spPictureLibrary).Title, ((SPList)spPictureLibrary).ID);
			return null;
		}
	}

	internal static bool ExistImageInSPPictureLibrary(SPPictureLibrary spPictureLibrary, DataTableIdentifier tableIdentifier, int imageId)
	{
		return GetSPPictureLibraryItem(spPictureLibrary, tableIdentifier, imageId) != null;
	}

	internal static string ResolveImageUrl(SPWeb spWeb, DataTableIdentifier tableIdentifier, int imageId)
	{
		SPPictureLibrary val = EnsureSPPictureLibrary(spWeb, tableIdentifier);
		if (val == null)
		{
			ULS.SendTraceTag(21095391u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.ResolveImageUrl: Unable to find Picture Library for Table '{0}'", tableIdentifier.TableName);
			return string.Empty;
		}
		try
		{
			SPListItem sPPictureLibraryItem = GetSPPictureLibraryItem(val, tableIdentifier, imageId);
			if (sPPictureLibraryItem == null)
			{
				ULS.SendTraceTag(21095392u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.ResolveImageUrl: Unable to find Picture Item of ImageId '{0}' for Table '{1}' from the Picture Library '{2}'; ListId='{3}'", imageId, tableIdentifier.TableName, ((SPList)val).Title, ((SPList)val).ID);
				return string.Empty;
			}
			string text = (string)sPPictureLibraryItem[SPBuiltInFieldId.EncodedAbsUrl];
			if (string.IsNullOrWhiteSpace(text))
			{
				ULS.SendTraceTag(21095393u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.ResolveImageUrl: URL is empty for Picture File Item with name '{0}' for Table '{1}' from the Picture Library '{2}'; ListId='{3}'", sPPictureLibraryItem.File.Name, tableIdentifier.TableName, ((SPList)val).Title, ((SPList)val).ID);
			}
			ULS.SendTraceTag(21095394u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.ResolveImageUrl: Found Picture Item with URL '{0}' with name '{1}' for Table '{2}' from the Picture Library '{3}'; ListId='{4}'", text, sPPictureLibraryItem.File.Name, tableIdentifier.TableName, ((SPList)val).Title, ((SPList)val).ID);
			return text;
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21095395u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.ResolveImageUrl: Failed to find and resolve Image Url for Image Id '{0}' for Table '{1}' stored in the Picture Library '{2}'; ListId='{3}'", imageId, tableIdentifier.TableName, ((SPList)val).Title, ((SPList)val).ID);
			return string.Empty;
		}
	}

	internal static bool EnsureSPLookupField(SPList spList, string lookupIdFieldName, string lookupFieldName, SPRelationshipDeleteBehavior deleteBehavior, SPList spLookupSourceList, string displayFieldName, out SPField spFieldLookupId, out SPField spFieldLookupDisplay)
	{
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected O, but got Unknown
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Expected O, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		using MonitoredScopeToLogResponseData monitoredScopeToLogResponseData = new MonitoredScopeToLogResponseData(AccessServicesSubsystem.ExportToSharePointList, ExportToSharePointListOperationType.LoadSharePointSite, "EnsureSPLookupField");
		spFieldLookupDisplay = null;
		spFieldLookupId = null;
		SPField sPField = GetSPField(spLookupSourceList, "ID");
		if (sPField == null)
		{
			ULS.SendTraceTag(21285066u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Unable to find referenced Field for ID '{0}' from the List referenced '{1}'; ListId='{2}'.", "ID", spLookupSourceList.Title, spLookupSourceList.ID);
			return false;
		}
		SPField val = null;
		if (!string.IsNullOrEmpty(displayFieldName))
		{
			val = TryGetSPField(spLookupSourceList, displayFieldName);
			if (val == null)
			{
				ULS.SendTraceTag(21285067u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Unable to find referenced Field for display '{0}' from the List referenced '{1}'; ListId='{2}'.", displayFieldName, spLookupSourceList.Title, spLookupSourceList.ID);
				return false;
			}
		}
		spFieldLookupId = TryGetSPField(spList, lookupIdFieldName);
		if (spFieldLookupId == null)
		{
			monitoredScopeToLogResponseData.AppendNote("LookupSourceListId", spLookupSourceList.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("LookupSourceListTitle", spLookupSourceList.Title);
			monitoredScopeToLogResponseData.AppendNote("LookupSourceIdFieldInternalName", sPField.InternalName);
			try
			{
				ULS.SendTraceTag(21285068u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Adding Bound Field '{0}' to the List '{1}'; ListId='{2}'.", lookupIdFieldName, spList.Title, spList.ID);
				string text = spList.Fields.AddLookup(lookupIdFieldName, spLookupSourceList.ID, false);
				spFieldLookupId = spList.Fields.GetFieldByInternalName(text);
				ULS.SendTraceTag(21285069u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Added Bound Field '{0}' to the List '{1}'; ListId='{2}'.", spFieldLookupId.Title, spList.Title, spList.ID);
				ULS.SendTraceTag(21285070u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Updating Settings for Bound Field '{0}' on the List '{1}'; ListId='{2}'.", spFieldLookupId.Title, spList.Title, spList.ID);
				SPFieldLookup val2 = (SPFieldLookup)spFieldLookupId;
				val2.LookupField = sPField.InternalName;
				if (((SPField)val2).Indexable)
				{
					((SPField)val2).Indexed = true;
				}
				val2.RelationshipDeleteBehavior = deleteBehavior;
				((SPField)val2).Update();
				ULS.SendTraceTag(21285071u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Updated Settings for Bound Field '{0}' on the List '{1}'; ListId='{2}'.", spFieldLookupId.Title, spList.Title, spList.ID);
				monitoredScopeToLogResponseData.AppendNote("AddedLookupListId", spList.ID.ToString());
				monitoredScopeToLogResponseData.AppendNote("AddedLookupListTitle", spList.Title);
				monitoredScopeToLogResponseData.AppendNote("AddedLookupIdFieldInternalName", text);
				monitoredScopeToLogResponseData.AppendNote("AddedLookupIdFieldDeleteBehavior", ((object)deleteBehavior).ToString());
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(21285072u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Failed to create and set Bound Field '{0}' to the List '{1}'; ListId='{2}'.", lookupIdFieldName, spList.Title, spList.ID);
				spFieldLookupId = null;
				monitoredScopeToLogResponseData.SetErrorDetails(ex);
			}
		}
		else
		{
			ULS.SendTraceTag(21285073u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Bound Field '{0}' is found from the List '{1}'; ListId='{2}'.", spFieldLookupId.Title, spList.Title, spList.ID);
		}
		if (spFieldLookupId == null)
		{
			ULS.SendTraceTag(21285074u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Bound Field '{0}' is not found nor created from the List '{1}'; ListId='{2}'.", lookupIdFieldName, spList.Title, spList.ID);
			monitoredScopeToLogResponseData.AppendNote("FailedAddLookupListId", spList.ID.ToString());
			monitoredScopeToLogResponseData.AppendNote("FailedAddLookupListTitle", spList.Title);
			monitoredScopeToLogResponseData.AppendNote("FailedAddLookupIdFieldName", lookupIdFieldName);
			return false;
		}
		SetAndRegisterSPField(spFieldLookupId, addFieldToDefaultView: true);
		if (string.IsNullOrEmpty(lookupFieldName) && string.IsNullOrEmpty(displayFieldName))
		{
			ULS.SendTraceTag(21337224u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: No separate Lookup field than Bound field '{0}' provided to reference from List '{1}'; ListId='{2}'.", lookupIdFieldName, spList.Title, spList.ID);
			return true;
		}
		spFieldLookupDisplay = TryGetSPField(spList, lookupFieldName);
		if (spFieldLookupDisplay == null)
		{
			monitoredScopeToLogResponseData.AppendNote("LookupSourceDependentFieldInternalName", val.InternalName);
			try
			{
				ULS.SendTraceTag(21285075u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Adding Display Field '{0}' to the List '{1}'; ListId='{2}'.", lookupFieldName, spList.Title, spList.ID);
				string text2 = spList.Fields.AddDependentLookup(lookupFieldName, spFieldLookupId.Id);
				spFieldLookupDisplay = spList.Fields.GetFieldByInternalName(text2);
				SPFieldLookup val3 = (SPFieldLookup)spFieldLookupDisplay;
				ULS.SendTraceTag(21285076u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Added Display Field '{0}' to the List '{1}'; ListId='{2}'.", spFieldLookupDisplay.Title, spList.Title, spList.ID);
				ULS.SendTraceTag(21285077u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Updating Settings for Display Field '{0}' on the List '{1}'; ListId='{2}'.", spFieldLookupDisplay.Title, spList.Title, spList.ID);
				val3.LookupField = val.InternalName;
				((SPField)val3).Update();
				ULS.SendTraceTag(21285078u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Updated Settings for Display Field '{0}' on the List '{1}'; ListId='{2}'.", spFieldLookupDisplay.Title, spList.Title, spList.ID);
				monitoredScopeToLogResponseData.AppendNote("AddedLookupDependentFieldInternalName", spFieldLookupDisplay.InternalName);
			}
			catch (Exception ex2)
			{
				ULS.SendExceptionTag(21285079u, ULSCat.msoulscat_ACCSRV_Administration, ex2, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Failed to create and set Display Field '{0}' to the List '{1}'; ListId='{2}'.", lookupFieldName, spList.Title, spList.ID);
				spFieldLookupDisplay = null;
				monitoredScopeToLogResponseData.SetErrorDetails(ex2);
			}
		}
		else
		{
			ULS.SendTraceTag(21285080u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Display Field '{0}' is found from the List '{1}'; ListId='{2}'.", spFieldLookupDisplay.Title, spList.Title, spList.ID);
		}
		if (spFieldLookupDisplay == null)
		{
			ULS.SendTraceTag(21285081u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.EnsureSPLookupField: Display Field '{0}' is not found nor created from the List '{1}'; ListId='{2}'.", lookupFieldName, spList.Title, spList.ID);
			monitoredScopeToLogResponseData.AppendNote("FailedAddLookupDependentFieldName", lookupFieldName);
			return false;
		}
		SetAndRegisterSPField(spFieldLookupDisplay, addFieldToDefaultView: true);
		return true;
	}

	internal static SPListItem FindItemByFieldValue(SPList spList, string fieldName, int value)
	{
		SPListItem val = null;
		try
		{
			IEnumerable<SPListItem> enumerable = from SPListItem spItem in (IEnumerable)spList.Items
				where (int)((SPItem)spItem)[fieldName] == value
				select spItem;
			if (enumerable == null || enumerable.Count() == 0)
			{
				ULS.SendTraceTag(21285082u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Medium, "ExportToSharePointListSPObjectManager.FindItemByFieldValue: Unable to find any item with value '{0}' on the field '{1}' from the SharePoint List='{2}'; ListId='{3}'", value, fieldName, spList.Title, spList.ID);
				return null;
			}
			if (enumerable.Count() > 1)
			{
				ULS.SendTraceTag(21285083u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Unexpected, "ExportToSharePointListSPObjectManager.FindItemByFieldValue: Multiple list items found with value '{0}' on the field '{1}' from the SharePoint List='{2}'; ListId='{3}'", value, fieldName, spList.Title, spList.ID);
			}
			val = enumerable.First();
			ULS.SendTraceTag(21285084u, ULSCat.msoulscat_ACCSRV_Administration, ULSTraceLevel.Verbose, "ExportToSharePointListSPObjectManager.FindItemByFieldValue: returning list item Id '{0}' found with value '{1}' on the field '{2}' from the SharePoint List='{3}'; ListId='{4}'", ((SPItem)val).ID, value, fieldName, spList.Title, spList.ID);
		}
		catch (Exception ex)
		{
			ULS.SendExceptionTag(21285085u, ULSCat.msoulscat_ACCSRV_Administration, ex, "ExportToSharePointListSPObjectManager.FindItemByFieldValue: Failed to find any item with value '{0}' on the field '{1}' from the SharePoint List='{2}'; ListId='{3}'", value, fieldName, spList.Title, spList.ID);
			val = null;
		}
		return val;
	}
}
