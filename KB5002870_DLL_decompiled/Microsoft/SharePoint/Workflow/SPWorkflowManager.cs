using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Web;
using System.Windows.Forms;
using System.Workflow.ComponentModel.Compiler;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Library;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Workflow;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
[SubsetCallableType]
public class SPWorkflowManager : IDisposable
{
	private delegate bool TemplateMatchOnGuid(Guid doclibId, int itemId, SPWorkflowTemplate template);

	internal static class LockObjects
	{
		private static Hashtable ht;

		internal static object ObjForString(string str, out bool bCreated)
		{
			bCreated = false;
			using (SPInitializeOnceLock.AcquireWriterLock())
			{
				if (ht == null)
				{
					ht = new Hashtable();
				}
			}
			object obj = null;
			lock (ht.SyncRoot)
			{
				obj = ht[str];
				if (obj == null)
				{
					bCreated = true;
					obj = DateTime.UtcNow;
					ht[str] = obj;
				}
			}
			return obj;
		}

		internal static object ObjForString(string str)
		{
			bool bCreated = false;
			return ObjForString(str, out bCreated);
		}
	}

	internal delegate bool StopHandler(TimeSpan timeout);

	private const string c_supportedWorkflowVersion = "v4.0";

	internal const string Workflow_Recursion_Detection_Key = "WorkflowCreationPath";

	internal const string Workflow_Change_Recursion_Detection_Key = "WorkflowChangePath";

	internal const int Workflow_Recursion_Max = 20000;

	private bool m_disposed;

	private bool m_shuttingDown;

	private readonly bool m_isIIS = Application.ProductName == "Internet Information Services";

	private readonly bool m_isSPTimer = Application.ProductName == "Microsoft SharePoint Foundation";

	private bool m_assumeStandAloneExe;

	private Hashtable m_runningInstances = Hashtable.Synchronized(new Hashtable());

	private static Hashtable _noCodeTemplates = Hashtable.Synchronized(new Hashtable());

	private static Hashtable _noCodeCacheUpdated = Hashtable.Synchronized(new Hashtable());

	private static SPVolatileCache<Guid, string> _wfConfigTempMap = new SPVolatileCache<Guid, string>();

	private HybridDictionary m_scopedReentrantComponents;

	public bool ShuttingDown
	{
		get
		{
			if (!m_shuttingDown)
			{
				return m_disposed;
			}
			return true;
		}
	}

	private object SyncRoot => this;

	internal event StopHandler OnStop;

	public static bool IsEnabled(SPSite site)
	{
		return !IsLegacyWorkflowDisabled(site);
	}

	internal static bool IsLegacyWorkflowDisabled(SPSite site)
	{
		bool flag = true;
		if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.LegacyWorkflowDeprecated))
		{
			flag = SPTenantAdmin.CheckLegacyWorkflowEnabled(site);
		}
		bool flag2 = !flag || !site.WebApplication.SharePoint2010WorkflowsEnabled;
		StringBuilder stringBuilder = new StringBuilder("Legacy workflow is disabled = [");
		stringBuilder.Append(flag2);
		stringBuilder.Append("]. Enabled at tenant level = [");
		stringBuilder.Append(flag);
		stringBuilder.Append("]. Enabled at web app level = [");
		stringBuilder.Append(site.WebApplication.SharePoint2010WorkflowsEnabled);
		stringBuilder.Append("].");
		ULS.SendTraceWithCallStackTag(5261523u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, stringBuilder.ToString());
		return flag2;
	}

	internal static void EnsureLegacyWorkflowIsEnabledInTenant(SPSite site)
	{
		if (!SPTenantAdmin.CheckLegacyWorkflowEnabled(site))
		{
			SPTenantAdmin.SetTenantLegacyWorkflow(site, enabled: true);
			ULS.SendTraceTag(5261524u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.High, "Legacy workflow has been enabled.");
		}
	}

	internal SPWorkflowManager()
	{
		m_assumeStandAloneExe = !Thread.CurrentThread.IsBackground && !Thread.CurrentThread.IsThreadPoolThread;
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.Finalizer)]
	~SPWorkflowManager()
	{
		Dispose(disposing: false);
	}

	internal static SPWorkflowTemplate WorkflowTemplateFromElement(SPWorkflowElement wfDef)
	{
		Guid templateId = new Guid(wfDef.Id);
		SPWorkflowTemplateIdSet templateIdSet = new SPWorkflowTemplateIdSet(templateId, wfDef.CodeBesideClass, wfDef.CodeBesideAssembly);
		SPContentTypeId taskListContentTypeId = SPBuiltInContentTypeId.System;
		if (!string.IsNullOrEmpty(wfDef.TaskListContentTypeId))
		{
			taskListContentTypeId = new SPContentTypeId(wfDef.TaskListContentTypeId);
		}
		SPWorkflowTemplate sPWorkflowTemplate = new SPWorkflowTemplate(wfDef.Name, wfDef.AssociationUrl, wfDef.InstantiationUrl, wfDef.ModificationUrl, wfDef.StatusUrl, taskListContentTypeId, templateIdSet);
		sPWorkflowTemplate.Description = wfDef.Description;
		sPWorkflowTemplate.AssociationData = wfDef.AssociationData;
		if (wfDef.Metadata != null)
		{
			foreach (XmlNode metadatum in wfDef.Metadata)
			{
				if (metadatum.NodeType != XmlNodeType.Comment)
				{
					sPWorkflowTemplate.SetProperty(metadatum.Name, metadatum.InnerXml);
				}
			}
		}
		string text = (string)sPWorkflowTemplate["InitiationType"];
		if (!string.IsNullOrEmpty(text))
		{
			sPWorkflowTemplate.AllowManual = text.Contains("Manual");
			sPWorkflowTemplate.AutoStartCreate = text.Contains("OnNewItem");
			sPWorkflowTemplate.AutoStartChange = text.Contains("OnItemUpdate");
			sPWorkflowTemplate.AllowDefaultContentApproval = text.Contains("OnMajorCheckIn");
		}
		return sPWorkflowTemplate;
	}

	internal static SPWorkflowTemplate DeployedWorkflowTemplateFromId(Guid id, CultureInfo ci, int platformVersion)
	{
		SPWorkflowTemplate result = null;
		SPWorkflowElement sPWorkflowElement = SPElementProvider.QueryForTypeElementById<SPWorkflowElement>(id, ci, platformVersion);
		if (sPWorkflowElement != null)
		{
			result = WorkflowTemplateFromElement(sPWorkflowElement);
		}
		return result;
	}

	internal static void RegisterFeatureTemplates(SPWorkflowTemplateCollection wftemplates, SPWeb web)
	{
		if (IsLegacyWorkflowDisabled(web.Site))
		{
			return;
		}
		SPElementProvider availableProvider = SPElementProvider.GetAvailableProvider();
		List<SPWorkflowElement> list = availableProvider.QueryForWorkflowDefinitions(web);
		foreach (SPWorkflowElement item in list)
		{
			SPWorkflowTemplate template = WorkflowTemplateFromElement(item);
			wftemplates.Add(template);
		}
	}

	internal static void RegisterNoCodeTemplates(SPWorkflowTemplateCollection wftemplates, SPWeb web)
	{
		if (IsLegacyWorkflowDisabled(web.Site) || !web.Site.UserDefinedWorkflowsEnabled)
		{
			return;
		}
		if (!GetNoCodeCacheUpdated(web.ID, out var lastChange, out var lastCacheCount))
		{
			lastChange = DateTime.MinValue;
		}
		if (!GetNoCodeCacheUpdated(web.Site.ID, out var lastChange2, out var lastCacheCount2))
		{
			lastChange2 = DateTime.MinValue;
		}
		LastUpdatedTimeForWorkflowTemplates(web, out var siteRootLastModified, out var curWebLastModified, out var siteRootItemCount, out var curWebItemCount);
		if (curWebLastModified > lastChange || curWebItemCount != lastCacheCount)
		{
			AddDeclSiteTemplates(web, "Public", wftemplates, SPListTemplateType.NoCodeWorkflows);
			SetNoCodeCacheUpdated(web.ID, curWebLastModified, curWebItemCount);
		}
		else
		{
			AddNoCodeTemplatesFromCacheByScope(ScopeIdFromWebAndTemplateType(web, "Public", SPListTemplateType.NoCodeWorkflows), wftemplates, "Public");
		}
		if (siteRootLastModified > lastChange2 || siteRootItemCount != lastCacheCount2)
		{
			if (web.IsRootWeb)
			{
				AddDeclSiteTemplates(web, "RootPublic", wftemplates, SPListTemplateType.NoCodePublic);
			}
			else
			{
				try
				{
					SPSecurity.RunWithElevatedPrivileges(delegate
					{
						using SPSite sPSite = new SPSite(web.Site.ID, web.Site.Zone, SPUserToken.SystemAccount);
						AddDeclSiteTemplates(sPSite.RootWeb, "RootPublic", wftemplates, SPListTemplateType.NoCodePublic);
					});
				}
				catch
				{
					throw;
				}
			}
			SetNoCodeCacheUpdated(web.Site.ID, siteRootLastModified, siteRootItemCount);
		}
		else
		{
			AddNoCodeTemplatesFromCacheByScope(ScopeIdFromWebAndTemplateType(web, "RootPublic", SPListTemplateType.NoCodePublic), wftemplates, "RootPublic");
		}
	}

	private static DateTime GetTemplateUpdated(SPWorkflowTemplate template)
	{
		if (template == null || template["LastUpdated"] == null || !(template["LastUpdated"] is DateTime))
		{
			return DateTime.MinValue;
		}
		return (DateTime)template["LastUpdated"];
	}

	private static void AddDeclSiteTemplates(SPWeb web, string visibility, SPWorkflowTemplateCollection wftemplates, SPListTemplateType templateType)
	{
		bool catchAccessDeniedException = SPSecurity.CatchAccessDeniedException;
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = "<Where><Eq><FieldRef Name='NoCodeVisibility'/><Value Type='Text'>" + visibility + "</Value></Eq></Where><OrderBy Override='TRUE'><FieldRef Name='ID' /></OrderBy>";
		sPQuery.ViewAttributes = "Scope=\"Recursive\"";
		sPQuery.MeetingInstanceId = -1;
		sPQuery.RowLimit = web.Site.WebApplication.MaxItemsPerThrottledOperation;
		try
		{
			SPSecurity.CatchAccessDeniedException = false;
			SPListCollection listsOfTemplate = web.GetListsOfTemplate(templateType);
			HashSet<Guid> hashSet = new HashSet<Guid>();
			foreach (SPList item in listsOfTemplate)
			{
				hashSet.Add(item.ID);
				if (GetNoCodeCacheUpdated(item.ID, out var lastChange, out var lastCacheCount) && item.LastItemModifiedDate <= lastChange && item.ItemCount == lastCacheCount)
				{
					AddNoCodeTemplatesFromCache(item, wftemplates, visibility);
				}
				else
				{
					if (item.Fields.GetFieldByInternalName("NoCodeVisibility", bThrowException: false) == null)
					{
						continue;
					}
					Collection<int> collection = new Collection<int>();
					do
					{
						SPListItemCollection items = item.GetItems(sPQuery);
						foreach (SPListItem item2 in items)
						{
							if (item2.Fields.GetFieldByInternalName("NoCodeVisibility", bThrowException: false) == null || !SPUtility.StsCompareStrings((string)item2["NoCodeVisibility"], visibility))
							{
								ULS.SendTraceTag(943028024u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Unexpected file found when discovering nocode template in list {0}", item.ID.ToString());
								continue;
							}
							collection.Add(item2.ID);
							SPWorkflowTemplate sPWorkflowTemplate = null;
							DateTime lastModified = (DateTime)item2[SPBuiltInFieldId.Modified];
							string text = SPWorkflowNoCodeSupport.BuildConfigNameFromParts(item.ID, item2.ID, item2.File.UIVersion);
							SPWorkflowTemplate noCodeTemplate = GetNoCodeTemplate(text);
							if (noCodeTemplate != null && lastModified == GetTemplateUpdated(noCodeTemplate))
							{
								sPWorkflowTemplate = wftemplates[noCodeTemplate.Id];
								if (sPWorkflowTemplate != null && GetTemplateUpdated(sPWorkflowTemplate) >= lastModified)
								{
									wftemplates.Add(noCodeTemplate);
									continue;
								}
							}
							if (sPWorkflowTemplate == null && wftemplates != null)
							{
								sPWorkflowTemplate = wftemplates[new Guid(item2["BaseAssociationGuid"].ToString())];
							}
							if (sPWorkflowTemplate != null && GetTemplateUpdated(sPWorkflowTemplate) >= lastModified)
							{
								continue;
							}
							if (sPWorkflowTemplate != null)
							{
								wftemplates.Remove(sPWorkflowTemplate);
							}
							try
							{
								int userid = -1;
								byte[] buffer = SPWorkflowNoCodeSupport.LoadWorkflowBytesElevated(item2.File, item2.File.UIVersion, out userid, out lastModified);
								MemoryStream stream = new MemoryStream(buffer);
								using StreamReader input = new StreamReader(stream);
								XmlDocument xmlDocument = new XmlDocument();
								XmlReader reader = XmlReader.Create(input);
								xmlDocument.Load(reader);
								string text2 = (string)item2[SPBuiltInFieldId.WorkflowDisplayName];
								if (string.IsNullOrEmpty(text2))
								{
									text2 = item2.File.ParentFolder.Name;
								}
								noCodeTemplate = SPWorkflowNoCodeSupport.CreateWorkflowTemplate(web, text2, xmlDocument, text, lastModified);
								if (noCodeTemplate != null)
								{
									AddNoCodeTemplate(text, noCodeTemplate);
									wftemplates.Add(noCodeTemplate);
								}
							}
							catch (XmlException)
							{
							}
						}
						sPQuery.ListItemCollectionPosition = items.ListItemCollectionPosition;
					}
					while (sPQuery.ListItemCollectionPosition != null);
					TrimNoCodeTemplatesCache(item, collection, visibility);
					SetNoCodeCacheUpdated(item);
				}
			}
			TrimNoCodeTemplatesCacheOfDeletedLists(ScopeIdFromWebAndTemplateType(web, visibility, templateType), hashSet, visibility);
		}
		catch (UnauthorizedAccessException)
		{
		}
		finally
		{
			SPSecurity.CatchAccessDeniedException = catchAccessDeniedException;
		}
	}

	internal static Guid ScopeIdFromWebAndTemplateType(SPWeb web, string visibility, SPListTemplateType doclibType)
	{
		if (SPListTemplateType.NoCodePublic != doclibType || string.Compare(visibility, "rootpublic", StringComparison.OrdinalIgnoreCase) != 0)
		{
			return web.ID;
		}
		return web.Site.ID;
	}

	public SPWorkflowTemplateCollection GetWorkflowTemplatesByCategory(SPWeb web, string strReqCategs)
	{
		string[] array = null;
		string[] separator = new string[1] { ";#" };
		if (strReqCategs == null)
		{
			strReqCategs = "General";
		}
		array = strReqCategs.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		SPWorkflowTemplateCollection workflowTemplates = web.WorkflowTemplates;
		SPWorkflowTemplateCollection sPWorkflowTemplateCollection = new SPWorkflowTemplateCollection(web);
		foreach (SPWorkflowTemplate item in workflowTemplates)
		{
			if (SPWorkflowTemplate.IsCategoryApplicable((string)item["AssociationCategories"], array))
			{
				sPWorkflowTemplateCollection.Add(item);
			}
		}
		return sPWorkflowTemplateCollection;
	}

	internal static void AddNoCodeTemplate(string config, SPWorkflowTemplate template)
	{
		lock (_noCodeTemplates.SyncRoot)
		{
			if (_noCodeTemplates.Contains(config))
			{
				_noCodeTemplates.Remove(config);
			}
			_noCodeTemplates.Add(config, template);
		}
	}

	internal static SPWorkflowTemplate GetNoCodeTemplate(string config)
	{
		lock (_noCodeTemplates.SyncRoot)
		{
			if (_noCodeTemplates.ContainsKey(config))
			{
				return _noCodeTemplates[config] as SPWorkflowTemplate;
			}
			return null;
		}
	}

	private static void AddNoCodeTemplatesFromCache(SPList list, SPWorkflowTemplateCollection wftemplates, string visibility)
	{
		AddNoCodeTemplatesFromCacheByFilter((Guid doclibId, int itemId, SPWorkflowTemplate template) => doclibId.Equals(list.ID), wftemplates, visibility);
	}

	private static void AddNoCodeTemplatesFromCacheByScope(Guid targetScopeId, SPWorkflowTemplateCollection wftemplates, string visibility)
	{
		AddNoCodeTemplatesFromCacheByFilter((Guid doclibid, int itemId, SPWorkflowTemplate template) => ScopeOwnsWorkflowTemplate(targetScopeId, template), wftemplates, visibility);
	}

	private static void AddNoCodeTemplatesFromCacheByFilter(TemplateMatchOnGuid shouldBeAddedMethod, SPWorkflowTemplateCollection wftemplates, string visibility)
	{
		lock (_noCodeTemplates.SyncRoot)
		{
			foreach (SPWorkflowTemplate value in _noCodeTemplates.Values)
			{
				Guid docLibID = Guid.Empty;
				int configID = 0;
				int configVer = 0;
				object obj = value["Visibility"];
				if (obj == null || !SPUtility.StsCompareStrings(obj.ToString(), visibility))
				{
					continue;
				}
				object obj2 = value["DeclarativeConfiguration"];
				if (obj2 == null || !SPWorkflowNoCodeSupport.ConvertConfigNameToParts(obj2.ToString(), out docLibID, out configID, out configVer) || !shouldBeAddedMethod(docLibID, configID, value))
				{
					continue;
				}
				SPWorkflowTemplate sPWorkflowTemplate2 = wftemplates[value.BaseId];
				object obj3 = sPWorkflowTemplate2?["DeclarativeConfiguration"];
				if (obj3 != null)
				{
					Guid docLibID2 = Guid.Empty;
					int configID2 = 0;
					int configVer2 = 0;
					if (!SPWorkflowNoCodeSupport.ConvertConfigNameToParts(obj3.ToString(), out docLibID2, out configID2, out configVer2) || configVer2 >= configVer)
					{
						continue;
					}
				}
				if (sPWorkflowTemplate2 != null)
				{
					wftemplates.Remove(sPWorkflowTemplate2);
				}
				wftemplates.Remove(value);
				wftemplates.Add(value);
			}
		}
	}

	private static void TrimNoCodeTemplatesCache(SPList list, Collection<int> itemIds, string visibility)
	{
		TrimNoCodeTemplatesCacheByFilter(delegate(Guid doclibId, int itemId, SPWorkflowTemplate template)
		{
			if (!doclibId.Equals(list.ID))
			{
				return false;
			}
			return !itemIds.Contains(itemId);
		}, visibility);
	}

	private static void TrimNoCodeTemplatesCacheOfDeletedLists(Guid targetScopeId, HashSet<Guid> workflowLibraries, string visibility)
	{
		TrimNoCodeTemplatesCacheByFilter(delegate(Guid doclibId, int itemId, SPWorkflowTemplate template)
		{
			if (!ScopeOwnsWorkflowTemplate(targetScopeId, template))
			{
				return false;
			}
			return !workflowLibraries.Contains(doclibId);
		}, visibility);
	}

	private static void TrimNoCodeTemplatesCacheByFilter(TemplateMatchOnGuid shouldBeRemovedMethod, string visibility)
	{
		lock (_noCodeTemplates.SyncRoot)
		{
			Collection<string> collection = new Collection<string>();
			foreach (SPWorkflowTemplate value in _noCodeTemplates.Values)
			{
				Guid docLibID = Guid.Empty;
				int configID = 0;
				int configVer = 0;
				object obj = value["Visibility"];
				if (obj != null && SPUtility.StsCompareStrings(obj.ToString(), visibility))
				{
					object obj2 = value["DeclarativeConfiguration"];
					if (obj2 != null && SPWorkflowNoCodeSupport.ConvertConfigNameToParts(obj2.ToString(), out docLibID, out configID, out configVer) && shouldBeRemovedMethod(docLibID, configID, value))
					{
						collection.Add(obj2.ToString());
					}
				}
			}
			foreach (string item in collection)
			{
				_noCodeTemplates.Remove(item);
			}
		}
	}

	private static bool ScopeOwnsWorkflowTemplate(Guid targetScopeId, SPWorkflowTemplate template)
	{
		object obj = template["ScopeID"];
		if (obj == null)
		{
			return false;
		}
		if (!((Guid)obj).Equals(targetScopeId))
		{
			return false;
		}
		return true;
	}

	private static void SetNoCodeCacheUpdated(SPList list)
	{
		SetNoCodeCacheUpdated(list.ID, list.LastItemModifiedDate, list.ItemCount);
	}

	private static void SetNoCodeCacheUpdated(Guid scopeId, DateTime dt, int count)
	{
		_noCodeCacheUpdated[scopeId] = dt;
		_noCodeCacheUpdated[scopeId.ToString()] = count;
	}

	private static bool GetNoCodeCacheUpdated(Guid scopeID, out DateTime lastChange, out int lastCacheCount)
	{
		object obj = null;
		lastChange = DateTime.MinValue;
		lastCacheCount = 0;
		lock (_noCodeCacheUpdated.SyncRoot)
		{
			obj = _noCodeCacheUpdated[scopeID];
			if (obj == null || !(obj is DateTime))
			{
				return false;
			}
			lastChange = (DateTime)obj;
			obj = _noCodeCacheUpdated[scopeID.ToString()];
			if (obj == null || !(obj is int))
			{
				return false;
			}
			lastCacheCount = (int)obj;
		}
		return true;
	}

	public int CountWorkflowAssociations(SPWorkflowTemplate template, SPSite site)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CountWorkflowAssociations(site.ID, template.Id);
		using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
		if (!sqlDataReader.Read())
		{
			return 0;
		}
		return sqlDataReader.GetInt32(0);
	}

	public SPWorkflow StartWorkflow(SPListItem item, SPWorkflowAssociation association, string eventData)
	{
		return StartWorkflow(item, association, eventData, isAutoStart: false);
	}

	public SPWorkflow StartWorkflow(SPListItem item, SPWorkflowAssociation association, string eventData, bool isAutoStart)
	{
		if (item == null || association == null)
		{
			throw new ArgumentNullException();
		}
		SPWorkflowRunOptions runOptions = SPWorkflowRunOptions.Synchronous;
		if (isAutoStart)
		{
			runOptions = SPWorkflowRunOptions.SynchronousAllowPostpone;
		}
		return StartWorkflow(item, association, eventData, runOptions);
	}

	public SPWorkflow StartWorkflow(object context, SPWorkflowAssociation association, string eventData, SPWorkflowRunOptions runOptions)
	{
		if (association == null)
		{
			throw new ArgumentNullException();
		}
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			throw new UnauthorizedAccessException();
		}
		SPWorkflowEvent sPWorkflowEvent = new SPWorkflowEvent();
		sPWorkflowEvent.IsActivation = true;
		sPWorkflowEvent.RunAsUserId = association.ParentWeb.CurrentUser.ID;
		sPWorkflowEvent.EventType = typeof(ISharePointService).GUID;
		sPWorkflowEvent.EventName = "OnWorkflowActivated";
		if (context is SPListItem)
		{
			sPWorkflowEvent.EventData = new object[3] { eventData, null, association.AssociationData };
		}
		else
		{
			sPWorkflowEvent.EventData = new object[3] { eventData, context, association.AssociationData };
		}
		return StartWorkflow(context, association, sPWorkflowEvent, runOptions);
	}

	public SPWorkflow StartWorkflow(SPListItem item, SPWorkflowAssociation association, string eventData, Guid correlationId, SPWorkflowRunOptions runOptions)
	{
		if (!SPUtilityInternal.IsUserAuthenticated)
		{
			throw new UnauthorizedAccessException();
		}
		SPWorkflowEvent sPWorkflowEvent = new SPWorkflowEvent(correlationId);
		sPWorkflowEvent.IsActivation = true;
		sPWorkflowEvent.RunAsUserId = association.ParentWeb.CurrentUser.ID;
		sPWorkflowEvent.EventType = typeof(ISharePointService).GUID;
		sPWorkflowEvent.EventName = "OnWorkflowActivated";
		sPWorkflowEvent.EventData = new object[3] { eventData, null, association.AssociationData };
		return StartWorkflow(item, association, sPWorkflowEvent, runOptions);
	}

	internal SPWorkflow StartWorkflow(object context, SPWorkflowAssociation association, SPWorkflowEvent startEvent, SPWorkflowRunOptions runOpts)
	{
		if (association == null)
		{
			throw new ArgumentNullException();
		}
		if (IsLegacyWorkflowDisabled(association.ParentWeb.Site))
		{
			throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled"));
		}
		SPWeb web = association.ParentWeb;
		SPWorkflow workflow = null;
		web.ValidateFormDigest();
		SPListItem sPListItem = null;
		if (context != null && context is SPListItem)
		{
			sPListItem = (SPListItem)context;
		}
		if (sPListItem != null)
		{
			if (!association.IsDeclarative && sPListItem.ContentTypeId.IsChildOf(SPBuiltInContentTypeId.WorkflowTask))
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowItemIsWorkflowTask"));
			}
			if (!sPListItem.DoesUserHavePermissions(SPBasePermissions.ViewListItems | association.PermissionsManual))
			{
				throw new UnauthorizedAccessException();
			}
			if (association.ParentList == null && association.ParentCollection is SPContentTypeWorkflowAssociationCollection)
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowAssociationCTypeInvalid"));
			}
			if ((association.ParentList == null || association.ParentList.ID != sPListItem.ParentList.ID) && (association.ParentContentType == null || association.ParentContentType.Id != sPListItem.ContentTypeId))
			{
				throw new ArgumentException(SPResource.GetString("StartWorkflowAssociationInvalid"));
			}
			if (sPListItem.File != null)
			{
				SPFile.SPCheckOutType checkOutType = sPListItem.File.CheckOutType;
				SPFile.SPLockType lockType = sPListItem.File.LockType;
				if (checkOutType != SPFile.SPCheckOutType.None && sPListItem.File.CheckedOutByUser != null && ((sPListItem.File.CheckedOutByUser.ID != association.ParentWeb.CurrentUser.ID && sPListItem.File.CheckedOutByUser.ID != 1073741823) || lockType == SPFile.SPLockType.Exclusive))
				{
					throw new SPException(SPResource.GetString("WorkflowCantStartFileBeingEdited"), -2130575306);
				}
			}
		}
		if (association.IsDeclarative && association.ParentSite.UserToken != null && association.ParentSite.UserToken.IsAppAccount)
		{
			ULS.SendTraceTag(2482176u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Declarative workflows cannot manually start if the triggering action was performed by an App-Only request. Canceling workflow. Workflow Association Id: {0}", association.Id.ToString());
			throw new UnauthorizedAccessException();
		}
		using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.StartWorkflow"))
		{
			SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite superUserSite, SPWeb superUserWeb)
			{
				SPWorkflowAssociation association2 = SPWorkflowAssociationCollection.RebaseAssociation(superUserWeb, association);
				SPWorkflow sPWorkflow = StartWorkflowElev(context, association2, association.Modified, startEvent, runOpts);
				if (sPWorkflow != null)
				{
					workflow = new SPWorkflow(web, sPWorkflow.InstanceId);
					workflow.SetInternalState(sPWorkflow.InternalState);
					workflow.DirtyEventReceivers();
				}
			});
		}
		return workflow;
	}

	internal SPWorkflow StartWorkflowElev(object context, SPWorkflowAssociation association, DateTime elevationTimeUtc, SPWorkflowEvent startEvent, SPWorkflowRunOptions runOptions)
	{
		if (IsLegacyWorkflowDisabled(association.ParentWeb.Site))
		{
			throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled"));
		}
		if (association == null || startEvent == null)
		{
			throw new ArgumentNullException();
		}
		if (!association.Enabled)
		{
			throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled"));
		}
		if (!SPWorkflowUtility.ValidateRunOptions((int)runOptions))
		{
			throw new ArgumentException();
		}
		if (association.IsDeclarative && !association.ParentWeb.Site.UserDefinedWorkflowsEnabled)
		{
			throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled"));
		}
		SPList parentList = association.ParentList;
		SPWeb parentWeb = association.ParentWeb;
		SPWorkflow sPWorkflow = null;
		bool flag = SPWorkflowUtility.IsRunOption((int)runOptions, 1024);
		SPWorkflowEngine sPWorkflowEngine = null;
		if (FUpdateAssociation(ref association) || elevationTimeUtc < association.Modified)
		{
			parentWeb.Lists.SetListsStateAsDirty();
		}
		if (association.TaskListId != Guid.Empty)
		{
			string text = association.TaskListId.ToString();
			lock (LockObjects.ObjForString("PrepForWorkflow" + text))
			{
				string str = "PrepForAssoc" + text + association.Id.ToString();
				lock (LockObjects.ObjForString(str))
				{
					DateTime dateTime = ((DateTime)LockObjects.ObjForString(str)).AddSeconds(10.0);
					if (dateTime > DateTime.UtcNow)
					{
						parentWeb.Lists.SetListsStateAsDirty();
						SPList sPList = parentWeb.Lists[association.TaskListId];
						try
						{
							sPList.PrepForWorkflowTemplate(association.BaseTemplate);
						}
						catch (SPException)
						{
							sPList.ResetContentTypes();
							sPList.DirtyProps();
						}
					}
				}
			}
		}
		sPWorkflowEngine = GetEngine(association);
		sPWorkflow = sPWorkflowEngine.CreateWorkflow(context, association, startEvent, flag);
		if (sPWorkflow == null)
		{
			return sPWorkflow;
		}
		using (SPWorkflowActivationProperties sPWorkflowActivationProperties = new SPWorkflowActivationProperties(sPWorkflow, (string)startEvent.EventData[0], startEvent.EventData[1]))
		{
			SPWorkflowEventProperties outProperties = null;
			if (!string.IsNullOrEmpty((string)startEvent.EventData[2]))
			{
				sPWorkflowActivationProperties.AssociationData = (string)startEvent.EventData[2];
			}
			SPWorkflowEventManager.FireWorkflowStartingEvent(sPWorkflow, startEvent.Id, sPWorkflowActivationProperties, out outProperties);
			if (outProperties != null && outProperties.Status != SPEventReceiverStatus.Continue)
			{
				string strMessage = string.Format(CultureInfo.InvariantCulture, SPResource.GetString("WorkflowEventCanceledErrorMessage"), new object[1] { "WorkflowStarting" });
				if (!string.IsNullOrEmpty(outProperties.ErrorMessage))
				{
					strMessage = outProperties.ErrorMessage;
				}
				DeleteWorkflow(sPWorkflow);
				throw new SPException(strMessage, -2130575223);
			}
			startEvent.EventData[0] = sPWorkflowActivationProperties.InitiationData;
			startEvent.EventData[2] = sPWorkflowActivationProperties.AssociationData;
		}
		Guid guid = ((parentWeb.Site.SiteSubscription != null) ? ((Guid)parentWeb.Site.SiteSubscription.Id) : Guid.Empty);
		ULS.SendTraceTag(6649540u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "New Workflow Site={0}, Web={1}, TemplateId={2}, AssociationId={3}, TenantId={4}", parentWeb.Site.ID, parentWeb.ID, association.BaseTemplate.Id, association.Id, guid);
		SQM.DpIncrementOne(SQMDP.DATAID_WFLOWINSTANCESSTARTED);
		if (association.IsDeclarative)
		{
			SQM.DpIncrementOne(SQMDP.DATAID_WFLOWINSTANCESSTARTEDDECLARATIVE);
		}
		using (SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("Start Workflow Workflow 2010", TaggingUtilities.ReserveTag(19994691u), TaggingUtilities.ReserveTag(19994692u), TaggingUtilities.ReserveTag(19994693u)))
		{
			try
			{
				if (!flag)
				{
					Collection<SPWorkflowEvent> collection = new Collection<SPWorkflowEvent>();
					startEvent.IsActivation = true;
					collection.Add(startEvent);
					SPWorkflowRunOptionsInternal sPWorkflowRunOptionsInternal = (SPWorkflowRunOptionsInternal)runOptions;
					sPWorkflowRunOptionsInternal |= SPWorkflowRunOptionsInternal.IsStarting;
					if (association.AllowAsyncManualStart)
					{
						sPWorkflowRunOptionsInternal |= SPWorkflowRunOptionsInternal.AllowThrottle;
					}
					RunWorkflowElev(sPWorkflow, collection, sPWorkflowRunOptionsInternal);
					sPReliabilityMonitor.Success();
				}
				else
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(22344961u), "bCreateOnlyIsTrue");
				}
			}
			catch (Exception ex2)
			{
				sPReliabilityMonitor.UnexpectedFailure(ex2);
				parentList?.ShowWorkflowStatusFieldElev(association);
				ULS.SendTraceTag(926049905u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Start Workflow: {0}", ex2.ToString());
				throw;
			}
		}
		return sPWorkflow;
	}

	private bool FUpdateAssociation(ref SPWorkflowAssociation wa)
	{
		if (!wa.StatusColumn && wa.BaseTemplate.NoTaskList && wa.BaseTemplate.NoHistoryList)
		{
			return false;
		}
		if (wa.TaskListId != Guid.Empty && wa.HistoryListId != Guid.Empty && !string.IsNullOrEmpty(wa.InternalNameStatusField))
		{
			return false;
		}
		bool flag = false;
		lock (LockObjects.ObjForString("SPWorkflowAssociation" + wa.Id.ToString()))
		{
			Guid id = wa.Id;
			bool flag2 = wa.BaseTemplate != null;
			object obj = (flag2 ? wa.BaseTemplate["ScopeID"] : null);
			Guid guid = (flag2 ? wa.BaseTemplate.Id : Guid.Empty);
			wa.ParentCollection.MakeDirty();
			wa = wa.ParentCollection[id];
			if (wa != null && flag2 && wa.BaseTemplate == null)
			{
				ULS.SendTraceTag(2238272u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "FUpdateAssociation clearing template cache for association: {0}, template: {1}, scope: {2}", id.ToString(), guid.ToString(), ((Guid)obj/*cast due to .constrained prefix*/).ToString());
				SetNoCodeCacheUpdated((Guid)obj, DateTime.MinValue, 0);
				wa.ParentCollection.MakeDirty();
				wa = wa.ParentCollection[id];
			}
			try
			{
				if (wa.TaskListId == Guid.Empty || wa.HistoryListId == Guid.Empty)
				{
					wa.ParentCollection.SetUtilityLists(wa, forceUtilityListCreation: true);
					flag = true;
				}
				if (wa.ParentList != null && string.IsNullOrEmpty(wa.InternalNameStatusField))
				{
					string text = StrStatusColumnForAssociation(wa);
					if (text == null)
					{
						text = wa.ParentList.CreateWorkflowStatusColumn(wa);
					}
					if (!string.IsNullOrEmpty(text))
					{
						wa.InternalNameStatusField = text;
						flag = true;
					}
				}
				if (flag)
				{
					wa.Update();
				}
			}
			catch (SPException ex)
			{
				ULS.SendTraceTag(2238273u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "FUpdateAssociation error: {0}", ex.ToString());
				wa.ParentCollection.MakeDirty();
				wa = wa.ParentCollection[id];
				flag = true;
			}
		}
		return flag;
	}

	internal static string StrStatusColumnForAssociation(SPWorkflowAssociation wa)
	{
		SPContentTypeId contentTypeId = wa.ContentTypeId;
		if (contentTypeId.Length == 0)
		{
			return null;
		}
		SPContentTypeCollection contentTypes = wa.ParentList.ContentTypes;
		foreach (SPContentType item in contentTypes)
		{
			if (!(item.Id != contentTypeId))
			{
				continue;
			}
			SPWorkflowAssociationCollection workflowAssociations = item.WorkflowAssociations;
			foreach (SPWorkflowAssociation item2 in workflowAssociations)
			{
				if (item2.Name == wa.Name && item2.BaseId == wa.BaseId)
				{
					return item2.InternalNameStatusField;
				}
			}
		}
		return null;
	}

	public void RemoveWorkflowFromListItem(SPWorkflow workflow)
	{
		if (workflow == null)
		{
			throw new ArgumentNullException();
		}
		SPListItem parentItem = workflow.ParentItem;
		SPList parentList = workflow.ParentList;
		SPWeb web = workflow.ParentWeb;
		SPRequest request = web.Request;
		if (request == null)
		{
			throw new ArgumentNullException();
		}
		if (parentList != null)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
		}
		request.RemoveWorkflow(web.Url, parentList?.InternalName, workflow.TaskListId, workflow.InstanceId);
		if (workflow.ParentWeb.Lists.GetListById(workflow.HistoryListId, bThrowException: false) != null)
		{
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				string description = SPUtility.FormatStringForTextField(SPResource.GetString("WFHistWorkflowDeletedDesc"), workflow.ParentAssociation.Name, web.CurrentUser.Name);
				workflow.CreateHistoryEvent(4, null, null, DateTime.UtcNow.Subtract(workflow.Created), "", description, "");
			});
		}
		parentItem?.DirtyWorkflowsCache();
	}

	internal SPWorkflow FetchRunningInstance(Guid instanceId)
	{
		return m_runningInstances[instanceId] as SPWorkflow;
	}

	private bool TrackCreatedInstance(SPWorkflow workflow)
	{
		if (workflow == null || !workflow.HasInstanceData)
		{
			throw new ArgumentNullException("workflow");
		}
		lock (SyncRoot)
		{
			if (!m_runningInstances.ContainsKey(workflow.InstanceId))
			{
				m_runningInstances.Add(workflow.InstanceId, workflow);
				return true;
			}
		}
		return false;
	}

	private void RemoveInstanceTracking(Guid instanceId)
	{
		lock (SyncRoot)
		{
			if (m_runningInstances.ContainsKey(instanceId))
			{
				m_runningInstances.Remove(instanceId);
			}
		}
	}

	internal byte[] LoadInstanceData(Guid instanceId, ref bool compressedData)
	{
		if (!m_disposed)
		{
			if (!(m_runningInstances[instanceId] is SPWorkflow sPWorkflow))
			{
				throw new ArgumentOutOfRangeException();
			}
			if (!sPWorkflow.HasInstanceData)
			{
				throw new ArgumentException();
			}
			using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.LoadInstanceData"))
			{
				if (sPWorkflow.InstanceData() != null)
				{
					compressedData = sPWorkflow.ParentAssociation.CompressInstanceData;
					ULS.SendTraceTag(1878161u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Loaded instance data for instance: {0}, data size: {1}, processing id: {2}", sPWorkflow.InstanceId, sPWorkflow.InstanceDataSize, sPWorkflow.ProcessingId);
					return sPWorkflow.InstanceData();
				}
			}
		}
		return null;
	}

	internal bool SaveInstanceData(Guid instanceId, Stream instanceStream, Stream activityDetailsStream, DateTime wakeupTime, bool workflowCompleted, bool workflowSuspended, bool workflowFaulting, bool workflowTerminated, bool workflowCanceled, bool unlockInstance)
	{
		if (!m_disposed)
		{
			if (instanceStream == null)
			{
				throw new ArgumentNullException();
			}
			SPWorkflow workflow = m_runningInstances[instanceId] as SPWorkflow;
			if (workflow == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			if (m_assumeStandAloneExe)
			{
				Thread.Sleep(21);
			}
			instanceStream.Position = 0L;
			byte[] array = new byte[instanceStream.Length];
			instanceStream.Read(array, 0, array.Length);
			workflow.SetInstanceData(array);
			activityDetailsStream.Position = 0L;
			byte[] array2 = new byte[activityDetailsStream.Length];
			activityDetailsStream.Read(array2, 0, array2.Length);
			SPList parentList = workflow.ParentList;
			SPWeb parentWeb = workflow.ParentWeb;
			SPSite site = parentWeb.Site;
			SPRequest request = parentWeb.Request;
			if (request == null)
			{
				throw new ArgumentNullException();
			}
			int[] array3 = workflow.IStatusData();
			bool[] array4 = workflow.IStatusUpdated();
			bool[] array5 = workflow.IStatusPersisted();
			int num = 0;
			if (wakeupTime.Millisecond > 500 && wakeupTime < DateTime.MaxValue.AddMilliseconds(-500.0))
			{
				wakeupTime = wakeupTime.AddMilliseconds(500.0);
			}
			if (parentList != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			}
			ULS.SendTraceTag(1878162u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Calling SaveInstanceData for workflow instance: {0}, instance data size: {1}, internal state: {2}, processing id: {3}", workflow.InstanceId, array.Length, workflow.InternalState, workflow.ProcessingId);
			SqlCommand sqlCommand = new SqlCommand("dbo.proc_UpdateListItemWorkflowInstanceData");
			try
			{
				sqlCommand.CommandType = CommandType.StoredProcedure;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@RETURN_VALUE", SqlDbType.Int);
				sqlParameter.Direction = ParameterDirection.ReturnValue;
				sqlCommand.Parameters.Add("@SiteId", SqlDbType.UniqueIdentifier).Value = site.ID;
				sqlCommand.Parameters.Add("@WebId", SqlDbType.UniqueIdentifier).Value = parentWeb.ID;
				if (parentList != null)
				{
					sqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = parentList.ID;
				}
				else
				{
					sqlCommand.Parameters.Add("@ListId", SqlDbType.UniqueIdentifier).Value = parentWeb.ID;
				}
				sqlCommand.Parameters.Add("@ItemId", SqlDbType.Int).Value = workflow.ItemId;
				sqlCommand.Parameters.Add("@WorkflowInstanceId", SqlDbType.UniqueIdentifier).Value = workflow.InstanceId;
				sqlCommand.Parameters.Add("@InstanceData", SqlDbType.VarBinary, -1).Value = array;
				sqlCommand.Parameters.Add("@InstanceDataSize", SqlDbType.Int).Value = array.Length;
				sqlCommand.Parameters.Add("@Modifications", SqlDbType.NVarChar, -1).Value = (workflow.Modifications.IsDirty ? workflow.Modifications.Xml : "");
				sqlCommand.Parameters.Add("@WakeupTime", SqlDbType.DateTime).Value = wakeupTime;
				sqlCommand.Parameters.Add("@InstanceDataVersionId", SqlDbType.Int).Value = 0;
				for (int i = 0; i < SPWorkflow.MaxIStatus; i++)
				{
					if (array3 != null && array3[i] >= 15 && (array4[i] || array5[i]))
					{
						array5[i] = true;
						sqlCommand.Parameters.Add("@Status" + (i + 1), SqlDbType.Int).Value = array3[i];
					}
					else
					{
						sqlCommand.Parameters.AddWithValue("@Status" + (i + 1), DBNull.Value);
					}
				}
				sqlCommand.Parameters.Add("@ActivityDetails", SqlDbType.VarBinary, -1).Value = array2;
				sqlCommand.Parameters.Add("@WorkflowCompleted", SqlDbType.Bit).Value = workflowCompleted;
				sqlCommand.Parameters.Add("@WorkflowSuspended", SqlDbType.Bit).Value = workflowSuspended;
				sqlCommand.Parameters.Add("@WorkflowFaulting", SqlDbType.Bit).Value = workflowFaulting;
				sqlCommand.Parameters.Add("@WorkflowTerminated", SqlDbType.Bit).Value = workflowTerminated;
				sqlCommand.Parameters.Add("@WorkflowCanceled", SqlDbType.Bit).Value = workflowCanceled;
				sqlCommand.Parameters.Add("@UnlockInstance", SqlDbType.Bit).Value = unlockInstance;
				sqlCommand.Parameters.Add("@ProcessingId", SqlDbType.UniqueIdentifier).Value = workflow.ProcessingId;
				SqlParameter sqlParameter2 = sqlCommand.Parameters.Add("@InternalState", SqlDbType.Int);
				sqlParameter2.Direction = ParameterDirection.Output;
				site.SqlSession.ExecuteNonQuery(sqlCommand);
				if (!DBNull.Value.Equals(sqlParameter2.Value))
				{
					num = (int)sqlParameter2.Value;
				}
				if (!DBNull.Value.Equals(sqlParameter.Value))
				{
					int num2 = (int)sqlParameter.Value;
					if (num2 != 0)
					{
						ULS.SendTraceTag(1878163u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Failed to persist workflow instance: {0} with error code: {1}, instance data size: {2}, internal state: {3}, processing id: {4}", workflow.InstanceId, num2, array.Length, workflow.InternalState, workflow.ProcessingId);
					}
					else
					{
						ULS.SendTraceTag(1878164u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Successfully persisted workflow instance: {0} with error code: {1}, instance data size: {2}, internal state: {3}, processing id: {4}", workflow.InstanceId, num2, array.Length, workflow.InternalState, workflow.ProcessingId);
					}
				}
			}
			catch (Exception ex)
			{
				workflow.LastRuntimeError = ex;
				ULS.SendTraceTag(926049906u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Workflow Save Instance: {0}", ex.ToString());
				throw;
			}
			finally
			{
				sqlCommand.Dispose();
			}
			if (num != 0)
			{
				workflow.SetInternalState((SPWorkflowState)num);
			}
			workflow.SetInstanceData(array);
			if ((workflowFaulting || workflowTerminated) && workflow.LastRuntimeError != null && workflow.ParentWeb.Lists.GetListById(workflow.HistoryListId, bThrowException: false) != null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					string description = SPUtility.FormatStringForTextField(SPResource.GetString("WFHistWorkflowErrorDesc"), workflow.ParentAssociation.Name);
					string empty = string.Empty;
					ULS.SendTraceTag(959996982u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", workflow.LastRuntimeError.ToString());
					workflow.CreateHistoryEvent(10, null, null, DateTime.UtcNow.Subtract(workflow.Created), "", description, empty);
				});
			}
			if (workflowTerminated)
			{
				workflow.PendingEvents.DeleteAllUnhandled();
			}
			WorkflowTelemetryEntry telemetryEntry = workflow.TelemetryEntry;
			if (telemetryEntry != null)
			{
				telemetryEntry.WorkflowCompletionCode = num;
				telemetryEntry.NextScheduledRun = wakeupTime;
			}
			return true;
		}
		throw new ArgumentNullException();
	}

	internal void UnlockInstance(Guid instanceId)
	{
		if (!(m_runningInstances[instanceId] is SPWorkflow workflow))
		{
			return;
		}
		try
		{
			UnlockInstance(workflow, eventDeliveryFailed: false);
		}
		finally
		{
			RemoveInstanceTracking(instanceId);
		}
	}

	private void UnlockInstance(SPWorkflow workflow, bool eventDeliveryFailed)
	{
		UnlockInstance(workflow, eventDeliveryFailed, -1);
	}

	private void UnlockInstance(SPWorkflow workflow, bool eventDeliveryFailed, int newStatus)
	{
		if (workflow == null || !workflow.IsLocked)
		{
			return;
		}
		if (workflow.ParentList != null)
		{
			SPSecurity.SetListInHttpContext(HttpContext.Current, workflow.ParentList.InternalName);
		}
		ULS.SendTraceTag(1878165u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "Calling UnlockInstance for workflow instance: {0}, processing id: {1}, eventDeliveryFailed: {2}, newstatus: {3}", workflow.InstanceId, workflow.ProcessingId, eventDeliveryFailed, newStatus);
		try
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_UpdateListItemWorkflowLock(workflow.ParentWeb.Site.ID, workflow.InstanceId, false, workflow.ProcessingId, eventDeliveryFailed, newStatus);
			workflow.ParentWeb.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		catch
		{
		}
		workflow.SetInternalState(workflow.InternalState & ~SPWorkflowState.Locked);
	}

	public static void CancelWorkflow(SPWorkflow workflow)
	{
		if (workflow == null)
		{
			throw new ArgumentNullException(SPResource.GetString("ArgumentNullExceptionMessage", "workflow"));
		}
		if (!workflow.Exists)
		{
			throw new ArgumentException(SPResource.GetString("ArgumentNullExceptionMessage", "workflow"));
		}
		using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.CancelWorkflow"))
		{
			SPList parentList = workflow.ParentList;
			SPWeb web = workflow.ParentWeb;
			SPRequest request = web.Request;
			if (parentList != null)
			{
				SPSecurity.SetListInHttpContext(HttpContext.Current, parentList.InternalName);
			}
			request.CancelWorkflow(web.Url, parentList?.InternalName, workflow.InstanceId);
			if (workflow.ParentWeb.Lists.GetListById(workflow.HistoryListId, bThrowException: false) != null)
			{
				SPSecurity.RunWithElevatedPrivileges(delegate
				{
					string description = string.Format(SPResource.GetString("WFHistWorkflowCancelledDesc"), workflow.ParentAssociation.Name, web.CurrentUser.Name);
					workflow.CreateHistoryEvent(3, null, null, DateTime.UtcNow.Subtract(workflow.Created), "", description, "");
				});
			}
			SPWorkflowEventManager.FireWorkflowCompletedEvent(workflow, SPWorkflowEventCompletionType.ExternallyTerminated, web.CurrentUser.ID, null);
		}
	}

	private static void DeleteWorkflow(SPWorkflow workflow)
	{
		using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.DeleteWorkflow"))
		{
			try
			{
				SPSqlCommand sPSqlCommand;
				using (sPSqlCommand = SPStoredProceduresContent.proc_DropWorkflow(workflow.InstanceId, workflow.SiteId, workflow.WebId, workflow.ListId, false))
				{
					if (!workflow.ParentWeb.Site.ContentDatabase.SupportsDeferDiskUsageUpdateInWorkflowCleanup && sPSqlCommand.Parameters.Contains("@DeferUpdateDiskUsed"))
					{
						sPSqlCommand.Parameters.RemoveAt("@DeferUpdateDiskUsed");
					}
					sPSqlCommand.CommandTimeout = 2000;
					workflow.ParentWeb.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
				}
			}
			catch
			{
			}
		}
	}

	internal static void EnableDeclarativeWorkflows(SPSite site, bool fEnable)
	{
		if (!fEnable)
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CancelDeclarativeWorkflows(site.ID);
			sPSqlCommand.CommandTimeout = 1000;
			site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		}
		using SPSqlCommand sPSqlCommand2 = SPStoredProceduresContent.proc_EnableDeclarativeWorkflowAssociations(site.ID, fEnable ? 1 : 0);
		site.SqlSession.ExecuteNonQuery(sPSqlCommand2);
	}

	internal bool WorkflowHasVisibleParentItem(SPWeb web, Guid InstanceId)
	{
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
		{
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_WorkflowHasVisibleParentItem(web.Site.ID, InstanceId);
			web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			return sPSqlCommand.ReturnValue != 0;
		}
	}

	internal static void LastUpdatedTimeForWorkflowTemplates(SPWeb web, out DateTime siteRootLastModified, out DateTime curWebLastModified, out int siteRootItemCount, out int curWebItemCount)
	{
		siteRootLastModified = DateTime.MinValue;
		curWebLastModified = DateTime.MinValue;
		siteRootItemCount = 0;
		curWebItemCount = 0;
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
		{
			SqlParameter SiteRootLastModified;
			SqlParameter CurWebLastModified;
			SqlParameter SiteRootItemCount;
			SqlParameter CurWebItemCount;
			using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetWFTemplatesLastModifiedForWeb(web.Site.ID, web.ID, out SiteRootLastModified, out CurWebLastModified, out SiteRootItemCount, out CurWebItemCount);
			web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
			if (!DBNull.Value.Equals(SiteRootLastModified.Value))
			{
				siteRootLastModified = (DateTime)SiteRootLastModified.Value;
			}
			if (!DBNull.Value.Equals(CurWebLastModified.Value))
			{
				curWebLastModified = (DateTime)CurWebLastModified.Value;
			}
			if (!DBNull.Value.Equals(SiteRootItemCount.Value))
			{
				siteRootItemCount = (int)SiteRootItemCount.Value;
			}
			if (!DBNull.Value.Equals(CurWebItemCount.Value))
			{
				curWebItemCount = (int)CurWebItemCount.Value;
			}
		}
	}

	internal void RunWorkflow(SPWorkflow originalWorkflow, SPWeb web, Guid workflowId, Collection<SPWorkflowEvent> events, SPWorkflowRunOptions runOptions)
	{
		if (web == null)
		{
			throw new ArgumentNullException();
		}
		SPWorkflow workflow = null;
		using (new SPSimpleUsageMonitoredScope("Workflow.WorkflowManager.RunWorkflow"))
		{
			web.ValidateFormDigest();
			try
			{
				SPSecurity.RunWithSystemSiteAndWeb(web, delegate(SPSite superUserSite, SPWeb superUserWeb)
				{
					workflow = new SPWorkflow(superUserWeb, workflowId, fetchInstanceData: true);
					RunWorkflowElev(workflow, events, (SPWorkflowRunOptionsInternal)runOptions);
				});
			}
			finally
			{
				if (originalWorkflow != null)
				{
					originalWorkflow.SetInternalState(workflow.InternalState);
					originalWorkflow.DirtyEventReceivers();
				}
			}
		}
	}

	internal void RunWorkflowElev(SPWorkflow workflow, Collection<SPWorkflowEvent> events, SPWorkflowRunOptionsInternal runOptions)
	{
		if (workflow == null)
		{
			throw new ArgumentNullException();
		}
		if (!SPWorkflowUtility.ValidateRunOptions((int)runOptions))
		{
			throw new ArgumentException();
		}
		if (IsLegacyWorkflowDisabled(workflow.ParentWeb.Site))
		{
			throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled"));
		}
		SPWorkflowAssociation parentAssociation = workflow.ParentAssociation;
		SPWorkflowHostService sPWorkflowHostService = null;
		SPWorkflowEngine sPWorkflowEngine = null;
		bool flag = SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.IsStarting);
		bool flag2 = false;
		bool flag3 = Thread.CurrentThread.GetApartmentState() == ApartmentState.MTA;
		bool flag4 = true;
		if (!flag3)
		{
			ULS.SendTraceTag(946758520u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Verbose, "RunWorkflow, cannot deliver events to STA thread");
		}
		bool flag5 = flag3 && parentAssociation.GloballyEnabled && !parentAssociation.MarkedForDelete && !parentAssociation.SiteOverQuota && !parentAssociation.SiteWriteLocked && !ShuttingDown && !SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.Asynchronous);
		if (flag && !flag5 && !SPWorkflowUtility.IsRunOption(runOptions, SPWorkflowRunOptionsInternal.AllowThrottle))
		{
			ULS.SendTraceTag(946758521u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, unable to synchronously deliver start event via a manual start workflow for association {0}, try again.", parentAssociation.Id);
			RemoveWorkflowFromListItem(workflow);
			if (parentAssociation.SiteOverQuota)
			{
				ULS.SendTraceTag(3540897u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, Unable to synchronously start workflow because the site is over quota.");
				workflow.ParentWeb.Request.ThrowError(-2130575282);
			}
			if (parentAssociation.SiteWriteLocked)
			{
				ULS.SendTraceTag(3540898u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, Unable to synchronously start workflow because the site is write locked.");
				workflow.ParentWeb.Request.ThrowError(-2130575258);
			}
			throw new OperationCanceledException(SPResource.GetString("StartWorkflowSyncDeliveryFailed"));
		}
		if (parentAssociation.IsDeclarative && !workflow.ParentWeb.Site.UserDefinedWorkflowsEnabled)
		{
			throw new ArgumentException(SPResource.GetString("StartWorkflowTemplateDisabled"));
		}
		if (!workflow.CanFetchInstanceData && flag5)
		{
			bool flag6 = events != null && events.Count == 1 && events[0].IsActivation;
			workflow = new SPWorkflow(workflow.ParentWeb, workflow.InstanceId, fetchInstanceData: true);
			if (flag6)
			{
				workflow.InitForNewWorkflow(parentAssociation);
			}
		}
		try
		{
			if (parentAssociation.IsDeclarative && parentAssociation.BaseTemplate == null)
			{
				if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
				{
					ULS.SendTraceTag(3540899u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, Failed to resume workflow instance {0} because the workflow definition was deleted.", workflow.InstanceId);
					UnlockInstance(workflow, eventDeliveryFailed: true, 3);
				}
				else
				{
					ULS.SendTraceTag(3540928u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow, Failed to start workflow instance {0} because the workflow definition was deleted.", workflow.InstanceId);
					UnlockInstance(workflow, eventDeliveryFailed: true, 1);
				}
				workflow.PendingEvents.DeleteAllUnhandled();
				throw new SPException(SPResource.GetString("WorkflowTemplateNotFound"));
			}
			if ((workflow.InternalState & SPWorkflowState.Completed) == SPWorkflowState.Completed || (workflow.InternalState & SPWorkflowState.Terminated) == SPWorkflowState.Terminated)
			{
				if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
				{
					ULS.SendTraceTag(1878166u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Unlocking instance: {0} with processing id: {1} because its internal state {2} is completed or terminated", workflow.InstanceId, workflow.ProcessingId, workflow.InternalState);
					UnlockInstance(workflow, eventDeliveryFailed: true);
				}
				workflow.PendingEvents.DeleteAllUnhandled();
				return;
			}
			flag5 &= workflow.HasInstanceData;
			if (events != null)
			{
				SPWorkflowRunOptionsInternal sPWorkflowRunOptionsInternal = runOptions;
				DateTime dateTime = DateTime.MinValue;
				if (flag5)
				{
					sPWorkflowRunOptionsInternal |= SPWorkflowRunOptionsInternal.ProcessNewEvents;
				}
				foreach (SPWorkflowEvent @event in events)
				{
					object[] array = null;
					if (@event.EventData != null)
					{
						array = new object[@event.EventData.Length];
						for (int i = 0; i < @event.EventData.Length; i++)
						{
							array[i] = null;
							if (@event.EventData[i] != null && !@event.EventData[i].GetType().IsSerializable)
							{
								array[i] = @event.EventData[i];
								@event.EventData[i] = null;
							}
						}
					}
					if (@event.WorkItem == null)
					{
						if (dateTime == DateTime.MinValue)
						{
							TimeSpan value = new TimeSpan(0, 0, 5);
							dateTime = workflow.ParentWeb.ServerNow.Subtract(value);
						}
						@event.WorkItem = workflow.PendingEvents.Enqueue(@event, dateTime, sPWorkflowRunOptionsInternal);
						ULS.SendTraceTag(1878167u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "In RunWorkflowElev(), Enqueued pending event of type {0}, work item id {1}, for instance: {2}", @event.EventType, @event.WorkItem.Id, workflow.InstanceId);
					}
					if (array == null)
					{
						continue;
					}
					for (int j = 0; j < @event.EventData.Length; j++)
					{
						if (array[j] != null)
						{
							@event.EventData[j] = array[j];
						}
					}
				}
			}
			if (flag5 && TrackCreatedInstance(workflow))
			{
				sPWorkflowEngine = GetEngine(parentAssociation);
				sPWorkflowHostService = GetService(parentAssociation, sPWorkflowEngine);
				try
				{
					bool flag7 = false;
					workflow.PendingEvents.BeginProcessing();
					ULS.SendTraceTag(1878168u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "In RunWorkflowElev(), begin processing events for instance: {0}", workflow.InstanceId);
					if (events == null)
					{
						events = new Collection<SPWorkflowEvent>();
					}
					if (workflow.PendingEvents.Count != events.Count)
					{
						events.Clear();
						foreach (SPWorkflowEvent pendingEvent in workflow.PendingEvents)
						{
							events.Add(pendingEvent);
						}
					}
					if (events.Count > 0)
					{
						TimeSpan workflowTimeoutMinutes = workflow.ParentWeb.Site.WebApplication.Farm.Services.GetValue<SPWebService>().WorkflowTimeoutMinutes;
						using (new WorflowTelemetryMonitoredScope(workflow))
						{
							flag7 = sPWorkflowEngine.RunWorkflow(sPWorkflowHostService, workflow, events, workflowTimeoutMinutes);
							SPReliabilityMonitorBase.WriteUsageTag(19994694u, "RunWorkflow Workflow 2010");
						}
					}
					if (flag7)
					{
						return;
					}
					SQM.DpIncrementOne(flag ? SQMDP.DATAID_WFLOWTHROTTLEDONSTART : SQMDP.DATAID_WFLOWTHROTTLEDONLOAD);
					try
					{
						if (workflow.ParentList != null)
						{
							ULS.SendTraceTag(959657586u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow: No pending events - possibly targeted for async delivery: List:{0} Item:{1} InstanceId:{2}", workflow.ParentList.RootFolderUrl, workflow.ItemId, workflow.InstanceId.ToString("B"));
						}
						else
						{
							ULS.SendTraceTag(1919839347u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow: No pending events - possibly targeted for async delivery: InstanceId:{0}", workflow.InstanceId.ToString("B"));
						}
					}
					catch
					{
					}
					if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
					{
						UnlockInstance(workflow, eventDeliveryFailed: false, workflow.GetIStatus(0));
					}
					return;
				}
				catch (Exception ex)
				{
					Exception ex2 = (workflow.LastRuntimeError = ex);
					ULS.SendTraceTag(926049907u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "RunWorkflow: {0}", ex2.ToString());
					flag4 = false;
					flag2 = flag && (workflow.InternalState & SPWorkflowState.NotStarted) != 0;
					throw;
				}
				finally
				{
					UnlockInstance(workflow.InstanceId);
					workflow.PendingEvents.EndProcessing();
					if (flag2)
					{
						CancelWorkflow(workflow);
					}
				}
			}
			SQM.DpIncrementOne(flag ? SQMDP.DATAID_WFLOWTHROTTLEDONSTART : SQMDP.DATAID_WFLOWTHROTTLEDONLOAD);
			SPWorkflowPostponedEventType postponedEvent = (((workflow.InternalState & SPWorkflowState.NotStarted) == SPWorkflowState.NotStarted) ? SPWorkflowPostponedEventType.Start : SPWorkflowPostponedEventType.Load);
			SPWorkflowEventManager.FireWorkflowPostponedEvent(workflow, postponedEvent);
			if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
			{
				UnlockInstance(workflow, eventDeliveryFailed: false, workflow.GetIStatus(0));
			}
			workflow.PendingEvents.EndProcessing();
		}
		catch (Exception ex4)
		{
			Exception ex5 = (workflow.LastRuntimeError = ex4);
			ULS.SendTraceTag(3213394u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "RunWorkflow Exception: {0}", ex5.ToString());
			if (workflow.ParentWeb.Lists.GetListById(workflow.HistoryListId, bThrowException: false) != null)
			{
				string name = ((workflow.GetIStatus(0) == 0) ? "WFHistWorkflowFailedOnStartDesc" : "WFHistWorkflowFailedToRunDesc");
				string description = SPUtility.FormatStringForTextField(SPResource.GetString(name), parentAssociation.Name);
				string empty = string.Empty;
				ULS.SendTraceTag(959996984u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "{0}", ex5.ToString());
				workflow.CreateHistoryEvent(10, null, null, TimeSpan.MinValue, "", description, empty);
			}
			if (workflow.HasInstanceData && workflow.ProcessingId != Guid.Empty)
			{
				UnlockInstance(workflow, eventDeliveryFailed: false);
			}
			workflow.PendingEvents.EndProcessing();
			if (flag4)
			{
				throw;
			}
		}
	}

	public void ModifyWorkflow(SPWorkflow workflow, SPWorkflowModification modification, string contextData)
	{
		if (workflow == null || modification == null)
		{
			throw new ArgumentNullException();
		}
		SPSecurableObject sPSecurableObject = workflow.ParentList;
		if (sPSecurableObject == null)
		{
			sPSecurableObject = workflow.ParentWeb;
		}
		if (!sPSecurableObject.DoesUserHavePermissions(SPBasePermissions.EditListItems) || (workflow.Author != workflow.ParentWeb.CurrentUser.ID && !sPSecurableObject.DoesUserHavePermissions(SPBasePermissions.ManageLists)))
		{
			throw new UnauthorizedAccessException();
		}
		if ((workflow.InternalState & SPWorkflowState.Completed) == SPWorkflowState.Completed || (workflow.InternalState & SPWorkflowState.Terminated) == SPWorkflowState.Terminated || (workflow.InternalState & SPWorkflowState.Cancelled) == SPWorkflowState.Cancelled)
		{
			throw new ArgumentException(SPResource.GetString("ModifyWorkflowBadState"));
		}
		if (workflow.Modifications[modification.Id] == null)
		{
			throw new ArgumentNullException();
		}
		Collection<SPWorkflowEvent> collection = new Collection<SPWorkflowEvent>();
		SPWorkflowEvent sPWorkflowEvent = new SPWorkflowEvent();
		sPWorkflowEvent.IsActivation = false;
		sPWorkflowEvent.RunAsUserId = workflow.ParentWeb.CurrentUser.ID;
		sPWorkflowEvent.EventType = typeof(IWorkflowModificationService).GUID;
		sPWorkflowEvent.EventName = "OnWorkflowModified";
		sPWorkflowEvent.EventData = new object[3]
		{
			modification.Id,
			workflow.ParentWeb.CurrentUser.LoginName,
			contextData
		};
		collection.Add(sPWorkflowEvent);
		RunWorkflow(workflow, workflow.ParentWeb, workflow.InstanceId, collection, SPWorkflowRunOptions.Synchronous);
	}

	public SPWorkflowCollection GetItemWorkflows(SPListItem item)
	{
		return GetItemWorkflows(item, null);
	}

	public SPWorkflowCollection GetItemWorkflows(SPListItem item, SPWorkflowFilter filter)
	{
		SPWorkflowState sPWorkflowState = SPWorkflowState.All;
		SPWorkflowState sPWorkflowState2 = SPWorkflowState.None;
		if (filter != null)
		{
			sPWorkflowState &= filter.InclusiveFilterStates;
			sPWorkflowState2 |= filter.ExclusiveFilterStates;
		}
		return new SPWorkflowCollection(item, sPWorkflowState, sPWorkflowState2);
	}

	public int CountWorkflows(SPWorkflowTemplate template, SPSite site)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CountWorkflows(null, site.ID, template.Id);
		using SqlDataReader sqlDataReader = site.SqlSession.ExecuteReader(sPSqlCommand);
		if (!sqlDataReader.Read())
		{
			return 0;
		}
		return sqlDataReader.GetInt32(0);
	}

	public int CountWorkflows(SPWorkflowAssociation association)
	{
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_CountWorkflows(association.Id, association.ParentSite.ID, association.BaseId);
		using SqlDataReader sqlDataReader = association.ParentSite.SqlSession.ExecuteReader(sPSqlCommand);
		if (!sqlDataReader.Read())
		{
			return 0;
		}
		return sqlDataReader.GetInt32(0);
	}

	public Dictionary<Guid, int> CountWorkflows(SPList list)
	{
		return CountWorkflows(list.ParentWeb, list.ID, DBNull.Value);
	}

	public Dictionary<Guid, int> CountWorkflows(SPContentType ct)
	{
		return CountWorkflows(ct.ParentWeb, DBNull.Value, ct.Id.ToByteArray());
	}

	public Dictionary<Guid, int> CountWorkflows(SPWeb web)
	{
		return CountWorkflows(web, web.ID, DBNull.Value);
	}

	private Dictionary<Guid, int> CountWorkflows(SPWeb web, object listId, object ctId)
	{
		using (new SPSecurityOnOperationScope(SPSecurity.SPOperationCode.ReadOnlyOpenPermissionCheck, web))
		{
			using SPSqlCommand sPSqlCommand = new SPSqlCommand();
			sPSqlCommand.SetStoredProcedure("proc_CountWorkflowsBatch");
			sPSqlCommand.Parameters.AddWithValue("@SiteId", web.Site.ID);
			sPSqlCommand.Parameters.AddWithValue("@WebId", web.ID);
			sPSqlCommand.Parameters.AddWithValue("@ListId", listId);
			sPSqlCommand.Parameters.AddWithValue("@ContentTypeId", ctId);
			sPSqlCommand.Parameters.AddWithValue("@InternalState", SPWorkflowState.Running);
			using SqlDataReader sqlDataReader = web.Site.SqlSession.ExecuteReader(sPSqlCommand);
			Dictionary<Guid, int> dictionary = new Dictionary<Guid, int>();
			while (sqlDataReader.Read())
			{
				dictionary[(Guid)sqlDataReader[0]] = (int)sqlDataReader[1];
			}
			return dictionary;
		}
	}

	public SPWorkflowCollection GetItemActiveWorkflows(SPListItem item)
	{
		return new SPWorkflowCollection(item, SPWorkflowState.Running, SPWorkflowState.None);
	}

	public SPWorkflowTaskCollection GetItemTasks(SPListItem item)
	{
		return GetItemTasks(item, null);
	}

	public SPWorkflowTaskCollection GetItemTasks(SPListItem item, SPWorkflowFilter filter)
	{
		return new SPWorkflowTaskCollection(item, filter);
	}

	public SPWorkflowTaskCollection GetWorkflowTasks(SPListItem item, Guid workflowInstanceId)
	{
		return GetWorkflowTasks(item, workflowInstanceId, null);
	}

	public SPWorkflowTaskCollection GetWorkflowTasks(SPListItem item, Guid workflowInstanceId, SPWorkflowFilter filter)
	{
		if (item == null)
		{
			throw new ArgumentNullException();
		}
		SPWorkflow workflow = new SPWorkflow(item.ParentList.ParentWeb, workflowInstanceId);
		return GetWorkflowTasks(item, workflow, filter);
	}

	public SPWorkflowTaskCollection GetWorkflowTasks(SPListItem item, SPWorkflow workflow)
	{
		return GetWorkflowTasks(item, workflow, null);
	}

	public SPWorkflowTaskCollection GetWorkflowTasks(SPListItem item, SPWorkflow workflow, SPWorkflowFilter filter)
	{
		return new SPWorkflowTaskCollection(workflow, filter);
	}

	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.PerSpec)]
	public int GetWorkflowAvailableRunCount(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (SPWebService.ContentService.WorkflowEventDeliveryThrottle == 0)
		{
			return int.MaxValue;
		}
		if (SPWebService.ContentService.WorkflowEventDeliveryThrottle < 0)
		{
			return 0;
		}
		using SPSqlCommand sPSqlCommand = SPStoredProceduresContent.proc_GetRunningWorkBatchCount(null, SPWorkflowGUIDs.WorkItemHostType);
		web.Site.SqlSession.ExecuteNonQuery(sPSqlCommand);
		return Math.Max(SPWebService.ContentService.WorkflowEventDeliveryThrottle - sPSqlCommand.ReturnValue, 0);
	}

	private object LoadPluggableClass(string classname, string assembly, object[] parameters)
	{
		object obj = null;
		try
		{
			using (SecurityContext.RevertToSelf())
			{
				Assembly assembly2 = ((assembly != null) ? Assembly.Load(assembly) : typeof(SPWorkflowManager).Assembly);
				return assembly2.CreateInstance(classname, ignoreCase: false, BindingFlags.Default, null, parameters, CultureInfo.CurrentCulture, null);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(926049909u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Unexpected, "Load Workflow Class: {0}", ex.ToString());
			throw;
		}
	}

	private SPWorkflowHostService GetService(SPWorkflowAssociation association, SPWorkflowEngine engine)
	{
		string hostServiceClass = association.TemplateIdSet.HostServiceClass;
		string hostServiceAssm = association.TemplateIdSet.HostServiceAssm;
		SPSite parentSite = association.ParentSite;
		SPWeb parentWeb = association.ParentWeb;
		SPWorkflowHostService sPWorkflowHostService = null;
		lock (SyncRoot)
		{
			sPWorkflowHostService = GetReentrantObject(Guid.Empty, hostServiceClass + hostServiceAssm) as SPWorkflowHostService;
			if (sPWorkflowHostService == null)
			{
				sPWorkflowHostService = GetReentrantObject(parentWeb.ID, hostServiceClass + hostServiceAssm) as SPWorkflowHostService;
			}
			if (sPWorkflowHostService == null)
			{
				sPWorkflowHostService = GetReentrantObject(parentSite.ID, hostServiceClass + hostServiceAssm) as SPWorkflowHostService;
			}
			if (sPWorkflowHostService == null)
			{
				sPWorkflowHostService = LoadPluggableClass(hostServiceClass, hostServiceAssm, new object[4] { parentSite, parentWeb, this, engine }) as SPWorkflowHostService;
				Guid guid = parentWeb?.ID ?? parentSite.ID;
				if (sPWorkflowHostService != null && sPWorkflowHostService.IsReentrant)
				{
					guid = (sPWorkflowHostService.IsGlobal ? Guid.Empty : guid);
					if (!(GetReentrantObject(guid, hostServiceClass + hostServiceAssm) is SPWorkflowHostService sPWorkflowHostService2))
					{
						AddReentrantObject(guid, hostServiceClass + hostServiceAssm, sPWorkflowHostService);
					}
					else
					{
						sPWorkflowHostService = sPWorkflowHostService2;
					}
				}
			}
		}
		if (sPWorkflowHostService == null && !string.IsNullOrEmpty(hostServiceClass))
		{
			throw new NotSupportedException();
		}
		return sPWorkflowHostService;
	}

	private SPWorkflowEngine GetEngine(SPWorkflowAssociation association)
	{
		string engineClass = association.TemplateIdSet.EngineClass;
		string engineAssm = association.TemplateIdSet.EngineAssm;
		SPSite parentSite = association.ParentSite;
		SPWorkflowEngine sPWorkflowEngine = GetReentrantObject(Guid.Empty, engineClass + engineAssm) as SPWorkflowEngine;
		if (sPWorkflowEngine == null)
		{
			sPWorkflowEngine = GetReentrantObject(parentSite.ID, engineClass + engineAssm) as SPWorkflowEngine;
		}
		if (sPWorkflowEngine == null)
		{
			sPWorkflowEngine = LoadPluggableClass(engineClass, engineAssm, null) as SPWorkflowEngine;
			if (sPWorkflowEngine != null && sPWorkflowEngine.IsReentrant)
			{
				lock (SyncRoot)
				{
					Guid scopeId = (sPWorkflowEngine.IsGlobal ? Guid.Empty : parentSite.ID);
					if (!(GetReentrantObject(scopeId, engineClass + engineAssm) is SPWorkflowEngine sPWorkflowEngine2))
					{
						AddReentrantObject(scopeId, engineClass + engineAssm, sPWorkflowEngine);
					}
					else
					{
						sPWorkflowEngine = sPWorkflowEngine2;
					}
				}
			}
		}
		if (sPWorkflowEngine == null)
		{
			throw new NotSupportedException();
		}
		return sPWorkflowEngine;
	}

	private void AddReentrantObject(Guid scopeId, string objId, object obj)
	{
		if (obj == null || m_disposed)
		{
			return;
		}
		SPWorkflowReentrantObjects sPWorkflowReentrantObjects = null;
		if (m_scopedReentrantComponents == null)
		{
			lock (SyncRoot)
			{
				if (m_scopedReentrantComponents == null)
				{
					m_scopedReentrantComponents = new HybridDictionary();
				}
			}
		}
		lock (m_scopedReentrantComponents.SyncRoot)
		{
			sPWorkflowReentrantObjects = m_scopedReentrantComponents[scopeId] as SPWorkflowReentrantObjects;
			if (sPWorkflowReentrantObjects == null)
			{
				sPWorkflowReentrantObjects = new SPWorkflowReentrantObjects();
				m_scopedReentrantComponents.Add(scopeId, sPWorkflowReentrantObjects);
			}
			sPWorkflowReentrantObjects.AddReentrantObject(objId, obj);
		}
	}

	private object GetReentrantObject(Guid scopeId, string objId)
	{
		object result = null;
		if (m_scopedReentrantComponents != null)
		{
			lock (m_scopedReentrantComponents.SyncRoot)
			{
				SPWorkflowReentrantObjects sPWorkflowReentrantObjects = (SPWorkflowReentrantObjects)m_scopedReentrantComponents[scopeId];
				if (sPWorkflowReentrantObjects != null)
				{
					result = sPWorkflowReentrantObjects.GetReentrantObject(objId);
				}
			}
		}
		return result;
	}

	internal static void CheckTrackHttpContextWorkflow(SPWorkflowInstance workflowInstance)
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return;
		}
		lock (SPGlobal.WorkflowManager.SyncRoot)
		{
			ArrayList arrayList = current.Items["Microsoft.SharePoint.Workflow.Workflows"] as ArrayList;
			if (arrayList == null && !current.Items.Contains("Microsoft.SharePoint.Workflow.Dehydrating"))
			{
				arrayList = new ArrayList(1);
				current.Items.Add("Microsoft.SharePoint.Workflow.Workflows", arrayList);
			}
			arrayList?.Add(workflowInstance);
		}
	}

	internal static void CheckReleaseHttpContextWorkflow(SPWorkflowInstance workflowInstance)
	{
		HttpContext current = HttpContext.Current;
		if (current == null)
		{
			return;
		}
		lock (SPGlobal.WorkflowManager.SyncRoot)
		{
			if (current.Items.Contains("Microsoft.SharePoint.Workflow.Dehydrating") && current.Items["Microsoft.SharePoint.Workflow.Workflows"] is ArrayList arrayList)
			{
				arrayList.Remove(workflowInstance);
			}
		}
	}

	internal void ForceDehydrateHttpContextWorkflows(HttpContext context)
	{
		if (context == null)
		{
			return;
		}
		ArrayList arrayList = null;
		lock (SyncRoot)
		{
			arrayList = context.Items["Microsoft.SharePoint.Workflow.Workflows"] as ArrayList;
			context.Items["Microsoft.SharePoint.Workflow.Workflows"] = null;
			context.Items.Add("Microsoft.SharePoint.Workflow.Dehydrating", true);
		}
		if (arrayList == null || arrayList.Count <= 0)
		{
			return;
		}
		int num = 0;
		WaitHandle[] array = new WaitHandle[arrayList.Count];
		foreach (SPWorkflowInstance item in arrayList)
		{
			try
			{
				array[num++] = item.Dehydrate();
			}
			catch
			{
			}
		}
		TimeSpan timeout = new TimeSpan(0, 5, 0);
		WaitHandle.WaitAll(array, timeout, exitContext: false);
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	[SubsetCallableExcludeMember(SubsetCallableExcludeMemberType.ProtectedMethod)]
	protected virtual void Dispose(bool disposing)
	{
		if (HttpContext.Current == null && !m_isIIS && !m_isSPTimer)
		{
			DoDispose(disposing);
		}
	}

	private void DoDispose(bool disposing)
	{
		if (m_disposed)
		{
			return;
		}
		TimeSpan timeSpan = new TimeSpan(0, 2, 0);
		SPEventManager.WaitForPostEvents(timeSpan);
		m_shuttingDown = true;
		if (this.OnStop != null)
		{
			this.OnStop(timeSpan);
			SPEventManager.WaitForPostEvents(timeSpan);
		}
		bool flag = false;
		lock (SyncRoot)
		{
			if (!m_disposed)
			{
				flag = !m_disposed;
				m_disposed = true;
				SPGlobal.WorkflowManager = null;
			}
		}
		if (!flag)
		{
			return;
		}
		if (m_scopedReentrantComponents != null)
		{
			lock (m_scopedReentrantComponents.SyncRoot)
			{
				foreach (DictionaryEntry scopedReentrantComponent in m_scopedReentrantComponents)
				{
					if (scopedReentrantComponent.Value is IDisposable disposable)
					{
						try
						{
							disposable.Dispose();
						}
						catch
						{
						}
					}
				}
			}
			m_scopedReentrantComponents = null;
		}
		lock (_wfConfigTempMap)
		{
			string[] values = _wfConfigTempMap.Values;
			foreach (string path in values)
			{
				File.Delete(path);
			}
			_wfConfigTempMap.Clear();
		}
		if (disposing)
		{
			GC.SuppressFinalize(this);
		}
	}

	[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
	public void Dispose()
	{
		Dispose(disposing: true);
	}

	internal static void AddAutoStartToList(SPList list, bool bCreate, bool bChange)
	{
		SPSite superUserSite = null;
		SPWeb superUserWeb = null;
		SPList superUserList = null;
		try
		{
			SPUtility.ValidateFormDigest();
			Guid webId = list.ParentWeb.ID;
			Guid siteId = list.ParentWeb.Site.ID;
			SPSecurity.RunWithElevatedPrivileges(delegate
			{
				superUserSite = new SPSite(siteId, list.ParentWeb.Site.Zone);
				superUserWeb = superUserSite.OpenWeb(webId);
				superUserList = superUserWeb.Lists[list.ID];
				if (bCreate)
				{
					CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemAdded, null, string.Empty);
					if (superUserList.BaseType == SPBaseType.DocumentLibrary)
					{
						CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemCheckedIn, null, string.Empty);
					}
				}
				if (bChange || bCreate)
				{
					CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemUpdated, null, string.Empty);
				}
				if (bChange && !bCreate && superUserList.BaseType == SPBaseType.DocumentLibrary)
				{
					CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemFileMoved, null, string.Empty);
					CreateListSubscription(superUserList, typeof(SPWorkflowAutostartEventReceiver), SPEventReceiverType.ItemCheckedIn, null, string.Empty);
				}
			});
		}
		finally
		{
			if (superUserWeb != null)
			{
				superUserWeb.Dispose();
			}
			if (superUserSite != null)
			{
				superUserSite.Dispose();
			}
		}
	}

	internal static void CreateListSubscription(SPList listElev, Type handlerClass, SPEventReceiverType rt, string filter, string strData)
	{
		int num = 0;
		foreach (SPEventReceiverDefinition eventReceiver in listElev.EventReceivers)
		{
			if (rt == eventReceiver.Type && eventReceiver.Class == handlerClass.FullName)
			{
				num = ((num < eventReceiver.SequenceNumber) ? eventReceiver.SequenceNumber : num);
				if (eventReceiver.Data == strData)
				{
					return;
				}
			}
		}
		SPEventReceiverDefinition sPEventReceiverDefinition2 = null;
		sPEventReceiverDefinition2 = listElev.EventReceivers.Add();
		sPEventReceiverDefinition2.SequenceNumber = num + 1;
		sPEventReceiverDefinition2.Type = rt;
		sPEventReceiverDefinition2.Assembly = handlerClass.Assembly.FullName.ToString();
		sPEventReceiverDefinition2.Class = handlerClass.FullName;
		sPEventReceiverDefinition2.Data = strData;
		sPEventReceiverDefinition2.Filter = filter;
		sPEventReceiverDefinition2.Update();
		listElev.Lists.SetListsStateAsDirty();
	}

	private static string GetTempConfigFile(SPSite site)
	{
		if (site.WebApplication == null || site.WebApplication.WorkflowConfigurationSettings == null)
		{
			ULS.SendTraceTag(1718773561u, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Workflow could not be run because SPWebApplication.UpdateWorkflowConfigurationSettings was not previously called, and the Web Application service has been disabled on this server.  Call UpdateWorkflowConfigurationSettings or turn on the Web Application service for this server.");
			return null;
		}
		string retval;
		lock (_wfConfigTempMap)
		{
			if (_wfConfigTempMap.TryGetValue(site.ID, out retval))
			{
				return retval;
			}
		}
		retval = string.Format(CultureInfo.InvariantCulture, "{0:B}-{1}-{2:B}.config", new object[3]
		{
			site.ID,
			site.Zone,
			Guid.NewGuid()
		});
		string text = Path.GetTempPath() + "\\" + retval;
		using (FileStream fileStream = new FileStream(text, FileMode.OpenOrCreate, FileAccess.Write, FileShare.Read))
		{
			using StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8);
			streamWriter.Write(site.WebApplication.WorkflowConfigurationSettings);
			streamWriter.Flush();
			fileStream.SetLength(fileStream.Position);
		}
		lock (_wfConfigTempMap)
		{
			_wfConfigTempMap[site.ID] = text;
			return text;
		}
	}

	private static bool IsConfigForSite(SPSite site)
	{
		if (site == null)
		{
			return false;
		}
		if (site.WebApplication != null)
		{
			SPIisSettings sPIisSettings = site.WebApplication.IisSettings[SPUrlZone.Default];
			if (sPIisSettings != null)
			{
				return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile == sPIisSettings.Path.ToString() + SPWebApplication.WEB_CONFIG_NAME;
			}
		}
		return false;
	}

	internal static string GetWorkflowConfigurationFile(SPSite site, bool allowCreate)
	{
		if (IsConfigForSite(site))
		{
			return AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
		}
		string text = SPAssemblyLoader.FindConfigPath(site);
		if (!string.IsNullOrEmpty(text) && File.Exists(text))
		{
			return text;
		}
		if (!allowCreate)
		{
			return null;
		}
		return GetTempConfigFile(site);
	}

	internal static ConfigurationSection GetWorkflowConfurationSection(SPSite site, string section)
	{
		if (IsConfigForSite(site))
		{
			return ConfigurationManager.GetSection(section) as ConfigurationSection;
		}
		string workflowConfigurationFile = GetWorkflowConfigurationFile(site, allowCreate: true);
		if (string.IsNullOrEmpty(workflowConfigurationFile))
		{
			return null;
		}
		ExeConfigurationFileMap exeConfigurationFileMap = new ExeConfigurationFileMap();
		exeConfigurationFileMap.ExeConfigFilename = workflowConfigurationFile;
		Configuration configuration = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);
		return configuration.GetSection(section);
	}

	internal static List<AuthorizedType> GetAuthorizedTypesNoSite(string section)
	{
		List<AuthorizedType> result = null;
		if (ConfigurationManager.GetSection(section) is IDictionary dictionary)
		{
			result = dictionary["v4.0"] as List<AuthorizedType>;
		}
		return result;
	}

	internal static List<AuthorizedType> GetAuthorizedTypes(SPSite site, string section)
	{
		if (IsConfigForSite(site))
		{
			return GetAuthorizedTypesNoSite(section);
		}
		string workflowConfigurationFile = GetWorkflowConfigurationFile(site, allowCreate: true);
		if (workflowConfigurationFile == null)
		{
			return null;
		}
		XmlDocument xmlDocument = new XmlDocument();
		List<AuthorizedType> list = new List<AuthorizedType>();
		if (string.IsNullOrEmpty(workflowConfigurationFile))
		{
			return list;
		}
		using (XmlTextReader xmlTextReader = new XmlTextReader(workflowConfigurationFile))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlDocument.Load(xmlTextReader);
		}
		XmlNode xmlNode = xmlDocument.SelectSingleNode("configuration/" + section + "/targetFx[@version='v4.0']");
		XmlAttributeOverrides xmlAttributeOverrides = new XmlAttributeOverrides();
		XmlAttributes xmlAttributes = new XmlAttributes();
		xmlAttributes.XmlRoot = new XmlRootAttribute("authorizedType");
		xmlAttributeOverrides.Add(typeof(AuthorizedType), xmlAttributes);
		if (xmlNode != null)
		{
			XmlSerializer xmlSerializer = new XmlSerializer(typeof(AuthorizedType), xmlAttributeOverrides);
			foreach (XmlNode childNode in xmlNode.ChildNodes)
			{
				if (xmlSerializer.Deserialize(new XmlNodeReader(childNode)) is AuthorizedType item)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}
}
