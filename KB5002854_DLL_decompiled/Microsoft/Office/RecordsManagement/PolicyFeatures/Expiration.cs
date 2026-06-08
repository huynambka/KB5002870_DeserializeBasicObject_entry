using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Xml;
using Microsoft.Office.CompliancePolicy.ComplianceData;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.InformationPolicy;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.Preservation;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.RecordsManagement.PolicyFeatures;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class Expiration : IPolicyFeature
{
	public const string ExpirationAction_RecycleAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.MoveToRecycleBin";

	[Obsolete("Default action is actually delete now, not recycle.")]
	public const string ExpirationAction_DefaultAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.MoveToRecycleBin";

	public const string ExpirationAction_DeleteAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Delete";

	public const string ExpirationAction_DeleteProjectAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeleteProject";

	public const string ExpirationAction_EmailNotificationOnProjectDeletionAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.EmailNotificationOnProjectDeletion";

	public const string ExpirationAction_SkipAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Skip";

	public const string ExpirationAction_RecordAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Record";

	public const string ExpirationAction_SubmitFileCopyAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileCopy";

	public const string ExpirationAction_SubmitFileMoveAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileMove";

	public const string ExpirationAction_SubmitFileLinkAction = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.SubmitFileLink";

	public const string ExpirationAction_DeletePreviousDrafts = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousDrafts";

	public const string ExpirationAction_DeletePreviousVersions = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousVersions";

	public const string ExpirationType_Workflow = "workflow";

	internal const string s_strListHasExpirationPolicy = "dlc_listHasExpirationPolicy";

	internal const string s_strWebHasExpirationPolicy = "dlc_webHasExpirationPolicy";

	internal const string s_strSiteHasExpirationPolicy = "dlc_siteHasExpirationPolicy";

	internal const string ExpirationAction_FormulaBuiltIn = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn";

	internal const string ExpirationAction_FormulaNone = "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.None";

	internal const string ItemStageKey = "_dlc_ItemStageId";

	internal const string ItemScheduleKey = "_dlc_ItemScheduleId";

	internal const string ItemPolicyId = "_dlc_policyId";

	internal const string ItemSavedRetentionData = "_dlc_ItemSavedData";

	internal const string ItemLastRetentionRunKey = "_dlc_LastRun";

	internal const string StageScheduleSeparator = ",";

	private const string strResourceTypeDateCalculator = "DateCalculator";

	private const string strRetentionEventReceiverName = "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver";

	internal static string ItemRetentionFormulaProperty = "ItemRetentionFormula";

	internal static readonly string[] ScheduleIDFromType = new string[2] { "Default", "Record" };

	internal static readonly char[] StageScheduleSeparatorArray = ",".ToCharArray();

	private static ThreadSafeDictionary<string, IExpirationFormula> s_formulaCache = new ThreadSafeDictionary<string, IExpirationFormula>(5);

	public static string PolicyId => "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration";

	public static string ResourceTypeAction => "Action";

	public static string ExpirationDateFieldInternalName => "_dlc_ExpireDate";

	public static string ExpirationDateSavedFieldInternalName => "_dlc_ExpireDateSaved";

	public static string GetManifest()
	{
		return "<p:PolicyFeature id='" + PolicyId + "' xmlns:p='urn:schemas-microsoft-com:office:server:policy' group='Policy'><p:LocalizationResources>dlccore</p:LocalizationResources><p:Name>$Resources:PolicyFeature_Expiration_Name</p:Name><p:Description>$Resources:PolicyFeature_Expiration_Description</p:Description><p:Publisher>$Resources:PolicyFeature_Any_Publisher</p:Publisher><p:ConfigPage>retentionsettings.ascx</p:ConfigPage><p:ConfigPageInstructions>$Resources:PolicyFeature_Expiration_Instructions</p:ConfigPageInstructions><p:DefaultCustomData /><p:ClassName>Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration</p:ClassName><p:ResourceTypes><p:ResourceType id='DateCalculator' required='false'><p:Name>Expiration Date Calculator</p:Name></p:ResourceType><p:ResourceType id='" + ResourceTypeAction + "' required='false'><p:Name>Expiration Action</p:Name></p:ResourceType></p:ResourceTypes></p:PolicyFeature>";
	}

	public void OnGlobalCustomDataChange(PolicyFeature feature)
	{
	}

	public void OnCustomDataChange(PolicyItem retention, SPContentType ct)
	{
	}

	public static bool SetExpirationDateForItem(SPListItem listItem, DateTime? expireDate, bool bUpdateCanFail)
	{
		return SetExpirationDateForItem(listItem, expireDate, bUpdate: true, bUpdateCanFail);
	}

	internal static bool SetExpirationDateForItem(SPListItem listItem, DateTime? expireDate, bool bUpdate, bool bUpdateCanFail)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (!((SPItem)listItem).Fields.ContainsField(ExpirationDateFieldInternalName))
		{
			ULS.SendTraceTag(1630615656u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Expiration Policy SetExpirationDateForItem:Failed. item {0} does not have the expiration date field", listItem.Url);
			return false;
		}
		ULS.SendTraceTag(963342202u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Expiration Update Start: Updating expiration date on {0} to {1}", listItem.Url, (!expireDate.HasValue) ? "null" : expireDate.ToString());
		if (!expireDate.HasValue)
		{
			if (((SPItem)listItem)[ExpirationDateFieldInternalName] == null && ((SPItem)listItem)[ExpirationDateSavedFieldInternalName] == null)
			{
				return false;
			}
			((SPItem)listItem)[ExpirationDateFieldInternalName] = null;
			((SPItem)listItem)[ExpirationDateSavedFieldInternalName] = null;
		}
		else if ((Hold.IsHoldEnabled(listItem.ParentList) && Hold.IsItemOnHold(listItem)) || Policy.IsItemExempt(listItem))
		{
			if (((SPItem)listItem)[ExpirationDateSavedFieldInternalName] != null && (DateTime)((SPItem)listItem)[ExpirationDateSavedFieldInternalName] == expireDate.Value)
			{
				return false;
			}
			((SPItem)listItem)[ExpirationDateSavedFieldInternalName] = expireDate.Value;
			((SPItem)listItem)[ExpirationDateFieldInternalName] = null;
		}
		else
		{
			if (((SPItem)listItem)[ExpirationDateFieldInternalName] != null && (DateTime)((SPItem)listItem)[ExpirationDateFieldInternalName] == expireDate.Value)
			{
				return false;
			}
			((SPItem)listItem)[ExpirationDateFieldInternalName] = expireDate.Value;
			((SPItem)listItem)[ExpirationDateSavedFieldInternalName] = null;
		}
		if (bUpdate)
		{
			UpdateItemForRetention(listItem, bUpdateCanFail);
		}
		ULS.SendTraceTag(963983669u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Expiration Update End: Expiration date was set on {0} to {1}", listItem.Url, (!expireDate.HasValue) ? "null" : expireDate.ToString());
		return true;
	}

	internal static void ExtractSchedulePolicy(string expirationItemPolicy, out RetentionScheduleType nonrecordSchedule, out RetentionScheduleType recordSchedule)
	{
		if (string.IsNullOrEmpty(expirationItemPolicy))
		{
			nonrecordSchedule = RetentionScheduleType.None;
			recordSchedule = RetentionScheduleType.None;
			return;
		}
		if (ListPolicySettings.ExemptFromPolicy(expirationItemPolicy))
		{
			nonrecordSchedule = RetentionScheduleType.Exempts;
			recordSchedule = RetentionScheduleType.Exempts;
			return;
		}
		nonrecordSchedule = RetentionScheduleType.Unique;
		recordSchedule = RetentionScheduleType.Unified;
		bool flag = false;
		bool flag2 = false;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(expirationItemPolicy)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.ReadToFollowing("Schedules"))
			{
				string attribute = xmlTextReader.GetAttribute("default");
				if (!string.IsNullOrEmpty(attribute) && attribute.Equals(Utility.AttributeFalseValue))
				{
					flag = true;
				}
			}
			if (flag && !xmlTextReader.EOF && xmlTextReader.ReadToFollowing("Schedule"))
			{
				do
				{
					string attribute2 = xmlTextReader.GetAttribute("type");
					if (string.Equals(attribute2, ScheduleIDFromType[1], StringComparison.OrdinalIgnoreCase) && xmlTextReader.ReadToFollowing("stages"))
					{
						flag2 = true;
					}
				}
				while (xmlTextReader.ReadToFollowing("Schedule"));
			}
		}
		if (flag && flag2)
		{
			recordSchedule = RetentionScheduleType.Unique;
		}
	}

	internal static string GetScheduleXml(string expirationItemPolicy, ScheduleType sType)
	{
		string result = string.Empty;
		string b = ScheduleIDFromType[(int)sType];
		if (string.IsNullOrEmpty(expirationItemPolicy))
		{
			return result;
		}
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(expirationItemPolicy)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.ReadToFollowing("Schedules"))
			{
				string attribute = xmlTextReader.GetAttribute("default");
				if (string.IsNullOrEmpty(attribute) || !attribute.Equals(Utility.AttributeFalseValue))
				{
					b = ScheduleIDFromType[0];
				}
			}
			else if (xmlTextReader.EOF)
			{
				result = expirationItemPolicy;
			}
			if (!xmlTextReader.EOF && xmlTextReader.ReadToFollowing("Schedule"))
			{
				do
				{
					string attribute2 = xmlTextReader.GetAttribute("type");
					if (string.Equals(attribute2, b, StringComparison.OrdinalIgnoreCase))
					{
						if (xmlTextReader.ReadToFollowing("stages"))
						{
							result = xmlTextReader.ReadInnerXml();
						}
						break;
					}
				}
				while (xmlTextReader.ReadToNextSibling("Schedule"));
			}
		}
		return result;
	}

	internal static void UpdateItemForRetention(SPListItem listItem, bool bUpdateCanFail)
	{
		if (listItem == null)
		{
			return;
		}
		if (PreservationUtility.ShouldSetPreservationDatePreserved() && PreservationUtility.IsPreservationList(listItem.ParentList) && ((SPItem)listItem)[DlcFieldInternalNames.PreservationDatePreserved] == null)
		{
			((SPItem)listItem)[DlcFieldInternalNames.PreservationDatePreserved] = DateTime.Now;
		}
		try
		{
			listItem.SystemUpdate(false);
			ULS.SendTraceTag(963342384u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Expiration Update Completed");
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(20046422u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Fail to update item {0} for retention. Exception {1}", listItem.Url, ex.ToString());
			if (!bUpdateCanFail)
			{
				ULSEvent.eventDlcPolCantCalExpDate_ss.Send(SPUrlUtility.CombineUrl(listItem.Web.Url, listItem.Url), ex.ToString());
			}
		}
	}

	private static IExpirationFormula GetExpirationFormula(string formulaID, out bool isExternalEvent)
	{
		isExternalEvent = string.Compare(formulaID, "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.None", StringComparison.OrdinalIgnoreCase) == 0;
		if (string.IsNullOrEmpty(formulaID) || isExternalEvent)
		{
			return null;
		}
		IExpirationFormula value = null;
		if (!s_formulaCache.TryGetValue(formulaID, out value))
		{
			string text;
			if ((text = formulaID) != null && text == "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn")
			{
				value = new ExpirationFormula();
			}
			else
			{
				PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
				PolicyFeature policyFeature = featureList[PolicyId];
				PolicyResourceCollection resourceList = policyFeature.ResourceList;
				PolicyResource policyResource = resourceList[formulaID];
				value = Utility.CreateInstanceOfType<IExpirationFormula>(policyResource.AssemblyName, policyResource.ClassName, fThrowOnError: true, fCacheInstances: false);
			}
			s_formulaCache[formulaID] = value;
		}
		return value;
	}

	public bool ProcessListItem(SPSite site, PolicyItem retention, SPListItem listItem)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (retention == null)
		{
			throw new ArgumentNullException("retention");
		}
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		string customData = retention.CustomData;
		if (string.IsNullOrEmpty(customData))
		{
			return false;
		}
		ApplyRetentionPolicy(site, customData, retention.StaticId, listItem, bUpdate: true);
		return true;
	}

	internal static bool ApplyRetentionPolicy(SPSite site, string retentionXml, string retentionId, SPListItem listItem, bool bUpdate)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (!((SPItem)listItem).Fields.ContainsField(ExpirationDateFieldInternalName))
		{
			ULS.SendTraceTag(1630615657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "ApplyRetentionPolicy: Item did not have the expiration date field. Content type may be new", listItem.Url);
			return false;
		}
		if (site == null)
		{
			site = listItem.Web.Site;
		}
		XmlNode customDataFormula = null;
		string itemStageXml = string.Empty;
		DateTime? expireDate = null;
		if (string.IsNullOrEmpty(retentionXml))
		{
			ULS.SendTraceTag(963983670u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "There is no policy applied to item {0}. Expiration Date set to null", listItem.Url);
		}
		else
		{
			object obj = listItem.Properties["_dlc_ItemStageId"];
			if (obj != null && !string.IsNullOrEmpty(obj.ToString()))
			{
				ClearRetentionInformationOnItemIfStale(listItem, retentionId);
			}
			ScheduleType currentItemRetentionSchedule = GetCurrentItemRetentionSchedule(listItem);
			ScheduleType scheduleForItem = GetScheduleForItem(listItem);
			bool flag = RetentionScheduleExists(retentionXml, scheduleForItem);
			if (!currentItemRetentionSchedule.Equals(scheduleForItem) || !flag)
			{
				if (scheduleForItem != ScheduleType.Default && flag)
				{
					SetScheduleOnItemIfExists(ref listItem, retentionXml, scheduleForItem, bNeedsUpdate: false);
				}
				else if (currentItemRetentionSchedule != ScheduleType.Default)
				{
					if (TryRestorePreviousSchedule(ref listItem, bNeedsUpdate: false))
					{
						ULS.SendTraceTag(1630828653u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "UndeclareItem: Successfully restored non-record retention data for {0}", listItem.Url);
					}
					else
					{
						ULS.SendTraceTag(1630828654u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "UndeclareItem: Could not restore non-record retention data for {0}", listItem.Url);
					}
				}
			}
			if (ListPolicySettings.ExemptFromPolicy(retentionXml, scheduleForItem))
			{
				string text = SPUrlUtility.CombineUrl(listItem.Web.ServerRelativeUrl, listItem.Url);
				ULS.SendTraceTag(963983671u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "item {0} is exempt from policy. Expiration Date was set to null", text);
			}
			else
			{
				expireDate = GetExpirationDateForItem(listItem, retentionXml, bCachedFormula: false, out itemStageXml, out customDataFormula);
			}
		}
		listItem.Properties[ItemRetentionFormulaProperty] = ((customDataFormula != null) ? customDataFormula.OuterXml : string.Empty);
		listItem.Properties["_dlc_policyId"] = retentionId;
		SetExpirationDateForItem(listItem, expireDate, bUpdate: false, bUpdateCanFail: false);
		if (bUpdate)
		{
			UpdateItemForRetention(listItem, bUpdateCanFail: false);
		}
		return !bUpdate;
	}

	public static string GetRetentionPolicyForItem(SPSite site, SPListItem listItem, bool useCachedSettings, out RetentionScheduleSource retnSrc, out string retentionSourceId)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (site == null)
		{
			site = listItem.Web.Site;
		}
		retnSrc = RetentionScheduleSource.None;
		retentionSourceId = string.Empty;
		bool flag = (useCachedSettings ? CommonUtilities.GetBoolIprProperty(listItem.ParentList, ListPolicySettings.UsesListPolicySystemKey) : ListPolicySettings.IsListPolicyFeatureEnabled(site));
		bool flag2 = false;
		ListPolicySettings listPolicySettings = null;
		string retentionPolicy = string.Empty;
		if (flag)
		{
			listPolicySettings = new ListPolicySettings(listItem.ParentList);
			flag2 = (useCachedSettings ? listPolicySettings.ListPolicySystemSetting : listPolicySettings.UseListPolicy);
		}
		if (flag2)
		{
			string leafUrl = SPUrlUtility.CombineUrl(listItem.Web.ServerRelativeUrl, SPResourcePath.GetDecodedUrlOrDefault(listItem.Path));
			retentionSourceId = listPolicySettings.GetUniquePolicyParentUrl(leafUrl, out retentionPolicy);
			retnSrc = RetentionScheduleSource.ParentList;
			if (!string.IsNullOrEmpty(retentionSourceId) && !listPolicySettings.IsRootFolder(retentionSourceId))
			{
				retnSrc = RetentionScheduleSource.ParentFolder;
			}
		}
		else
		{
			Policy policy = Policy.GetPolicy(listItem.ContentType);
			if (policy != null)
			{
				PolicyItem policyItem = policy.Items[PolicyId];
				if (policyItem != null)
				{
					retentionPolicy = policyItem.CustomData;
					retnSrc = RetentionScheduleSource.ContentType;
					retentionSourceId = policyItem.StaticId;
				}
			}
		}
		return retentionPolicy;
	}

	public static DateTime? GetExpirationDateForItem(SPListItem listItem, out bool bCurrentStageRecurs)
	{
		string retentionSourceId = string.Empty;
		RetentionScheduleSource retnSrc = RetentionScheduleSource.None;
		string retentionPolicyForItem = GetRetentionPolicyForItem(listItem.Web.Site, listItem, useCachedSettings: true, out retnSrc, out retentionSourceId);
		return GetExpirationDateForItem(listItem, retentionPolicyForItem, out bCurrentStageRecurs, getCurrentValue: false);
	}

	internal static DateTime? GetExpirationDateForItem(SPListItem listItem, string retentionXml, out bool bCurrentStageRecurs, bool getCurrentValue)
	{
		string itemStageXml = string.Empty;
		XmlNode customDataFormula = null;
		return GetExpirationDateForItem(listItem, retentionXml, bCachedFormula: false, out itemStageXml, out customDataFormula, out bCurrentStageRecurs, getCurrentValue);
	}

	internal static DateTime? GetExpirationDateForItem(SPListItem listItem, string retentionXml, bool bCachedFormula, out string itemStageXml, out XmlNode customDataFormula)
	{
		bool bCurrentStageRecurs = false;
		return GetExpirationDateForItem(listItem, retentionXml, bCachedFormula, out itemStageXml, out customDataFormula, out bCurrentStageRecurs, getCurrentValue: false);
	}

	internal static DateTime? GetExpirationDateForItem(SPListItem listItem, string retentionXml, bool bCachedFormula, out string itemStageXml, out XmlNode customDataFormula, out bool bCurrentStageRecurs, bool getCurrentValue)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		customDataFormula = null;
		itemStageXml = string.Empty;
		bCurrentStageRecurs = false;
		DateTime? result = null;
		if (string.IsNullOrEmpty(retentionXml))
		{
			return result;
		}
		string text = string.Empty;
		string nextStageXml = string.Empty;
		if (bCachedFormula)
		{
			XmlDocument xmlDocument = new XmlDocument();
			using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(retentionXml)))
			{
				xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
				xmlDocument.Load(xmlTextReader);
			}
			customDataFormula = xmlDocument.SelectSingleNode("formula");
		}
		else
		{
			text = GetStageXml(retentionXml, listItem, out customDataFormula, out nextStageXml, getCurrentValue);
		}
		if (customDataFormula == null)
		{
			return result;
		}
		result = CalculateNextRecurrenceDate(listItem, customDataFormula);
		if (result.HasValue)
		{
			bCurrentStageRecurs = true;
			itemStageXml = text;
		}
		try
		{
			DateTime? dateTime = CalculateNextStageOccurenceDate(listItem, customDataFormula);
			if (dateTime.HasValue && (!result.HasValue || dateTime <= result))
			{
				result = dateTime;
				itemStageXml = nextStageXml;
				bCurrentStageRecurs = false;
			}
		}
		catch (Exception ex)
		{
			ULSEvent.eventDlcPolCantCalExpDate_ss.Send(listItem.Web.Url + "/" + listItem.Url, ex.ToString());
		}
		return result;
	}

	private static DateTime? CalculateNextRecurrenceDate(SPListItem listItem, XmlNode customFormulaNode)
	{
		DateTime? result = null;
		if (listItem == null || customFormulaNode == null)
		{
			return result;
		}
		object obj = listItem.Properties["_dlc_LastRun"];
		if (obj == null)
		{
			return result;
		}
		DateTime dateTime = Convert.ToDateTime(obj, DateTimeFormatInfo.InvariantInfo);
		string text = string.Empty;
		string text2 = string.Empty;
		XmlAttribute xmlAttribute = customFormulaNode.Attributes["offset"];
		if (xmlAttribute != null)
		{
			text = xmlAttribute.Value;
		}
		xmlAttribute = customFormulaNode.Attributes["unit"];
		if (xmlAttribute != null)
		{
			text2 = xmlAttribute.Value;
		}
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
		{
			int num = int.Parse(text, CultureInfo.InvariantCulture);
			switch (text2.ToUpperInvariant())
			{
			case "DAYS":
				result = dateTime.AddDays(num);
				break;
			case "MONTHS":
				result = dateTime.AddMonths(num);
				break;
			case "YEARS":
				result = dateTime.AddYears(num);
				break;
			}
		}
		return result;
	}

	private static DateTime? CalculateNextStageOccurenceDate(SPListItem listItem, XmlNode customFormulaNode)
	{
		if (listItem == null || customFormulaNode == null)
		{
			return null;
		}
		XmlAttribute xmlAttribute = customFormulaNode.Attributes["id"];
		if (xmlAttribute == null)
		{
			return null;
		}
		DateTime? result = null;
		string value = xmlAttribute.Value;
		bool isExternalEvent;
		IExpirationFormula expirationFormula = GetExpirationFormula(value, out isExternalEvent);
		if (expirationFormula != null)
		{
			return expirationFormula.ComputeExpireDate(listItem, customFormulaNode);
		}
		if (isExternalEvent)
		{
			result = (DateTime)((SPItem)listItem)[ExpirationDateFieldInternalName];
			ULS.SendTraceTag(1664444013u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Obsolete retention stage detected, which sets the expiration date through an external event. Retention may not function properly for item {0}", listItem.Url);
		}
		return result;
	}

	public bool ProcessListItemOnRemove(SPSite site, SPListItem listItem)
	{
		return false;
	}

	public void Register(SPContentType ct)
	{
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		if (ct.ParentList != null)
		{
			Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(ct.ParentList.EventReceivers, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver");
		}
		ULS.SendTraceTag(20046423u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Registering event handler {0} on content type {1} on parent list {2} on web {3}", "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", ct.Name, (ct.ParentList != null) ? ct.ParentList.Title : "None", (ct.ParentWeb != null) ? ct.ParentWeb.Url : "None");
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10001, 101, (SPEventReceiverSynchronization)1);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10002, 102, (SPEventReceiverSynchronization)1);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10004, 103, (SPEventReceiverSynchronization)1);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10006, 104, (SPEventReceiverSynchronization)1);
		Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10009, 105, (SPEventReceiverSynchronization)1);
		EnsureRetentionFields(ct);
		MarkAsHavingExpirationPolicy(ct);
	}

	public void UnRegister(SPContentType ct)
	{
		if (ct == null)
		{
			throw new ArgumentException();
		}
		if (ct.ParentList == null)
		{
			Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", (SPEventReceiverType)10002);
			Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", (SPEventReceiverType)10001);
			Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", (SPEventReceiverType)10004);
			Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", (SPEventReceiverType)10006);
			Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(ct, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", (SPEventReceiverType)10009);
		}
		ct.FieldLinks.Delete(FieldId.ExpirationDateSaved);
		ct.FieldLinks.Delete(FieldId.ExpirationDate);
	}

	internal static bool EnsureRetentionFields(SPContentType ct)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		if (ct == null)
		{
			throw new ArgumentNullException("ct");
		}
		if (ct.Sealed || ct.ReadOnly)
		{
			return false;
		}
		bool flag = Policy.EnsurePolicyFields(ct);
		string text = ((ct.ParentList != null) ? ct.ParentList.Title : "None");
		string text2 = ((ct.ParentWeb != null) ? ct.ParentWeb.Url : "None");
		if (ct.FieldLinks[FieldId.ExpirationDateSaved] == null)
		{
			ULS.SendTraceTag(20046424u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Adding ExpirationDateSaved field for content type {0} on list {1} on web {2}", ct.Name, text, text2);
			ct.FieldLinks.Add(new SPFieldLink(ct.ParentWeb.AvailableFields[FieldId.ExpirationDateSaved]));
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(20046425u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ExpirationDateSaved field exists for content type {0} on list {1} on web {2}", ct.Name, text, text2);
		}
		if (ct.FieldLinks[FieldId.ExpirationDate] == null)
		{
			ULS.SendTraceTag(20046426u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Adding ExpirationDate field for content type {0} on list {1} on web {2}", ct.Name, text, text2);
			ct.FieldLinks.Add(new SPFieldLink(ct.ParentWeb.AvailableFields[FieldId.ExpirationDate]));
			flag = true;
		}
		else
		{
			ULS.SendTraceTag(20046427u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "ExpirationDate field exists for content type {0} on list {1} on web {2}", ct.Name, text, text2);
		}
		if (flag)
		{
			if (ct.ParentList != null)
			{
				ULS.SendTraceTag(1633775922u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Provisioned retention-related fields for content type {0} on list {1} on web {2}.", ct.Name, ct.ParentList.Title, ct.ParentWeb.Url);
			}
			else
			{
				ULS.SendTraceTag(1633775923u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Provisioned retention-related fields for content type {0} on web {1}.", ct.Name, ct.ParentWeb.Url);
			}
		}
		return flag;
	}

	internal static bool? EnsureExpirationDateFieldIndexed(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		if (list.HasExternalDataSource)
		{
			throw new NotSupportedException();
		}
		return EnsureFieldIndexed(list.Fields[FieldId.ExpirationDate]);
	}

	internal static bool EnsureFieldIndexed(SPField field)
	{
		//IL_007c: Expected O, but got Unknown
		if (field == null)
		{
			throw new ArgumentNullException("field");
		}
		if (!field.Indexed)
		{
			try
			{
				ULS.SendTraceTag(1667971431u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "EnsureFieldIndexed: Marking {0} field as indexed", field.InternalName);
				field.Indexed = true;
				field.Update();
				ULS.SendTraceTag(1667971432u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "EnsureFieldIndexed: Marked {0} field as indexed", field.InternalName);
				return true;
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1667971433u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "EnsureFieldIndexed: Unable to index {0} field - SPException ({1}): {2}", field.InternalName, ex2.ErrorCode, ((Exception)(object)ex2).Message);
			}
			catch (ArgumentException ex3)
			{
				ULS.SendTraceTag(1667971434u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "EnsureFieldIndexed: Unable to index {0} field: {1}", field.InternalName, ex3.Message);
			}
		}
		return false;
	}

	internal static void Register(SPList policyList)
	{
		if (policyList == null)
		{
			throw new ArgumentNullException("policyList");
		}
		if (!MarkedAsHavingExpirationPolicy(policyList))
		{
			Microsoft.Office.DocumentManagement.CommonUtility.RemoveEventHandler(policyList.EventReceivers, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver");
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(policyList, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10001, 101, (SPEventReceiverSynchronization)1);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(policyList, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10002, 102, (SPEventReceiverSynchronization)1);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(policyList, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10004, 103, (SPEventReceiverSynchronization)1);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(policyList, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10006, 104, (SPEventReceiverSynchronization)1);
			Microsoft.Office.DocumentManagement.CommonUtility.AddEventHandler(policyList, "Microsoft.Office.RecordsManagement.PolicyFeatures.ExpirationEventReceiver", typeof(UpdateExpireDate), (SPEventReceiverType)10009, 105, (SPEventReceiverSynchronization)1);
			SPFieldCollection fields = policyList.Fields;
			if (!fields.ContainsField(ExpirationDateSavedFieldInternalName))
			{
				fields.Add(policyList.ParentWeb.AvailableFields[FieldId.ExpirationDateSaved]);
			}
			if (!fields.ContainsField(ExpirationDateFieldInternalName))
			{
				fields.Add(policyList.ParentWeb.AvailableFields[FieldId.ExpirationDate]);
			}
			if (!fields.ContainsField(Policy.ExemptFieldInternalName))
			{
				fields.Add(policyList.ParentWeb.AvailableFields[FieldId.ExemptFromPolicy]);
			}
			MarkAsHavingExpirationPolicy(policyList);
		}
	}

	internal static bool OnScheduleChange(SPListItem item, bool bUpdateItem)
	{
		bool result = false;
		if (item.Properties.ContainsKey(ItemRetentionFormulaProperty))
		{
			item.Properties.Remove(ItemRetentionFormulaProperty);
			result = true;
		}
		SPSite site = item.Web.Site;
		RetentionScheduleSource retnSrc = RetentionScheduleSource.None;
		string retentionSourceId = string.Empty;
		string retentionPolicyForItem = GetRetentionPolicyForItem(site, item, useCachedSettings: true, out retnSrc, out retentionSourceId);
		if (retnSrc == RetentionScheduleSource.None)
		{
			return result;
		}
		ApplyRetentionPolicy(site, retentionPolicyForItem, retentionSourceId, item, bUpdateItem);
		return !bUpdateItem;
	}

	internal static ScheduleType GetScheduleForItem(SPListItem item)
	{
		if (!Records.IsRecord(item))
		{
			return ScheduleType.Default;
		}
		return ScheduleType.Record;
	}

	internal static bool RetentionScheduleExists(string retentionXml, ScheduleType sType)
	{
		bool flag = false;
		if (string.IsNullOrEmpty(retentionXml))
		{
			return flag;
		}
		string b = ScheduleIDFromType[(int)sType];
		bool flag2 = true;
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(retentionXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			if (xmlTextReader.ReadToFollowing("Schedules"))
			{
				string attribute = xmlTextReader.GetAttribute("default");
				if (!string.IsNullOrEmpty(attribute))
				{
					flag2 = !string.Equals(bool.FalseString, attribute, StringComparison.OrdinalIgnoreCase);
				}
			}
			if (flag2 && sType == ScheduleType.Record)
			{
				return false;
			}
			if (xmlTextReader.ReadToFollowing("Schedule"))
			{
				do
				{
					string attribute2 = xmlTextReader.GetAttribute("type");
					if (string.Equals(attribute2, b, StringComparison.OrdinalIgnoreCase))
					{
						flag = true;
						break;
					}
				}
				while (!flag && xmlTextReader.ReadToNextSibling("Schedule"));
			}
		}
		return flag;
	}

	internal static void SetScheduleOnItemIfExists(ref SPListItem item, string retentionXml, ScheduleType sType, bool bNeedsUpdate)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (string.IsNullOrEmpty(retentionXml) || !RetentionScheduleExists(retentionXml, sType))
		{
			return;
		}
		object obj = item.Properties["_dlc_ItemScheduleId"];
		object obj2 = item.Properties["_dlc_ItemStageId"];
		bool flag = false;
		if (obj == null || Convert.ToInt32(obj, NumberFormatInfo.InvariantInfo) != (int)sType)
		{
			if (obj2 != null)
			{
				string text = ((obj == null) ? 0.ToString(NumberFormatInfo.InvariantInfo) : obj.ToString());
				string value = text + "," + obj2.ToString();
				item.Properties["_dlc_ItemSavedData"] = value;
			}
			Hashtable properties = item.Properties;
			int num = (int)sType;
			properties["_dlc_ItemScheduleId"] = num.ToString(NumberFormatInfo.InvariantInfo);
			item.Properties["_dlc_ItemStageId"] = string.Empty;
			flag = true;
		}
		if (flag && bNeedsUpdate)
		{
			((SPItem)item).Update();
		}
	}

	internal static bool TryRestorePreviousSchedule(ref SPListItem item, bool bNeedsUpdate)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		bool flag = false;
		object obj = item.Properties["_dlc_ItemSavedData"];
		if (obj != null)
		{
			string[] array = ((string)obj).Split(StageScheduleSeparatorArray);
			if (array.Length == 2)
			{
				int result = 0;
				if (int.TryParse(array[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out result) && result >= 0 && result <= 1)
				{
					item.Properties["_dlc_ItemScheduleId"] = array[0];
					item.Properties["_dlc_ItemStageId"] = array[1];
					flag = true;
				}
			}
			item.Properties.Remove("_dlc_ItemSavedData");
		}
		if (!flag)
		{
			item.Properties["_dlc_ItemScheduleId"] = 0.ToString(NumberFormatInfo.InvariantInfo);
			item.Properties["_dlc_ItemStageId"] = string.Empty;
			flag = true;
		}
		if (bNeedsUpdate)
		{
			((SPItem)item).Update();
		}
		return flag;
	}

	public static string GetItemRetentionStage(SPListItem item)
	{
		return GetItemRetentionStage(item, getCurrentValue: false);
	}

	internal static string GetItemRetentionStage(SPListItem item, bool getCurrentValue)
	{
		if (item == null)
		{
			return string.Empty;
		}
		object obj = item.Properties["_dlc_ItemStageId"];
		if (obj == null || string.IsNullOrEmpty(obj.ToString()))
		{
			return string.Empty;
		}
		if (getCurrentValue)
		{
			string retentionSourceId = string.Empty;
			RetentionScheduleSource retnSrc = RetentionScheduleSource.None;
			GetRetentionPolicyForItem(item.Web.Site, item, useCachedSettings: false, out retnSrc, out retentionSourceId);
			if (RetentionSourceChanged(item, retentionSourceId))
			{
				return string.Empty;
			}
		}
		return Convert.ToString(obj, CultureInfo.InvariantCulture);
	}

	internal static bool RetentionSourceChanged(SPListItem item, string retentionSourceId)
	{
		object obj = item.Properties["_dlc_ItemStageId"];
		if (obj != null && !string.IsNullOrEmpty(obj.ToString()))
		{
			object obj2 = item.Properties["_dlc_policyId"];
			if (obj2 == null || string.Compare(obj2.ToString(), retentionSourceId, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return true;
			}
		}
		return false;
	}

	internal static ScheduleType GetCurrentItemRetentionSchedule(SPListItem item)
	{
		if (item == null)
		{
			return ScheduleType.Default;
		}
		object obj = item.Properties["_dlc_ItemScheduleId"];
		if (obj != null)
		{
			return (ScheduleType)Convert.ToInt32(obj, CultureInfo.InvariantCulture);
		}
		return ScheduleType.Default;
	}

	internal static void ClearRetentionInformationOnItemIfStale(SPListItem spListItem, string retentionId)
	{
		if (spListItem != null)
		{
			object obj = spListItem.Properties["_dlc_policyId"];
			if (obj == null || string.Compare(obj.ToString(), retentionId, StringComparison.OrdinalIgnoreCase) != 0)
			{
				ClearRetentionInformation(spListItem);
				ULS.SendTraceTag(1664444014u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Resetting policy on item {0}. Policy now comes from {1}", spListItem.Url, retentionId);
			}
		}
	}

	internal static void ClearRetentionInformation(SPListItem spListItem)
	{
		if (spListItem != null)
		{
			spListItem.Properties.Remove("_dlc_ItemStageId");
			spListItem.Properties.Remove("_dlc_ItemScheduleId");
			spListItem.Properties.Remove(ItemRetentionFormulaProperty);
		}
	}

	internal static bool HasExpirationPolicy(SPWeb web)
	{
		return true;
	}

	private static bool MarkedAsHavingExpirationPolicy(SPWeb web)
	{
		object obj = ((StringDictionary)(object)web.Properties)["dlc_webHasExpirationPolicy"];
		if (obj != null)
		{
			return 0 == CaseInsensitiveComparer.DefaultInvariant.Compare(bool.TrueString, obj);
		}
		return false;
	}

	internal static bool HasExpirationPolicy(SPSite site)
	{
		object obj = ((StringDictionary)(object)site.RootWeb.Properties)["dlc_siteHasExpirationPolicy"];
		if (obj != null)
		{
			return 0 == CaseInsensitiveComparer.DefaultInvariant.Compare(bool.TrueString, obj);
		}
		return false;
	}

	internal static void MarkAsHavingExpirationPolicy(SPContentType ct)
	{
		ULS.SendTraceTag(4208128u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Marking retention policy on content type {0}.", ct.Name);
		SPWeb parentWeb = ct.ParentWeb;
		SPSite site = parentWeb.Site;
		MarkAsHavingExpirationPolicy(site, parentWeb);
		ULS.SendTraceTag(4035490u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully marked retention policy on content type {0}, web {1}, site {2}.", ct.Name, parentWeb.Url, site.Url);
	}

	internal static bool MarkedAsHavingExpirationPolicy(SPList list)
	{
		object obj = list.RootFolder.Properties["dlc_listHasExpirationPolicy"];
		if (obj != null)
		{
			return 0 == CaseInsensitiveComparer.DefaultInvariant.Compare(bool.TrueString, obj);
		}
		return false;
	}

	internal static void MarkAsHavingExpirationPolicy(SPList list)
	{
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		ULS.SendTraceTag(4208129u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Marking retention policy on list {0}", list.Title);
		if (!MarkedAsHavingExpirationPolicy(list))
		{
			list.RootFolder.Properties["dlc_listHasExpirationPolicy"] = bool.TrueString;
			list.RootFolder.Update();
			MarkAsHavingExpirationPolicy(list.ParentWeb.Site, list.ParentWeb);
			ULS.SendTraceTag(4035491u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully marked retention policy on list {0}, web {1}, site {2}.", list.Title, list.ParentWebUrl, list.ParentWeb.Site.Url);
		}
	}

	internal static void MarkAsHavingExpirationPolicy(SPSite parentSite, SPWeb parentWeb)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		if (parentSite == null)
		{
			throw new ArgumentNullException("parentSite");
		}
		if (parentWeb == null)
		{
			throw new ArgumentNullException("parentWeb");
		}
		bool fSiteMarkedAsHavingPolicy = HasExpirationPolicy(parentSite);
		bool fWebMarkedAsHavingPolicy = parentWeb != null && MarkedAsHavingExpirationPolicy(parentWeb);
		if (fSiteMarkedAsHavingPolicy && (parentWeb == null || fWebMarkedAsHavingPolicy))
		{
			return;
		}
		SPSecurity.RunWithElevatedPrivileges((CodeToRunElevated)delegate
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected O, but got Unknown
			SPSite val = new SPSite(parentSite.ID);
			try
			{
				Policy.MarkAsHavingPolicy(val, null);
				if (!fSiteMarkedAsHavingPolicy)
				{
					val.AllowUnsafeUpdates = true;
					SPWeb rootWeb = val.RootWeb;
					rootWeb.AllowUnsafeUpdates = true;
					((StringDictionary)(object)rootWeb.Properties)["dlc_siteHasExpirationPolicy"] = bool.TrueString;
					rootWeb.Properties.Update();
				}
				if (!fWebMarkedAsHavingPolicy)
				{
					SPWeb val2 = val.OpenWeb(parentWeb.ID);
					try
					{
						val2.AllowUnsafeUpdates = true;
						((StringDictionary)(object)val2.Properties)["dlc_webHasExpirationPolicy"] = bool.TrueString;
						val2.Properties.Update();
						return;
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		});
		ULS.SendTraceTag(4035520u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Successfully marked retention policy on site {0}.", parentSite.Url);
	}

	internal static string GetRetentionViewFields(SPFieldCollection fields)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Invalid comparison between Unknown and I4
		if (fields == null || ((SPBaseCollection)fields).Count == 0)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, ContentIterator.ItemCoreViewFields + "<FieldRef Name=\"{0}\" /><FieldRef Name=\"{1}\" /><FieldRef Name=\"{2}\" /><FieldRef Name=\"{3}\" /><FieldRef Name=\"{4}\" />", ExpirationDateFieldInternalName, ExpirationDateSavedFieldInternalName, RecordFieldNames.ItemExemptFromPolicy, RecordFieldNames.ItemHoldRecordStatus, RecordFieldNames.ItemIsLocked);
		foreach (SPField item in (SPBaseCollection)fields)
		{
			SPField val = item;
			if ((int)val.Type == 4)
			{
				stringBuilder.AppendFormat("<FieldRef Name=\"{0}\"/>", val.InternalName);
			}
		}
		return stringBuilder.ToString();
	}

	internal static bool PrepareListForRetentionAction(string retentionXml, string actionID)
	{
		if (!string.IsNullOrEmpty(retentionXml) && !string.IsNullOrEmpty(actionID))
		{
			return retentionXml.IndexOf(actionID, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}

	internal static bool RestrictViewFields(string strRetentionXml)
	{
		if (string.IsNullOrEmpty(strRetentionXml))
		{
			return true;
		}
		using (XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(strRetentionXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType == XmlNodeType.Element && xmlTextReader.LocalName == "formula")
				{
					string attribute = xmlTextReader.GetAttribute("id");
					if (!attribute.Equals("Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.BuiltIn") && !attribute.Equals("Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Formula.None"))
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	internal static string GetStageXml(string retentionXml, SPListItem listItem, out XmlNode customFormula, out string nextStageXml, bool getCurrentValue)
	{
		string itemRetentionStage = GetItemRetentionStage(listItem, getCurrentValue);
		string scheduleId = ScheduleIDFromType[(int)GetCurrentItemRetentionSchedule(listItem)];
		return GetStageXml(retentionXml, itemRetentionStage, scheduleId, out customFormula, out nextStageXml);
	}

	private static string GetStageXml(string retentionXml, string stageId, string scheduleId, out XmlNode customFormula, out string nextStageXml)
	{
		customFormula = null;
		nextStageXml = string.Empty;
		if (string.IsNullOrEmpty(retentionXml))
		{
			return string.Empty;
		}
		if (string.IsNullOrEmpty(scheduleId))
		{
			scheduleId = ScheduleIDFromType[0];
		}
		string result = string.Empty;
		XmlTextReader xmlTextReader = null;
		XmlDocument xmlDocument = new XmlDocument();
		string value = string.Empty;
		string value2 = string.Empty;
		string s = string.Empty;
		bool flag = false;
		using (xmlTextReader = new XmlTextReader(new StringReader(retentionXml)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			xmlTextReader.MoveToContent();
			if (xmlTextReader.LocalName.Equals("Schedules"))
			{
				xmlTextReader.ReadToFollowing("Schedule");
				do
				{
					string attribute = xmlTextReader.GetAttribute("type");
					flag = string.Equals(attribute, scheduleId, StringComparison.OrdinalIgnoreCase);
				}
				while (!flag && xmlTextReader.ReadToNextSibling("Schedule"));
				if (!flag)
				{
					return string.Empty;
				}
				s = xmlTextReader.ReadInnerXml();
			}
			else
			{
				s = retentionXml;
			}
		}
		using (xmlTextReader = new XmlTextReader(new StringReader(s)))
		{
			xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
			flag = false;
			bool flag2 = false;
			xmlTextReader.ReadToFollowing("data");
			while (!xmlTextReader.EOF && !(xmlTextReader.LocalName != "data"))
			{
				string attribute2 = xmlTextReader.GetAttribute("stageId");
				bool flag3 = !string.IsNullOrEmpty(xmlTextReader.GetAttribute("stageDeleted"));
				if (!flag3 && (string.IsNullOrEmpty(stageId) || string.IsNullOrEmpty(attribute2) || flag2))
				{
					flag = true;
					XmlNode xmlNode = xmlDocument.ReadNode(xmlTextReader);
					nextStageXml = xmlNode.OuterXml;
					customFormula = xmlNode.SelectSingleNode("formula");
					break;
				}
				if (attribute2 == stageId)
				{
					if (!flag3 && !string.IsNullOrEmpty(xmlTextReader.GetAttribute("recur")))
					{
						value2 = xmlTextReader.GetAttribute("offset");
						value = xmlTextReader.GetAttribute("unit");
					}
					result = xmlTextReader.ReadOuterXml();
					flag2 = true;
				}
				else
				{
					xmlTextReader.ReadToNextSibling("data");
				}
				if (flag)
				{
					break;
				}
			}
			if (!string.IsNullOrEmpty(value2) && !string.IsNullOrEmpty(value))
			{
				if (customFormula == null)
				{
					customFormula = xmlDocument.CreateNode(XmlNodeType.Element, "formula", "");
					customFormula.InnerXml = string.Empty;
				}
				XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("offset");
				xmlAttribute.Value = value2;
				customFormula.Attributes.Append(xmlAttribute);
				xmlAttribute = xmlDocument.CreateAttribute("unit");
				xmlAttribute.Value = value;
				customFormula.Attributes.Append(xmlAttribute);
			}
		}
		return result;
	}

	public static void ExpireItemsViaSearch(SPList list, string basedDateColumn, int expirationPeriodInDays, string contentType = null)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Invalid comparison between Unknown and I4
		if (list == null)
		{
			throw new ArgumentException("list");
		}
		DateTime expireDate = DateTime.UtcNow.AddDays(-1 * expirationPeriodInDays);
		SPSiteComplianceItemContainer container = new SPSiteComplianceItemContainer(list.ParentWeb.Site);
		SPSearchComplianceItemPagedReader sPSearchComplianceItemPagedReader = new SPSearchComplianceItemPagedReader(container);
		sPSearchComplianceItemPagedReader.Query = BuildQueryForListExpiration(list, basedDateColumn, expirationPeriodInDays, contentType);
		sPSearchComplianceItemPagedReader.Scenario = PolicyScenario.Hold;
		sPSearchComplianceItemPagedReader.RetentionQueryBasedonField = basedDateColumn;
		int num = 0;
		int num2 = 0;
		for (IEnumerable<ComplianceItem> nextPage = sPSearchComplianceItemPagedReader.GetNextPage(); nextPage != null; nextPage = sPSearchComplianceItemPagedReader.GetNextPage())
		{
			int num3 = 0;
			num++;
			foreach (ComplianceItem item in nextPage)
			{
				num3++;
				try
				{
					if (!(item is SPListItemComplianceItem { ListItem: var listItem }))
					{
						throw new InvalidOperationException("ComplianceItem is not a valid SPListComplianceItem.");
					}
					if (listItem == null)
					{
						throw new InvalidOperationException("Unable to retrieve List Item from SPListItemPolicyItem");
					}
					if (listItem.Folder == null && ValidateDocumentBeforeDelete(listItem, basedDateColumn, expireDate))
					{
						SPFile file = listItem.File;
						if (file != null && (int)file.CheckOutType != 2)
						{
							file.UndoCheckOut();
						}
						if (file != null)
						{
							file.Recycle();
						}
						else
						{
							listItem.Recycle();
						}
						num2++;
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20449295u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Fail to remove item {0}. Exception {1}.", item.Id, ex.ToString());
				}
			}
			if (sPSearchComplianceItemPagedReader.InLastPage)
			{
				ULS.SendTraceTag(20714560u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Finishing processing the last page. Total page reads {0}", num);
				break;
			}
		}
		ULS.SendTraceTag(20449297u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Finished process list {0}, in web {1}, site {2}, based colum {3}, expiration period {4}, content type {5}. Number of pages {6}, items processed {7}.", list.ID, list.ParentWeb.ID, list.ParentWeb.Site.Url, basedDateColumn, expirationPeriodInDays, (contentType == null) ? string.Empty : contentType, num, num2);
	}

	private static string BuildQueryForListExpiration(SPList list, string basedDateColumn = null, int expirationPeriodInDays = 0, string contentType = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"(SiteID:\"{list.ParentWeb.Site.ID}\" AND WebID:\"{list.ParentWeb.ID}\" AND ListId:\"{list.ID}\")");
		if (basedDateColumn != null && expirationPeriodInDays != 0)
		{
			stringBuilder.Append($" AND ({basedDateColumn}<\"{DateTime.UtcNow.AddDays(-1 * expirationPeriodInDays)}\")");
		}
		if (contentType != null)
		{
			stringBuilder.Append($" AND (ContentType:\"{contentType}\")");
		}
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, " AND (ContentClass:STS_ListItem_DocumentLibrary OR ContentClass:STS_ListItem_MySiteDocumentLibrary)");
		return stringBuilder.ToString();
	}

	private static bool ValidateDocumentBeforeDelete(SPListItem spListItem, string baseDateColumn, DateTime expireDate)
	{
		object obj = null;
		DateTime minValue = DateTime.MinValue;
		switch (baseDateColumn)
		{
		case "Created":
			obj = ((SPItem)spListItem)["Created_x0020_Date"];
			break;
		case "Modified":
			obj = ((SPItem)spListItem)["Last_x0020_Modified"];
			break;
		}
		if (obj != null)
		{
			minValue = (DateTime)SPFieldDateTime.GetDateTimeFromObject(spListItem.ParentList.ParentWeb, (SPDateFormat)0, obj, true);
			return minValue < expireDate;
		}
		return false;
	}
}
