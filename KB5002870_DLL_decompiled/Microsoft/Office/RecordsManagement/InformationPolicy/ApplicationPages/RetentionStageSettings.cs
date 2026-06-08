using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Office.DocumentManagement;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.RecordsManagement.PolicyFeatures;
using Microsoft.Office.RecordsManagement.RecordsRepository;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Publishing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;
using Microsoft.SharePoint.Workflow;

namespace Microsoft.Office.RecordsManagement.InformationPolicy.ApplicationPages;

[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
public class RetentionStageSettings : LayoutsPageBase
{
	private const string QStrListParam = "List";

	private const string QStrCtypeParam = "ctype";

	private const string QStrScheduleParam = "l";

	private const string ActionErrorKey = "ActionError";

	private const string ActionDescriptionFormat = "ActionDescriptions[\"{0}\"] = \"{1}\";\n";

	protected RadioButton PropertiesBasedExpirationFormula;

	protected RadioButton WorkflowBasedExpirationFormula;

	protected RadioButton CustomExpirationFormula;

	protected TextBox TxtBoxTimePeriod;

	protected DropDownList DropDownListProperties;

	protected DropDownList DropDownListTimeUnit;

	protected DropDownList DropDownListCustomPeriod;

	protected Literal BaseCTWarning;

	protected DropDownList DropDownListActions;

	protected DropDownList DropDownListWorkflows;

	protected DropDownList DropDownListDestinations;

	protected TextBox TxtExpirationExplanation;

	protected RadioButton RadioBtnCopyDestination;

	protected RadioButton RadioBtnMoveDestination;

	protected RadioButton RadioBtnLinkDestination;

	protected CustomValidator ActionsValidator;

	protected CheckBox CheckRecurrence;

	protected TextBox TxtBoxTimePeriod2;

	protected DropDownList DropDownListTimeUnit2;

	private SPWeb web;

	private SPList list;

	private SPContentType ct;

	private bool isRecordSchedule;

	protected override void OnInit(EventArgs e)
	{
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		((UnsecuredLayoutsPageBase)this).OnInit(e);
		web = SPControl.GetContextWeb(((Control)(object)this).Context);
		string text = ((Page)this).Request.QueryString["List"];
		string text2 = ((Page)this).Request.QueryString["ctype"];
		string value = ((Page)this).Request.QueryString["l"];
		if (!string.IsNullOrEmpty(text))
		{
			list = web.Lists[new Guid(text)];
		}
		if (!string.IsNullOrEmpty(text2))
		{
			SPContentTypeId val = default(SPContentTypeId);
			((SPContentTypeId)(ref val))._002Ector(text2);
			if (list == null)
			{
				((SPSecurableObject)web).CheckPermissions((SPBasePermissions)1073741824);
				ct = web.ContentTypes[val];
			}
			else
			{
				((SPSecurableObject)list).CheckPermissions((SPBasePermissions)2048);
				ct = list.ContentTypes[val];
			}
		}
		isRecordSchedule = !string.IsNullOrEmpty(value);
	}

	protected override void OnPreRender(EventArgs e)
	{
		((UnsecuredLayoutsPageBase)this).OnPreRender(e);
		InitPageVariables();
	}

	protected override void OnLoad(EventArgs e)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((LayoutsPageBase)this).OnLoad(e);
		((DialogMaster)((Page)this).Master).OkButton.Attributes.Add("onclick", "ClientValidate();return false;");
		PopulateEventSection();
		PopulateActionSection();
		PopulateRecurrenceSection();
	}

	private void InitPageVariables()
	{
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "rbEventId", "var rbEventId = '" + PropertiesBasedExpirationFormula.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "rbFormulaId", "var rbFormulaId = '" + CustomExpirationFormula.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ddEventId", "var ddEventId = '" + DropDownListProperties.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ddFormulaId", "var ddFormulaId = '" + DropDownListCustomPeriod.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "txtEventOffsetId", "var txtEventOffsetId = '" + TxtBoxTimePeriod.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ddUnitId", "var ddUnitId = '" + DropDownListTimeUnit.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ddActionId", "var ddActionId = '" + DropDownListActions.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ddWFid", "var ddWFid = '" + DropDownListWorkflows.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ddLocationsId", "var ddLocationsId = '" + DropDownListDestinations.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "rbCopyId", "var rbCopyId = '" + RadioBtnCopyDestination.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "rbMoveId", "var rbMoveId = '" + RadioBtnMoveDestination.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "rbLinkId", "var rbLinkId = '" + RadioBtnLinkDestination.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "txtSendId", "var txtSendId = '" + TxtExpirationExplanation.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "cbrecurId", "var cbrecurId = '" + CheckRecurrence.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "txtrecurId", "var txtrecurId = '" + TxtBoxTimePeriod2.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "ddrecurId", "var ddrecurId = '" + DropDownListTimeUnit2.ClientID + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar1a", "var sendActionId = 'SendToAction';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar1b", "var wfActionId = 'WorkflowAction';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar2", "var pStageId = 'stageID';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar3", "var pEventbased = 'eventbased';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar4", "var pIsproperty = 'isProperty';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar5", "var pOffset = 'offset';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar6", "var pTimeunit = 'timeUnit';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar7", "var pEventid = 'eventId';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar8", "var pActionId = 'actionId';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar9", "var pActionName = 'actionName';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar10", "var pLocn = 'actionLocn';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar11", "var pActionStr = 'actionStr';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar12", "var pRecur = 'recur';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar13", "var pRecuroffset = 'recurOffset';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar14", "var pRecurunit = 'recurUnit';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar19", "var pScheduleId = 'scheduleID';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar20", "var recycleActionId = 'Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.MoveToRecycleBin';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar21", "var deleteActionId = 'Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Delete';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar22", "var skipActionId = 'Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Skip';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar23", "var recordActionId = 'Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Record';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar24", "var delDraftsActionId = 'Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousDrafts';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar25", "var delVersionsActionId = 'Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousVersions';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar15", "var pnumberError = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_numeric_validation")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar16", "var pdaysError = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_days_validation")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar17", "var pmonthsError = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_months_validation")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar18", "var pyearsError = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_years_validation")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "constvar19", "var actionErrorAttr = 'ActionError';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "expirationDateEventId", "var expirationDateEventId = '" + Expiration.ExpirationDateFieldInternalName + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "expirationDateEventName", "var expirationDateEventName = '" + SPHttpUtility.EcmaScriptStringLiteralEncode((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "RecordResourcesItemExpirationDate_DisplayName")) + "';\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "registerBuiltinActionDescriptions", "RegisterBuiltinActionDescriptions();\n");
		SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), "pageInit", "pageInit();\n");
	}

	private void PopulateEventSection()
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		bool flag = true;
		if (ct == null)
		{
			if (list != null)
			{
				foreach (SPField item7 in (SPBaseCollection)list.Fields)
				{
					SPField val = item7;
					if (IsValidDateField(val, bAllowSystemDates: true))
					{
						ListItem item = new ListItem(val.Title, val.InternalName);
						DropDownListProperties.Items.Add(item);
					}
				}
			}
			else
			{
				ListItem item2 = new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formulafields_modified"), SPBuiltInFieldNames.Modified);
				DropDownListProperties.Items.Add(item2);
				item2 = new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formulafields_created"), SPBuiltInFieldNames.Created);
				DropDownListProperties.Items.Add(item2);
			}
		}
		else
		{
			flag = isRecordSchedule || (ct.Id != SPBuiltInContentTypeId.Document && ct.Id != SPBuiltInContentTypeId.Item);
			foreach (SPField item8 in (SPBaseCollection)ct.Fields)
			{
				SPField val2 = item8;
				if (IsValidDateField(val2, flag))
				{
					ListItem item3 = new ListItem(val2.Title, val2.InternalName);
					DropDownListProperties.Items.Add(item3);
				}
			}
		}
		if (flag)
		{
			if (DropDownListProperties.Items.FindByValue(RecordFieldNames.ItemDeclaredRecord) == null)
			{
				ListItem item4 = new ListItem(Utility.GetResxResourceString("$Resources:dlccore,RecordResourcesItemDeclaredRecord_DisplayName;"), RecordFieldNames.ItemDeclaredRecord);
				DropDownListProperties.Items.Add(item4);
			}
			if (DropDownListProperties.Items.FindByValue(SPBuiltInFieldNames.Created) == null)
			{
				DropDownListProperties.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formulafields_created"), SPBuiltInFieldNames.Created));
			}
			DropDownListProperties.SelectedValue = SPBuiltInFieldNames.Created;
			BaseCTWarning.Visible = false;
		}
		else
		{
			BaseCTWarning.Visible = DropDownListProperties.Items == null || DropDownListProperties.Items.Count <= 0;
		}
		DropDownListTimeUnit.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_days"), "days"));
		DropDownListTimeUnit.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_months"), "months"));
		DropDownListTimeUnit.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_years"), "years"));
		DropDownListTimeUnit.SelectedValue = "years";
		PolicyFeatureCollection featureList = PolicyCatalog.FeatureList;
		PolicyFeature policyFeature = featureList[Expiration.PolicyId];
		PolicyResourceCollection resourceList = policyFeature.ResourceList;
		bool flag2 = RecordsRepositoryCommon.IsRecordCenterWeb(web);
		foreach (PolicyResource item9 in resourceList)
		{
			if (item9.Type == "DateCalculator")
			{
				ListItem item5 = new ListItem(item9.Name, item9.Id);
				DropDownListCustomPeriod.Items.Add(item5);
			}
			if (item9.Type == "Action" && ((!(item9.Id == "Microsoft.Office.RecordsManagement.RecordsRepository.RecordsRepositoryExpirationAction") && !(item9.Id == "Microsoft.Office.RecordsManagement.RecordsRepository.HoldingZoneExpirationAction")) || flag2))
			{
				if (item9.Description != null)
				{
					SPPageContentManager.RegisterStartupScript(((Control)(object)this).Page, ((object)this).GetType(), item9.Id, string.Format(CultureInfo.InvariantCulture, "ActionDescriptions[\"{0}\"] = \"{1}\";\n", new object[2]
					{
						SPHttpUtility.EcmaScriptStringLiteralEncode(item9.Id),
						SPHttpUtility.EcmaScriptStringLiteralEncode(item9.Description)
					}));
				}
				ListItem item6 = new ListItem(item9.Name, item9.Id);
				DropDownListActions.Items.Add(item6);
			}
		}
		CustomExpirationFormula.Enabled = DropDownListCustomPeriod.Items.Count > 0;
		DropDownListCustomPeriod.Enabled = DropDownListCustomPeriod.Items.Count > 0;
		bool flag3 = DropDownListProperties.Items.Count > 0;
		if (!flag3)
		{
			PropertiesBasedExpirationFormula.Checked = false;
		}
		PropertiesBasedExpirationFormula.Enabled = flag3;
	}

	private void PopulateActionSection()
	{
		DropDownListActions.Attributes.Add("onchange", "javascript:return ActionSelectionChanged(true);");
		SPSite contextSite = SPControl.GetContextSite(((Control)(object)this).Context);
		ListItem listItem = new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actions_movetorecycle"), "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.MoveToRecycleBin");
		DropDownListActions.Items.Add(listItem);
		if (!SPContext.Current.Web.RecycleBinEnabled)
		{
			listItem.Attributes.Add("ActionError", Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actionerr_recycle"));
		}
		DropDownListActions.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actions_delete"), "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Delete"));
		PopulateSendToAction(contextSite);
		PopulateWorkflowAction();
		DropDownListActions.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actions_skip"), "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Skip"));
		PopulateMakeRecordAction(contextSite);
		DropDownListActions.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actions_deletepreviousdrafts"), "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousDrafts"));
		DropDownListActions.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actions_deletepreviousversions"), "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.DeletePreviousVersions"));
		TxtExpirationExplanation.Text = (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_sendaction_explanation");
	}

	private void PopulateSendToAction(SPSite site)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		ListItem listItem = new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actions_transfer"), "SendToAction");
		DropDownListActions.Items.Add(listItem);
		if (ct != null)
		{
			if (!((object)ct.Id/*cast due to .constrained prefix*/).Equals((object)SPBuiltInContentTypeId.BlogPost))
			{
				SPContentTypeId id = ct.Id;
				if (!((SPContentTypeId)(ref id)).IsChildOf(SPBuiltInContentTypeId.BlogPost) && !((object)ct.Id/*cast due to .constrained prefix*/).Equals((object)SPBuiltInContentTypeId.WikiDocument))
				{
					SPContentTypeId id2 = ct.Id;
					if (!((SPContentTypeId)(ref id2)).IsChildOf(SPBuiltInContentTypeId.WikiDocument) && !((object)ct.Id/*cast due to .constrained prefix*/).Equals((object)ContentTypeId.Page))
					{
						SPContentTypeId id3 = ct.Id;
						if (!((SPContentTypeId)(ref id3)).IsChildOf(ContentTypeId.Page))
						{
							goto IL_012a;
						}
					}
				}
			}
			listItem.Attributes.Add("ActionError", (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actionserr1_transfer"));
			return;
		}
		goto IL_012a;
		IL_012a:
		ICollection<SPOfficialFileHost> officialFileHosts = CommonUtility.GetOfficialFileHosts(site);
		if (officialFileHosts != null && officialFileHosts.Count > 0)
		{
			foreach (SPOfficialFileHost item in officialFileHosts)
			{
				DropDownListDestinations.Items.Add(new ListItem(item.OfficialFileName, item.UniqueId.ToString()));
			}
			return;
		}
		listItem.Attributes.Add("ActionError", Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actionserr2_transfer"));
	}

	private void PopulateWorkflowAction()
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected O, but got Unknown
		ListItem listItem = new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actions_wf"), "WorkflowAction");
		DropDownListActions.Items.Add(listItem);
		if (ct == null && list == null)
		{
			listItem.Attributes.Add("ActionError", (string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actionserr1_wf"));
			return;
		}
		Hashtable hashtable = new Hashtable();
		if (ct != null)
		{
			foreach (SPWorkflowAssociation item2 in (SPBaseCollection)ct.WorkflowAssociations)
			{
				SPWorkflowAssociation val = item2;
				if (!hashtable.ContainsKey(val.ParentAssociationId))
				{
					ListItem value = new ListItem(val.Name, val.ParentAssociationId.ToString());
					hashtable.Add(val.ParentAssociationId, value);
				}
			}
		}
		else
		{
			foreach (SPContentType item3 in (SPBaseCollection)list.ContentTypes)
			{
				SPContentType val2 = item3;
				foreach (SPWorkflowAssociation item4 in (SPBaseCollection)val2.WorkflowAssociations)
				{
					SPWorkflowAssociation val3 = item4;
					if (!hashtable.ContainsKey(val3.ParentAssociationId))
					{
						ListItem value2 = new ListItem(val3.Name, val3.ParentAssociationId.ToString());
						hashtable.Add(val3.ParentAssociationId, value2);
					}
				}
			}
		}
		if (list != null)
		{
			foreach (SPWorkflowAssociation item5 in (SPBaseCollection)list.WorkflowAssociations)
			{
				SPWorkflowAssociation val4 = item5;
				if (!hashtable.ContainsKey(val4.Id))
				{
					ListItem value3 = new ListItem(val4.Name, val4.Id.ToString());
					hashtable.Add(val4.Id, value3);
				}
			}
		}
		foreach (ListItem value4 in hashtable.Values)
		{
			DropDownListWorkflows.Items.Add(value4);
		}
		DropDownListWorkflows.Visible = DropDownListWorkflows.Items.Count > 0;
		if (DropDownListWorkflows.Items.Count <= 0)
		{
			string resourceId = ((list != null) ? "expiration_actionserr2_wf" : "expiration_actionserr3_wf");
			listItem.Attributes.Add("ActionError", Utility.GetWebPageResxResourceString("dlcpolicy", resourceId));
		}
	}

	private void PopulateMakeRecordAction(SPSite site)
	{
		if (!isRecordSchedule)
		{
			ListItem listItem = new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_actions_record"), "Microsoft.Office.RecordsManagement.PolicyFeatures.Expiration.Action.Record");
			DropDownListActions.Items.Add(listItem);
			if (!Records.IsInPlaceRecordsEnabled(site))
			{
				listItem.Attributes.Add("ActionError", Utility.GetWebPageResxResourceString("dlcpolicy", "expiration_actionerr_record"));
			}
		}
	}

	private void PopulateRecurrenceSection()
	{
		DropDownListTimeUnit2.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_days"), "days"));
		DropDownListTimeUnit2.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_months"), "months"));
		DropDownListTimeUnit2.Items.Add(new ListItem((string)((TemplateControl)this).GetGlobalResourceObject("dlcpolicy", "expiration_formula_years"), "years"));
		DropDownListTimeUnit2.SelectedValue = "years";
	}

	private static bool IsValidDateField(SPField field, bool bAllowSystemDates)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (field == null)
		{
			return false;
		}
		bool flag = (int)field.Type == 4 && field.InternalName != Expiration.ExpirationDateFieldInternalName && field.InternalName != Expiration.ExpirationDateSavedFieldInternalName;
		if (flag && !bAllowSystemDates)
		{
			flag = field.Id != SPBuiltInFieldId.Created && field.Id != SPBuiltInFieldId.Modified;
		}
		return flag;
	}
}
