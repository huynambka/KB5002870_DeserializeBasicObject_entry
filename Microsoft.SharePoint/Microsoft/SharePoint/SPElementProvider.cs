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

namespace Microsoft.SharePoint
{
	// Token: 0x020016DE RID: 5854
	internal class SPElementProvider
	{
		// Token: 0x0600EE04 RID: 60932 RVA: 0x005D3B08 File Offset: 0x005D1D08
		internal static SPElementProvider GetAvailableProvider()
		{
			SPRequestContext sprequestContext = SPRequestContext.Current;
			if (sprequestContext != null)
			{
				return sprequestContext.ElementProvider;
			}
			return new SPElementProvider();
		}

		// Token: 0x0600EE05 RID: 60933 RVA: 0x005D3B2C File Offset: 0x005D1D2C
		internal static SPListTemplateElement GetFeatureListTemplateElement(Guid featidHostingFeature, SPFeatureDefinition featdef, string sTemplateType, CultureInfo ciElement)
		{
			if (featdef == null)
			{
				throw new ArgumentException(SPResource.GetString("ListTemplateFeatureNotInstalled", new object[] { featidHostingFeature, sTemplateType }));
			}
			SPElementDefinitionCollection elementDefinitions = featdef.GetElementDefinitions(ciElement);
			foreach (object obj in ((IEnumerable)elementDefinitions))
			{
				SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
				SPListTemplateElement splistTemplateElement = spelementDefinition as SPListTemplateElement;
				if (splistTemplateElement != null && splistTemplateElement.Type == sTemplateType)
				{
					return splistTemplateElement;
				}
			}
			return null;
		}

		// Token: 0x0600EE06 RID: 60934 RVA: 0x005D3BDC File Offset: 0x005D1DDC
		internal List<SPCustomActionElement> GetCustomMenuItemActions(SPWeb web, SPList list, string location)
		{
			List<SPCustomActionElement> list2 = (List<SPCustomActionElement>)this.m_CustomMenuItemTable[location];
			if (list2 == null)
			{
				list2 = this.QueryForCustomActions(web, list, null, location, null);
				this.m_CustomMenuItemTable[location] = list2;
				if (list != null && list.HasListScopedUserCustomActions)
				{
					this.m_ListsInCustomMenuItemTable.Add(list.ID);
				}
			}
			else if (list != null && list.HasListScopedUserCustomActions && !this.m_ListsInCustomMenuItemTable.Contains(list.ID))
			{
				List<SPCustomActionElement> list3 = this.QueryForCustomActions(web, list, "List", location, null);
				if (list3 != null && list3.Count != 0)
				{
					foreach (SPCustomActionElement spcustomActionElement in list3)
					{
						list2.Add(spcustomActionElement);
					}
				}
				this.m_ListsInCustomMenuItemTable.Add(list.ID);
			}
			return list2;
		}

		// Token: 0x0600EE07 RID: 60935 RVA: 0x005D3CC8 File Offset: 0x005D1EC8
		internal List<SPCustomViewElement> QueryForCalendarViews(SPWeb web, string sListType, string sListViewType)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, web.Features, typeof(SPCustomViewElement), ref list);
			return this.QueryForSortedElements<SPCustomViewElement>(new Dictionary<string, string>
			{
				{ "ListType", sListType },
				{ "ListViewType", sListViewType }
			}, list, null, web.LanguageCulture, web.UIVersion);
		}

		// Token: 0x0600EE08 RID: 60936 RVA: 0x005D3D38 File Offset: 0x005D1F38
		internal List<SPUserMigratorElement> QueryForUserMigrators()
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPFeature.AddFeatureIdsToList(null, SPUtility.ContextCompatibilityLevel, SPWebService.ContentService.Features, typeof(SPUserMigratorElement), ref list);
			return this.QueryForElements<SPUserMigratorElement>(null, list, null, CultureInfo.InvariantCulture, -1);
		}

		// Token: 0x0600EE09 RID: 60937 RVA: 0x005D3D80 File Offset: 0x005D1F80
		internal List<SPGroupMigratorElement> QueryForGroupMigrators()
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPFeature.AddFeatureIdsToList(null, SPUtility.ContextCompatibilityLevel, SPWebService.ContentService.Features, typeof(SPGroupMigratorElement), ref list);
			return this.QueryForElements<SPGroupMigratorElement>(null, list, null, CultureInfo.InvariantCulture, -1);
		}

		// Token: 0x0600EE0A RID: 60938 RVA: 0x005D3DC5 File Offset: 0x005D1FC5
		internal List<SPEventElement> QueryForEventReceivers(SPWeb web, SPList list)
		{
			return this.QueryForEventReceivers(web, list.BaseTemplate);
		}

		// Token: 0x0600EE0B RID: 60939 RVA: 0x005D3DD4 File Offset: 0x005D1FD4
		internal List<SPEventElement> QueryForEventReceivers(SPWeb web, SPListTemplateType listTemplate)
		{
			return this.QueryForEventReceivers(web, listTemplate, false);
		}

		// Token: 0x0600EE0C RID: 60940 RVA: 0x005D3DE0 File Offset: 0x005D1FE0
		internal List<SPEventElement> QueryForEventReceivers(SPWeb web, SPListTemplateType listTemplate, bool querySiteFeatures)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, web.Features, typeof(SPEventElement), querySiteFeatures, ref list);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			Dictionary<string, string> dictionary2 = dictionary;
			string text = "ListTemplateId";
			int num = (int)listTemplate;
			dictionary2.Add(text, num.ToString(CultureInfo.InvariantCulture));
			return this.QueryForElements<SPEventElement>(dictionary, list, null, web.LanguageCulture, web.UIVersion);
		}

		// Token: 0x0600EE0D RID: 60941 RVA: 0x005D3E54 File Offset: 0x005D2054
		internal List<SPCustomActionGroupElement> QueryForCustomActionGroups(SPWeb web, string scope, string location)
		{
			List<SPFeatureDefinition> featureGuids = SPElementProvider.GetFeatureGuids(web, scope, typeof(SPCustomActionGroupElement));
			return this.QueryForSortedElements<SPCustomActionGroupElement>(new Dictionary<string, string> { { "Location", location } }, featureGuids, null, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
		}

		// Token: 0x0600EE0E RID: 60942 RVA: 0x005D3EA0 File Offset: 0x005D20A0
		internal List<SPCustomActionElement> QueryForECBItems(SPWeb web, SPList list, bool bExcludeWOPIActions = false)
		{
			if (this.m_lstcaelemAllECBItems == null)
			{
				List<SPFeatureDefinition> featureGuids = SPElementProvider.GetFeatureGuids(web, null, typeof(SPCustomActionElement));
				List<SPCustomActionElement> userCustomActionsFromScope = SPElementProvider.GetUserCustomActionsFromScope(web.Site, web, list, null, Thread.CurrentThread.CurrentUICulture);
				List<SPCustomActionElement> list2 = null;
				if (!bExcludeWOPIActions)
				{
					list2 = SPElementProvider.GetWOPICustomActions(web, list);
				}
				List<SPCustomActionElement> list3 = SPElementProvider.QueryForSortedElementsOneAttribute<SPCustomActionElement>("Location", "EditControlBlock", featureGuids, userCustomActionsFromScope, list2, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
				list3 = SPCustomActionElement.QueryForWOPI(list3);
				this.m_lstcaelemAllECBItems = list3;
				if (list != null && list.HasListScopedUserCustomActions)
				{
					this.m_listOfListScopedECBItemsFound = new List<Guid>();
					this.m_listOfListScopedECBItemsFound.Add(list.ID);
				}
			}
			else if (list != null && list.HasListScopedUserCustomActions)
			{
				bool flag = false;
				if (this.m_listOfListScopedECBItemsFound == null)
				{
					this.m_listOfListScopedECBItemsFound = new List<Guid>();
				}
				else
				{
					flag = this.m_listOfListScopedECBItemsFound.Contains(list.ID);
				}
				if (!flag)
				{
					List<SPCustomActionElement> userCustomActionsFromScope2 = SPElementProvider.GetUserCustomActionsFromScope(null, null, list, null, Thread.CurrentThread.CurrentUICulture);
					List<SPCustomActionElement> list4 = SPElementProvider.QueryForSortedElementsOneAttribute<SPCustomActionElement>("Location", "EditControlBlock", null, userCustomActionsFromScope2, null, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
					if (list4 != null && list4.Count != 0)
					{
						this.m_listOfListScopedECBItemsFound.Add(list.ID);
						foreach (SPCustomActionElement spcustomActionElement in list4)
						{
							this.m_lstcaelemAllECBItems.Add(spcustomActionElement);
						}
					}
				}
			}
			return this.m_lstcaelemAllECBItems;
		}

		// Token: 0x0600EE0F RID: 60943 RVA: 0x005D4040 File Offset: 0x005D2240
		internal List<SPCustomActionElement> QueryForCustomActions(SPWeb web, SPList list, string scope, string location, string groupId)
		{
			return this.QueryForCustomActions(web, list, scope, location, groupId, false);
		}

		// Token: 0x0600EE10 RID: 60944 RVA: 0x005D4050 File Offset: 0x005D2250
		internal List<SPCustomActionElement> QueryForCustomActions(SPWeb web, SPList list, string scope, string location, string groupId, bool ignoreRights)
		{
			List<SPFeatureDefinition> list2;
			List<SPFeatureDefinition> list3;
			if (scope == null)
			{
				if (this.m_listOfAllCustomActions == null)
				{
					this.m_listOfAllCustomActions = SPElementProvider.GetFeatureGuids(web, null, typeof(SPCustomActionElement));
				}
				list2 = this.m_listOfAllCustomActions;
				if (this.m_listOfAllHideCustomActions == null)
				{
					this.m_listOfAllHideCustomActions = SPElementProvider.GetFeatureGuids(web, null, typeof(SPHideCustomActionElement));
				}
				list3 = this.m_listOfAllHideCustomActions;
			}
			else
			{
				list2 = SPElementProvider.GetFeatureGuids(web, scope, typeof(SPCustomActionElement));
				list3 = SPElementProvider.GetFeatureGuids(web, scope, typeof(SPHideCustomActionElement));
			}
			List<SPCustomActionElement> userCustomActionsFromScope = SPElementProvider.GetUserCustomActionsFromScope(web.Site, web, list, scope, Thread.CurrentThread.CurrentUICulture);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary.Add("Location", location);
			if (groupId != null)
			{
				dictionary.Add("GroupId", groupId);
			}
			List<SPCustomActionElement> list4 = this.QueryForSortedElements<SPCustomActionElement>(dictionary, list2, userCustomActionsFromScope, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
			Dictionary<string, SPHideCustomActionElement> dictionary2 = this.QueryForElementDictionary<SPHideCustomActionElement>("HideActionId", dictionary, list3, Thread.CurrentThread.CurrentUICulture, web.UIVersion);
			List<SPCustomActionElement> list5 = new List<SPCustomActionElement>();
			bool flag = web.CurrentUser != null && web.CurrentUser.IsSiteAuditor;
			foreach (SPCustomActionElement spcustomActionElement in list4)
			{
				ExpFeatureId expFeatureId;
				if ((string.IsNullOrEmpty(spcustomActionElement.Id) || !dictionary2.ContainsKey(spcustomActionElement.Id) || !SPUtility.UIVersionsAreCompatible(web.UIVersion, dictionary2[spcustomActionElement.Id].UIVersion)) && (!SPElementProvider.IsWexSiteManagerDeprecationEnabled() || (!string.Equals(spcustomActionElement.Id, "SiteManagement", StringComparison.OrdinalIgnoreCase) && !string.Equals(spcustomActionElement.Id, "SiteManagerLogs", StringComparison.OrdinalIgnoreCase))) && SPUtility.UIVersionsAreCompatible(web.UIVersion, spcustomActionElement.UIVersion) && (string.IsNullOrEmpty(spcustomActionElement.RequireFlight) || !Enum.TryParse<ExpFeatureId>(spcustomActionElement.RequireFlight, out expFeatureId) || !Enum.IsDefined(typeof(ExpFeatureId), expFeatureId) || (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, expFeatureId))) && (ignoreRights || !spcustomActionElement.RequireSiteAdministrator || (spcustomActionElement.RequireSiteAdministrator && flag)))
				{
					bool flag2 = ignoreRights || (flag && (web.Site.DenyPermissionsMask & spcustomActionElement.Rights) == SPBasePermissions.EmptyMask);
					if (!flag2)
					{
						if (list != null)
						{
							flag2 = list.DoesUserHavePermissions(spcustomActionElement.Rights);
						}
						else
						{
							flag2 = web.DoesUserHavePermissions(spcustomActionElement.Rights);
						}
					}
					if (flag2)
					{
						list5.Add(spcustomActionElement);
					}
				}
			}
			return list5;
		}

		// Token: 0x0600EE11 RID: 60945 RVA: 0x005D4310 File Offset: 0x005D2510
		internal static bool IsWexSiteManagerDeprecationEnabled()
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.WexSiteManagerDeprecation);
		}

		// Token: 0x0600EE12 RID: 60946 RVA: 0x005D4324 File Offset: 0x005D2524
		internal List<SPDocumentConverterElement> QueryForDocumentConverters(SPWebApplication webapp)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPFeature.AddFeatureIdsToList(null, SPUtility.ContextCompatibilityLevel, webapp.Features, typeof(SPDocumentConverterElement), ref list);
			return this.QueryForElements<SPDocumentConverterElement>(null, list, null, CultureInfo.CurrentCulture, -1);
		}

		// Token: 0x0600EE13 RID: 60947 RVA: 0x005D4368 File Offset: 0x005D2568
		internal List<SPWorkflowElement> QueryForWorkflowDefinitions(SPWeb web)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPFeature.AddFeatureIdsToList(web.LanguageCulture, web.Site.CompatibilityLevel, web.Site.Features, typeof(SPWorkflowElement), ref list);
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			return this.QueryForSortedElements<SPWorkflowElement>(dictionary, list, null, web.LanguageCulture, web.UIVersion);
		}

		// Token: 0x0600EE14 RID: 60948 RVA: 0x005D43C8 File Offset: 0x005D25C8
		internal SPControlElement QueryForTopControlElement(SPWeb web, string sScope, string sControlId)
		{
			List<SPControlElement> allControlElements = this.GetAllControlElements(web);
			SPControlElement spcontrolElement = null;
			IComparable<SPControlElement> comparable = null;
			if (string.IsNullOrEmpty(sScope))
			{
				using (List<SPControlElement>.Enumerator enumerator = allControlElements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPControlElement spcontrolElement2 = enumerator.Current;
						if (!(spcontrolElement2.Id != sControlId) && (spcontrolElement == null || comparable.CompareTo(spcontrolElement2) >= 0))
						{
							spcontrolElement = spcontrolElement2;
							comparable = spcontrolElement2;
						}
					}
					return spcontrolElement;
				}
			}
			SPFeatureScope spfeatureScope = SPFeature.StringToScope(sScope);
			foreach (SPControlElement spcontrolElement3 in allControlElements)
			{
				if (!(spcontrolElement3.Id != sControlId) && spcontrolElement3.FeatureDefinition.Scope == spfeatureScope && (spcontrolElement == null || comparable.CompareTo(spcontrolElement3) >= 0))
				{
					spcontrolElement = spcontrolElement3;
					comparable = spcontrolElement3;
				}
			}
			return spcontrolElement;
		}

		// Token: 0x0600EE15 RID: 60949 RVA: 0x005D44B8 File Offset: 0x005D26B8
		internal List<SPControlElement> QueryForControlElements(SPWeb web, string sScope, string sControlId)
		{
			List<SPControlElement> allControlElements = this.GetAllControlElements(web);
			List<SPControlElement> list = new List<SPControlElement>();
			if (string.IsNullOrEmpty(sScope))
			{
				using (List<SPControlElement>.Enumerator enumerator = allControlElements.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						SPControlElement spcontrolElement = enumerator.Current;
						if (!(spcontrolElement.Id != sControlId))
						{
							list.Add(spcontrolElement);
						}
					}
					return list;
				}
			}
			SPFeatureScope spfeatureScope = SPFeature.StringToScope(sScope);
			foreach (SPControlElement spcontrolElement2 in allControlElements)
			{
				if (!(spcontrolElement2.Id != sControlId) && spcontrolElement2.FeatureDefinition.Scope == spfeatureScope)
				{
					list.Add(spcontrolElement2);
				}
			}
			return list;
		}

		// Token: 0x0600EE16 RID: 60950 RVA: 0x005D4594 File Offset: 0x005D2794
		internal List<SPControlElement> QueryForAllControlElements(SPWeb web)
		{
			return SPElementProvider.QueryForElements<SPControlElement>(web);
		}

		// Token: 0x0600EE17 RID: 60951 RVA: 0x005D459C File Offset: 0x005D279C
		internal List<SPWebTemplateElement> QueryForWebTemplates(SPSite site, CultureInfo culture)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			SPWebService contentService = SPWebService.ContentService;
			if (site == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(943025460U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "site", typeof(ArgumentNullException));
			}
			SPFeature.AddFeatureIdsToList(culture, site.CompatibilityLevel, contentService.Features, typeof(SPWebTemplateElement), ref list);
			SPFeature.AddFeatureIdsToList(culture, site.CompatibilityLevel, site.Features, typeof(SPWebTemplateElement), true, ref list);
			return this.QueryForWebTemplates(list, culture);
		}

		// Token: 0x0600EE18 RID: 60952 RVA: 0x005D461C File Offset: 0x005D281C
		internal List<SPWebTemplateElement> QueryWebSolutionsForWebTemplates(SPWeb web, CultureInfo culture)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			if (web == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(860510U, ULSCat.msoulscat_WSS_FeaturesInfrastructure, "web", typeof(ArgumentNullException));
			}
			SPFeature.AddFeatureIdsToList(culture, web.Site.CompatibilityLevel, web.Features, typeof(SPWebTemplateElement), true, ref list);
			return this.QueryForWebTemplates(list, culture);
		}

		// Token: 0x0600EE19 RID: 60953 RVA: 0x005D467C File Offset: 0x005D287C
		private List<SPWebTemplateElement> QueryForWebTemplates(List<SPFeatureDefinition> featuredefsWebTemplates, CultureInfo culture)
		{
			List<SPWebTemplateElement> list = null;
			if (featuredefsWebTemplates.Count != 0)
			{
				list = this.QueryForElements<SPWebTemplateElement>(null, featuredefsWebTemplates, null, culture, -1);
			}
			return list;
		}

		// Token: 0x0600EE1A RID: 60954 RVA: 0x005D46A0 File Offset: 0x005D28A0
		internal static List<SPEmailTemplateElement> QueryForEmailTemplates(SPWebApplication webApp, CultureInfo culture, int compatLevel, string id)
		{
			List<SPEmailTemplateElement> list = new List<SPEmailTemplateElement>();
			SPElementProvider.AddElementsFromFeatures<SPEmailTemplateElement>(webApp.Features, culture, compatLevel, null, list);
			List<SPEmailTemplateElement> list2 = new List<SPEmailTemplateElement>();
			if (!string.IsNullOrEmpty(id))
			{
				foreach (SPEmailTemplateElement spemailTemplateElement in list)
				{
					if (string.Equals(spemailTemplateElement.Id, id, StringComparison.OrdinalIgnoreCase))
					{
						list2.Add(spemailTemplateElement);
					}
				}
				return list2;
			}
			return list;
		}

		// Token: 0x0600EE1B RID: 60955 RVA: 0x005D4724 File Offset: 0x005D2924
		internal static List<SPEmailTemplateElement> QueryForEmailTemplates(SPSite site, CultureInfo culture, string id)
		{
			return SPElementProvider.QueryForEmailTemplates(site.WebApplication, culture, site.CompatibilityLevel, id);
		}

		// Token: 0x0600EE1C RID: 60956 RVA: 0x005D4739 File Offset: 0x005D2939
		internal static List<SPEmailTemplateElement> QueryForEmailTemplates(SPWeb web, string id)
		{
			return SPElementProvider.QueryForEmailTemplates(web.Site, web.LanguageCulture, id);
		}

		// Token: 0x0600EE1D RID: 60957 RVA: 0x005D4750 File Offset: 0x005D2950
		internal static List<ElementType> QueryForElements<ElementType>(SPWeb web) where ElementType : SPElementDefinition
		{
			List<ElementType> list = new List<ElementType>();
			SPElementProvider.AddElementsFromFeatures<ElementType>(web.Features, web.LanguageCulture, web, list);
			SPElementProvider.AddElementsFromFeatures<ElementType>(web.Site.Features, web.LanguageCulture, web.Site.CompatibilityLevel, null, list);
			SPElementProvider.AddElementsFromFeatures<ElementType>(web.Site.WebApplication.Features, web.LanguageCulture, web.Site.CompatibilityLevel, null, list);
			SPElementProvider.AddElementsFromFeatures<ElementType>(SPWebService.ContentService.Features, web.LanguageCulture, web.Site.CompatibilityLevel, null, list);
			return list;
		}

		// Token: 0x0600EE1E RID: 60958 RVA: 0x005D47E4 File Offset: 0x005D29E4
		private static void AddElementsFromFeatures<ElementType>(SPFeatureCollection features, CultureInfo culture, SPWeb web, List<ElementType> list) where ElementType : SPElementDefinition
		{
			SPElementProvider.AddElementsFromFeatures<ElementType>(features, culture, 15, web, list);
		}

		// Token: 0x0600EE1F RID: 60959 RVA: 0x005D47F4 File Offset: 0x005D29F4
		private static void AddElementsFromFeatures<ElementType>(SPFeatureCollection features, CultureInfo culture, int compatLevel, SPWeb web, List<ElementType> list) where ElementType : SPElementDefinition
		{
			SPFarm local = SPFarm.Local;
			int num = compatLevel;
			if (web != null && web.Site != null)
			{
				num = web.Site.CompatibilityLevel;
			}
			foreach (SPFeature spfeature in ((IEnumerable<SPFeature>)features))
			{
				SPFeatureDefinition spfeatureDefinition = local.FeatureDefinitions[spfeature.DefinitionId, num];
				if (!(spfeatureDefinition == null))
				{
					SPElementDefinitionCollection spelementDefinitionCollection = null;
					try
					{
						spelementDefinitionCollection = spfeatureDefinition.GetElementDefinitions(culture);
					}
					catch (SPException)
					{
						continue;
					}
					foreach (object obj in ((IEnumerable)spelementDefinitionCollection))
					{
						SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
						ElementType elementType = spelementDefinition as ElementType;
						if (elementType != null && (web == null || SPUtility.UIVersionsAreCompatible(web.UIVersion, spelementDefinition.UIVersion)))
						{
							list.Add(elementType);
						}
					}
				}
			}
		}

		// Token: 0x0600EE20 RID: 60960 RVA: 0x005D4918 File Offset: 0x005D2B18
		internal List<TElementType> QueryForElements<TElementType>(Dictionary<string, string> dictAttrPattern, List<SPFeatureDefinition> lstfeatdeffeaturesOfInterest, List<TElementType> listofOptionalElementsToQuery, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
		{
			List<Dictionary<string, string>> list = null;
			if (dictAttrPattern != null)
			{
				list = new List<Dictionary<string, string>>();
				list.Add(dictAttrPattern);
			}
			return SPElementProvider.QueryForElementsJoinOR<TElementType>(list, lstfeatdeffeaturesOfInterest, listofOptionalElementsToQuery, ciElements, webUIVersion);
		}

		// Token: 0x0600EE21 RID: 60961 RVA: 0x005D4944 File Offset: 0x005D2B44
		internal static List<TElementType> QueryForElementsJoinOR<TElementType>(List<Dictionary<string, string>> lstdictAttrPatterns, List<SPFeatureDefinition> lstfeatdefsOfInterest, List<TElementType> listofOptionalElementsToQuery, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
		{
			List<TElementType> list = new List<TElementType>();
			foreach (SPFeatureDefinition spfeatureDefinition in lstfeatdefsOfInterest)
			{
				SPElementDefinitionCollection spelementDefinitionCollection = null;
				try
				{
					spelementDefinitionCollection = spfeatureDefinition.GetElementDefinitions(ciElements);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303605U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[]
					{
						spfeatureDefinition.Id,
						"(unknown)",
						ex.ToString()
					}) });
					continue;
				}
				foreach (object obj in ((IEnumerable)spelementDefinitionCollection))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					TElementType telementType = spelementDefinition as TElementType;
					if (telementType != null && SPUtility.UIVersionsAreCompatible(webUIVersion, telementType.UIVersion))
					{
						bool flag = true;
						if (lstdictAttrPatterns != null)
						{
							foreach (Dictionary<string, string> dictionary in lstdictAttrPatterns)
							{
								flag = SPElementProvider.PatternMatchElementWithAttributes(telementType, dictionary);
								if (flag)
								{
									break;
								}
							}
						}
						if (flag)
						{
							list.Add(telementType);
						}
					}
				}
			}
			if (listofOptionalElementsToQuery != null && listofOptionalElementsToQuery.Count != 0)
			{
				foreach (TElementType telementType2 in listofOptionalElementsToQuery)
				{
					if (SPUtility.UIVersionsAreCompatible(webUIVersion, telementType2.UIVersion))
					{
						bool flag2 = false;
						if (lstdictAttrPatterns == null)
						{
							flag2 = true;
						}
						else
						{
							foreach (Dictionary<string, string> dictionary2 in lstdictAttrPatterns)
							{
								flag2 = SPElementProvider.PatternMatchElementWithAttributes(telementType2, dictionary2);
								if (flag2)
								{
									break;
								}
							}
						}
						if (flag2)
						{
							list.Add(telementType2);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x0600EE22 RID: 60962 RVA: 0x005D4BF8 File Offset: 0x005D2DF8
		internal List<TElementType> QueryForSortedElements<TElementType>(Dictionary<string, string> dictAttrPattern, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, List<TElementType> listofOptionalElementsToQuery, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
		{
			List<TElementType> list = this.QueryForElements<TElementType>(dictAttrPattern, lstfeatdefFeaturesOfInterest, listofOptionalElementsToQuery, ciElements, webUIVersion);
			list.Sort();
			return list;
		}

		// Token: 0x0600EE23 RID: 60963 RVA: 0x005D4C1C File Offset: 0x005D2E1C
		internal static List<TElementType> QueryForSortedElementsOneAttribute<TElementType>(string sAttrName, string sAttrValue, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, List<TElementType> listofOptionalElementsToQuery, List<TElementType> listofWopiElements, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
		{
			List<TElementType> list = new List<TElementType>();
			if (lstfeatdefFeaturesOfInterest != null && lstfeatdefFeaturesOfInterest.Count != 0)
			{
				foreach (SPFeatureDefinition spfeatureDefinition in lstfeatdefFeaturesOfInterest)
				{
					SPElementDefinitionCollection spelementDefinitionCollection = null;
					try
					{
						spelementDefinitionCollection = spfeatureDefinition.GetElementDefinitions(ciElements);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(946303606U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[]
						{
							spfeatureDefinition.FeatureId,
							"(unknown)",
							ex.ToString()
						}) });
						continue;
					}
					foreach (object obj in ((IEnumerable)spelementDefinitionCollection))
					{
						SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
						TElementType telementType = spelementDefinition as TElementType;
						if (telementType != null && SPUtility.UIVersionsAreCompatible(webUIVersion, telementType.UIVersion) && SPElementProvider.QueryForOneAttribute(sAttrName, sAttrValue, telementType))
						{
							list.Add(telementType);
						}
					}
				}
			}
			if (listofOptionalElementsToQuery != null && listofOptionalElementsToQuery.Count != 0)
			{
				foreach (TElementType telementType2 in listofOptionalElementsToQuery)
				{
					if (SPUtility.UIVersionsAreCompatible(webUIVersion, telementType2.UIVersion) && SPElementProvider.QueryForOneAttribute(sAttrName, sAttrValue, telementType2))
					{
						list.Add(telementType2);
					}
				}
			}
			if (listofWopiElements != null && listofWopiElements.Count != 0)
			{
				foreach (TElementType telementType3 in listofWopiElements)
				{
					if (SPUtility.UIVersionsAreCompatible(webUIVersion, telementType3.UIVersion) && SPElementProvider.QueryForOneAttribute(sAttrName, sAttrValue, telementType3))
					{
						list.Add(telementType3);
					}
				}
			}
			return list;
		}

		// Token: 0x0600EE24 RID: 60964 RVA: 0x005D4EA8 File Offset: 0x005D30A8
		internal static List<TElementType> QueryForSortedElementsJoinOR<TElementType>(List<Dictionary<string, string>> dictAttrPatterns, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, List<TElementType> listofOptionalElementsToQuery, CultureInfo ciElements, IComparer<TElementType> icmp, int webUIVersion) where TElementType : SPElementDefinition
		{
			List<TElementType> list = SPElementProvider.QueryForElementsJoinOR<TElementType>(dictAttrPatterns, lstfeatdefFeaturesOfInterest, listofOptionalElementsToQuery, ciElements, webUIVersion);
			list.Sort(icmp);
			return list;
		}

		// Token: 0x0600EE25 RID: 60965 RVA: 0x005D4ECC File Offset: 0x005D30CC
		internal Dictionary<string, TElementType> QueryForElementDictionary<TElementType>(string attrLookupBy, Dictionary<string, string> dictAttrPattern, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
		{
			List<Dictionary<string, string>> list = null;
			if (dictAttrPattern != null)
			{
				list = new List<Dictionary<string, string>>();
				list.Add(dictAttrPattern);
			}
			return SPElementProvider.QueryForElementDictionaryJoinOR<TElementType>(attrLookupBy, list, lstfeatdefFeaturesOfInterest, ciElements, webUIVersion);
		}

		// Token: 0x0600EE26 RID: 60966 RVA: 0x005D4EF8 File Offset: 0x005D30F8
		internal static Dictionary<string, TElementType> QueryForElementDictionaryJoinOR<TElementType>(string attrLookupBy, List<Dictionary<string, string>> dictAttrPatterns, List<SPFeatureDefinition> lstfeatdefFeaturesOfInterest, CultureInfo ciElements, int webUIVersion) where TElementType : SPElementDefinition
		{
			Dictionary<string, TElementType> dictionary = new Dictionary<string, TElementType>();
			foreach (SPFeatureDefinition spfeatureDefinition in lstfeatdefFeaturesOfInterest)
			{
				SPElementDefinitionCollection spelementDefinitionCollection = null;
				try
				{
					spelementDefinitionCollection = spfeatureDefinition.GetElementDefinitions(ciElements);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303607U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[]
					{
						spfeatureDefinition.FeatureId,
						"(unknown)",
						ex.ToString()
					}) });
					continue;
				}
				foreach (object obj in ((IEnumerable)spelementDefinitionCollection))
				{
					SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
					TElementType telementType = spelementDefinition as TElementType;
					if (telementType != null)
					{
						XmlAttribute xmlAttribute = telementType.XmlDefinition.Attributes[attrLookupBy];
						if (xmlAttribute != null && !string.IsNullOrEmpty(xmlAttribute.Value))
						{
							bool flag = true;
							if (dictAttrPatterns != null)
							{
								foreach (Dictionary<string, string> dictionary2 in dictAttrPatterns)
								{
									flag = SPElementProvider.PatternMatchElementWithAttributes(telementType, dictionary2);
									if (flag)
									{
										break;
									}
								}
							}
							if (flag && SPUtility.UIVersionsAreCompatible(webUIVersion, telementType.UIVersion))
							{
								try
								{
									dictionary.Add(xmlAttribute.Value, telementType);
								}
								catch (ArgumentException)
								{
								}
							}
						}
					}
				}
			}
			return dictionary;
		}

		// Token: 0x0600EE27 RID: 60967 RVA: 0x005D5128 File Offset: 0x005D3328
		internal static TElementType QueryForTypeElementById<TElementType>(Guid elemIdTarget, CultureInfo ci, int compatibilityLevel) where TElementType : SPElementDefinition
		{
			TElementType telementType = default(TElementType);
			foreach (SPFeatureDefinition spfeatureDefinition in SPFarm.Local.GetFeatureDefinitionsByVersion(compatibilityLevel))
			{
				try
				{
					if (spfeatureDefinition.HasElementType(typeof(TElementType)) && spfeatureDefinition.SupportsLanguage(ci))
					{
						SPElementDefinitionCollection elementDefinitions = spfeatureDefinition.GetElementDefinitions(ci);
						foreach (object obj in ((IEnumerable)elementDefinitions))
						{
							SPElementDefinition spelementDefinition = (SPElementDefinition)obj;
							TElementType telementType2 = spelementDefinition as TElementType;
							if (telementType2 != null)
							{
								Guid guid;
								try
								{
									guid = new Guid(telementType2.Id);
								}
								catch (FormatException)
								{
									continue;
								}
								if (guid == elemIdTarget)
								{
									telementType = telementType2;
									break;
								}
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946303608U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "{0}", new object[] { string.Format(CultureInfo.InvariantCulture, "Exception thrown while determining definition for Feature with ID '{0}': {2}.  Skipping this feature for element querying consideration.", new object[]
					{
						spfeatureDefinition.Id,
						"(unknown)",
						ex.ToString()
					}) });
					continue;
				}
				if (telementType != null)
				{
					break;
				}
			}
			return telementType;
		}

		// Token: 0x0600EE28 RID: 60968 RVA: 0x005D52E8 File Offset: 0x005D34E8
		internal static bool PatternMatchElementWithAttributes(SPElementDefinition elem, Dictionary<string, string> dictAttrPattern)
		{
			XmlNode xmlDefinition = elem.XmlDefinition;
			XmlAttributeCollection attributes = xmlDefinition.Attributes;
			bool flag = dictAttrPattern.ContainsKey("RegistrationType") && dictAttrPattern["RegistrationType"] == "ContentType";
			foreach (KeyValuePair<string, string> keyValuePair in dictAttrPattern)
			{
				XmlAttribute xmlAttribute = attributes[keyValuePair.Key];
				if (xmlAttribute == null)
				{
					return false;
				}
				if (flag && xmlAttribute.Name == "RegistrationId")
				{
					if (!keyValuePair.Value.StartsWith(xmlAttribute.Value))
					{
						return false;
					}
				}
				else if (xmlAttribute.Name == "RegistrationId" || xmlAttribute.Name == "TemplateName")
				{
					if (!xmlAttribute.Value.Equals(keyValuePair.Value, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
				}
				else if (xmlAttribute.Value != keyValuePair.Value)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600EE29 RID: 60969 RVA: 0x005D5408 File Offset: 0x005D3608
		internal static bool QueryForOneAttribute(string attributeName, string attributeValue, SPElementDefinition element)
		{
			XmlNode xmlDefinition = element.XmlDefinition;
			if (xmlDefinition == null)
			{
				SPUtility.ThrowArgumentExceptionWithTraceTag(892564848U, ULSCat.msoulscat_WSS_General, "element", typeof(ArgumentException));
			}
			XmlAttribute xmlAttribute = xmlDefinition.Attributes[attributeName];
			return xmlAttribute != null && xmlAttribute.Value == attributeValue;
		}

		// Token: 0x0600EE2A RID: 60970 RVA: 0x005D5460 File Offset: 0x005D3660
		internal static List<SPCustomActionElement> GetUserCustomActionsFromScope(SPSite site, SPWeb web, SPList list, string scopeAsString, CultureInfo culture)
		{
			List<SPCustomActionElement> list2 = null;
			if (string.IsNullOrEmpty(scopeAsString))
			{
				if (site != null)
				{
					SPUserCustomActionCollection userCustomActionsFromScope = SPElementProvider.GetUserCustomActionsFromScope(site, null, null, SPUserCustomActionScope.Site);
					if (userCustomActionsFromScope != null)
					{
						SPElementProvider.GetCustomActionElementsFromUserCustomActions(userCustomActionsFromScope.PeekAtUserCustomActions, culture, ref list2);
					}
				}
				if (web != null)
				{
					SPUserCustomActionCollection userCustomActionsFromScope2 = SPElementProvider.GetUserCustomActionsFromScope(null, web, null, SPUserCustomActionScope.Web);
					if (userCustomActionsFromScope2 != null)
					{
						SPElementProvider.GetCustomActionElementsFromUserCustomActions(userCustomActionsFromScope2.PeekAtUserCustomActions, culture, ref list2);
					}
				}
				if (list != null)
				{
					SPUserCustomActionCollection userCustomActionsFromScope3 = SPElementProvider.GetUserCustomActionsFromScope(null, null, list, SPUserCustomActionScope.List);
					if (userCustomActionsFromScope3 != null)
					{
						SPElementProvider.GetCustomActionElementsFromUserCustomActions(userCustomActionsFromScope3.PeekAtUserCustomActions, culture, ref list2);
					}
				}
			}
			else
			{
				SPUserCustomActionScope spuserCustomActionScope = SPUserCustomAction.StringToUserCustomActionScope(scopeAsString);
				SPUserCustomActionCollection userCustomActionsFromScope4 = SPElementProvider.GetUserCustomActionsFromScope(site, web, list, spuserCustomActionScope);
				if (userCustomActionsFromScope4 != null)
				{
					SPElementProvider.GetCustomActionElementsFromUserCustomActions(userCustomActionsFromScope4.PeekAtUserCustomActions, culture, ref list2);
				}
			}
			return list2;
		}

		// Token: 0x0600EE2B RID: 60971 RVA: 0x005D550C File Offset: 0x005D370C
		internal static List<SPCustomActionElement> GetWOPICustomActions(SPWeb web, SPList list)
		{
			List<SPCustomActionElement> list2 = null;
			try
			{
				if (web != null && list != null)
				{
					SPWOPIElementProvider.CreateCustomActionElements(web, list, ref list2);
				}
				else
				{
					ULS.SendTraceTag(6640992U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Monitorable, "GetWOPICustomAction - web or list is null, cannot get CustomActionElement.");
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(6640993U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "GetWOPICustomAction - web: {0}, List {1}, Exception: {2}", new object[] { web.Name, list.Title, ex });
			}
			return list2;
		}

		// Token: 0x0600EE2C RID: 60972 RVA: 0x005D5590 File Offset: 0x005D3790
		internal static List<SPCustomActionElement> GetCustomActionElementsFromUserCustomActions(List<SPUserCustomAction> listofUserCustomActions, CultureInfo culture, ref List<SPCustomActionElement> elements)
		{
			if (listofUserCustomActions != null && listofUserCustomActions.Count != 0)
			{
				foreach (SPUserCustomAction spuserCustomAction in listofUserCustomActions)
				{
					if (elements == null)
					{
						elements = new List<SPCustomActionElement>();
					}
					SPCustomActionElement spcustomActionElement = spuserCustomAction.CreateSPCustomActionElementFromSPUserCustomAction(culture);
					elements.Add(spcustomActionElement);
				}
			}
			return elements;
		}

		// Token: 0x0600EE2D RID: 60973 RVA: 0x005D5600 File Offset: 0x005D3800
		internal static SPUserCustomActionCollection GetUserCustomActionsFromScope(SPSite site, SPWeb web, SPList list, SPUserCustomActionScope scope)
		{
			SPUserCustomActionCollection spuserCustomActionCollection = null;
			switch (scope)
			{
			case SPUserCustomActionScope.Site:
				if (site == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892565044U, ULSCat.msoulscat_WSS_General, "site", typeof(ArgumentException));
				}
				spuserCustomActionCollection = site.GetUserCustomActionsIfExists();
				break;
			case SPUserCustomActionScope.Web:
				if (web == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892565100U, ULSCat.msoulscat_WSS_General, "web", typeof(ArgumentException));
				}
				spuserCustomActionCollection = web.GetUserCustomActionsIfExists();
				break;
			case SPUserCustomActionScope.List:
				if (list == null)
				{
					SPUtility.ThrowArgumentExceptionWithTraceTag(892565106U, ULSCat.msoulscat_WSS_General, "list", typeof(ArgumentException));
				}
				spuserCustomActionCollection = list.GetUserCustomActionsIfExists();
				break;
			default:
				SPUtility.ThrowArgumentExceptionWithTraceTag(892565345U, ULSCat.msoulscat_WSS_General, "The scope parameter is unknown", typeof(ArgumentException));
				break;
			}
			return spuserCustomActionCollection;
		}

		// Token: 0x0600EE2E RID: 60974 RVA: 0x005D56C4 File Offset: 0x005D38C4
		internal static List<SPFeatureDefinition> GetFeatureGuids(SPWeb web, string strScope, Type typeOfInterest)
		{
			List<SPFeatureDefinition> list = new List<SPFeatureDefinition>();
			if (!string.IsNullOrEmpty(strScope))
			{
				if (string.Compare("List", strScope, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return list;
				}
				switch (SPFeature.StringToScope(strScope))
				{
				case SPFeatureScope.Farm:
					SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, SPWebService.ContentService.Features, typeOfInterest, ref list);
					break;
				case SPFeatureScope.WebApplication:
					SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Site.WebApplication.Features, typeOfInterest, ref list);
					break;
				case SPFeatureScope.Site:
					SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Site.Features, typeOfInterest, ref list);
					break;
				case SPFeatureScope.Web:
					SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Features, typeOfInterest, ref list);
					break;
				}
			}
			else
			{
				SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Features, typeOfInterest, ref list);
				SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Site.Features, typeOfInterest, ref list);
				SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, web.Site.WebApplication.Features, typeOfInterest, ref list);
				SPFeature.AddFeatureIdsToList(Thread.CurrentThread.CurrentUICulture, web.Site.CompatibilityLevel, SPWebService.ContentService.Features, typeOfInterest, ref list);
			}
			return list;
		}

		// Token: 0x0600EE2F RID: 60975 RVA: 0x005D586C File Offset: 0x005D3A6C
		private List<SPControlElement> GetAllControlElements(SPWeb web)
		{
			if (this.m_lstctlelemAll == null)
			{
				List<SPControlElement> list = this.QueryForAllControlElements(web);
				list.Sort();
				this.m_lstctlelemAll = list;
			}
			return this.m_lstctlelemAll;
		}

		// Token: 0x04009569 RID: 38249
		private Hashtable m_CustomMenuItemTable = new Hashtable();

		// Token: 0x0400956A RID: 38250
		private List<Guid> m_ListsInCustomMenuItemTable = new List<Guid>();

		// Token: 0x0400956B RID: 38251
		private List<SPControlElement> m_lstctlelemAll;

		// Token: 0x0400956C RID: 38252
		private List<SPCustomActionElement> m_lstcaelemAllECBItems;

		// Token: 0x0400956D RID: 38253
		private List<Guid> m_listOfListScopedECBItemsFound;

		// Token: 0x0400956E RID: 38254
		private List<SPFeatureDefinition> m_listOfAllCustomActions;

		// Token: 0x0400956F RID: 38255
		private List<SPFeatureDefinition> m_listOfAllHideCustomActions;
	}
}
