using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Web.UI;
using Microsoft.Office.CompliancePolicy.PolicyEvaluation;
using Microsoft.Office.CompliancePolicy.SharePoint;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Controls;
using Microsoft.Office.RecordsManagement.Holds;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities.Security;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class ItemExpirationUI : LayoutsPageBase, ICallbackEventHandler
{
	private const string EventArg_Exempt = "ID_Exempt";

	private const string EventArg_Record = "ID_Recd";

	protected SPListItem ItemContext;

	protected StageViewGridControl StageViewControl;

	private bool m_calculateitemschedule = true;

	private RetentionScheduleSource m_scheduletype;

	private string m_schedulesource;

	private string m_scheduledesc;

	protected SPWeb web;

	private SPList list;

	private int itemId;

	private List<SPComplianceTag> m_ListOfComplianceTags;

	private bool m_bComplianceTagsInited;

	private bool isRecord;

	private bool isOnHold;

	private bool isExempt;

	private string returnValue = string.Empty;

	protected List<SPComplianceTag> ComplianceTags
	{
		get
		{
			if (!m_bComplianceTagsInited)
			{
				SPWeb contextWeb = SPControl.GetContextWeb(((Control)(object)this).Context);
				SPSite site = contextWeb.Site;
				m_ListOfComplianceTags = SPComplianceUtility.GetAllSPComplianceTagsForSite(site);
				m_bComplianceTagsInited = true;
			}
			return m_ListOfComplianceTags;
		}
	}

	protected string FolderPath => SPUtility.GetUrlDirectory(ItemContext.Url);

	protected string ItemScheduleDescription
	{
		get
		{
			if (m_calculateitemschedule)
			{
				EvaluateSchedule();
			}
			return m_scheduledesc;
		}
	}

	protected string ItemScheduleSource
	{
		get
		{
			if (m_calculateitemschedule)
			{
				EvaluateSchedule();
			}
			return m_schedulesource;
		}
	}

	protected string ItemExemptStatus
	{
		get
		{
			if (!isExempt)
			{
				return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemExemptFalse");
			}
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemExemptTrue");
		}
	}

	protected string ItemRecordStatus
	{
		get
		{
			DateTime? dateTime = Records.RecordDeclarationDate(ItemContext);
			string result = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemRecordFalse");
			if (dateTime.HasValue)
			{
				result = string.Format(CultureInfo.CurrentUICulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemRecordStatusWithDate"), new object[1] { SPUtility.FormatDate(SPContext.Current.Web, dateTime.Value, (SPDateFormat)1) });
			}
			return result;
		}
	}

	protected string ItemComplianceTagExpirationStatus
	{
		get
		{
			string text = null;
			string result = null;
			if (list != null || ItemContext != null)
			{
				text = (string)((SPItem)ItemContext)["_ComplianceTag"];
				if (!string.IsNullOrEmpty(text))
				{
					foreach (SPComplianceTag complianceTag in ComplianceTags)
					{
						if (string.Compare(complianceTag.TagName, text, StringComparison.OrdinalIgnoreCase) != 0)
						{
							continue;
						}
						if (!complianceTag.HasRetentionAction)
						{
							break;
						}
						DateTime dateTime = DateTime.UtcNow;
						DateTime utcNow = DateTime.UtcNow;
						object obj = null;
						try
						{
							if (string.Compare(complianceTag.TagRetentionBasedOn, TagRetentionBasedOn.TaggedAgeInDays.ToString(), ignoreCase: true) == 0)
							{
								obj = ((SPItem)ItemContext)["_ComplianceTagWrittenTime"];
								dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat((string)obj);
							}
							else if (string.Compare(complianceTag.TagRetentionBasedOn, TagRetentionBasedOn.CreationAgeInDays.ToString(), ignoreCase: true) == 0)
							{
								obj = ((SPItem)ItemContext)["Created_x0020_Date"];
								dateTime = SPUtility.CreateSystemDateTimeFromXmlDataDateTimeFormat((string)obj);
							}
							else if (string.Compare(complianceTag.TagRetentionBasedOn, TagRetentionBasedOn.ModificationAgeInDays.ToString(), ignoreCase: true) == 0)
							{
								dateTime = (DateTime)((SPItem)ItemContext)["Modified"];
							}
							else if (string.Compare(complianceTag.TagRetentionBasedOn, TagRetentionBasedOn.EventAgeInDays.ToString(), ignoreCase: true) == 0)
							{
								dateTime = (DateTime)((SPItem)ItemContext)["TagEventDate"];
							}
							if (complianceTag.TagDuration > 0)
							{
								utcNow = dateTime.AddDays(complianceTag.TagDuration);
								result = string.Format(CultureInfo.CurrentUICulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_LabelExpirationDate"), new object[1] { SPUtility.FormatDate(SPContext.Current.Web, utcNow, (SPDateFormat)1) });
							}
						}
						catch (Exception ex)
						{
							ULS.SendTraceTag(24916447u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Cannot get the item date  SiteId:{0}, WebId:{1}, ListId:{2}  item {3} ,error {4})", ItemContext.Web.Site.ID, ItemContext.Web.ID, ItemContext.ParentList.ID, ((SPItem)ItemContext).ID, ex);
						}
						break;
					}
				}
			}
			return result;
		}
	}

	protected string ItemComplianceTagStatus
	{
		get
		{
			string text = null;
			if (list != null || ItemContext != null)
			{
				text = (string)((SPItem)ItemContext)["_ComplianceTag"];
				if (string.IsNullOrEmpty(text))
				{
					text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "policy_none");
				}
				else
				{
					foreach (SPComplianceTag complianceTag in ComplianceTags)
					{
						if (complianceTag.TagName.Equals(text))
						{
							text = (string.IsNullOrEmpty(complianceTag.DisplayName) ? text : complianceTag.DisplayName);
							break;
						}
					}
				}
			}
			return text;
		}
	}

	protected string ItemHoldStatus
	{
		get
		{
			if (!isOnHold)
			{
				return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemHoldFalse");
			}
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemHoldTrue");
		}
	}

	protected bool CanHaveRetentionSchedules
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			if ((int)ItemContext.FileSystemObjectType == 1)
			{
				SPContentTypeId id = ItemContext.ContentType.Id;
				if (!((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.DocumentSet))
				{
					if (m_calculateitemschedule)
					{
						EvaluateSchedule();
					}
					if (m_scheduletype == RetentionScheduleSource.ParentFolder || m_scheduletype == RetentionScheduleSource.ParentList)
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	protected bool CanHaveManageScheduleLink
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			if (list == null || ItemContext == null)
			{
				return false;
			}
			if ((int)ItemContext.FileSystemObjectType == 1)
			{
				return true;
			}
			return false;
		}
	}

	protected bool CanHaveAuditReport
	{
		get
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Invalid comparison between Unknown and I4
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			if (list == null || ItemContext == null)
			{
				return false;
			}
			if (web.Site.Features[DlcFeatureIds.Reporting] != null && !web.Site.ReadOnly && web.CurrentUser != null && web.CurrentUser.IsSiteAuditor)
			{
				if ((int)ItemContext.FileSystemObjectType == 1)
				{
					SPContentTypeId id = ItemContext.ContentType.Id;
					return ((SPContentTypeId)(ref id)).IsChildOf(DlcContentTypeIds.DocumentSet);
				}
				return true;
			}
			return false;
		}
	}

	protected bool CanHaveRecord
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Invalid comparison between Unknown and I4
			if (list == null || ItemContext == null)
			{
				return false;
			}
			return (int)ItemContext.FileSystemObjectType != 1;
		}
	}

	protected bool SupportTagInformation
	{
		get
		{
			if (list == null || ItemContext == null)
			{
				return false;
			}
			return Utility.TenantTagPolicyEnabled(web);
		}
	}

	protected bool HasExpirationTime => !string.IsNullOrEmpty(ItemComplianceTagExpirationStatus);

	protected override void OnLoad(EventArgs e)
	{
		((LayoutsPageBase)this).OnLoad(e);
		web = SPControl.GetContextWeb(((Control)(object)this).Context);
		bool readOnly = web.Site.ReadOnly;
		string text = ((Page)this).Request.QueryString["List"];
		if (string.IsNullOrEmpty(text))
		{
			throw new ArgumentException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expirationconfigerrorListNotFound"));
		}
		try
		{
			if (!CommonUtilities.TryGetListByID(web, new Guid(text), false, ref list))
			{
				throw new ArgumentException((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expirationconfigerrorListNotFound"));
			}
		}
		catch (FormatException ex)
		{
			ULS.SendTraceTag(1953856116u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "List Id was not in correct format: FormatException when attempting get list id from {0}: {1}", text, ex.StackTrace);
			throw;
		}
		string text2 = ((Page)this).Request.QueryString["ID"];
		if (!int.TryParse(text2, out itemId) || itemId == 0)
		{
			throw new ArgumentException(string.Format(CultureInfo.InvariantCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expirationconfigerrorFolderNotFound"), new object[1] { text2 }));
		}
		ItemContext = list.GetItemById(itemId);
		if (ItemContext == null)
		{
			throw new InvalidOperationException();
		}
		Hashtable properties = list.RootFolder.Properties;
		bool boolValueFromHashtable = Records.GetBoolValueFromHashtable(properties, "ecm_AutoDeclareRecords");
		bool flag = Records.IsInPlaceRecordsEnabled(SPControl.GetContextSite(((Control)(object)this).Context));
		bool flag2 = Hold.IsHoldEnabledForCurrentUser(web);
		bool flag3 = true;
		isRecord = Records.IsRecord(ItemContext);
		try
		{
			isExempt = Policy.IsItemExempt(ItemContext);
		}
		catch (ArgumentException)
		{
			flag3 = false;
		}
		bool flag4 = ((SPSecurableObject)list).DoesUserHavePermissions((SPBasePermissions)2048);
		isOnHold = Hold.IsItemOnHold(ItemContext);
		ConfigureOkButton();
		StageViewControl.CtxItem = ItemContext;
		StageViewControl.CustomRetentionXml = ItemScheduleDescription;
		string callbackEventReference = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "'" + "ID_Exempt" + "'", "ToggleExemptStatus", "''", "ToggleExemptStatusErr", useAsync: false);
		string text3 = "function ChangeExemptStatus() { " + callbackEventReference + ";}";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "ToggleExemptStatusID", text3);
		string callbackEventReference2 = ((Control)(object)this).Page.ClientScript.GetCallbackEventReference((Control)(object)this, "'" + "ID_Recd" + "'", "ToggleRecordStatus", "''", "ToggleRecordStatusErr", useAsync: false);
		text3 = "function ChangeRecordStatus() { " + callbackEventReference2 + ";}";
		SPPageContentManager.RegisterClientScriptBlock(((Control)(object)this).Page, ((object)this).GetType(), "ToggleRecdStatusID", text3);
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		RecordRestrictions restrictions = RecordRestrictions.BlockDelete | RecordRestrictions.BlockEdit;
		if (SecurityUtilities.DoesUserHaveAccessToRootwebProperties(SPContext.Current.Site))
		{
			SPWeb rootWeb = SPContext.Current.Site.RootWeb;
			flag5 = Records.GetListAllowsManualRecordDeclaration(list, rootWeb.Properties);
			flag6 = flag5 && Records.DoesUserHavePermissionsAndRestrictionsToDeclare(list, rootWeb, out restrictions);
			flag7 = flag5 && Records.DoesUserHavePermissionsToUndeclare(list, rootWeb);
		}
		string resourceKey = "itemexpiration_recd_confirmation";
		if (restrictions == RecordRestrictions.BlockDelete)
		{
			resourceKey = "itemexpiration_recd_confirmation_delete_only";
		}
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "brecordBlocked", "var brecordBlocked = " + ((restrictions == RecordRestrictions.None) ? "false" : "true") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "bautoDeclare", "var bautoDeclare = " + (boolValueFromHashtable ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "brecordEnabled", "var brecordEnabled = " + ((!readOnly && flag) ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "bholdEnabled", "var bholdEnabled = " + ((!readOnly && flag2) ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "bexemptEnabled", "var bexemptEnabled = " + ((!readOnly && flag3 && flag4) ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "hasDeclareRight", "var hasDeclareRight = " + (flag6 ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "hasUndeclareRight", "var hasUndeclareRight = " + (flag7 ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "isexempt", "var isexempt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemExemptTrue")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "isnotexempt", "var notexempt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemExemptFalse")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "isrecd", "var isrecd = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemRecordTrue")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "isnrecd", "var isnrecd = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ItemRecordFalse")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "declex", "var declex = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_exemptbuttontext")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "undeclex", "var undeclex = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_removeexemptionbuttontext")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "declrecd", "var declrecd = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_declrecord")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "undeclrecd", "var undeclrecd = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_undeclrecord")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "bIsRecd", "var bIsRecd = " + (isRecord ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "bIsExempt", "var bIsExempt = " + (isExempt ? "true" : "false") + ";\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "processing", "var processing = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_status_processing")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "exPrompt", "var exprompt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_exempt_confirmation")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "unexPrompt", "var unexprompt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_unexempt_confirmation")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "recdPrompt", "var recdprompt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", resourceKey)) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "nrecdPrompt", "var nrecdprompt = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_notrecd_confirmation")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, typeof(ItemExpirationUI), "startup", "StartupScript();\n");
	}

	private void ConfigureOkButton()
	{
		MasterPage master = ((Page)this).Master;
		DialogMaster val = (DialogMaster)(object)((master is DialogMaster) ? master : null);
		if (val != null)
		{
			val.OkButton.Visible = false;
			val.StrictMode = SPUtility.IsCompatibilityLevel15Up;
		}
	}

	private void EvaluateSchedule()
	{
		string retentionSourceId = string.Empty;
		m_scheduledesc = Expiration.GetRetentionPolicyForItem(((UnsecuredLayoutsPageBase)this).Site, ItemContext, useCachedSettings: false, out m_scheduletype, out retentionSourceId);
		if (ListPolicySettings.ExemptFromPolicy(m_scheduledesc, Expiration.GetScheduleForItem(ItemContext)))
		{
			m_scheduledesc = string.Empty;
		}
		m_schedulesource = GetRetentionSourceAsString(m_scheduletype, retentionSourceId);
		m_calculateitemschedule = false;
	}

	private string GetRetentionSourceAsString(RetentionScheduleSource source, string folderUrl)
	{
		switch (source)
		{
		case RetentionScheduleSource.ContentType:
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_ctsource");
		case RetentionScheduleSource.ParentList:
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_listsource");
		case RetentionScheduleSource.ParentFolder:
		{
			object[] args = new object[1] { Path.GetFileName(folderUrl) };
			return string.Format(CultureInfo.CurrentCulture, (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_foldersource"), args);
		}
		default:
			return (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "itemexpiration_retention_stages");
		}
	}

	public string GetCallbackResult()
	{
		return returnValue;
	}

	private void ToggleExemptionState(SPListItem item)
	{
		try
		{
			if (Policy.IsItemExempt(item))
			{
				Policy.RemoveExemption(item);
				returnValue = "false";
			}
			else
			{
				Policy.SetExemption(item);
				returnValue = "true";
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(1668839737u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Failed to toggle exemption state : {0}. Exception Message : {1}, Stack Trace : {2}", item.File.Path, ex.Message, ex.StackTrace);
		}
	}

	void ICallbackEventHandler.RaiseCallbackEvent(string eventArgument)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		ElevatedSiteAndWebProcessor val = null;
		if (ItemContext == null)
		{
			return;
		}
		switch (eventArgument)
		{
		case "ID_Exempt":
			try
			{
				if (Records.IsRecord(ItemContext))
				{
					SPSite site = web.Site;
					SPWeb obj = web;
					if (val == null)
					{
						val = (ElevatedSiteAndWebProcessor)delegate(SPSite siteElev, SPWeb webElev, bool isNewUserToken)
						{
							//IL_001a: Unknown result type (might be due to invalid IL or missing references)
							//IL_0024: Expected O, but got Unknown
							SPListItem listItemFromWeb = CommonUtilities.GetListItemFromWeb(webElev, ItemContext.Url);
							CommonUtilities.BypassLocks(listItemFromWeb, new BypassLockedItemDelegateMethod(ToggleExemptionState));
						};
					}
					CommonUtilities.RunWithElevatedSiteAndWebEx(site, obj, true, false, val);
				}
				else
				{
					ToggleExemptionState(ItemContext);
				}
				break;
			}
			catch (ArgumentException)
			{
				returnValue = "false";
				break;
			}
		case "ID_Recd":
			if (Records.IsRecord(ItemContext))
			{
				try
				{
					ULS.SendTraceTag(21628808u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Undeclare item {0} ", ItemContext.Url);
					Records.UndeclareItemAsRecord(ItemContext);
					returnValue = "false";
					break;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(892614776u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to undeclare item {0} due to exception {1}: {2}", ItemContext.Url, ex.Message, ex.StackTrace);
					returnValue = "true";
					break;
				}
			}
			try
			{
				ULS.SendTraceTag(21628809u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "declare item {0} ", ItemContext.Url);
				Records.DeclareItemAsRecord(ItemContext);
				returnValue = "true";
				break;
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(892614777u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Failed to Declare item as record {0} due to exception {1}: {2}", ItemContext.Url, ex2.Message, ex2.StackTrace);
				returnValue = "false";
				break;
			}
		}
	}
}
