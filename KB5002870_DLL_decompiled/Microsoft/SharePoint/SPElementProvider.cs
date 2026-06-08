using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Xml;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint;

internal class SPElementProvider
{
	private Hashtable m_CustomMenuItemTable = new Hashtable();

	private List<Guid> m_ListsInCustomMenuItemTable = new List<Guid>();

	private List<SPControlElement> m_lstctlelemAll;

	private List<SPCustomActionElement> m_lstcaelemAllECBItems;

	private List<Guid> m_listOfListScopedECBItemsFound;

	private List<SPFeatureDefinition> m_listOfAllCustomActions;

	private List<SPFeatureDefinition> m_listOfAllHideCustomActions;

	internal static SPElementProvider GetAvailableProvider()
	{
		SPRequestContext current = SPRequestContext.Current;
		if (current != null)
		{
			return current.ElementProvider;
		}
		return new SPElementProvider();
	}

	internal static SPListTemplateElement GetFeatureListTemplateElement(Guid featidHostingFeature, SPFeatureDefinition featdef, string sTemplateType, CultureInfo ciElement)
	{
		if (featdef == null)
		{
			throw new ArgumentException(SPResource.GetString("ListTemplateFeatureNotInstalled", featidHostingFeature, sTemplateType));
		}
		SPElementDefinitionCollection elementDefinitions = featdef.GetElementDefinitions(ciElement);
		foreach (SPElementDefinition item in (IEnumerable)elementDefinitions)
		{
			if (item is SPListTemplateElement sPListTemplateElement && sPListTemplateElement.Type == sTemplateType)
			{
				return sPListTemplateElement;
			}
		}
		return null;
	}

	internal List<SPCustomActionElement> GetCustomMenuItemActions(SPWeb web, SPList list, string location)
	{
		List<SPCustomActionElement> list2 = (List<SPCustomActionElement>)m_CustomMenuItemTable[location];
		if (list2 == null)
		{
			list2 = QueryForCustomActions(web, list, null, location, null);
			m_CustomMenuItemTable[location] = list2;
			if (list != null && list.HasListScopedUserCustomActions)
			{
				m_ListsInCustomMenuItemTable.Add(list.ID);
			}
		}
		else if (list != null && list.HasListScopedUserCustomActions && !m_ListsInCustomMenuItemTable.Contains(list.ID))
		{
			List<SPCustomActionElement> list3 = QueryForCustomActions(web, list, "List", location, null);
			if (list3 != null && list3.Count != 0)
			{
				foreach (SPCustomActionElement item in list3)
				{
					list2.Add(item);
				}
			}
			m_ListsInCustomMenuItemTable.Add(list.ID);
		}
		return list2;
	}

	internal List<SPCustomViewElement> QueryForCalendarViews(SPWeb web, string sListType, string sListViewType)
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, web.Features, typeof(SPCustomViewElement), ref lstfeatdefs);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("ListType", sListType);
		dictionary.Add("ListViewType", sListViewType);
		return QueryForSortedElements<SPCustomViewElement>(dictionary, lstfeatdefs, null, web.LanguageCulture, web.UIVersion);
	}

	internal List<SPUserMigratorElement> QueryForUserMigrators()
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPFeature.AddFeatureIdsToList(null, SPUtility.ContextCompatibilityLevel, SPWebService.ContentService.Features, typeof(SPUserMigratorElement), ref lstfeatdefs);
		return QueryForElements<SPUserMigratorElement>(null, lstfeatdefs, null, CultureInfo.InvariantCulture, -1);
	}

	internal List<SPGroupMigratorElement> QueryForGroupMigrators()
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPFeature.AddFeatureIdsToList(null, SPUtility.ContextCompatibilityLevel, SPWebService.ContentService.Features, typeof(SPGroupMigratorElement), ref lstfeatdefs);
		return QueryForElements<SPGroupMigratorElement>(null, lstfeatdefs, null, CultureInfo.InvariantCulture, -1);
	}

	internal List<SPEventElement> QueryForEventReceivers(SPWeb web, SPList list)
	{
		return QueryForEventReceivers(web, list.BaseTemplate);
	}

	internal List<SPEventElement> QueryForEventReceivers(SPWeb web, SPListTemplateType listTemplate)
	{
		return QueryForEventReceivers(web, listTemplate, querySiteFeatures: false);
	}

	internal List<SPEventElement> QueryForEventReceivers(SPWeb web, SPListTemplateType listTemplate, bool querySiteFeatures)
	{
		List<SPFeatureDefinition> lstfeatid = new List<SPFeatureDefinition>();
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, web.Features, typeof(SPEventElement), querySiteFeatures, ref lstfeatid);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		int num = (int)listTemplate;
		dictionary.Add("ListTemplateId", num.ToString(CultureInfo.InvariantCulture));
		return QueryForElements<SPEventElement>(dictionary, lstfeatid, null, web.LanguageCulture, web.UIVersion);
	}

	internal List<SPCustomActionGroupElement> QueryForCustomActionGroups(SPWeb web, string scope, string location)
	{
		List<SPFeatureDefinition> featureGuids = GetFeatureGuids(web, scope, typeof(SPCustomActionGroupElement));
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Location", location);
		return QueryForSortedElements<SPCustomActionGroupElement>(dictionary, featureGuids, null, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
	}

	internal List<SPCustomActionElement> QueryForECBItems(SPWeb web, SPList list, bool bExcludeWOPIActions = false)
	{
		if (m_lstcaelemAllECBItems == null)
		{
			List<SPFeatureDefinition> featureGuids = GetFeatureGuids(web, null, typeof(SPCustomActionElement));
			List<SPCustomActionElement> userCustomActionsFromScope = GetUserCustomActionsFromScope(web.Site, web, list, null, Thread.CurrentThread.CurrentUICulture);
			List<SPCustomActionElement> listofWopiElements = null;
			if (!bExcludeWOPIActions)
			{
				listofWopiElements = GetWOPICustomActions(web, list);
			}
			List<SPCustomActionElement> lstCustomActionElement = QueryForSortedElementsOneAttribute("Location", "EditControlBlock", featureGuids, userCustomActionsFromScope, listofWopiElements, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
			lstCustomActionElement = SPCustomActionElement.QueryForWOPI(lstCustomActionElement);
			m_lstcaelemAllECBItems = lstCustomActionElement;
			if (list != null && list.HasListScopedUserCustomActions)
			{
				m_listOfListScopedECBItemsFound = new List<Guid>();
				m_listOfListScopedECBItemsFound.Add(list.ID);
			}
		}
		else if (list != null && list.HasListScopedUserCustomActions)
		{
			bool flag = false;
			if (m_listOfListScopedECBItemsFound == null)
			{
				m_listOfListScopedECBItemsFound = new List<Guid>();
			}
			else
			{
				flag = m_listOfListScopedECBItemsFound.Contains(list.ID);
			}
			if (!flag)
			{
				List<SPCustomActionElement> userCustomActionsFromScope2 = GetUserCustomActionsFromScope(null, null, list, null, Thread.CurrentThread.CurrentUICulture);
				List<SPCustomActionElement> list2 = QueryForSortedElementsOneAttribute("Location", "EditControlBlock", null, userCustomActionsFromScope2, null, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
				if (list2 != null && list2.Count != 0)
				{
					m_listOfListScopedECBItemsFound.Add(list.ID);
					foreach (SPCustomActionElement item in list2)
					{
						m_lstcaelemAllECBItems.Add(item);
					}
				}
			}
		}
		return m_lstcaelemAllECBItems;
	}

	internal List<SPCustomActionElement> QueryForCustomActions(SPWeb web, SPList list, string scope, string location, string groupId)
	{
		return QueryForCustomActions(web, list, scope, location, groupId, ignoreRights: false);
	}

	internal List<SPCustomActionElement> QueryForCustomActions(SPWeb web, SPList list, string scope, string location, string groupId, bool ignoreRights)
	{
		List<SPFeatureDefinition> list2 = null;
		List<SPFeatureDefinition> list3 = null;
		if (scope == null)
		{
			if (m_listOfAllCustomActions == null)
			{
				m_listOfAllCustomActions = GetFeatureGuids(web, null, typeof(SPCustomActionElement));
			}
			list2 = m_listOfAllCustomActions;
			if (m_listOfAllHideCustomActions == null)
			{
				m_listOfAllHideCustomActions = GetFeatureGuids(web, null, typeof(SPHideCustomActionElement));
			}
			list3 = m_listOfAllHideCustomActions;
		}
		else
		{
			list2 = GetFeatureGuids(web, scope, typeof(SPCustomActionElement));
			list3 = GetFeatureGuids(web, scope, typeof(SPHideCustomActionElement));
		}
		List<SPCustomActionElement> userCustomActionsFromScope = GetUserCustomActionsFromScope(web.Site, web, list, scope, Thread.CurrentThread.CurrentUICulture);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add("Location", location);
		if (groupId != null)
		{
			dictionary.Add("GroupId", groupId);
		}
		List<SPCustomActionElement> list4 = QueryForSortedElements(dictionary, list2, userCustomActionsFromScope, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
		Dictionary<string, SPHideCustomActionElement> dictionary2 = QueryForElementDictionary<SPHideCustomActionElement>("HideActionId", dictionary, list3, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
		List<SPCustomActionElement> list5 = new List<SPCustomActionElement>();
		bool flag = web.CurrentUser != null && web.CurrentUser.IsSiteAuditor;
		foreach (SPCustomActionElement item in list4)
		{
			if ((string.IsNullOrEmpty(item.Id) || !dictionary2.ContainsKey(item.Id) || !SPUtility.UIVersionsAreCompatible(web.UIVersion, dictionary2[item.Id].UIVersion)) && (!IsWexSiteManagerDeprecationEnabled() || (!string.Equals(item.Id, "SiteManagement", StringComparison.OrdinalIgnoreCase) && !string.Equals(item.Id, "SiteManagerLogs", StringComparison.OrdinalIgnoreCase))) && SPUtility.UIVersionsAreCompatible(web.UIVersion, item.UIVersion) && (string.IsNullOrEmpty(item.RequireFlight) || !Enum.TryParse<ExpFeatureId>(item.RequireFlight, out var result) || !Enum.IsDefined(typeof(ExpFeatureId), result) || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, result))) && (ignoreRights || !item.RequireSiteAdministrator || (item.RequireSiteAdministrator && flag)))
			{
				bool flag2 = ignoreRights || (flag && (web.Site.DenyPermissionsMask & item.Rights) == 0);
				if (!flag2)
				{
					flag2 = list?.DoesUserHavePermissions(item.Rights) ?? web.DoesUserHavePermissions(item.Rights);
				}
				if (flag2)
				{
					list5.Add(item);
				}
			}
		}
		return list5;
	}

	internal static bool IsWexSiteManagerDeprecationEnabled()
	{
		return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSiteManagerDeprecation);
	}

	internal List<SPDocumentConverterElement> QueryForDocumentConverters(SPWebApplication webapp)
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPFeature.AddFeatureIdsToList(null, SPUtility.ContextCompatibilityLevel, webapp.Features, typeof(SPDocumentConverterElement), ref lstfeatdefs);
		return QueryForElements<SPDocumentConverterElement>(null, lstfeatdefs, null, CultureInfo.CurrentCulture, -1);
	}

	internal List<SPWorkflowElement> QueryForWorkflowDefinitions(SPWeb web)
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, web.Site.Features, typeof(SPWorkflowElement), ref lstfeatdefs);
		Dictionary<string, string> dictAttrPattern = new Dictionary<string, string>();
		return QueryForSortedElements<SPWorkflowElement>(dictAttrPattern, lstfeatdefs, null, web.LanguageCulture, web.UIVersion);
	}

	internal SPControlElement QueryForTopControlElement(SPWeb web, string sScope, string sControlId)
	{
		List<SPControlElement> allControlElements = GetAllControlElements(web);
		SPControlElement sPControlElement = null;
		IComparable<SPControlElement> comparable = null;
		if (string.IsNullOrEmpty(sScope))
		{
			foreach (SPControlElement item in allControlElements)
			{
				if (!(item.Id != sControlId) && (sPControlElement == null || comparable.CompareTo(item) >= 0))
				{
					sPControlElement = item;
					comparable = item;
				}
			}
		}
		else
		{
			SPFeatureScope sPFeatureScope = SPFeature.StringToScope(sScope);
			foreach (SPControlElement item2 in allControlElements)
			{
				if (!(item2.Id != sControlId) && item2.FeatureDefinition.Scope == sPFeatureScope && (sPControlElement == null || comparable.CompareTo(item2) >= 0))
				{
					sPControlElement = item2;
					comparable = item2;
				}
			}
		}
		return sPControlElement;
	}

	internal List<SPControlElement> QueryForControlElements(SPWeb web, string sScope, string sControlId)
	{
		List<SPControlElement> allControlElements = GetAllControlElements(web);
		List<SPControlElement> list = new List<SPControlElement>();
		if (string.IsNullOrEmpty(sScope))
		{
			foreach (SPControlElement item in allControlElements)
			{
				if (!(item.Id != sControlId))
				{
					list.Add(item);
				}
			}
		}
		else
		{
			SPFeatureScope sPFeatureScope = SPFeature.StringToScope(sScope);
			foreach (SPControlElement item2 in allControlElements)
			{
				if (!(item2.Id != sControlId) && item2.FeatureDefinition.Scope == sPFeatureScope)
				{
					list.Add(item2);
				}
			}
		}
		return list;
	}

	internal List<SPControlElement> QueryForAllControlElements(SPWeb web)
	{
		return QueryForElements<SPControlElement>(web);
	}

	internal List<SPWebTemplateElement> QueryForWebTemplates(SPSite site, CultureInfo culture)
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		SPWebService contentService = SPWebService.ContentService;
		if (site == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(943025460u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
		}
		SPFeature.AddFeatureIdsToList(culture, site.CompatibilityLevel, contentService.Features, typeof(SPWebTemplateElement), ref lstfeatdefs);
		SPFeature.AddFeatureIdsToList(culture, site.CompatibilityLevel, site.Features, typeof(SPWebTemplateElement), querySiteFeatures: true, ref lstfeatdefs);
		return QueryForWebTemplates(lstfeatdefs, culture);
	}

	internal List<SPWebTemplateElement> QueryWebSolutionsForWebTemplates(SPWeb web, CultureInfo culture)
	{
		List<SPFeatureDefinition> lstfeatid = new List<SPFeatureDefinition>();
		if (web == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(860510u, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
		}
		SPFeature.AddFeatureIdsToList(culture, web.Site.CompatibilityLevel, web.Features, typeof(SPWebTemplateElement), querySiteFeatures: true, ref lstfeatid);
		return QueryForWebTemplates(lstfeatid, culture);
	}

	private List<SPWebTemplateElement> QueryForWebTemplates(List<SPFeatureDefinition> featuredefsWebTemplates, CultureInfo culture)
	{
		List<SPWebTemplateElement> result = null;
		if (featuredefsWebTemplates.Count != 0)
		{
			result = QueryForElements<SPWebTemplateElement>(null, featuredefsWebTemplates, null, culture, -1);
		}
		return result;
	}

	internal static List<SPEmailTemplateElement> QueryForEmailTemplates(SPWebApplication webApp, CultureInfo culture, int compatLevel, string id)
	{
		List<SPEmailTemplateElement> list = new List<SPEmailTemplateElement>();
		AddElementsFromFeatures(webApp.Features, culture, compatLevel, null, list);
		List<SPEmailTemplateElement> list2 = new List<SPEmailTemplateElement>();
		if (!string.IsNullOrEmpty(id))
		{
			foreach (SPEmailTemplateElement item in list)
			{
				if (string.Equals(item.Id, id, StringComparison.OrdinalIgnoreCase))
				{
					list2.Add(item);
				}
			}
			return list2;
		}
		return list;
	}

	internal static List<SPEmailTemplateElement> QueryForEmailTemplates(SPSite site, CultureInfo culture, string id)
	{
		return QueryForEmailTemplates(site.WebApplication, culture, site.CompatibilityLevel, id);
	}

	internal static List<SPEmailTemplateElement> QueryForEmailTemplates(SPWeb web, string id)
	{
		return QueryForEmailTemplates(web.Site, web.LanguageCulture, id);
	}

	internal static List<ElementType> QueryForElements<ElementType>(SPWeb web) where ElementType : SPElementDefinition
	{
		List<ElementType> list = new List<ElementType>();
		AddElementsFromFeatures(web.Features, web.LanguageCulture, web, list);
		AddElementsFromFeatures(web.Site.Features, web.LanguageCulture, web.Site.CompatibilityLevel, null, list);
		AddElementsFromFeatures(web.Site.WebApplication.Features, web.LanguageCulture, web.Site.CompatibilityLevel, null, list);
		AddElementsFromFeatures(SPWebService.ContentService.Features, web.LanguageCulture, web.Site.CompatibilityLevel, null, list);
		return list;
	}

	private static void AddElementsFromFeatures<ElementType>(SPFeatureCollection features, CultureInfo culture, SPWeb web, List<ElementType> list) where ElementType : SPElementDefinition
	{
		AddElementsFromFeatures(features, culture, 15, web, list);
	}

	private static void AddElementsFromFeatures<ElementType>(SPFeatureCollection features, CultureInfo culture, int compatLevel, SPWeb web, List<ElementType> list) where ElementType : SPElementDefinition
	{
		SPFarm local = SPFarm.Local;
		int compatibilityLevel = compatLevel;
		if (web != null && web.Site != null)
		{
			compatibilityLevel = web.Site.CompatibilityLevel;
		}
		foreach (SPFeature item2 in (IEnumerable<SPFeature>)features)
		{
			SPFeatureDefinition sPFeatureDefinition = local.FeatureDefinitions[item2.DefinitionId, compatibilityLevel];
			if (sPFeatureDefinition == null)
			{
				continue;
			}
			SPElementDefinitionCollection sPElementDefinitionCollection = null;
			try
			{
				sPElementDefinitionCollection = sPFeatureDefinition.GetElementDefinitions(culture);
			}
			catch (SPException)
			{
				continue;
			}
			foreach (SPElementDefinition item3 in (IEnumerable)sPElementDefinitionCollection)
			{
				if (item3 is ElementType item && (web == null || SPUtility.UIVersionsAreCompatible(web.UIVersion, item3.UIVersion)))
				{
					list.Add(item);
				}
			}
		}
	}

	internal List<TElementType> QueryForElements<TElementType>(Dictionary<string, string> dictAttrPattern, List<SPFeatureDefinition> lstfeatdeffeaturesOfInterest, List<TElementType> listofOptionalElementsToQuery, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
	{
		List<Dictionary<string, string>> list = null;
		if (dictAttrPattern != null)
		{
			list = new List<Dictionary<string, string>>();
			list.Add(dictAttrPattern);
		}
		return QueryForElementsJoinOR(list, lstfeatdeffeaturesOfInterest, listofOptionalElementsToQuery, ciElements, webUIVersion);
	}

	internal static List<TElementType> QueryForElementsJoinOR<TElementType>(List<Dictionary<string, string>> lstdictAttrPatterns, List<SPFeatureDefinition> lstfeatdefsOfInterest, List<TElementType> listofOptionalElementsToQuery, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
	{
		List<TElementType> list = new List<TElementType>();
		foreach (SPFeatureDefinition item in lstfeatdefsOfInterest)
		{
			SPElementDefinitionCollection sPElementDefinitionCollection = null;
			try
			{
				sPElementDefinitionCollection = item.GetElementDefinitions(ciElements);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946303605u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[3]
				{
					item.Id,
					"(unknown)",
					ex.ToString()
				}));
				continue;
			}
			foreach (SPElementDefinition item2 in (IEnumerable)sPElementDefinitionCollection)
			{
				TElementType val = item2 as TElementType;
				if (val == null || !SPUtility.UIVersionsAreCompatible(webUIVersion, val.UIVersion))
				{
					continue;
				}
				bool flag = true;
				if (lstdictAttrPatterns != null)
				{
					foreach (Dictionary<string, string> lstdictAttrPattern in lstdictAttrPatterns)
					{
						flag = PatternMatchElementWithAttributes(val, lstdictAttrPattern);
						if (flag)
						{
							break;
						}
					}
				}
				if (flag)
				{
					list.Add(val);
				}
			}
		}
		if (listofOptionalElementsToQuery != null && listofOptionalElementsToQuery.Count != 0)
		{
			foreach (TElementType item3 in listofOptionalElementsToQuery)
			{
				TElementType current3 = item3;
				if (!SPUtility.UIVersionsAreCompatible(webUIVersion, current3.UIVersion))
				{
					continue;
				}
				bool flag2 = false;
				if (lstdictAttrPatterns == null)
				{
					flag2 = true;
				}
				else
				{
					foreach (Dictionary<string, string> lstdictAttrPattern2 in lstdictAttrPatterns)
					{
						flag2 = PatternMatchElementWithAttributes(current3, lstdictAttrPattern2);
						if (flag2)
						{
							break;
						}
					}
				}
				if (flag2)
				{
					list.Add(current3);
				}
			}
		}
		return list;
	}

	internal List<TElementType> QueryForSortedElements<TElementType>(Dictionary<string, string> dictAttrPattern, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, List<TElementType> listofOptionalElementsToQuery, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
	{
		List<TElementType> list = QueryForElements(dictAttrPattern, lstfeatdefFeaturesOfInterest, listofOptionalElementsToQuery, ciElements, webUIVersion);
		list.Sort();
		return list;
	}

	internal static List<TElementType> QueryForSortedElementsOneAttribute<TElementType>(string sAttrName, string sAttrValue, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, List<TElementType> listofOptionalElementsToQuery, List<TElementType> listofWopiElements, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
	{
		List<TElementType> list = new List<TElementType>();
		if (lstfeatdefFeaturesOfInterest != null && lstfeatdefFeaturesOfInterest.Count != 0)
		{
			foreach (SPFeatureDefinition item in lstfeatdefFeaturesOfInterest)
			{
				SPElementDefinitionCollection sPElementDefinitionCollection = null;
				try
				{
					sPElementDefinitionCollection = item.GetElementDefinitions(ciElements);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303606u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[3]
					{
						item.FeatureId,
						"(unknown)",
						ex.ToString()
					}));
					continue;
				}
				foreach (SPElementDefinition item2 in (IEnumerable)sPElementDefinitionCollection)
				{
					TElementType val = item2 as TElementType;
					if (val != null && SPUtility.UIVersionsAreCompatible(webUIVersion, val.UIVersion) && QueryForOneAttribute(sAttrName, sAttrValue, val))
					{
						list.Add(val);
					}
				}
			}
		}
		if (listofOptionalElementsToQuery != null && listofOptionalElementsToQuery.Count != 0)
		{
			foreach (TElementType item3 in listofOptionalElementsToQuery)
			{
				TElementType current2 = item3;
				if (SPUtility.UIVersionsAreCompatible(webUIVersion, current2.UIVersion) && QueryForOneAttribute(sAttrName, sAttrValue, current2))
				{
					list.Add(current2);
				}
			}
		}
		if (listofWopiElements != null && listofWopiElements.Count != 0)
		{
			foreach (TElementType listofWopiElement in listofWopiElements)
			{
				TElementType current3 = listofWopiElement;
				if (SPUtility.UIVersionsAreCompatible(webUIVersion, current3.UIVersion) && QueryForOneAttribute(sAttrName, sAttrValue, current3))
				{
					list.Add(current3);
				}
			}
		}
		return list;
	}

	internal static List<TElementType> QueryForSortedElementsJoinOR<TElementType>(List<Dictionary<string, string>> dictAttrPatterns, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, List<TElementType> listofOptionalElementsToQuery, CultureInfo ciElements, IComparer<TElementType> icmp, int webUIVersion) where TElementType : SPElementDefinition
	{
		List<TElementType> list = QueryForElementsJoinOR(dictAttrPatterns, lstfeatdefFeaturesOfInterest, listofOptionalElementsToQuery, ciElements, webUIVersion);
		list.Sort(icmp);
		return list;
	}

	internal Dictionary<string, TElementType> QueryForElementDictionary<TElementType>(string attrLookupBy, Dictionary<string, string> dictAttrPattern, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
	{
		List<Dictionary<string, string>> list = null;
		if (dictAttrPattern != null)
		{
			list = new List<Dictionary<string, string>>();
			list.Add(dictAttrPattern);
		}
		return QueryForElementDictionaryJoinOR<TElementType>(attrLookupBy, list, lstfeatdefFeaturesOfInterest, ciElements, webUIVersion);
	}

	internal static Dictionary<string, TElementType> QueryForElementDictionaryJoinOR<TElementType>(string attrLookupBy, List<Dictionary<string, string>> dictAttrPatterns, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
	{
		Dictionary<string, TElementType> dictionary = new Dictionary<string, TElementType>();
		foreach (SPFeatureDefinition item in lstfeatdefFeaturesOfInterest)
		{
			SPElementDefinitionCollection sPElementDefinitionCollection = null;
			try
			{
				sPElementDefinitionCollection = item.GetElementDefinitions(ciElements);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(946303607u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[3]
				{
					item.FeatureId,
					"(unknown)",
					ex.ToString()
				}));
				continue;
			}
			foreach (SPElementDefinition item2 in (IEnumerable)sPElementDefinitionCollection)
			{
				TElementType val = item2 as TElementType;
				if (val == null)
				{
					continue;
				}
				XmlAttribute xmlAttribute = val.XmlDefinition.Attributes[attrLookupBy];
				if (xmlAttribute == null || string.IsNullOrEmpty(xmlAttribute.Value))
				{
					continue;
				}
				bool flag = true;
				if (dictAttrPatterns != null)
				{
					foreach (Dictionary<string, string> dictAttrPattern in dictAttrPatterns)
					{
						flag = PatternMatchElementWithAttributes(val, dictAttrPattern);
						if (flag)
						{
							break;
						}
					}
				}
				if (flag && SPUtility.UIVersionsAreCompatible(webUIVersion, val.UIVersion))
				{
					try
					{
						dictionary.Add(xmlAttribute.Value, val);
					}
					catch (ArgumentException)
					{
					}
				}
			}
		}
		return dictionary;
	}

	internal static TElementType QueryForTypeElementById<TElementType>(Guid elemIdTarget, CultureInfo ci, int compatibilityLevel) where TElementType : SPElementDefinition
	{
		TElementType val = null;
		foreach (SPFeatureDefinition item in SPFarm.Local.GetFeatureDefinitionsByVersion(compatibilityLevel))
		{
			try
			{
				if (item.HasElementType(typeof(TElementType)) && item.SupportsLanguage(ci))
				{
					SPElementDefinitionCollection sPElementDefinitionCollection = null;
					sPElementDefinitionCollection = item.GetElementDefinitions(ci);
					foreach (SPElementDefinition item2 in (IEnumerable)sPElementDefinitionCollection)
					{
						TElementType val2 = item2 as TElementType;
						if (val2 != null)
						{
							Guid guid;
							try
							{
								guid = new Guid(val2.Id);
							}
							catch (FormatException)
							{
								continue;
							}
							if (guid == elemIdTarget)
							{
								val = val2;
								break;
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946303608u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[3]
				{
					item.Id,
					"(unknown)",
					ex2.ToString()
				}));
				continue;
			}
			if (val != null)
			{
				break;
			}
		}
		return val;
	}

	internal static bool PatternMatchElementWithAttributes(SPElementDefinition elem, Dictionary<string, string> dictAttrPattern)
	{
		XmlNode xmlDefinition = elem.XmlDefinition;
		XmlAttributeCollection attributes = xmlDefinition.Attributes;
		bool flag = dictAttrPattern.ContainsKey("RegistrationType") && dictAttrPattern["RegistrationType"] == "ContentType";
		foreach (KeyValuePair<string, string> item in dictAttrPattern)
		{
			XmlAttribute xmlAttribute = attributes[item.Key];
			if (xmlAttribute != null)
			{
				if (flag && xmlAttribute.Name == "RegistrationId")
				{
					if (item.Value.StartsWith(xmlAttribute.Value))
					{
						continue;
					}
				}
				else if (xmlAttribute.Name == "RegistrationId" || xmlAttribute.Name == "TemplateName")
				{
					if (xmlAttribute.Value.Equals(item.Value, StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
				}
				else if (!(xmlAttribute.Value != item.Value))
				{
					continue;
				}
			}
			goto IL_0101;
		}
		return true;
		IL_0101:
		return false;
	}

	internal static bool QueryForOneAttribute(string attributeName, string attributeValue, SPElementDefinition element)
	{
		XmlNode xmlDefinition = element.XmlDefinition;
		if (xmlDefinition == null)
		{
			SPUtility.ThrowArgumentExceptionWithTraceTag(892564848u, ULSCat.msoulscat_WSS_General, "element", typeof(ArgumentException));
		}
		XmlAttribute xmlAttribute = xmlDefinition.Attributes[attributeName];
		if (xmlAttribute != null && xmlAttribute.Value == attributeValue)
		{
			return true;
		}
		return false;
	}

	internal static List<SPCustomActionElement> GetUserCustomActionsFromScope(SPSite site, SPWeb web, SPList list, string scopeAsString, CultureInfo culture)
	{
		SPUserCustomActionCollection sPUserCustomActionCollection = null;
		SPUserCustomActionCollection sPUserCustomActionCollection2 = null;
		SPUserCustomActionCollection sPUserCustomActionCollection3 = null;
		SPUserCustomActionCollection sPUserCustomActionCollection4 = null;
		List<SPCustomActionElement> elements = null;
		if (string.IsNullOrEmpty(scopeAsString))
		{
			if (site != null)
			{
				sPUserCustomActionCollection = GetUserCustomActionsFromScope(site, null, null, SPUserCustomActionScope.Site);
				if (sPUserCustomActionCollection != null)
				{
					GetCustomActionElementsFromUserCustomActions(sPUserCustomActionCollection.PeekAtUserCustomActions, culture, ref elements);
				}
			}
			if (web != null)
			{
				sPUserCustomActionCollection2 = GetUserCustomActionsFromScope(null, web, null, SPUserCustomActionScope.Web);
				if (sPUserCustomActionCollection2 != null)
				{
					GetCustomActionElementsFromUserCustomActions(sPUserCustomActionCollection2.PeekAtUserCustomActions, culture, ref elements);
				}
			}
			if (list != null)
			{
				sPUserCustomActionCollection3 = GetUserCustomActionsFromScope(null, null, list, SPUserCustomActionScope.List);
				if (sPUserCustomActionCollection3 != null)
				{
					GetCustomActionElementsFromUserCustomActions(sPUserCustomActionCollection3.PeekAtUserCustomActions, culture, ref elements);
				}
			}
		}
		else
		{
			SPUserCustomActionScope scope = SPUserCustomAction.StringToUserCustomActionScope(scopeAsString);
			sPUserCustomActionCollection4 = GetUserCustomActionsFromScope(site, web, list, scope);
			if (sPUserCustomActionCollection4 != null)
			{
				GetCustomActionElementsFromUserCustomActions(sPUserCustomActionCollection4.PeekAtUserCustomActions, culture, ref elements);
			}
		}
		return elements;
	}

	internal static List<SPCustomActionElement> GetWOPICustomActions(SPWeb web, SPList list)
	{
		List<SPCustomActionElement> customActionElements = null;
		try
		{
			if (web != null && list != null)
			{
				SPWOPIElementProvider.CreateCustomActionElements(web, list, ref customActionElements);
			}
			else
			{
				ULS.SendTraceTag(6640992u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetWOPICustomAction - web or list is null, cannot get CustomActionElement.");
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6640993u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetWOPICustomAction - web: {0}, List {1}, Exception: {2}", web.Name, list.Title, ex);
		}
		return customActionElements;
	}

	internal static List<SPCustomActionElement> GetCustomActionElementsFromUserCustomActions(List<SPUserCustomAction> listofUserCustomActions, CultureInfo culture, ref List<SPCustomActionElement> elements)
	{
		if (listofUserCustomActions != null && listofUserCustomActions.Count != 0)
		{
			foreach (SPUserCustomAction listofUserCustomAction in listofUserCustomActions)
			{
				if (elements == null)
				{
					elements = new List<SPCustomActionElement>();
				}
				SPCustomActionElement item = listofUserCustomAction.CreateSPCustomActionElementFromSPUserCustomAction(culture);
				elements.Add(item);
			}
		}
		return elements;
	}

	internal static SPUserCustomActionCollection GetUserCustomActionsFromScope(SPSite site, SPWeb web, SPList list, SPUserCustomActionScope scope)
	{
		SPUserCustomActionCollection result = null;
		switch (scope)
		{
		case SPUserCustomActionScope.Site:
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565044u, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
			}
			result = site.GetUserCustomActionsIfExists();
			break;
		case SPUserCustomActionScope.Web:
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565100u, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentException));
			}
			result = web.GetUserCustomActionsIfExists();
			break;
		case SPUserCustomActionScope.List:
			if (list == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565106u, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
			}
			result = list.GetUserCustomActionsIfExists();
			break;
		default:
			SPUtility.ThrowArgumentExceptionWithTraceTag(892565345u, ULSCat.msoulscat_WSS_General, "The scope parameter is unknown", typeof(ArgumentException));
			break;
		}
		return result;
	}

	internal static List<SPFeatureDefinition> GetFeatureGuids(SPWeb web, string strScope, Type typeOfInterest)
	{
		List<SPFeatureDefinition> lstfeatdefs = new List<SPFeatureDefinition>();
		if (!string.IsNullOrEmpty(strScope))
		{
			if (string.Compare("List", strScope, StringComparison.OrdinalIgnoreCase) == 0)
			{
				return lstfeatdefs;
			}
			switch (SPFeature.StringToScope(strScope))
			{
			case SPFeatureScope.Web:
				SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Features, typeOfInterest, ref lstfeatdefs);
				break;
			case SPFeatureScope.Site:
				SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Site.Features, typeOfInterest, ref lstfeatdefs);
				break;
			case SPFeatureScope.WebApplication:
				SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Site.WebApplication.Features, typeOfInterest, ref lstfeatdefs);
				break;
			case SPFeatureScope.Farm:
				SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, SPWebService.ContentService.Features, typeOfInterest, ref lstfeatdefs);
				break;
			}
		}
		else
		{
			SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Features, typeOfInterest, ref lstfeatdefs);
			SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Site.Features, typeOfInterest, ref lstfeatdefs);
			SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Site.WebApplication.Features, typeOfInterest, ref lstfeatdefs);
			SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, SPWebService.ContentService.Features, typeOfInterest, ref lstfeatdefs);
		}
		return lstfeatdefs;
	}

	private List<SPControlElement> GetAllControlElements(SPWeb web)
	{
		if (m_lstctlelemAll == null)
		{
			List<SPControlElement> list = QueryForAllControlElements(web);
			list.Sort();
			m_lstctlelemAll = list;
		}
		return m_lstctlelemAll;
	}
}
