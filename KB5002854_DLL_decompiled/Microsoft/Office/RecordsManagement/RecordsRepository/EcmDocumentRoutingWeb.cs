using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.DocumentSets;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.RecordsRepository;

public class EcmDocumentRoutingWeb
{
	internal enum EcmDocumentRouterVersioningOptions
	{
		UseSharePointVersioning,
		AppendUniqueSuffixes
	}

	internal const string DropOffZoneRoutingForm = "DropOffZoneRoutingForm";

	internal const string WebServiceLeafUrl = "/_vti_bin/OfficialFile.asmx";

	private const int defaultStaleContentTimeLimit = 3;

	private const int defaultFolderMaxCount = 2000;

	private const string RouterManagerProperty = "_routerManagerEmail";

	private const string RouterVersioning = "_routerVersioning";

	private const string RouterSaveAuditLogs = "_routerSaveAuditLogs";

	private const string RouterPartitionFolders = "_routerPartitionFolders";

	private const string RouterFolderItemMax = "_routerFolderItemMax";

	private const string RouterFolderNameFormat = "_routerFolderNameFormat";

	private const string RouterEnableDirectSave = "_routerEnableDirectSave";

	private const string RouterEnableCrossSiteRouting = "_routerEnableCrossSiteRouting";

	private const string RouterPreRuleRouterName = "_routerPreRuleRouterName";

	private const string RouterEmailForProblems = "_routerEmailForProblems";

	private const string RouterEmailForStaleContent = "_routerEmailForStaleContent";

	private const string RouterStaleContentThreshold = "_routerStaleContentThreshold";

	private const string RouterAutoFolderSettings = "_routerAutoFolderSettings";

	private const string RouterEnforceRoutingProperty = "client_routerEnforceRouting";

	private const string DocumentCTAlreadyCleared = "_documentCTAlreadyCleared";

	internal const char RouterOwnerLoginNameSeparator = ',';

	private SPWeb myWeb;

	private bool isRoutingEnabled;

	private bool isEmailRoutingEnabled;

	private bool routingEnabledBoolReady;

	private bool emailRoutingEnabledBoolReady;

	private SPList routingRuleList;

	private SPList submittedEmailRecordsList;

	private string dropOffZoneUrl;

	private SPList dropOffZone;

	private EcmDocumentRouter router;

	private EcmDocumentRouterRuleCollection cachedRuleList;

	private EcmDocumentRouterRuleCollection uncachedRuleList;

	private string routerOwners;

	private bool versioningOptionReady;

	private EcmDocumentRouterVersioningOptions versioningOption;

	private bool saveAuditLogsReady;

	private bool saveAuditLogs;

	private bool enableDirectSaveReady;

	private bool enableDirectSave = true;

	private bool enableCrossSiteRoutingReady;

	private bool enableCrossSiteRouting;

	private bool emailWhenRoutingProblemsReady;

	private bool emailWhenRoutingProblems = true;

	private bool emailForStaleContentReady;

	private bool emailForStaleContent = true;

	private int staleContentTimeLimit = -1;

	private DocumentRouterAutoFolderSettings autoFolderSettingsProperty;

	private bool isDirty;

	private bool enforceRoutingReady;

	private bool enforceRouting = true;

	internal SPWeb ContextWeb => myWeb;

	public bool IsRoutingEnabled
	{
		get
		{
			if (!routingEnabledBoolReady)
			{
				isRoutingEnabled = Microsoft.Office.DocumentManagement.CommonUtility.RoutingHelpers.IsRoutingEnabledInWeb(myWeb);
				routingEnabledBoolReady = true;
			}
			return isRoutingEnabled;
		}
	}

	public bool IsEmailRoutingEnabled
	{
		get
		{
			if (!emailRoutingEnabledBoolReady)
			{
				if (IsRoutingEnabled)
				{
					SPFeature val = null;
					if (myWeb.Features != null)
					{
						val = myWeb.Features[DlcFeatureIds.EmailRouting];
						isEmailRoutingEnabled = val != null;
						if (isEmailRoutingEnabled)
						{
							submittedEmailRecordsList = Utility.UniqueListManager.GetList("EmailSubmittedRecordsListID", myWeb, fThrowIfNotFound: true);
						}
					}
				}
				else
				{
					isEmailRoutingEnabled = false;
				}
				emailRoutingEnabledBoolReady = true;
			}
			return isEmailRoutingEnabled;
		}
	}

	internal EcmDocumentRouterRuleCollection CachedOrUncachedRuleList
	{
		get
		{
			if (uncachedRuleList != null)
			{
				return uncachedRuleList;
			}
			return ElevatedCachedRuleList;
		}
	}

	internal EcmDocumentRouterRuleCollection ElevatedCachedRuleList
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected O, but got Unknown
			ElevatedSiteAndWebProcessor val = null;
			if (cachedRuleList == null)
			{
				SPSite site = ContextWeb.Site;
				SPWeb contextWeb = ContextWeb;
				if (val == null)
				{
					val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElevated, SPWeb webElevated, bool isNewUserToken)
					{
						EcmDocumentRoutingWeb edrWeb = this;
						if (isNewUserToken)
						{
							edrWeb = new EcmDocumentRoutingWeb(webElevated);
						}
						cachedRuleList = EcmDocumentRouterRuleCache.GetRulesForWeb(edrWeb);
					};
				}
				CommonUtilities.RunWithElevatedSiteAndWebEx(site, contextWeb, true, false, val);
			}
			return cachedRuleList;
		}
	}

	internal string WebServiceUrl
	{
		get
		{
			string text = CommonUtilities.ConcatUrls(myWeb.ServerRelativePath.DecodedUrl, "/_vti_bin/OfficialFile.asmx");
			return myWeb.Site.MakeFullUrl(text);
		}
	}

	internal string RoutingWebEmailAddress
	{
		get
		{
			SPIncomingEmailService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<SPIncomingEmailService>(string.Empty);
			if (IsEmailRoutingEnabled && SubmittedEmailRecordsList != null && (SPPersistedObject)(object)value != (SPPersistedObject)null)
			{
				return SubmittedEmailRecordsList.EmailAlias + "@" + value.ServerDisplayAddress;
			}
			return string.Empty;
		}
	}

	public EcmDocumentRouterRuleCollection RoutingRuleCollection
	{
		get
		{
			if (uncachedRuleList == null)
			{
				uncachedRuleList = new EcmDocumentRouterRuleCollection(this, forCaching: false);
			}
			return uncachedRuleList;
		}
	}

	internal SPList RoutingRuleList
	{
		get
		{
			if (IsRoutingEnabled && routingRuleList == null)
			{
				routingRuleList = EcmCommonUrls.GetList(myWeb, EcmCommonUrls.Id.RoutingRules);
			}
			return routingRuleList;
		}
	}

	internal SPList SubmittedEmailRecordsList => submittedEmailRecordsList;

	public EcmDocumentRouter Router
	{
		get
		{
			if (IsRoutingEnabled && router == null)
			{
				router = new EcmDocumentRouter(this);
			}
			return router;
		}
	}

	internal string RouterOwners
	{
		get
		{
			if (string.IsNullOrEmpty(routerOwners))
			{
				routerOwners = ((StringDictionary)(object)myWeb.Properties)["_routerManagerEmail"];
			}
			return routerOwners;
		}
		set
		{
			routerOwners = value;
			SetWebPropertyAndDirtyBitIfAppropriate("_routerManagerEmail", value);
		}
	}

	internal string[] RouterOwnerEmailAddresses
	{
		get
		{
			//IL_0062: Expected O, but got Unknown
			string text = RouterOwners;
			string[] array = text.Split(',');
			string[] array2 = new string[array.Length];
			int num = 0;
			string[] array3 = array;
			foreach (string text2 in array3)
			{
				try
				{
					SPUser val = myWeb.AllUsers[text2];
					if (val != null)
					{
						array2[num] = val.Email;
						num++;
					}
				}
				catch (SPException ex)
				{
					SPException ex2 = ex;
					ULS.SendTraceTag(1701918774u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Router owner {0} was not found in {1}: {2}", text2, myWeb.Url, ((Exception)(object)ex2).Message);
				}
			}
			return array2;
		}
	}

	internal EcmDocumentRouterVersioningOptions Versioning
	{
		get
		{
			if (!versioningOptionReady)
			{
				string value = ((StringDictionary)(object)myWeb.Properties)["_routerVersioning"];
				if (!string.IsNullOrEmpty(value))
				{
					versioningOption = (EcmDocumentRouterVersioningOptions)Enum.Parse(typeof(EcmDocumentRouterVersioningOptions), value);
				}
				versioningOptionReady = true;
			}
			return versioningOption;
		}
		set
		{
			versioningOption = value;
			versioningOptionReady = true;
			SetWebPropertyAndDirtyBitIfAppropriate("_routerVersioning", value.ToString());
		}
	}

	internal bool SaveAuditLogs
	{
		get
		{
			if (!saveAuditLogsReady)
			{
				string value = ((StringDictionary)(object)myWeb.Properties)["_routerSaveAuditLogs"];
				if (!string.IsNullOrEmpty(value))
				{
					saveAuditLogs = bool.Parse(value);
				}
				saveAuditLogsReady = true;
			}
			return saveAuditLogs;
		}
		set
		{
			saveAuditLogs = value;
			saveAuditLogsReady = true;
			SetWebPropertyAndDirtyBitIfAppropriate("_routerSaveAuditLogs", value.ToString());
		}
	}

	internal DocumentRouterAutoFolderSettings AutoFolderSettings
	{
		get
		{
			if (autoFolderSettingsProperty == null)
			{
				string text = ((StringDictionary)(object)myWeb.Properties)["_routerAutoFolderSettings"];
				if (string.IsNullOrEmpty(text))
				{
					autoFolderSettingsProperty = new DocumentRouterAutoFolderSettings();
				}
				else
				{
					autoFolderSettingsProperty = DocumentRouterAutoFolderSettings.CreateAutoFolderSettings(text);
				}
			}
			if (string.IsNullOrEmpty(autoFolderSettingsProperty.AutoFolderFolderNameFormat))
			{
				autoFolderSettingsProperty.AutoFolderFolderNameFormat = Utility.GetResourceString(PolicyResourceManager.Ids.DocumentRouterSettings_AutoFolder_DefaultFolderName);
			}
			return autoFolderSettingsProperty;
		}
	}

	internal int StaleContentTimeLimitInDays
	{
		get
		{
			if (staleContentTimeLimit < 0)
			{
				staleContentTimeLimit = 3;
				string text = ((StringDictionary)(object)myWeb.Properties)["_routerStaleContentThreshold"];
				if (!string.IsNullOrEmpty(text))
				{
					staleContentTimeLimit = int.Parse(text, CultureInfo.InvariantCulture);
				}
			}
			return staleContentTimeLimit;
		}
		set
		{
			staleContentTimeLimit = value;
			SetWebPropertyAndDirtyBitIfAppropriate("_routerStaleContentThreshold", value.ToString(CultureInfo.InvariantCulture));
		}
	}

	internal bool EnableDirectSave
	{
		get
		{
			if (!enableDirectSaveReady)
			{
				string value = ((StringDictionary)(object)myWeb.Properties)["_routerEnableDirectSave"];
				if (!string.IsNullOrEmpty(value))
				{
					enableDirectSave = bool.Parse(value);
				}
				enableDirectSaveReady = true;
			}
			return enableDirectSave;
		}
		set
		{
			enableDirectSave = value;
			enableDirectSaveReady = true;
			SetWebPropertyAndDirtyBitIfAppropriate("_routerEnableDirectSave", value.ToString());
		}
	}

	internal bool EnableCrossSiteRouting
	{
		get
		{
			if (!enableCrossSiteRoutingReady)
			{
				string value = ((StringDictionary)(object)myWeb.Properties)["_routerEnableCrossSiteRouting"];
				if (!string.IsNullOrEmpty(value))
				{
					enableCrossSiteRouting = bool.Parse(value);
				}
				enableCrossSiteRoutingReady = true;
			}
			return enableCrossSiteRouting;
		}
		set
		{
			enableCrossSiteRouting = value;
			enableCrossSiteRoutingReady = true;
			SetWebPropertyAndDirtyBitIfAppropriate("_routerEnableCrossSiteRouting", value.ToString());
		}
	}

	internal bool EmailOwnerWhenProblemsExist
	{
		get
		{
			if (!emailWhenRoutingProblemsReady)
			{
				string value = ((StringDictionary)(object)myWeb.Properties)["_routerEmailForProblems"];
				if (!string.IsNullOrEmpty(value))
				{
					emailWhenRoutingProblems = bool.Parse(value);
				}
				emailWhenRoutingProblemsReady = true;
			}
			return emailWhenRoutingProblems;
		}
		set
		{
			emailWhenRoutingProblems = value;
			emailWhenRoutingProblemsReady = true;
			SetWebPropertyAndDirtyBitIfAppropriate("_routerEmailForProblems", value.ToString());
		}
	}

	internal bool EmailOwnerWhenContentStale
	{
		get
		{
			if (!emailForStaleContentReady)
			{
				string value = ((StringDictionary)(object)myWeb.Properties)["_routerEmailForStaleContent"];
				if (!string.IsNullOrEmpty(value))
				{
					emailForStaleContent = bool.Parse(value);
				}
				emailForStaleContentReady = true;
			}
			return emailForStaleContent;
		}
		set
		{
			emailForStaleContent = value;
			emailForStaleContentReady = true;
			SetWebPropertyAndDirtyBitIfAppropriate("_routerEmailForStaleContent", value.ToString());
		}
	}

	public string DropOffZoneUrl
	{
		get
		{
			if (dropOffZoneUrl == null)
			{
				SPResourcePath val = myWeb.Site.MakeFullUrl(DropOffZone.RootFolder.ServerRelativePath);
				dropOffZoneUrl = val.DecodedUrl;
			}
			return dropOffZoneUrl;
		}
	}

	public SPList DropOffZone
	{
		get
		{
			if (dropOffZone == null)
			{
				dropOffZone = EcmCommonUrls.GetList(myWeb, EcmCommonUrls.Id.DropOffZone);
			}
			return dropOffZone;
		}
	}

	internal SPDocumentLibrary DropOffZoneDocLib
	{
		get
		{
			SPList obj = DropOffZone;
			return (SPDocumentLibrary)(object)((obj is SPDocumentLibrary) ? obj : null);
		}
	}

	internal bool EnforceRouting
	{
		get
		{
			if (!enforceRoutingReady)
			{
				string value = ((StringDictionary)(object)myWeb.Properties)["client_routerEnforceRouting"];
				if (!string.IsNullOrEmpty(value))
				{
					enforceRouting = bool.Parse(value);
				}
				enforceRoutingReady = true;
			}
			return enforceRouting;
		}
		set
		{
			enforceRouting = value;
			enforceRoutingReady = true;
			SetWebPropertyAndDirtyBitIfAppropriate("client_routerEnforceRouting", value.ToString());
		}
	}

	internal SPGroup OfficialFileSubmittersGroup => GetOFUGroup(myWeb);

	public EcmDocumentRoutingWeb(SPWeb web)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		myWeb = web;
		ULS.SendTraceTag(1902537325u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: Routing Web created; this.Enabled={0} ", isRoutingEnabled.ToString());
	}

	private void SetWebPropertyAndDirtyBitIfAppropriate(string propertyKey, string propertyValue)
	{
		string text = ((StringDictionary)(object)myWeb.Properties)[propertyKey];
		if (text != propertyValue)
		{
			((StringDictionary)(object)myWeb.Properties)[propertyKey] = propertyValue;
			isDirty = true;
		}
	}

	internal static SPGroup GetOFUGroup(SPWeb web)
	{
		SPGroupCollection siteGroups = web.SiteGroups;
		string text = ((StringDictionary)(object)web.Properties)["_dlc_RepositoryUsersGroup"];
		SPGroup result = null;
		if (!string.IsNullOrEmpty(text))
		{
			result = siteGroups.GetByID(int.Parse(text, NumberFormatInfo.InvariantInfo));
		}
		return result;
	}

	internal static bool IsCurrentUserAllowedToSubmit(SPWeb web, SPListItem item)
	{
		if (web == null)
		{
			return false;
		}
		if (item != null)
		{
			SPSite site = web.Site;
			SPSite site2 = item.Web.Site;
			if (((SPPersistedObject)site2.WebApplication).Id == ((SPPersistedObject)site.WebApplication).Id)
			{
				if (site2.WebApplication.ScopeExternalConnectionsToSiteSubscriptions)
				{
					if (site2.SiteSubscription != null && site.SiteSubscription != null)
					{
						return site2.SiteSubscription.Id == site.SiteSubscription.Id;
					}
					if (site2.SiteSubscription == null)
					{
						return site.SiteSubscription == null;
					}
					return false;
				}
				return true;
			}
		}
		return IsSubmitter(web);
	}

	private static bool IsSubmitter(SPWeb web)
	{
		if (web == null)
		{
			return false;
		}
		bool result = false;
		try
		{
			string text = ((StringDictionary)(object)web.Properties)["_dlc_RepositoryUsersGroup"];
			if (!string.IsNullOrEmpty(text))
			{
				result = web.IsCurrentUserMemberOfGroup(int.Parse(text, NumberFormatInfo.InvariantInfo));
			}
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1668117817u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: User does not have permissions to submit to this site. Exception: {0}", ex.Message);
			result = false;
		}
		return result;
	}

	internal static string GetListItemEditPropertiesUrl(SPListItem item)
	{
		return PublishingObjectStatus.GetUrlForListItemEditPage(item, false, false);
	}

	internal static string GetUrlForListItemEditPage(string itemId, string RootFolderUrl, string webUrl, bool editMode)
	{
		StringBuilder stringBuilder = new StringBuilder();
		string text = SPUrlUtility.CombineUrl(webUrl, RootFolderUrl);
		stringBuilder.Append(editMode ? "Forms/EditForm.aspx" : "Forms/DispForm.aspx");
		stringBuilder.AppendFormat("?ID={0}", SPHttpUtility.UrlKeyValueEncode(itemId));
		return SPUrlUtility.CombineUrl(text, stringBuilder.ToString());
	}

	internal bool AddRule(EcmDocumentRouterRule rule, out int newItemId)
	{
		newItemId = 0;
		string text = ((rule != null && rule.Name != null) ? rule.Name : "<null>");
		ULS.SendTraceTag(1902537335u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: AddRule() invoked, rule.Name={0} ", text);
		if (!IsRoutingEnabled)
		{
			ULS.SendTraceTag(1902537336u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: AddRule() failed, because routing is not enabled on this SPWeb, rule.Name={0} ", text);
			return false;
		}
		SPList val = RoutingRuleList;
		SPListItem val2 = val.AddItem();
		newItemId = ((SPItem)val2).ID;
		ULS.SendTraceTag(2004449400u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: AddRule() has created new list item, UpdateRule will be called. rule.Name={0} ", text);
		return UpdateRuleListItem(val2, rule);
	}

	internal bool UpdateRule(EcmDocumentRouterRule rule, SPListItem ruleToUpdate)
	{
		string text = ((ruleToUpdate != null && ruleToUpdate.Name != null) ? ruleToUpdate.Name : "<null>");
		ULS.SendTraceTag(1902537570u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: UpdateRule() invoked, rule.Name={0} ", text);
		if (!IsRoutingEnabled)
		{
			ULS.SendTraceTag(1902537571u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: UpdateRule() failed, because routing is not enabled on this SPWeb, rule.Name={0} ", text);
			return false;
		}
		MonitoredScopeWrapper monitoredScopeWrapper = new MonitoredScopeWrapper("Update Routing Rule", 3000u, 200, -1);
		SPMonitoredScope val = monitoredScopeWrapper.CreateScope();
		try
		{
			return UpdateRuleListItem(ruleToUpdate, rule);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	internal bool RemoveRule(SPListItem ruleToUpdate)
	{
		string text = ((ruleToUpdate != null && ruleToUpdate.Name != null) ? ruleToUpdate.Name : "<null>");
		ULS.SendTraceTag(2004449634u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: RemoveRule() invoked, rule.Name={0} ", text);
		if (!IsRoutingEnabled)
		{
			ULS.SendTraceTag(2004449635u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: RemoveRule() failed, because routing is not enabled on this SPWeb, rule.Name={0} ", text);
			return false;
		}
		((SPItem)ruleToUpdate).Delete();
		ULS.SendTraceTag(2004449636u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: RemoveRule() succeeded, rule.Name={0} ", text);
		return true;
	}

	private bool UpdateRuleListItem(SPListItem ruleItem, EcmDocumentRouterRule rule)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		if (rule != null && rule.Properties != null && rule.Properties.Keys != null)
		{
			ElevatedSiteAndWebProcessor val = null;
			string ruleName = ((!string.IsNullOrEmpty(rule.Name)) ? rule.Name : "<null>");
			SPContentType submittedContentType = rule.SubmittedContentType;
			RoutableContentType originalRoutableContentType = rule.RoutableSubmittedContentType;
			SPContentTypeId id = submittedContentType.Id;
			bool bIsDocSet = ((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.DocumentSet);
			rule.UpdateAutoFolderSettings();
			SPList val2 = DropOffZone;
			RoutableContentType rct = rule.RoutableSubmittedContentType;
			SPContentType val3 = val2.ContentTypes[rct.LocalizedName];
			if (val3 == null)
			{
				SPContentTypeId val4 = default(SPContentTypeId);
				((SPContentTypeId)(ref val4))._002Ector(rct.ID);
				val3 = val2.ContentTypes[val4];
			}
			if (val3 == null || val3.EditFormTemplateName != "DropOffZoneRoutingForm" || bIsDocSet)
			{
				myWeb.ValidateFormDigest();
				SPSite site = myWeb.Site;
				SPWeb obj = myWeb;
				if (val == null)
				{
					val = (ElevatedSiteAndWebProcessor)delegate(SPSite elevatedSite, SPWeb elevatedWeb, bool isNewUserToken)
					{
						//IL_0293: Unknown result type (might be due to invalid IL or missing references)
						//IL_011d: Unknown result type (might be due to invalid IL or missing references)
						//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
						ULS.SendTraceTag(6136858u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Updating rule item {0}", ruleName);
						if (elevatedWeb == null)
						{
							ULS.SendTraceTag(6136859u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "elevatedWeb is null");
						}
						EcmDocumentRoutingWeb ecmDocumentRoutingWeb = new EcmDocumentRoutingWeb(elevatedWeb);
						try
						{
							SPList val5 = ecmDocumentRoutingWeb.DropOffZone;
							if (val5 == null)
							{
								ULS.SendTraceTag(6136860u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "elevatedDoz is null");
							}
							bIsDocSet = AdjustSubmittedContentTypeForDocumentSet(elevatedWeb, rule);
							if (bIsDocSet)
							{
								if (rule == null)
								{
									ULS.SendTraceTag(6136861u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "rule is null");
								}
								rct = rule.RoutableSubmittedContentType;
								if (originalRoutableContentType.LocalizedName == null)
								{
									ULS.SendTraceTag(6333081u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "originalRoutableContentType LocalizedName is null");
								}
								SPContentType val6 = val5.ContentTypes[originalRoutableContentType.LocalizedName];
								if (val6 == null)
								{
									SPContentTypeId val7 = default(SPContentTypeId);
									((SPContentTypeId)(ref val7))._002Ector(originalRoutableContentType.ID);
									SPContentType val8 = elevatedWeb.AvailableContentTypes[val7];
									if (val8 == null)
									{
										ULS.SendTraceTag(6333082u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Failed to get elevatedSourceDocSetCT by Id: {0}", originalRoutableContentType.ID);
										val8 = elevatedWeb.AvailableContentTypes[originalRoutableContentType.LocalizedName];
										if (val8 == null)
										{
											ULS.SendTraceTag(6333083u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "elevatedSourceDocSetCT is null. Failed to get by localized name:", originalRoutableContentType.LocalizedName);
										}
									}
									ULS.SendTraceTag(1651079481u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: the Drop-Off Zone does not have the docset content type associated with this rule: {0}", val8.Name);
									bool flag = (val8.ParentWeb.AllowUnsafeUpdates = true);
									bool allowUnsafeUpdates = flag;
									val6 = val5.ContentTypes.Add(val8);
									if (val6 == null)
									{
										ULS.SendTraceTag(6333084u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "elevatedDocSetCT is null.");
									}
									val8.ParentWeb.AllowUnsafeUpdates = allowUnsafeUpdates;
									ULS.SendTraceTag(1651079728u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: the content type {0} has been added to the Drop-Off Zone", val6.Name);
								}
							}
							if (rct == null)
							{
								ULS.SendTraceTag(6136862u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "rct is null");
							}
							SPContentType val9 = val5.ContentTypes[rct.LocalizedName];
							SPContentTypeId val10 = default(SPContentTypeId);
							((SPContentTypeId)(ref val10))._002Ector(rct.ID);
							if (val9 == null)
							{
								val9 = val5.ContentTypes[val10];
							}
							if (val9 == null)
							{
								SPContentType val11 = elevatedWeb.AvailableContentTypes[rct.LocalizedName];
								if (val11 == null)
								{
									val11 = elevatedWeb.AvailableContentTypes[val10];
									if (val11 == null)
									{
										ULS.SendTraceTag(6333085u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "elevatedSourceCT is null");
									}
								}
								ULS.SendTraceTag(1902537585u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: the Drop-Off Zone does not have the content type associated with this rule: {0}", rule.ContentTypeString);
								if (val5.ContentTypes == null)
								{
									ULS.SendTraceTag(6136863u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "elevatedDoz.ContentTypes is null");
								}
								val9 = val5.ContentTypes.Add(val11);
								SPFolder rootFolder = val5.RootFolder;
								if (rootFolder == null)
								{
									ULS.SendTraceTag(6136864u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "elevatedFolder is null");
								}
								IList<SPContentType> uniqueContentTypeOrder = rootFolder.UniqueContentTypeOrder;
								if (uniqueContentTypeOrder != null)
								{
									rootFolder.UniqueContentTypeOrder = new List<SPContentType>(uniqueContentTypeOrder) { val9 };
									rootFolder.Update();
								}
								ULS.SendTraceTag(1902537586u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: the content type {0} has been added to the Drop-Off Zone", rule.ContentTypeString);
							}
							if (val9 == null)
							{
								ULS.SendTraceTag(6136865u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "elevatedCT is null");
							}
							if (val9.EditFormTemplateName != "DropOffZoneRoutingForm")
							{
								val9.Sealed = false;
								val9.ReadOnly = false;
								val9.EditFormTemplateName = "DropOffZoneRoutingForm";
								val9.Update(false, true);
								ULS.SendTraceTag(1902537587u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: the appropriate Edit Form has been associated to content type {0} in the Drop-Off Zone", rule.ContentTypeString);
								ClearOutDefaultDocumentContentTypeIfFirstTime(val5, val9, ecmDocumentRoutingWeb.RoutingRuleList);
							}
							ULS.SendTraceTag(6136866u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Updated rule item {0}", ruleName);
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(6333086u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Failed to update rule {0}.Exception: {1}", rule.Name, ex);
							throw;
						}
					};
				}
				CommonUtilities.RunWithElevatedSiteAndWebEx(site, obj, true, false, val);
			}
			foreach (object key in rule.Properties.Keys)
			{
				object obj2 = rule.Properties[key];
				string text = ((obj2 != null) ? obj2.ToString() : string.Empty);
				((SPItem)ruleItem)[key.ToString()] = text;
			}
			ruleItem[SPBuiltInFieldId.ContentTypeId] = DlcContentTypeIds.RoutingRule;
			ruleItem[SPBuiltInFieldId.Title] = ((SPItem)ruleItem)[RouterFieldNames.RoutingRuleName];
			ULS.SendTraceTag(2004449639u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: UpdateRule() has set all properties on the list item, rule.Name={0}", ruleName);
			((SPItem)ruleItem).Update();
			ULS.SendTraceTag(1902537584u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: UpdateRule() has successfully updated the rule, rule.Name={0}", ruleName);
			return true;
		}
		if (rule == null)
		{
			ULS.SendTraceTag(1902537589u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "{0}", "Routing Engine: UpdateRule() failed, because this rule is null");
		}
		else if (rule.Properties == null)
		{
			ULS.SendTraceTag(1902537590u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "{0}", "Routing Engine: UpdateRule() failed, because this rule has a null property set");
		}
		else if (rule.Properties.Keys == null)
		{
			ULS.SendTraceTag(1902537591u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "{0}", "Routing Engine: UpdateRule() failed, because this rule has no properties");
		}
		return false;
	}

	private static bool AdjustSubmittedContentTypeForDocumentSet(SPWeb web, EcmDocumentRouterRule rule)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		SPContentType submittedContentType = rule.SubmittedContentType;
		SPContentTypeId id = submittedContentType.Id;
		if (((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.DocumentSet))
		{
			DocumentSetTemplate documentSetTemplate = DocumentSetTemplate.GetDocumentSetTemplate(submittedContentType);
			if (!rule.RouteToExternalLocation)
			{
				SPList list = web.GetList(rule.TargetPath);
				DocumentSet.ProvisionListForDocSet(list, documentSetTemplate);
			}
			SPContentType val = DocumentSet.GetShadowFromDocSetContentType(web, submittedContentType);
			if (val == null)
			{
				val = DocumentSet.CreateDocSetShadowContentType(web, submittedContentType);
			}
			string[] array = null;
			if (!string.IsNullOrEmpty(rule.Aliases))
			{
				array = rule.Aliases.Split(EcmDocumentRouterRule.ContentTypeNameSeparatorChar);
			}
			else
			{
				RoutableContentType fromString = RoutableContentType.GetFromString(rule.ContentTypeString);
				array = new string[1] { fromString.LocalizedName };
			}
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!flag)
				{
					stringBuilder.Append(EcmDocumentRouterRule.ContentTypeNameSeparatorChar);
				}
				stringBuilder.Append(text);
				if (flag)
				{
					SPContentType val2 = web.AvailableContentTypes[text];
					if (val2 != null)
					{
						SPContentType shadowFromDocSetContentType = DocumentSet.GetShadowFromDocSetContentType(web, val2);
						if (shadowFromDocSetContentType != null)
						{
							stringBuilder.Append(EcmDocumentRouterRule.ContentTypeNameSeparatorChar);
							stringBuilder.Append(shadowFromDocSetContentType.Name);
						}
					}
				}
				flag = false;
			}
			rule.Aliases = stringBuilder.ToString();
			rule.SubmittedContentType = val;
			return true;
		}
		return false;
	}

	private static void ClearOutDefaultDocumentContentTypeIfFirstTime(SPList dropOffZone, SPContentType addedCT, SPList routingList)
	{
		//IL_011c: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			SPFolder rootFolder = dropOffZone.RootFolder;
			if ((rootFolder.Properties.ContainsKey("_documentCTAlreadyCleared") && !(rootFolder.Properties["_documentCTAlreadyCleared"].ToString() != true.ToString())) || routingList.ItemCount != 0)
			{
				return;
			}
			if (addedCT.Parent.Id != SPBuiltInContentTypeId.Document)
			{
				foreach (SPContentType item in (SPBaseCollection)dropOffZone.ContentTypes)
				{
					SPContentType val = item;
					if (val.Parent.Id == SPBuiltInContentTypeId.Document)
					{
						dropOffZone.ContentTypes.Delete(val.Id);
						dropOffZone.Update();
						ULS.SendTraceTag(963929718u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "{0}", "Routing Engine: Removed default content type from Drop Off Library.");
					}
				}
			}
			rootFolder.Properties["_documentCTAlreadyCleared"] = true.ToString();
			rootFolder.Update();
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendTraceTag(963929719u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Could not remove existing content type from Drop Off Library.  Exception message: {0}", ((Exception)(object)ex2).Message);
		}
	}

	internal void Update()
	{
		if (isDirty || AutoFolderSettings.IsDirty)
		{
			ULS.SendTraceTag(845509730u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "{0}", "Routing Engine: Web.Update() did work because there were changes");
			if (autoFolderSettingsProperty != null)
			{
				((StringDictionary)(object)myWeb.Properties)["_routerAutoFolderSettings"] = autoFolderSettingsProperty.ToString();
			}
			myWeb.Properties.Update();
			isDirty = false;
			AutoFolderSettings.IsDirty = false;
		}
		ULS.SendTraceTag(845509731u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "{0}", "Routing Engine: Web.Update(): Nothing changed");
	}

	internal void ProcessWaitingFiles(TimerJobUtility tju)
	{
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		if (tju == null)
		{
			throw new ArgumentNullException("tju");
		}
		SPList doz = null;
		if (IsRoutingEnabled)
		{
			try
			{
				doz = DropOffZone;
				if (!doz.NoCrawl)
				{
					doz.NoCrawl = true;
					doz.Update();
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(1668118064u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Could not get Drop off zone list for {0}. Ensure it has not been deleted or re-activate the content organizer feature from the site features list: {1}: {2}", myWeb.Url, ex.Message, ex.StackTrace);
				doz = null;
			}
			if (doz != null)
			{
				SPMonitoredScope val = new SPMonitoredScope("Process Waiting Files in web: " + myWeb.Url, (uint)(3000uL * (ulong)doz.ItemCount), (ISPScopedPerformanceMonitor[])(object)new ISPScopedPerformanceMonitor[0]);
				try
				{
					bool isModerationEnabled = doz.EnableModeration;
					int failedItemCount = 0;
					StringCollection failedItemViewForms = new StringCollection();
					string dispFormUrlFormat = SPUrlUtility.CombineUrl(DropOffZoneUrl, "/Forms/DispForm.aspx?ID={0}");
					SPQuery val2 = new SPQuery();
					val2.Query = ContentIterator.ItemEnumerationOrderByPath;
					val2.ViewFields = ContentIterator.ItemCoreViewFields;
					tju.ProcessListItems(doz, val2, fIterateInReverseOrder: true, delegate(SPListItem minimalItem)
					{
						//IL_0028: Unknown result type (might be due to invalid IL or missing references)
						//IL_002e: Invalid comparison between Unknown and I4
						SPListItem itemById = doz.GetItemById(((SPItem)minimalItem).ID);
						if (itemById.File != null)
						{
							if ((int)itemById.File.CheckOutType == 2)
							{
								if (!ProcessWaitingFile(itemById, isModerationEnabled))
								{
									failedItemCount++;
									if (failedItemCount < 10)
									{
										failedItemViewForms.Add(string.Format(CultureInfo.InvariantCulture, dispFormUrlFormat, new object[1] { ((SPItem)itemById).ID.ToString(NumberFormatInfo.InvariantInfo) }));
									}
								}
							}
							else
							{
								ULS.SendTraceTag(1633760569u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Routing Engine: ProcessWaitingFiles : {0} cannot be routed because it checked out.", itemById.Url);
							}
						}
					}, delegate(SPListItem item, Exception e)
					{
						ULSEvent.eventDlcRtgProcessingFailedItem_ss.Send(item.Url, e.ToString());
						return false;
					});
					if (tju.ShouldCancel(IterationGranularity.Web))
					{
						return;
					}
					bool flag = false;
					DateTime utcNow = DateTime.UtcNow;
					int staleContentTimeLimitInDays = StaleContentTimeLimitInDays;
					List<string> list = new List<string>();
					SPDocumentLibrary dropOffZoneDocLib = DropOffZoneDocLib;
					IList<SPCheckedOutFile> checkedOutFiles = dropOffZoneDocLib.CheckedOutFiles;
					foreach (SPCheckedOutFile item in checkedOutFiles)
					{
						string checkedOutByEmail = item.CheckedOutByEmail;
						if (!list.Contains(checkedOutByEmail))
						{
							list.Add(checkedOutByEmail);
						}
						if (item.TimeLastModified.AddDays(staleContentTimeLimitInDays) < utcNow)
						{
							flag = true;
						}
					}
					foreach (string item2 in list)
					{
						SendEmailForCheckedOutFile(item2);
					}
					if (flag)
					{
						SendEmailForStaleCheckedOutFiles(staleContentTimeLimitInDays);
					}
					if (failedItemCount > 0)
					{
						SendEmailForInadequateRules(failedItemCount, failedItemViewForms);
					}
					return;
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			string url = myWeb.Url;
			ULSEvent.eventDropOffZoneJobDropOffZoneCantBeFound_s.Send(url);
		}
		else
		{
			string url2 = myWeb.Url;
			ULSEvent.eventDropOffZoneJobRoutingNotEnabled_s.Send(url2);
		}
	}

	internal bool ProcessWaitingFile(SPListItem item, bool isModerationEnabled)
	{
		//IL_0085: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (item == null)
		{
			throw new ArgumentException();
		}
		bool result = false;
		if (isModerationEnabled && (item.ModerationInformation == null || (int)item.ModerationInformation.Status != 0))
		{
			ULS.SendTraceTag(926036598u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Verbose, "Didn't route file {0} because it is not approved.", item.Url);
			return result;
		}
		try
		{
			try
			{
				string routedDestination = string.Empty;
				Microsoft.Office.DocumentManagement.CommonUtility.EnsureSiteUsers(item);
				result = Router.RouteFileToFinalLocationNowAsSystem(item, myWeb, myWeb.CurrentUser, string.Empty, out routedDestination, out var _);
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(2004449644u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Monitorable, "There was an error when routing file {0}: {1}", item.Url, ((Exception)(object)ex2).Message);
			}
			catch (ArgumentException ex3)
			{
				ULS.SendTraceTag(1701918775u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Monitorable, "There was an error when routing file {0}. {1}: {2}", item.Url, ex3.Message, ex3.StackTrace);
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(2020569712u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "There was an error when routing file {0}: {1}", item.Url, ex4.Message);
		}
		return result;
	}

	public void AddCustomRouter(string routerName, string assemblyName, string className)
	{
		Router r = new Router(routerName, assemblyName, className);
		Microsoft.Office.RecordsManagement.RecordsRepository.Router.AddRouterToList(r, RoutingRuleList);
	}

	public void RemoveCustomRouter(string routerName)
	{
		Microsoft.Office.RecordsManagement.RecordsRepository.Router.RemoveRouterFromList(routerName, RoutingRuleList);
	}

	internal void SendEmailForInadequateRules(int failedItemCount, StringCollection fileLinks)
	{
		string title = myWeb.Title;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<HTML>");
		stringBuilder.Append("<BODY>");
		if (Utility.IsWebRtl(myWeb))
		{
			Utility.OpenDiv(stringBuilder, "dir=rtl");
		}
		stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobRulesInadequateEmailBody, CultureInfo.CurrentUICulture), new object[2]
		{
			failedItemCount.ToString(NumberFormatInfo.CurrentInfo),
			title
		});
		stringBuilder.Append("<br>");
		StringEnumerator enumerator = fileLinks.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				string current = enumerator.Current;
				stringBuilder.AppendFormat("<a href=\"{0}\">{0}</a>", current);
				stringBuilder.Append("<br>");
			}
		}
		finally
		{
			if (enumerator is IDisposable disposable)
			{
				disposable.Dispose();
			}
		}
		stringBuilder.Append("<br>");
		stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobRulesInadequateDocumentList, CultureInfo.CurrentUICulture), new object[1] { string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{0}</a>", new object[1] { DropOffZoneUrl }) });
		stringBuilder.Append("<br>");
		SPResourcePath val = myWeb.Site.MakeFullUrl(RoutingRuleList.RootFolder.ServerRelativePath);
		string decodedUrl = val.DecodedUrl;
		stringBuilder.AppendFormat(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobRulesInadequateCreateNewRule, CultureInfo.CurrentUICulture), new object[1] { string.Format(CultureInfo.InvariantCulture, "<a href=\"{0}\">{0}</a>", new object[1] { decodedUrl }) });
		stringBuilder.Append("<br>");
		if (Utility.IsWebRtl(myWeb))
		{
			Utility.CloseDiv(stringBuilder);
		}
		stringBuilder.Append("</BODY>");
		stringBuilder.Append("</HTML>");
		try
		{
			SPWebApplication webApplication = myWeb.Site.WebApplication;
			if (!((SPPersistedObject)(object)webApplication.OutboundMailServiceInstance != (SPPersistedObject)null))
			{
				return;
			}
			string strFrom = myWeb.Title + " <" + webApplication.OutboundMailSenderAddress + ">";
			string strSubject = string.Format(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobRulesInadequateEmailSubject, CultureInfo.CurrentUICulture), new object[1] { title });
			string[] routerOwnerEmailAddresses = RouterOwnerEmailAddresses;
			foreach (string text in routerOwnerEmailAddresses)
			{
				if (!string.IsNullOrEmpty(text))
				{
					Utility.SendEmail(webApplication, text, strFrom, strSubject, stringBuilder.ToString(), bIsBodyHtml: true);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2004449646u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Error sending email about inadequate rules for site {0}.\n{1}\n{2}", myWeb.Url, ex.Message, ex.StackTrace);
		}
	}

	internal void SendEmailForCheckedOutFile(string checkedOutByEmail)
	{
		if (string.IsNullOrEmpty(checkedOutByEmail))
		{
			return;
		}
		string title = myWeb.Title;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<HTML>");
		stringBuilder.Append("<BODY>");
		if (Utility.IsWebRtl(myWeb))
		{
			Utility.OpenDiv(stringBuilder, "dir=rtl");
		}
		stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobCheckedOutFileEmailBody, CultureInfo.CurrentUICulture), new object[1] { title }));
		stringBuilder.Append("<br>");
		stringBuilder.Append("<br>");
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append("<a href=\"");
		stringBuilder2.Append(DropOffZoneUrl);
		stringBuilder2.Append("\">");
		stringBuilder2.Append(DropOffZoneUrl);
		stringBuilder2.Append("</a>");
		stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobRulesInadequateDocumentList, CultureInfo.CurrentUICulture), new object[1] { stringBuilder2.ToString() }));
		stringBuilder.Append("<br>");
		if (Utility.IsWebRtl(myWeb))
		{
			Utility.CloseDiv(stringBuilder);
		}
		stringBuilder.Append("</BODY>");
		stringBuilder.Append("</HTML>");
		try
		{
			SPWebApplication webApplication = myWeb.Site.WebApplication;
			if ((SPPersistedObject)(object)webApplication.OutboundMailServiceInstance != (SPPersistedObject)null)
			{
				string strFrom = myWeb.Title + " <" + webApplication.OutboundMailSenderAddress + ">";
				string strSubject = string.Format(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobCheckedOutFileEmailSubject, CultureInfo.CurrentUICulture), new object[1] { title });
				Utility.SendEmail(webApplication, checkedOutByEmail, strFrom, strSubject, stringBuilder.ToString(), bIsBodyHtml: true);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2004449647u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Error sending email to {3} about checked out file for site {0}.\n{1}\n{2}", myWeb.Url, ex.Message, ex.StackTrace, checkedOutByEmail);
		}
	}

	internal void SendEmailForStaleCheckedOutFiles(int daysOld)
	{
		string title = myWeb.Title;
		string text = daysOld.ToString(CultureInfo.CurrentCulture);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<HTML>");
		stringBuilder.Append("<BODY>");
		if (Utility.IsWebRtl(myWeb))
		{
			Utility.OpenDiv(stringBuilder, "dir=rtl");
		}
		stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobStaleCheckedOutFilesEmailBody, CultureInfo.CurrentUICulture), new object[2] { title, text }));
		stringBuilder.Append("<br>");
		stringBuilder.Append("<br>");
		string text2 = SiteAdminUrls.GetUrl((SiteAdminPages)18, myWeb) + "?List=" + SPHttpUtility.UrlKeyValueEncode(DropOffZone.ID);
		string value = myWeb.Site.MakeFullUrl(text2);
		StringBuilder stringBuilder2 = new StringBuilder();
		stringBuilder2.Append("<a href=\"");
		stringBuilder2.Append(value);
		stringBuilder2.Append("\">");
		stringBuilder2.Append(value);
		stringBuilder2.Append("</a>");
		stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobStaleCheckedOutFilesEmailLink, CultureInfo.CurrentUICulture), new object[1] { stringBuilder2.ToString() }));
		stringBuilder.Append("<br>");
		stringBuilder.Append(string.Format(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobStaleCheckedOutFilesEmailInfo, CultureInfo.CurrentUICulture), new object[1] { text }));
		stringBuilder.Append("<br>");
		if (Utility.IsWebRtl(myWeb))
		{
			Utility.CloseDiv(stringBuilder);
		}
		stringBuilder.Append("</BODY>");
		stringBuilder.Append("</HTML>");
		try
		{
			SPWebApplication webApplication = myWeb.Site.WebApplication;
			if (!((SPPersistedObject)(object)webApplication.OutboundMailServiceInstance != (SPPersistedObject)null))
			{
				return;
			}
			string strFrom = myWeb.Title + " <" + webApplication.OutboundMailSenderAddress + ">";
			string strSubject = string.Format(CultureInfo.CurrentUICulture, PolicyResourceManager.GetString(PolicyResourceManager.Ids.DropOffZoneJobStaleCheckedOutFilesEmailSubject, CultureInfo.CurrentUICulture), new object[1] { title });
			string[] routerOwnerEmailAddresses = RouterOwnerEmailAddresses;
			foreach (string text3 in routerOwnerEmailAddresses)
			{
				if (!string.IsNullOrEmpty(text3))
				{
					Utility.SendEmail(webApplication, text3, strFrom, strSubject, stringBuilder.ToString(), bIsBodyHtml: true);
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(2004449648u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Unexpected, "Error sending email about checked out files for site {0}.\n{1}\n{2}", myWeb.Url, ex.Message, ex.StackTrace);
		}
	}

	internal void SyncAllShadowContentTypes()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		foreach (EcmDocumentRouterRule cachedOrUncachedRule in CachedOrUncachedRuleList)
		{
			RoutableContentType routableSubmittedContentType = cachedOrUncachedRule.RoutableSubmittedContentType;
			SPContentType matchingContentTypeFromWeb = routableSubmittedContentType.GetMatchingContentTypeFromWeb(myWeb);
			if (matchingContentTypeFromWeb != null)
			{
				SPContentType shadowFromDocSetContentType = DocumentSet.GetShadowFromDocSetContentType(myWeb, matchingContentTypeFromWeb);
				if (shadowFromDocSetContentType != null)
				{
					matchingContentTypeFromWeb = matchingContentTypeFromWeb.ParentWeb.ContentTypes[matchingContentTypeFromWeb.Id];
					shadowFromDocSetContentType = shadowFromDocSetContentType.ParentWeb.ContentTypes[shadowFromDocSetContentType.Id];
					DocumentSet.SyncShadowContentType(matchingContentTypeFromWeb, shadowFromDocSetContentType);
				}
			}
		}
	}

	internal RoutableContentType GetDocSetCTBestMatchForRouting(string incomingDocSetCTName)
	{
		SortedDictionary<string, EcmDocumentRouterRule> sortedDictionary = new SortedDictionary<string, EcmDocumentRouterRule>();
		bool allowUniversalCT = true;
		sortedDictionary = EcmDocumentRouter.GetSortedRuleList(Router.RoutingRules, incomingDocSetCTName, ref allowUniversalCT);
		RoutableContentType docSetCTBestMatchForRoutingCore = GetDocSetCTBestMatchForRoutingCore(incomingDocSetCTName, sortedDictionary, ruleEnabled: true);
		if (docSetCTBestMatchForRoutingCore != null)
		{
			ULS.SendTraceTag(1868312u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Found routable content type {0} for incoming docset name {1}", docSetCTBestMatchForRoutingCore.LocalizedName, incomingDocSetCTName);
		}
		else
		{
			docSetCTBestMatchForRoutingCore = GetDocSetCTBestMatchForRoutingCore(incomingDocSetCTName, sortedDictionary, ruleEnabled: false);
			if (docSetCTBestMatchForRoutingCore != null)
			{
				ULS.SendTraceTag(1868313u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.Medium, "Routing Engine: Found routable content type {0} for incoming docset name {1}, but the rule is disabled", docSetCTBestMatchForRoutingCore.LocalizedName, incomingDocSetCTName);
			}
			else
			{
				ULS.SendTraceTag(1868314u, ULSCat.msoulscat_DLC_Routing, ULSTraceLevel.High, "Routing Engine: Could not find routable content type for incoming docset name {0}", incomingDocSetCTName);
			}
		}
		return docSetCTBestMatchForRoutingCore;
	}

	private static RoutableContentType GetDocSetCTBestMatchForRoutingCore(string incomingDocSetCTName, SortedDictionary<string, EcmDocumentRouterRule> executionOrder, bool ruleEnabled)
	{
		foreach (EcmDocumentRouterRule value in executionOrder.Values)
		{
			if (value.Enabled != ruleEnabled)
			{
				continue;
			}
			if (value.RoutableSubmittedContentType.Matches(incomingDocSetCTName))
			{
				return value.RoutableSubmittedContentType;
			}
			string[] array = null;
			if (!string.IsNullOrEmpty(value.Aliases))
			{
				array = value.Aliases.Split(EcmDocumentRouterRule.ContentTypeNameSeparatorChar);
			}
			if (array == null)
			{
				continue;
			}
			string[] array2 = array;
			foreach (string ctString in array2)
			{
				RoutableContentType fromString = RoutableContentType.GetFromString(ctString);
				if (fromString != null && fromString.Matches(incomingDocSetCTName))
				{
					return fromString;
				}
			}
		}
		return null;
	}
}
